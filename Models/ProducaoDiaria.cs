using Microsoft.VisualBasic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("ProducaoDiaria")]
public class ProducaoDiaria
{
    public ProducaoDiaria()
    {
        AnimalProducaoDiaria = new Collection<AnimalProducaoDiaria>();
    }

    [Key]
    [Column("prodDiariaId")]
    public int ProducaoDiariaId { get; set; }

    [Column("descricao")]
    [StringLength(80)]
    public required string Descricao { get; set; }

    [Column("media", TypeName ="decimal(10,2)")]
    public decimal MediaAnimal { get; set; }

    [Column("dtHrInicio")]
    [Required]
    public DateTime DataHoraInicio { get; set; }

    [Column("qtdVacas")]
    public int QtdVacas { get; set; }

    [Column("qtdLitros", TypeName="decimal(10,2)")]
    [Required]
    public decimal QtdLitros { get; set; }

    [Column("observacao")]
    [StringLength(100)]
    public string? Observacao { get; set; }

    public int ProducaoMensalId { get; set; }
    public ProducaoMensal? ProducaoMensal { get; set; }

    public ICollection<AnimalProducaoDiaria>? AnimalProducaoDiaria { get; set; }
}
