using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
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
    [StringLength(65)]
    public required string Nome { get; set; }

    [Column("genero")]
    [StringLength(20)]
    public required string Genero { get; set; }

    [Column("dtNascimento")]
    [Required]
    public DateOnly DataNascimento { get; set; }

    [Column("celular")]
    [StringLength(40)]
    public required string Celular {  get; set; }

    [Column("email")]
    [StringLength(80)]
    public required string Email { get; set; }

    [Column("cargo")]
    [StringLength(50)]
    public required string Cargo { get; set; }

    public ICollection<ContasPagar> ContasPagar { get; set; }
    public ICollection<ContasReceber> ContasReceber { get; set; }

}
