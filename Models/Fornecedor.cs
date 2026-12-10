using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgroLeite.Models;

[Table("Fornecedores")]
public class Fornecedor
{
    public Fornecedor()
    {
        VendasAnimal = new Collection<VendaAnimal>();
        VendasProducao = new Collection<VendaProducao>();
        ContasPagar = new Collection<ContasPagar>();
        EstoquesInsumo = new Collection<EstoqueInsumo>();
    }

    [Column("fornecedorId")]
    public int FornecedorId { get; set; }

    [Column("razaoSocial")]
    [StringLength(80)]
    public required string RazaoSocial { get; set; }

    [Column("fantasia")]
    [StringLength(90)]
    public required string Fantasia {  get; set; }

    [Column("personalidade")]
    [StringLength(40)]
    public required string Personalidade { get; set; }

    [Column("cnpjCpf")]
    [StringLength(40)]
    public required string CnpjCpf { get; set; }

    [Column("celular")]
    [StringLength(40)]
    public string? Celular {  get; set; }

    [Column("email")]
    [StringLength(80)]
    public string? Email { get; set; }

    [Column("telefone")]
    [StringLength(40)]
    public string? Telefone { get; set; }
        
    public int EnderecoId { get; set; }
    public Endereco? Endereco { get; set; }

    public ICollection<VendaAnimal>? VendasAnimal { get; set; }
    public ICollection<VendaProducao>? VendasProducao { get; set; }
    public ICollection<ContasPagar>? ContasPagar { get; set; }
    public ICollection<EstoqueInsumo>? EstoquesInsumo { get; set; }
}
