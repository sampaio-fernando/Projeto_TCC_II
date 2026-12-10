using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models
{
    [Table("MovimenFinanceira")]
    public class MovimentacaoFinanceira
    {
        [Key]
        [Column("movimentacaoId")]
        public int MovimentacaoId { get; set; }

        [Column("descricao")]
        public required string Descricao { get; set; }

        [Column("data")]
        public DateOnly Data {  get; set; }

        [Column("valor")]
        public decimal Valor {  get; set; }

        [Column("tipo")]
        public required string tipo { get; set; }

        [Column("observacao")]
        public string? Observacao { get; set; }

        public int VendaProducaoId { get; set; }
        public VendaProducao? VendaProducao { get; set; }

        public int ContasPagarId { get; set; }
        public ContasPagar? ContasPagar { get; set; }

        public int ContasReceberId { get; set; }
        public ContasReceber? ContasReceber { get; set; }
    }
}
