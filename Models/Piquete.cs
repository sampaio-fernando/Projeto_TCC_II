using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("Piquetes")]
public class Piquete
{
    [Column("piqueteId")]
    public int PiqueteId { get; set; }

    [Column("descricao")]
    [StringLength(40)]
    public required string Descricao { get; set; }

    [Column("tamanho", TypeName ="decimal(10,2)")]
    public decimal Tamanho { get; set; }

    [Column("pastagem")]
    [StringLength(60)]
    public string? TipoPastagem { get; set; }

    [Column("qtdAnimais")]
    [Required]
    public int QtdAnimais { get; set; }

    public int PropriedadeId { get; set; }
    public Propriedade? Propriedade { get; set; }
}
