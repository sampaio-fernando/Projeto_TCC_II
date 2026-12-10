using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;

namespace AgroLeite.Models;

[Table("Enderecos")]
public class Endereco
{
    public Endereco() 
    {
        Fornecedores = new Collection<Fornecedor>();
    }

    [Column("enderecoId")]
    public int EnderecoId { get; set; }

    [Column("cep")]
    [StringLength(15)]
    public required string Cep { get; set; }

    [Column("logradouro")]
    [StringLength(60)]
    public required string Logradouro { get; set; }

    [Column("bairro")]
    [StringLength(60)]
    public required string Bairro { get; set; }

    [Column("numero")]
    [Required]
    public int Numero { get; set; }

    [Column("complemento")]
    [StringLength(60)]
    public string? Complemento { get; set; }

    public int CidadeId { get; set; }
    public Cidade? Cidade { get; set; }

    public ICollection<Fornecedor>? Fornecedores { get; set; }
}
