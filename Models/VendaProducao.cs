using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("VendasProducao")]
public class VendaProducao
{
    public VendaProducao() 
    {
        ProducaoMensal = new Collection<ProducaoMensal>();
    }

    [Key]
    [Column("vendaProdId")]
    public int VendaProducaoId { get; set; }

    [Column("observacao")]
    public required string Observacao { get; set; }

    [Column("data")]
    public DateOnly Data { get; set; }

    [Column("desconto")]
    public decimal ValorDesconto { get; set; }

    [Column("valorTotal")]
    public decimal ValorTotal { get; set; }

    public int FornecedorId { get; set; }
    public Fornecedor? Fornecedor { get; set; }

    public MovimentacaoFinanceira? Movimentacao { get; set; }

    public ICollection<ProducaoMensal>?  ProducaoMensal { get; set; }
}
