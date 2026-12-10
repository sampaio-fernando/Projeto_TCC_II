using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("ContasPagar")]
public class ContasPagar
{
    [Key]
    [Column("contasPagarId")]
    public int ContasPagarId { get; set; }

    [Column("descricao")]
    [StringLength(80)]
    public required string Descricao { get; set; }

    [Column("qtdParcela")]
    [Required]
    public int QtdParcela { get; set; }

    [Column("dtEmissao")]
    [Required]
    public DateOnly DataEmissao { get; set; }

    [Column("dtVencimento")]
    [Required]
    public DateOnly DataVencimento { get; set; }

    [Column("valor", TypeName ="decimal(10,2)")]
    [Required]
    public decimal Valor {  get; set; }

    [Column("status")]
    [Required]
    public bool Status {  get; set; }

    [Column("categoria")]
    [StringLength(50)]
    public required string Categoria { get; set; }

    [Column("formaPagam")]
    [StringLength(50)]
    public string? FormaPagamento { get; set; }

    [Column("observacao")]
    [StringLength(100)]
    public string? Observacao { get; set; }

    public MovimentacaoFinanceira? Movimentacao { get; set; }

    public int FornecedorId { get; set; }
    public Fornecedor? Fornecedor { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public int EstoqueId { get; set; }
    public EstoqueInsumo? EstoqueInsumo { get; set; }
}
