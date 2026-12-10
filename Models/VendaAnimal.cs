using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("VendasAnimal")]
public class VendaAnimal
{
    public VendaAnimal()
    {
        Animais = new Collection<Animal>();
        ContasReceber = new Collection<ContasReceber>();
    }

    [Key]
    [Column("vendaAnimalId")]
    public int VendaAnimalId { get; set; }

    [Column("descricao")]
    public required string Descricao { get; set; }

    [Column("totalVenda")]
    public decimal TotalVenda { get; set; }

    [Column("dataVenda")]
    public DateOnly DataVenda { get; set; }

    [Column("formaReceb")]
    public required string FormaRecebimento { get; set; }

    [Column("qtdParcela")]
    public int QtdParcela { get; set; }

    [Column("dtRecebimento")]
    public DateOnly DataRecebimento { get; set; }

    [Column("desconto")]
    public decimal ValorDesconto { get; set; }

    [Column("mediaPeso")]
    public decimal MediaPeso { get; set; }
    
    public int FornecedorId { get; set; }
    public Fornecedor? Fornecedor { get; set; }

    public ICollection<Animal>? Animais { get; set; }
    public ICollection<ContasReceber>? ContasReceber { get; set; }

}
