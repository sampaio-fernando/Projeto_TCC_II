using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("EstoqueInsumo")]
public class EstoqueInsumo
{
    public EstoqueInsumo()
    {
        ContasPagar = new Collection<ContasPagar>();
    }

    [Key]
    [Column("estoqueInsumoId")]
    public int EstoqueInsumoId { get; set; }

    [Column("valor", TypeName ="decimal(10,2)")]
    [Required]
    public decimal ValorUnit { get; set; }

    [Column("dtValidade")]
    [Required]
    public DateOnly DataValidade { get; set; }

    [Column("qtd", TypeName ="decimal(10,2)")]
    [Required]
    public decimal Quantidade { get; set; }

    [Column("dtVencimento")]
    [Required]
    public DateOnly DataVencimento { get; set; }

    [Column("qtdParcela")]
    [Required]
    public int QtdParcela { get; set; }

    [Column("formaPag")]
    [StringLength(40)]
    public required string FormaPagamento { get; set; }

    public int InsumoId { get; set; }
    public Insumo? Insumo { get; set; }

    public int FornecedorId { get; set; }
    public Fornecedor? Fornecedor { get; set; }

    public int PropriedadeId { get; set; }
    public Propriedade? Propriedade { get; set; }
    public MovimentacaoFinanceira? Movimentacao { get; set; }

    public ICollection<ContasPagar>? ContasPagar { get; set; }
}
