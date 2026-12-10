using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("Insumos")]
public class Insumo
{
    public Insumo()
    {
        EstoquesInsumo = new Collection<EstoqueInsumo>();
    }

    [Column("insumoId")]
    public int InsumoId { get; set; }

    [Column("descricao")]
    public required string Descricao { get; set; }

    [Column("undMedida")]
    public required string UndMedida { get; set; }

    public int CategoriaInsumoId { get; set; }
    public CategoriaInsumo? CategoriaInsumo { get; set; }

    public ICollection<EstoqueInsumo>? EstoquesInsumo { get; set; }
}
