using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models
{
    [Table("AnimalProducaoDiaria")]
    public class AnimalProducaoDiaria
    {
        [Column("animalId")]
        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        [Column("producaoDiariaId")]
        public int ProducaoDiariaId { get; set; }
        public ProducaoDiaria? Producao { get; set; }
    }
}
