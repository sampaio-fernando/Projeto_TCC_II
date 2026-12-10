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
    [StringLength(70)]
    public required string Descricao { get; set; }

    [Column("totalVenda", TypeName ="decimal(10,2)")]
    public decimal TotalVenda { get; set; }

    [Column("dataVenda")]
    [Required]
    public DateOnly DataVenda { get; set; }

    [Column("formaReceb")]
    [StringLength(50)]
    public required string FormaRecebimento { get; set; }

    [Column("qtdParcela")]
    [Required]
    public int QtdParcela { get; set; }

    [Column("dtRecebimento")]
    [Required]
    public DateOnly DataRecebimento { get; set; }

    [Column("desconto", TypeName ="decimal(10,2)")]
    public decimal ValorDesconto { get; set; }

    [Column("mediaPeso", TypeName = "decimal(10,2)")]
    public decimal MediaPeso { get; set; }
    
    public int FornecedorId { get; set; }
    public Fornecedor? Fornecedor { get; set; }

    public ICollection<Animal>? Animais { get; set; }
    public ICollection<ContasReceber>? ContasReceber { get; set; }

}
