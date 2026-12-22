using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.Versioning;

namespace MakeMKV.KeyInstallers;

[method: SupportedOSPlatform("Windows")]
internal class Windows() : IKeyInstaller
{
    /// <summary>
    /// File Name of MakeMKV Executable
    /// </summary>
    private const string AppExe = "MakeMKV.exe";

    /// <summary>
    /// Registry Key of MakeMKV
    /// </summary>
    private const string KeyName = @"HKEY_CURRENT_USER\Software\MakeMKV";

    [SupportedOSPlatform("Windows")]
    public void Install(RegistrationKey key, bool force)
    {
        ArgumentNullException.ThrowIfNull(key);
        Registry.SetValue(KeyName, "app_Key", key.Key);
        Registry.SetValue(KeyName, "updater_KeyExpires", key.Expires.ToUnixTimeSeconds(), RegistryValueKind.DWord);
    }

    [SupportedOSPlatform("Windows")]
    public bool NeedKeyUpdate()
    {
        var updateCutoff = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 3600; //Try to update 1 hour before expiration
        try
        {
            var exp = (int)Registry.GetValue(KeyName, "updater_KeyExpires", 0);
            return exp == 0 || exp < updateCutoff;
        }
        catch
        {
            //Invalid values should force an update
            return true;
        }
    }

    public void LaunchMakeMKV()
    {
        using var p = new Process();
        p.StartInfo.FileName = GetMakeMKVExecutablePath();
        p.StartInfo.WorkingDirectory = Path.GetDirectoryName(p.StartInfo.FileName);
        p.Start();
    }

    public string GetMakeMKVExecutablePath()
    {
        //Assume current directory (for portable MakeMKV)
        var exe = Path.Combine(Environment.CurrentDirectory, AppExe);
        if (!File.Exists(exe))
        {
            //Assume application directory (if exe is placed in MakeMKV Folder)
            exe = Path.Combine(AppContext.BaseDirectory, AppExe);
            if (!File.Exists(exe))
            {
                //Assume regular Installation directory, adapted for 64 bit OS if needed
                exe = Path.Combine(Environment.GetFolderPath(Environment.Is64BitOperatingSystem ? Environment.SpecialFolder.ProgramFilesX86 : Environment.SpecialFolder.ProgramFiles), "MakeMKV", AppExe);
            }
            if (!File.Exists(exe))
            {
                //Cannot find exe
                throw new InvalidOperationException("MakeMKV is neither installed nor is it in the updater directory nor the working directory");
            }
        }
        return exe;
    }
}
