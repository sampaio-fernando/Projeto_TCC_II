using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("Estados")]
public class Estado
{
    public Estado ()
    {
        Cidades = new Collection<Cidade>();
    }    

    [Column("estadoId")]
    public int EstadoId { get; set; }

    [Column("nome")]
    [StringLength(50)]
    public required string Nome { get; set; }

    [Column("uf")]
    [StringLength(6)]
    public required string Uf { get; set; }

    public ICollection<Cidade>? Cidades { get; set; }
}
