using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("ProducaoMensal")]
public class ProducaoMensal
{
    public ProducaoMensal()
    {
        ProducoesDiaria = new Collection<ProducaoDiaria>();
    }

    [Key]
    [Column("prodMensalId")]
    public int ProducaoMensalId { get; set; }

    [Column("descricao")]
    [StringLength(80)]
    public required string Descricao { get; set; }

    [Column("valorTotal", TypeName = "decimal(10,2)")]
    public decimal ValorTotal { get; set; }

    [Column("mesReferencia")]
    [StringLength(40)]
    public required string MesReferencia { get; set; }

    [Column("ano")]
    [Required]
    public int Ano { get; set; }

    [Column("valorLitro", TypeName = "decimal(10,2)")]
    [Required]
    public decimal ValorLitro { get; set; }

    [Column("litragem", TypeName = "decimal(10,2)")]
    [Required]
    public decimal Litragem { get; set; }

    [Column("mediaLitros", TypeName ="decimal(10,2)")]
    public decimal Media { get; set; }  

    public int VendaProducaoId { get; set; }
    public VendaProducao? VendaProducao { get; set; }

    public ICollection<ProducaoDiaria> ProducoesDiaria { get; set; }
}
