using Microsoft.AspNetCore.DataProtection;
using System.Security.Cryptography.X509Certificates;

namespace Finance.Api.Assistente;

public static class ProtecaoAssistente
{
    public static void Registrar(WebApplicationBuilder builder)
    {
        var configured = builder.Configuration["Assistente:KeyRingPath"];
        var directory = string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FinanceAssistente", "keyring")
            : configured;
        if (!Path.IsPathFullyQualified(directory))
            throw new InvalidOperationException("Assistente:KeyRingPath deve ser um caminho absoluto fora do repositorio.");
        var absolute = Path.GetFullPath(directory);
        // Procura a raiz efetiva do repositorio; em publicacao, usa o diretorio da aplicacao.
        var repository = new DirectoryInfo(builder.Environment.ContentRootPath);
        while (repository.Parent is not null && !Directory.Exists(Path.Combine(repository.FullName, ".git"))
            && !File.Exists(Path.Combine(repository.FullName, ".git"))) repository = repository.Parent;
        var root = repository.Parent is null ? builder.Environment.ContentRootPath : repository.FullName;
        var relative = Path.GetRelativePath(root, absolute);
        if (relative == "." || (!Path.IsPathRooted(relative) && relative != ".." && !relative.StartsWith(".." + Path.DirectorySeparatorChar)))
            throw new InvalidOperationException("O keyring pessoal deve ficar fora do repositorio/aplicacao.");
        var protection = builder.Services.AddDataProtection()
            .SetApplicationName("Finance.Assistente")
            .PersistKeysToFileSystem(new DirectoryInfo(absolute));
        if (OperatingSystem.IsWindows())
        {
            protection.ProtectKeysWithDpapi();
            return;
        }

        var certificatePath = builder.Configuration["Assistente:KeyRingCertificatePath"];
        var certificatePassword = builder.Configuration["Assistente:KeyRingCertificatePassword"];
        ValidarConfiguracaoLinux(certificatePath, certificatePassword);
        var certificate = new X509Certificate2(certificatePath!, certificatePassword, X509KeyStorageFlags.EphemeralKeySet);
        protection.ProtectKeysWithCertificate(certificate);
    }
    public static void ValidarConfiguracaoLinux(string? certificatePath, string? certificatePassword)
    {
        if (string.IsNullOrWhiteSpace(certificatePath) || string.IsNullOrWhiteSpace(certificatePassword))
        {
            throw new InvalidOperationException("Configure o certificado de protecao do keyring para executar o assistente fora do Windows.");
        }

        if (!Path.IsPathFullyQualified(certificatePath) || !File.Exists(certificatePath))
        {
            throw new InvalidOperationException("Assistente:KeyRingCertificatePath deve apontar para um certificado existente fora da aplicacao.");
        }
    }
}
