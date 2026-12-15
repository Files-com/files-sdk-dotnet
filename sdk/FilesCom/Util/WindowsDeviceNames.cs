using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace FilesCom.Util
{
    // The names Windows reserves for devices in every folder, such as NUL or the console: a local path that ends in
    // one names the device in place of a file. Elsewhere they are ordinary names.
    internal static class WindowsDeviceNames
    {
        // A device name, in any case, with any spaces after it, then anything after a dot or a colon, such as the
        // extension in NUL.txt. The same pattern is in every Files.com SDK.
        private static readonly Regex Pattern = new Regex(
            @"\A(?:CON|PRN|AUX|NUL|CONIN\$|CONOUT\$|(?:COM|LPT)[0-9\u00b9\u00b2\u00b3]) *([.:].*)?\z",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);

        // Whether name is a device name, with or without anything after it, whatever the system.
        internal static bool IsDeviceName(string name)
        {
            return Pattern.IsMatch(name);
        }

        // Whether name is one Windows reserves for a device. A bare device name is always a device. Anything
        // after it, such as the extension in NUL.txt, makes it a device on some Windows versions and a file on others,
        // so Windows decides those names: it resolves a device to a \\.\ path.
        internal static bool OpensDevice(string name)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return false;
            }
            Match match = Pattern.Match(name);
            if (!match.Success)
            {
                return false;
            }
            return !match.Groups[1].Success || Path.GetFullPath(name).StartsWith(@"\\.\", StringComparison.Ordinal);
        }

        // Refuses, on Windows, a local path a download is to write that Windows opens as a device, before anything is
        // asked of Files.com or opened locally: a download to it would write to the device. That is a path that ends in
        // a device name, such as C:\data\NUL, or one already resolved to the device, such as \\.\NUL, which
        // Path.GetFullPath gives for it.
        internal static void RefuseDownloadPath(string paramName, string localPath)
        {
            string path = localPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string name = Path.GetFileName(path);
            if (!OpensDevice(name))
            {
                name = ResolvedDevice(path);
                if (name == null)
                {
                    return;
                }
            }
            throw InvalidParameterException.For(paramName, $"\"{localPath}\" is not a valid file name on this computer: Windows reserves \"{name}\" for a device");
        }

        // The device a path in Windows' \\.\ namespace names, such as NUL for \\.\NUL, or null for any other path.
        private static string ResolvedDevice(string path)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || !path.StartsWith(@"\\.\", StringComparison.Ordinal))
            {
                return null;
            }
            string device = path.Substring(4);
            Match match = Pattern.Match(device);
            return match.Success && !match.Groups[1].Success ? device : null;
        }
    }
}