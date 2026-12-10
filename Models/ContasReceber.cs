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
    public required string Descricao { get; set; }

    [Column("valor")]
    public decimal Valor { get; set; }

    [Column("valorRecebido")]
    public decimal ValorRecebido { get; set; }

    [Column("status")]
    public bool Status { get; set; }

    [Column("dtRecebimento")]
    public DateOnly DataRecebimento { get; set; }

    [Column("parcela")]
    public string? Parcela {  get; set; }

    public Usuario? Usuario { get; set; }
    public MovimentacaoFinanceira? Movimentacao { get; set; }

    public int VendaAnimalId { get; set; }
    public VendaAnimal? VendaAnimal { get; set; }
}
