using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace AgroLeite.Models;

[Table("Usuarios")]
public class Usuario
{
    public Usuario()
    {
        ContasPagar = new Collection<ContasPagar>();
        ContasReceber = new Collection<ContasReceber>();
    }

    [Column("usuarioId")]
    public int UsuarioId { get; set; }

    [Column("nome")]
    public required string Nome { get; set; }

    [Column("genero")]
    public required string Genero { get; set; }

    [Column("dtNascimento")]
    public DateOnly DataNascimento { get; set; }

    [Column("celular")]
    public required string Celular {  get; set; }

    [Column("email")]
    public required string Email { get; set; }

    [Column("cargo")]
    public required string Cargo { get; set; }

    public ICollection<ContasPagar> ContasPagar { get; set; }
    public ICollection<ContasReceber> ContasReceber { get; set; }

}
