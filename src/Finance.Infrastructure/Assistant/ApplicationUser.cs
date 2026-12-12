using Microsoft.AspNetCore.Identity;
namespace Finance.Infrastructure.Assistente;
public sealed class UsuarioIdentity : IdentityUser<Guid>
{
    public UsuarioIdentity() => Id = Guid.NewGuid();
}
public interface IPessoaAtual { Guid Id { get; } }
