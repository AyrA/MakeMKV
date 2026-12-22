using MakeMKV.KeyInstallers;
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;

namespace MakeMKV;

/// <summary>
/// General utility functions
/// </summary>
public static class Utils
{
    private static readonly JsonSerializerOptions jsonOpt;

    static Utils()
    {
        jsonOpt = new(JsonSerializerDefaults.Web);
        jsonOpt.Converters.Add(new UnixDateTimeConverter());
    }

    /// <summary>
    /// Gets the key installer for the current environment
    /// </summary>
    /// <returns>Key installer</returns>
    /// <exception cref="PlatformNotSupportedException">Environment is not supported</exception>
    public static IKeyInstaller GetInstaller()
    {
        if (OperatingSystem.IsWindows())
        {
            return new Windows();
        }
        throw new PlatformNotSupportedException("This key updater does not support your Environment. See readme at https://github.com/AyrA/MakeMKV for details.");
    }

    /// <summary>
    /// Gets the current Application Version
    /// </summary>
    /// <returns>Application Version</returns>
    public static string GetVersion()
    {
        using var P = Process.GetCurrentProcess();
        try
        {
            return P.MainModule.FileVersionInfo.FileVersion;
        }
        catch
        {
            return "Unknown";
        }
    }

    /// <summary>
    /// Gets the current MakeMKV Key from the API
    /// </summary>
    /// <returns>MakeMKV Key (null on problems)</returns>
    public static async Task<RegistrationKey> GetKeyFromAPI()
    {
        using var cli = new HttpClient();
        cli.DefaultRequestHeaders.UserAgent.Clear();
        cli.DefaultRequestHeaders.TryAddWithoutValidation(
            "User-Agent",
            $"MakeMKVUpdater/{GetVersion()} ({RuntimeInformation.OSDescription}) +https://github.com/AyrA/MakeMKV");
        var key = await cli.GetFromJsonAsync<RegistrationKey>("https://ayra.ch/makemkv/api.php?json", jsonOpt);
        key.Validate();
        return key;
    }
}
