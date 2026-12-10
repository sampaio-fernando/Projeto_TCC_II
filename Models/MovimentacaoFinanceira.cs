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
        [StringLength(70)]
        public required string Descricao { get; set; }

        [Column("data")]
        [Required]
        public DateOnly Data {  get; set; }

        [Column("valor", TypeName ="decimal(10,2)")]
        [Required]
        public decimal Valor {  get; set; }

        [Column("tipo")]
        [StringLength(40)]
        public required string tipo { get; set; }

        [Column("observacao")]
        [StringLength(100)]
        public string? Observacao { get; set; }

        public int VendaProducaoId { get; set; }
        public VendaProducao? VendaProducao { get; set; }

        public int ContasPagarId { get; set; }
        public ContasPagar? ContasPagar { get; set; }

        public int ContasReceberId { get; set; }
        public ContasReceber? ContasReceber { get; set; }
    }
}
