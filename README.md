# MakeMKV

MakeMKV Automatic Beta key Update Tool

Automatically updates the local key with the one from the official forum

## How it Works

This tool contacts the API at https://ayra.ch/makemkv/ to get the latest key. It uses the "json" API method.
Whenever the key is about to expire or has already expired, the tool will try to obtain the new key.

## Supported Operating Systems

- Windows

If your OS is not on the list, and you want to add it, do as follows:

1. Fork this repository and open it in your IDE
2. In the KeyInstallers folder, add a class for your OS, and implement the `IKeyInstaller` interface (see the Windows Installer for an example)
3. Edit the `Utils.GetInstaller()` method to add support for your new installer.
4. Create a PR

To have your PR accepted, you should adhere to these rules:

- Coding style similar to what is already here
- No existing code is changed except for the `GetInstaller` method of the `Utils` class
- OS guard clauses and attributes in use where applicable
- Reasonable amount of error checking
- Throwing exceptions where appropriate

## Download

Check the "[Releases](https://github.com/AyrA/MakeMKV/releases)" section for the latest builds.
You can also clone the repository and build "as-is".
No dependencies outside of .NET 10 at all.

## Installing

If you have not yet, install the .NET 10 runtime. The application itself does not need installation.

## Usage

Simply launch the updater, it will automatically update the key if necessary,
and launch MakeMKV afterwards.

MakeMKV is searched in the following paths in the given order:

1. Working directory
2. Directory containing this executable
3. Default MakeMKV installation path

## Command Line

This application is actually a command line tool.
If it doesn't behaves like you think it should, run it on the command line to see its error output.

### Optional Arguments

- `/force`: Force a key update even if it is unnecessary
- `/norun`: Do not try to start MakeMKV after a key update
