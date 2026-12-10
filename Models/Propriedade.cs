using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("Propriedades")]
public class Propriedade
{
    public Propriedade()
    {
        Animais = new Collection<Animal>();
        Piquetes = new Collection<Piquete>();
        EstoquesInsumo = new Collection<EstoqueInsumo>();
    }

    [Column("propriedadeId")]
    public int PropriedadeId { get; set; }

    [Column("descricao")]
    [StringLength(60)]
    public required string Descricao { get; set; }

    [Column("tamanho", TypeName ="decimal(10,2)")]
    public decimal Tamanho { get; set; }

    [Column("endereco")]
    [StringLength(120)]
    public required string Endereco { get; set; }

    [Column("qtdAnimais")]
    [Required]
    public int QtdAnimais { get; set; }

    public ICollection<Animal>? Animais { get; set; }
    public ICollection<Piquete>? Piquetes { get; set; }
    public ICollection<EstoqueInsumo>? EstoquesInsumo { get; set; }

}
