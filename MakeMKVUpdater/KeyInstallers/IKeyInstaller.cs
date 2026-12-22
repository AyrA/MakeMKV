namespace MakeMKV.KeyInstallers;

public interface IKeyInstaller
{
    /// <summary>
    /// Gets if the key needs updating
    /// </summary>
    /// <returns>true if key needs updating or is not installed at all, false otherwise</returns>
    bool NeedKeyUpdate();

    /// <summary>
    /// Install new API key
    /// </summary>
    /// <param name="key">Key value</param>
    /// <param name="force">Force installation, even if unnecessary</param>
    void Install(RegistrationKey key, bool force);

    /// <summary>
    /// Gets the executable path of MakeMKV
    /// </summary>
    /// <returns>Executable path</returns>
    string GetMakeMKVExecutablePath();

    /// <summary>
    /// Launches the MakeMKV application referenced by <see cref="GetMakeMKVExecutablePath"/>
    /// </summary>
    void LaunchMakeMKV();
}
