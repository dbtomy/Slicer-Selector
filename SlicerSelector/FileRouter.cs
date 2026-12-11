using Microsoft.Win32;
using System.Diagnostics;

namespace SlicerSelector;

internal static class FileRouter
{
    public static void Open(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("O arquivo .3mf não foi encontrado.", filePath);

        if (!string.Equals(Path.GetExtension(filePath), ".3mf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Este programa aceita apenas arquivos .3mf.", nameof(filePath));

        var settings = SettingsStore.Load();
        var fileName = Path.GetFileNameWithoutExtension(filePath);
        var rule = settings.Rules
            .Where(item => !string.IsNullOrWhiteSpace(item.Suffix) && !string.IsNullOrWhiteSpace(item.ExecutablePath))
            .OrderByDescending(item => item.Suffix.Length)
            .FirstOrDefault(item => fileName.EndsWith(item.Suffix, StringComparison.OrdinalIgnoreCase));
        var slicerPath = rule?.ExecutablePath ?? settings.DefaultSlicerPath;

        if (string.IsNullOrWhiteSpace(slicerPath) || !File.Exists(slicerPath))
            throw new FileNotFoundException(
                rule is null
                    ? "Configure o caminho do Creality Print como slicer padrão."
                    : $"O executável configurado para o sufixo {rule.Suffix} não foi encontrado.",
                slicerPath);

        var startInfo = new ProcessStartInfo(slicerPath) { UseShellExecute = true };
        startInfo.ArgumentList.Add(filePath);
        Process.Start(startInfo);
    }

    public static void RegisterForThreeMf()
    {
        var appPath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(appPath) || !File.Exists(appPath))
            throw new InvalidOperationException("Não foi possível determinar o caminho deste programa.");

        const string progId = "SlicerSelector.3mf";
        const string appName = "Slicer Selector";

        using (var appKey = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{progId}"))
        {
            appKey.SetValue(null, "Arquivo 3MF - Slicer Selector");
            using var commandKey = appKey.CreateSubKey(@"shell\open\command");
            commandKey.SetValue(null, $"\"{appPath}\" \"%1\"");
        }

        using (var extensionKey = Registry.CurrentUser.CreateSubKey(@"Software\Classes\.3mf\OpenWithProgids"))
            extensionKey.SetValue(progId, string.Empty, RegistryValueKind.String);

        using (var applicationsKey = Registry.CurrentUser.CreateSubKey($@"Software\Classes\Applications\{Path.GetFileName(appPath)}"))
        {
            applicationsKey.SetValue("FriendlyAppName", appName);
            using var supportedTypes = applicationsKey.CreateSubKey("SupportedTypes");
            supportedTypes.SetValue(".3mf", string.Empty, RegistryValueKind.String);
            using var commandKey = applicationsKey.CreateSubKey(@"shell\open\command");
            commandKey.SetValue(null, $"\"{appPath}\" \"%1\"");
        }

        const string capabilitiesPath = @"Software\SlicerSelector\Capabilities";
        using (var capabilitiesKey = Registry.CurrentUser.CreateSubKey(capabilitiesPath))
        {
            capabilitiesKey.SetValue("ApplicationName", appName);
            capabilitiesKey.SetValue("ApplicationDescription", "Seleciona o slicer para arquivos 3MF com base no sufixo do nome.");
            using var associationsKey = capabilitiesKey.CreateSubKey("FileAssociations");
            associationsKey.SetValue(".3mf", progId);
        }

        using (var registeredApps = Registry.CurrentUser.CreateSubKey(@"Software\RegisteredApplications"))
            registeredApps.SetValue(appName, capabilitiesPath, RegistryValueKind.String);
    }

    public static void RemoveThreeMfRegistration()
    {
        const string progId = "SlicerSelector.3mf";
        const string appName = "Slicer Selector";
        const string capabilitiesPath = @"Software\SlicerSelector\Capabilities";

        using (var extensionKey = Registry.CurrentUser.OpenSubKey(@"Software\Classes\.3mf\OpenWithProgids", writable: true))
            extensionKey?.DeleteValue(progId, throwOnMissingValue: false);

        using (var registeredApps = Registry.CurrentUser.OpenSubKey(@"Software\RegisteredApplications", writable: true))
            registeredApps?.DeleteValue(appName, throwOnMissingValue: false);

        Registry.CurrentUser.DeleteSubKeyTree($@"Software\Classes\{progId}", throwOnMissingSubKey: false);
        if (!string.IsNullOrWhiteSpace(Environment.ProcessPath))
        {
            var applicationKey = $@"Software\Classes\Applications\{Path.GetFileName(Environment.ProcessPath)}";
            Registry.CurrentUser.DeleteSubKeyTree(applicationKey, throwOnMissingSubKey: false);
        }
        Registry.CurrentUser.DeleteSubKeyTree(capabilitiesPath, throwOnMissingSubKey: false);
    }
}
