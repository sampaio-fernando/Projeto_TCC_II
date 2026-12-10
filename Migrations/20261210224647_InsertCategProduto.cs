using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroLeite.Migrations
{
    /// <inheritdoc />
    public partial class InsertCategProduto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder mb)
        {
            mb.Sql("INSERT INTO categinsumo(descricao) VALUES" +
                "('Nutrição'),('Manutenção/Ferramentas'),('Medicamentos'),('Operacional')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder mb)
        {
            mb.Sql("Delete from categinsumo");
        }
    }
}
