using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("ContasReceber")]
public class ContasReceber
{
    [Key]
    [Column("contasReceberId")]
    public int ContasReceberId { get; set; }

    [Column("descricao")]
    [StringLength(80)]
    public required string Descricao { get; set; }

    [Column("valor", TypeName ="decimal(10,2)")]
    [Required]
    public decimal Valor { get; set; }

    [Column("valorRecebido", TypeName ="decimal(10,2)")]
    public decimal ValorRecebido { get; set; } = 0;

    [Column("status")]
    [Required]
    public bool Status { get; set; }

    [Column("dtRecebimento")]
    [Required]
    public DateOnly DataRecebimento { get; set; }

    [Column("parcela")]
    [StringLength(20)]
    public string? Parcela {  get; set; }

    public Usuario? Usuario { get; set; }
    public MovimentacaoFinanceira? Movimentacao { get; set; }

    public int VendaAnimalId { get; set; }
    public VendaAnimal? VendaAnimal { get; set; }
}
