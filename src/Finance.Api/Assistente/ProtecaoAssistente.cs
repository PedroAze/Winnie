using Microsoft.AspNetCore.DataProtection;

namespace Finance.Api.Assistente;

public static class ProtecaoAssistente
{
    public static void Registrar(WebApplicationBuilder builder)
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Configure um protetor de chaves para este sistema; o ambiente local usa DPAPI Windows.");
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
        builder.Services.AddDataProtection()
            .SetApplicationName("Finance.Assistente")
            .PersistKeysToFileSystem(new DirectoryInfo(absolute))
            .ProtectKeysWithDpapi();
    }
}
