namespace MakeMKV;

internal static class ReturnCodes
{
    /// <summary>
    /// Everything is OK
    /// </summary>
    public const int Ok = 0;

    /// <summary>
    /// Platform/Environment is not supported
    /// </summary>
    public const int PlatformError = 1;

    /// <summary>
    /// Key updater failed to instantiate
    /// </summary>
    public const int KeyUpdaterInstantiationError = 2;

    /// <summary>
    /// Failed to get new key from API
    /// </summary>
    public const int ApiError = 3;

    /// <summary>
    /// Key from API is already expired
    /// </summary>
    public const int KeyExpiredError = 4;

    /// <summary>
    /// Key failed to install
    /// </summary>
    public const int KeyInstallError = 5;

    /// <summary>
    /// Failed to launch MakeMKV
    /// </summary>
    public const int LaunchError = 6;
}
