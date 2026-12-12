using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.DataProtection;

namespace Finance.Api.Assistant;

public static class AssistantDataProtection
{
    // The application name and the default key folder identify the existing key ring:
    // changing either one makes every protected text and token unreadable. They keep
    // their original Portuguese names on purpose.
    private const string ApplicationName = "Finance.Assistente";
    private const string DefaultKeyRingFolder = "FinanceAssistente";

    public static void AddKeyRing(WebApplicationBuilder builder)
    {
        var keyRing = ResolveKeyRingDirectory(builder);
        var protection = builder.Services.AddDataProtection()
            .SetApplicationName(ApplicationName)
            .PersistKeysToFileSystem(new DirectoryInfo(keyRing));
        if (OperatingSystem.IsWindows())
        {
            protection.ProtectKeysWithDpapi();
            return;
        }

        var certificatePath = builder.Configuration["Assistente:KeyRingCertificatePath"];
        var certificatePassword = builder.Configuration["Assistente:KeyRingCertificatePassword"];
        ValidateLinuxCertificate(certificatePath, certificatePassword);
        var certificate = new X509Certificate2(certificatePath!, certificatePassword, X509KeyStorageFlags.EphemeralKeySet);
        protection.ProtectKeysWithCertificate(certificate);
    }

    public static void ValidateLinuxCertificate(string? certificatePath, string? certificatePassword)
    {
        if (string.IsNullOrWhiteSpace(certificatePath) || string.IsNullOrWhiteSpace(certificatePassword))
            throw new InvalidOperationException("Configure the key ring protection certificate to run the assistant outside Windows.");

        if (!Path.IsPathFullyQualified(certificatePath) || !File.Exists(certificatePath))
            throw new InvalidOperationException("Assistente:KeyRingCertificatePath must point to an existing certificate outside the application.");
    }

    private static string ResolveKeyRingDirectory(WebApplicationBuilder builder)
    {
        var configured = builder.Configuration["Assistente:KeyRingPath"];
        var directory = string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DefaultKeyRingFolder, "keyring")
            : configured;
        if (!Path.IsPathFullyQualified(directory))
            throw new InvalidOperationException("Assistente:KeyRingPath must be an absolute path outside the repository.");

        var keyRing = Path.GetFullPath(directory);
        if (IsInside(keyRing, ApplicationRoot(builder.Environment.ContentRootPath)))
            throw new InvalidOperationException("The personal key ring must live outside the repository and the application.");
        return keyRing;
    }

    // The repository root when running from source; the content root when published.
    private static string ApplicationRoot(string contentRoot)
    {
        var directory = new DirectoryInfo(contentRoot);
        while (directory.Parent is not null && !Directory.Exists(Path.Combine(directory.FullName, ".git"))
            && !File.Exists(Path.Combine(directory.FullName, ".git")))
            directory = directory.Parent;
        return directory.Parent is null ? contentRoot : directory.FullName;
    }

    private static bool IsInside(string path, string root)
    {
        var relative = Path.GetRelativePath(root, path);
        return relative == "."
            || (!Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith(".." + Path.DirectorySeparatorChar));
    }
}
