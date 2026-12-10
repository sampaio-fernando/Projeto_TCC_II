using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroLeite.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CategAnimal",
                columns: table => new
                {
                    categAnimalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategAnimal", x => x.categAnimalId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CategInsumo",
                columns: table => new
                {
                    categInsumoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategInsumo", x => x.categInsumoId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Estados",
                columns: table => new
                {
                    estadoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    uf = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estados", x => x.estadoId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Propriedades",
                columns: table => new
                {
                    propriedadeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tamanho = table.Column<double>(type: "double", nullable: false),
                    endereco = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    qtdAnimais = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Propriedades", x => x.propriedadeId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    usuarioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    genero = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    dtNascimento = table.Column<DateOnly>(type: "date", nullable: false),
                    celular = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cargo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.usuarioId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Insumos",
                columns: table => new
                {
                    insumoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    undMedida = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CategoriaInsumoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Insumos", x => x.insumoId);
                    table.ForeignKey(
                        name: "FK_Insumos_CategInsumo_CategoriaInsumoId",
                        column: x => x.CategoriaInsumoId,
                        principalTable: "CategInsumo",
                        principalColumn: "categInsumoId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Cidades",
                columns: table => new
                {
                    cidadeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nome = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EstadoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cidades", x => x.cidadeId);
                    table.ForeignKey(
                        name: "FK_Cidades_Estados_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "Estados",
                        principalColumn: "estadoId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Piquetes",
                columns: table => new
                {
                    piqueteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tamanho = table.Column<double>(type: "double", nullable: false),
                    pastagem = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    qtdAnimais = table.Column<int>(type: "int", nullable: false),
                    PropriedadeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Piquetes", x => x.piqueteId);
                    table.ForeignKey(
                        name: "FK_Piquetes_Propriedades_PropriedadeId",
                        column: x => x.PropriedadeId,
                        principalTable: "Propriedades",
                        principalColumn: "propriedadeId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Enderecos",
                columns: table => new
                {
                    enderecoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    cep = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    logradouro = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    bairro = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    numero = table.Column<int>(type: "int", nullable: false),
                    complemento = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CidadeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enderecos", x => x.enderecoId);
                    table.ForeignKey(
                        name: "FK_Enderecos_Cidades_CidadeId",
                        column: x => x.CidadeId,
                        principalTable: "Cidades",
                        principalColumn: "cidadeId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Fornecedores",
                columns: table => new
                {
                    fornecedorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    razaoSocial = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    fantasia = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    personalidade = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cnpjCpf = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    celular = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    telefone = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EnderecoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fornecedores", x => x.fornecedorId);
                    table.ForeignKey(
                        name: "FK_Fornecedores_Enderecos_EnderecoId",
                        column: x => x.EnderecoId,
                        principalTable: "Enderecos",
                        principalColumn: "enderecoId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "VendasAnimal",
                columns: table => new
                {
                    vendaAnimalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    totalVenda = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    dataVenda = table.Column<DateOnly>(type: "date", nullable: false),
                    formaReceb = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    qtdParcela = table.Column<int>(type: "int", nullable: false),
                    dtRecebimento = table.Column<DateOnly>(type: "date", nullable: false),
                    desconto = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    mediaPeso = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    FornecedorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendasAnimal", x => x.vendaAnimalId);
                    table.ForeignKey(
                        name: "FK_VendasAnimal_Fornecedores_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "Fornecedores",
                        principalColumn: "fornecedorId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "VendasProducao",
                columns: table => new
                {
                    vendaProdId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    observacao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    desconto = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    valorTotal = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    FornecedorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendasProducao", x => x.vendaProdId);
                    table.ForeignKey(
                        name: "FK_VendasProducao_Fornecedores_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "Fornecedores",
                        principalColumn: "fornecedorId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Animais",
                columns: table => new
                {
                    animalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    identificacao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    dtNascimento = table.Column<DateOnly>(type: "date", nullable: false),
                    peso = table.Column<double>(type: "double", nullable: false),
                    status = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    PropriedadeId = table.Column<int>(type: "int", nullable: false),
                    VendaAnimalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animais", x => x.animalId);
                    table.ForeignKey(
                        name: "FK_Animais_CategAnimal_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "CategAnimal",
                        principalColumn: "categAnimalId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Animais_Propriedades_PropriedadeId",
                        column: x => x.PropriedadeId,
                        principalTable: "Propriedades",
                        principalColumn: "propriedadeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Animais_VendasAnimal_VendaAnimalId",
                        column: x => x.VendaAnimalId,
                        principalTable: "VendasAnimal",
                        principalColumn: "vendaAnimalId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ContasReceber",
                columns: table => new
                {
                    contasReceberId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    valor = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    valorRecebido = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    status = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    dtRecebimento = table.Column<DateOnly>(type: "date", nullable: false),
                    parcela = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UsuarioId = table.Column<int>(type: "int", nullable: true),
                    VendaAnimalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContasReceber", x => x.contasReceberId);
                    table.ForeignKey(
                        name: "FK_ContasReceber_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "usuarioId");
                    table.ForeignKey(
                        name: "FK_ContasReceber_VendasAnimal_VendaAnimalId",
                        column: x => x.VendaAnimalId,
                        principalTable: "VendasAnimal",
                        principalColumn: "vendaAnimalId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProducaoMensal",
                columns: table => new
                {
                    prodMensalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    valorTotal = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    mesReferencia = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ano = table.Column<int>(type: "int", nullable: false),
                    valorLitro = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    litragem = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    mediaLitros = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    VendaProducaoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProducaoMensal", x => x.prodMensalId);
                    table.ForeignKey(
                        name: "FK_ProducaoMensal_VendasProducao_VendaProducaoId",
                        column: x => x.VendaProducaoId,
                        principalTable: "VendasProducao",
                        principalColumn: "vendaProdId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ProducaoDiaria",
                columns: table => new
                {
                    prodDiariaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    media = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    dtHrInicio = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    qtdVacas = table.Column<int>(type: "int", nullable: false),
                    qtdLitros = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    observacao = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProducaoMensalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProducaoDiaria", x => x.prodDiariaId);
                    table.ForeignKey(
                        name: "FK_ProducaoDiaria_ProducaoMensal_ProducaoMensalId",
                        column: x => x.ProducaoMensalId,
                        principalTable: "ProducaoMensal",
                        principalColumn: "prodMensalId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AnimalProducaoDiaria",
                columns: table => new
                {
                    animalId = table.Column<int>(type: "int", nullable: false),
                    producaoDiariaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnimalProducaoDiaria", x => new { x.animalId, x.producaoDiariaId });
                    table.ForeignKey(
                        name: "FK_AnimalProducaoDiaria_Animais_animalId",
                        column: x => x.animalId,
                        principalTable: "Animais",
                        principalColumn: "animalId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AnimalProducaoDiaria_ProducaoDiaria_producaoDiariaId",
                        column: x => x.producaoDiariaId,
                        principalTable: "ProducaoDiaria",
                        principalColumn: "prodDiariaId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ContasPagar",
                columns: table => new
                {
                    contasPagarId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    qtdParcela = table.Column<int>(type: "int", nullable: false),
                    dtEmissao = table.Column<DateOnly>(type: "date", nullable: false),
                    dtVencimento = table.Column<DateOnly>(type: "date", nullable: false),
                    valor = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    status = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    categoria = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    formaPagam = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    observacao = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FornecedorId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    EstoqueId = table.Column<int>(type: "int", nullable: false),
                    EstoqueInsumoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContasPagar", x => x.contasPagarId);
                    table.ForeignKey(
                        name: "FK_ContasPagar_Fornecedores_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "Fornecedores",
                        principalColumn: "fornecedorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContasPagar_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "usuarioId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MovimenFinanceira",
                columns: table => new
                {
                    movimentacaoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    valor = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    tipo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    observacao = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    VendaProducaoId = table.Column<int>(type: "int", nullable: false),
                    ContasPagarId = table.Column<int>(type: "int", nullable: false),
                    ContasReceberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimenFinanceira", x => x.movimentacaoId);
                    table.ForeignKey(
                        name: "FK_MovimenFinanceira_ContasPagar_ContasPagarId",
                        column: x => x.ContasPagarId,
                        principalTable: "ContasPagar",
                        principalColumn: "contasPagarId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovimenFinanceira_ContasReceber_ContasReceberId",
                        column: x => x.ContasReceberId,
                        principalTable: "ContasReceber",
                        principalColumn: "contasReceberId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovimenFinanceira_VendasProducao_VendaProducaoId",
                        column: x => x.VendaProducaoId,
                        principalTable: "VendasProducao",
                        principalColumn: "vendaProdId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "EstoqueInsumo",
                columns: table => new
                {
                    estoqueInsumoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    valor = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    dtValidade = table.Column<DateOnly>(type: "date", nullable: false),
                    qtd = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    dtVencimento = table.Column<DateOnly>(type: "date", nullable: false),
                    qtdParcela = table.Column<int>(type: "int", nullable: false),
                    formaPag = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InsumoId = table.Column<int>(type: "int", nullable: false),
                    FornecedorId = table.Column<int>(type: "int", nullable: false),
                    PropriedadeId = table.Column<int>(type: "int", nullable: false),
                    MovimentacaoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstoqueInsumo", x => x.estoqueInsumoId);
                    table.ForeignKey(
                        name: "FK_EstoqueInsumo_Fornecedores_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "Fornecedores",
                        principalColumn: "fornecedorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EstoqueInsumo_Insumos_InsumoId",
                        column: x => x.InsumoId,
                        principalTable: "Insumos",
                        principalColumn: "insumoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EstoqueInsumo_MovimenFinanceira_MovimentacaoId",
                        column: x => x.MovimentacaoId,
                        principalTable: "MovimenFinanceira",
                        principalColumn: "movimentacaoId");
                    table.ForeignKey(
                        name: "FK_EstoqueInsumo_Propriedades_PropriedadeId",
                        column: x => x.PropriedadeId,
                        principalTable: "Propriedades",
                        principalColumn: "propriedadeId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Animais_CategoriaId",
                table: "Animais",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Animais_PropriedadeId",
                table: "Animais",
                column: "PropriedadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Animais_VendaAnimalId",
                table: "Animais",
                column: "VendaAnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_AnimalProducaoDiaria_producaoDiariaId",
                table: "AnimalProducaoDiaria",
                column: "producaoDiariaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cidades_EstadoId",
                table: "Cidades",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_ContasPagar_EstoqueInsumoId",
                table: "ContasPagar",
                column: "EstoqueInsumoId");

            migrationBuilder.CreateIndex(
                name: "IX_ContasPagar_FornecedorId",
                table: "ContasPagar",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContasPagar_UsuarioId",
                table: "ContasPagar",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ContasReceber_UsuarioId",
                table: "ContasReceber",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ContasReceber_VendaAnimalId",
                table: "ContasReceber",
                column: "VendaAnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_Enderecos_CidadeId",
                table: "Enderecos",
                column: "CidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_EstoqueInsumo_FornecedorId",
                table: "EstoqueInsumo",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_EstoqueInsumo_InsumoId",
                table: "EstoqueInsumo",
                column: "InsumoId");

            migrationBuilder.CreateIndex(
                name: "IX_EstoqueInsumo_MovimentacaoId",
                table: "EstoqueInsumo",
                column: "MovimentacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_EstoqueInsumo_PropriedadeId",
                table: "EstoqueInsumo",
                column: "PropriedadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Fornecedores_EnderecoId",
                table: "Fornecedores",
                column: "EnderecoId");

            migrationBuilder.CreateIndex(
                name: "IX_Insumos_CategoriaInsumoId",
                table: "Insumos",
                column: "CategoriaInsumoId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimenFinanceira_ContasPagarId",
                table: "MovimenFinanceira",
                column: "ContasPagarId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimenFinanceira_ContasReceberId",
                table: "MovimenFinanceira",
                column: "ContasReceberId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimenFinanceira_VendaProducaoId",
                table: "MovimenFinanceira",
                column: "VendaProducaoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Piquetes_PropriedadeId",
                table: "Piquetes",
                column: "PropriedadeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProducaoDiaria_ProducaoMensalId",
                table: "ProducaoDiaria",
                column: "ProducaoMensalId");

            migrationBuilder.CreateIndex(
                name: "IX_ProducaoMensal_VendaProducaoId",
                table: "ProducaoMensal",
                column: "VendaProducaoId");

            migrationBuilder.CreateIndex(
                name: "IX_VendasAnimal_FornecedorId",
                table: "VendasAnimal",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_VendasProducao_FornecedorId",
                table: "VendasProducao",
                column: "FornecedorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContasPagar_EstoqueInsumo_EstoqueInsumoId",
                table: "ContasPagar",
                column: "EstoqueInsumoId",
                principalTable: "EstoqueInsumo",
                principalColumn: "estoqueInsumoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EstoqueInsumo_Propriedades_PropriedadeId",
                table: "EstoqueInsumo");

            migrationBuilder.DropForeignKey(
                name: "FK_ContasReceber_VendasAnimal_VendaAnimalId",
                table: "ContasReceber");

            migrationBuilder.DropForeignKey(
                name: "FK_Cidades_Estados_EstadoId",
                table: "Cidades");

            migrationBuilder.DropForeignKey(
                name: "FK_ContasPagar_EstoqueInsumo_EstoqueInsumoId",
                table: "ContasPagar");

            migrationBuilder.DropTable(
                name: "AnimalProducaoDiaria");

            migrationBuilder.DropTable(
                name: "Piquetes");

            migrationBuilder.DropTable(
                name: "Animais");

            migrationBuilder.DropTable(
                name: "ProducaoDiaria");

            migrationBuilder.DropTable(
                name: "CategAnimal");

            migrationBuilder.DropTable(
                name: "ProducaoMensal");

            migrationBuilder.DropTable(
                name: "Propriedades");

            migrationBuilder.DropTable(
                name: "VendasAnimal");

            migrationBuilder.DropTable(
                name: "Estados");

            migrationBuilder.DropTable(
                name: "EstoqueInsumo");

            migrationBuilder.DropTable(
                name: "Insumos");

            migrationBuilder.DropTable(
                name: "MovimenFinanceira");

            migrationBuilder.DropTable(
                name: "CategInsumo");

            migrationBuilder.DropTable(
                name: "ContasPagar");

            migrationBuilder.DropTable(
                name: "ContasReceber");

            migrationBuilder.DropTable(
                name: "VendasProducao");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Fornecedores");

            migrationBuilder.DropTable(
                name: "Enderecos");

            migrationBuilder.DropTable(
                name: "Cidades");
        }
    }
}
