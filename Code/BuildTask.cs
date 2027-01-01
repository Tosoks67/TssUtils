using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Microsoft.Build.Framework;
using TssUtils.Code.Classes;
using TssUtils.Code.Classes.Results;
using TssUtils.Code.Extensions;
using TssUtils.LocalizedResources;
using Task = Microsoft.Build.Utilities.Task;

namespace TssUtils.Code;

[UsedImplicitly]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
[SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
public class BuildTask : Task
{
    [Required] public string AssemblyPath { get; set; } = string.Empty;
    [Required] public string OutputPath { get; set; } = string.Empty;
    [Required] public string ReferencePath { get; set; } = string.Empty;
    public string[] BlacklistedAssemblyNames { get; set; } = [];

    public override bool Execute()
    {
        (AssemblyName Name, string FullPath)[] outputAssemblyNames = [];
        (AssemblyName Name, string FullPath)[] referenceAssemblyNames = [];

        try
        {
            BlacklistedAssemblyNames =
            [
                .. BlacklistedAssemblyNames
                    .Select(static str => str.Trim())
                    .Where(static str => !str.IsEmptyOrWhitespace())
            ];

            outputAssemblyNames =
            [
                .. Directory.GetFiles(OutputPath, "*.dll")
                    .Select((AssemblyName, string)? (path) =>
                        {
                            if (
                                !TryGet<AssemblyName>
                                    .RunSafe(() =>
                                        AssemblyName.GetAssemblyName(path)
                                    )
                                    .HasErrored(out _, out var value)
                            )
                                return (value, path);

                            Log.LogWarning(
                                LocalizedBuildTask.AssemblyNameLoadFailed,
                                "output",
                                Path.GetFileName(path)
                            );
                            return null;
                        }
                    )
                    .RemoveNulls()
            ];
            referenceAssemblyNames =
            [
                .. Directory.GetFiles(ReferencePath, "*.dll")
                    .Select((AssemblyName, string)? (path) =>
                        {
                            if (
                                !TryGet<AssemblyName>
                                    .RunSafe(() =>
                                        AssemblyName.GetAssemblyName(path)
                                    )
                                    .HasErrored(out _, out var value)
                            )
                                return (value, path);

                            Log.LogWarning(
                                LocalizedBuildTask.AssemblyNameLoadFailed,
                                "reference",
                                Path.GetFileName(path)
                            );
                            return null;
                        }
                    )
                    .RemoveNulls()
            ];

            AppDomain.CurrentDomain.AssemblyResolve += Resolver;

            if (!File.Exists(AssemblyPath))
            {
                Log.LogError(LocalizedBuildTask.TargetDllNotFound, AssemblyPath);
                return false;
            }

            var assemblyToCheck = Assembly.LoadFrom(AssemblyPath);

            var methods = outputAssemblyNames
                .Select(tuple =>
                    {
                        if (BlacklistedAssemblyNames.Any(name => name == tuple.Name.Name))
                        {
                            LogFormatted(LocalizedBuildTask.AssemblyBlacklisted, tuple.Name.Name);
                            return null;
                        }

                        if (
                            AppDomain.CurrentDomain
                                .GetAssemblies()
                                .FirstOrDefault(loaded =>
                                    loaded.GetName().Name == tuple.Name.Name
                                ) is { } foundAssembly
                        )
                            return foundAssembly;

                        if (
                            !TryGet<Assembly>
                                .RunSafe(() =>
                                    Assembly.LoadFrom(tuple.FullPath)
                                )
                                .HasErrored(out _, out var value)
                        )
                            return value;

                        Log.LogWarning(LocalizedBuildTask.AssemblyLoadFailed, tuple.Name);
                        return null;
                    }
                )
                .RemoveNulls()
                .AppendIfAll(assemblyToCheck, loaded => loaded != assemblyToCheck)
                .SelectMany(loaded =>
                    {
                        if (
                            !TryGet<Type[]>
                                .RunSafe(loaded.GetTypes)
                                .HasErrored(out _, out var types)
                        )
                            return types;

                        Log.LogWarning(LocalizedBuildTask.TypeLoadFailed, loaded.FullName);
                        return [];
                    }
                )
                .SelectMany(static t =>
                    t.GetMethods(
                        BindingFlags.Static
                        | BindingFlags.NonPublic
                        | BindingFlags.Public
                        | BindingFlags.DeclaredOnly
                    )
                )
                .Where(method =>
                    {
                        if (
                            !TryGet<bool>
                                .RunSafe(() =>
                                    method.IsDefined(typeof(VerifyMethodAttribute), false)
                                )
                                .HasErrored(out _, out var value)
                        )
                            return value;

                        Log.LogWarning(LocalizedBuildTask.MethodAttributeCheckFailed, ShortMethodName(method));
                        return false;
                    }
                )
                .ToArray();

            LogMsg($"\n{LocalizedBuildTask.CheckingVerifyingMethods}\n");

            foreach (var method in methods)
            {
                var longName = LongMethodName(method);

                if (
                    method.IsDefined(
                        typeof(AsyncStateMachineAttribute),
                        false
                    )
                )
                    throw new InvalidOperationException(
                        $"{LocalizedBuildTask.MethodCannotBeAsync}\n\n{longName}\n"
                    );

                if (method.ContainsGenericParameters)
                    throw new InvalidOperationException(
                        $"{LocalizedBuildTask.MethodCannotBeGeneric}\n\n{longName}\n"
                    );

                /*
                 TODO change verifying methods to either have void (Assembly, Assembly[]) or void (Assembly[])
                 to allow checking either all referenced assemblies or only non-blacklisted
                */
                if (
                    method.GetParameters().Length is not 1
                    || method.GetParameters()[0].ParameterType != typeof(Assembly)
                    || method.ReturnType != typeof(void)
                )
                    throw new FormatException(
                        string.Format(
                            LocalizedBuildTask.MethodDoesntHaveSignature,
                            "void (Assembly)"
                        ) +
                        $"\n\n{longName}\n"
                    );

                LogFormatted(LocalizedBuildTask.CheckedX, ShortMethodName(method));
            }

            LogMsg($"\n{LocalizedBuildTask.RunningVerifiers}\n");

            foreach (var method in methods)
            {
                method.Invoke(null, [assemblyToCheck]);
                LogFormatted(LocalizedBuildTask.SuccessfullyRanX, ShortMethodName(method));
            }

            LogMsg($"\n{LocalizedBuildTask.RanAllVerifiers}\n");
        }
        catch (ReflectionTypeLoadException e)
        {
            foreach (var loaderEx in e.LoaderExceptions)
                Log.LogError($"{LocalizedBuildTask.LoaderError}\n{loaderEx}");

            return false;
        }
        catch (TargetInvocationException e) when (e.InnerException is not null)
        {
            Log.LogError(e.InnerException.ToString());
            return false;
        }
        catch (Exception ex)
        {
            Log.LogError(ex.ToString());
            return false;
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= Resolver;
        }

        return true;

        Assembly? Resolver(object _, ResolveEventArgs args)
        {
            try
            {
                var nameObj = new AssemblyName(args.Name);

                if (
                    AppDomain.CurrentDomain
                        .GetAssemblies()
                        .FirstOrDefault(assembly =>
                            assembly.GetName().Name == nameObj.Name
                        ) is { } foundLoaded
                )
                    return foundLoaded;

                if (
                    outputAssemblyNames
                        .FirstOrNullable(tuple =>
                            tuple.Name.Name == nameObj.Name
                        ) is { } foundOutputTuple
                )
                    return Assembly.LoadFrom(foundOutputTuple.FullPath);

                if (
                    referenceAssemblyNames
                        .FirstOrNullable(tuple =>
                            tuple.Name.Name == nameObj.Name
                        ) is { } foundReferenceTuple
                )
                    return Assembly.LoadFrom(foundReferenceTuple.FullPath);
            }
            catch (Exception ex)
            {
                Log.LogError($"{LocalizedBuildTask.ResolverError}\n{ex}");
            }

            return null;
        }

        void LogMsg(string message)
        {
            Log.LogMessage(MessageImportance.High, message);
        }

        void LogFormatted([StringSyntax(StringSyntaxAttribute.CompositeFormat)] string format, params object[] args)
        {
            Log.LogMessage(MessageImportance.High, string.Format(format, args));
        }

        static string LongMethodName(MethodInfo method)
        {
            return $"{method.DeclaringType?.FullName ?? "<global>"}::{method.Name}()";
        }

        static string ShortMethodName(MethodInfo method)
        {
            return (
                    method.DeclaringType is { } declaring
                        ? $"[{declaring.Assembly.GetName().Name}] {declaring.Name}"
                        : "<global>"
                ) + $"::{method.Name}()";
        }
    }
}
