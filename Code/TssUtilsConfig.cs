namespace TssUtils.Code;

public static class TssUtilsConfig
{
    public static bool Debug { get; set; } =
#if DEBUG
        true;
#else
        false;
#endif
}
