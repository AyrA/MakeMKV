using MakeMKV;
using MakeMKV.KeyInstallers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

//Switches
var forceUpdate = Switch(args, "/force");
var norun = Switch(args, "/norun");
var help = Switch(args, "/help");

if (help)
{
    Help();
    return ReturnCodes.Ok;
}

IKeyInstaller installer;
try
{
    installer = Utils.GetInstaller();
}
catch (PlatformNotSupportedException ex)
{
    Console.Error.WriteLine(ex.Message);
    return ReturnCodes.PlatformError;
}
catch (Exception ex)
{
    Console.Error.WriteLine("Failed to create an installer instance. Error: {0}", ex.Message);
    return ReturnCodes.KeyUpdaterInstantiationError;
}

//For codes that do not terminate immediately
var ret = ReturnCodes.Ok;

//Try to update the key
try
{
    if (forceUpdate || installer.NeedKeyUpdate())
    {
        var K = await Utils.GetKeyFromAPI();
        if (!forceUpdate && K.HasExpired)
        {
            Console.Error.WriteLine("Key has expired. Will not install it");
            ret = ReturnCodes.KeyExpiredError;
        }
        else
        {
            installer.Install(K, forceUpdate);
            Console.Error.WriteLine("Key updated to {0}", K.Key);
        }
    }
    else
    {
        Console.Error.WriteLine("No key update needed");
    }
}
catch (HttpRequestException ex)
{
    Console.Error.WriteLine("API error. {0}", ex.Message);
    //Handle HTTP 429 specifically
    if (ex.StatusCode.HasValue && ex.StatusCode.Value == System.Net.HttpStatusCode.TooManyRequests)
    {
        Console.Error.WriteLine("API rate limit reached");
        Console.Error.WriteLine("You are trying to update an unexpired key too many times. Try again in 24 hours");
    }
    ret = ReturnCodes.ApiError;
}
catch (Exception ex)
{
    Console.Error.WriteLine("Failed to obtain or install the key");
    Console.Error.WriteLine("Error: [{0}] {1}", ex.GetType().Name, ex.Message);
    ret = ReturnCodes.KeyInstallError;
}

//Launch MakeMKV
if (!norun)
{
    Console.WriteLine("Launching MakeMKV...");
    try
    {
        installer.LaunchMakeMKV();
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine("Failed to launch MakeMKV");
        Console.Error.WriteLine("Error: [{0}] {1}", ex.GetType().Name, ex.Message);
        return ReturnCodes.LaunchError;
    }
}
return ret;

static void Help()
{
    Console.WriteLine(@"MakeMKV key updater
{0} [/force] [/norun]
/force   - Force a key update, even if it's not expired
/norun   - Key update only. Do not attempt to start MakeMKV", Environment.ProcessPath ?? "MakeMKVUpdater");
}

static bool Switch(IEnumerable<string> args, string sw)
{
    return args.Any(m => m.Equals(sw, StringComparison.InvariantCultureIgnoreCase));
}
