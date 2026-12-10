using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroLeite.Migrations
{
    /// <inheritdoc />
    public partial class InsertCategAnimal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder mb)
        {
            mb.Sql("INSERT INTO categanimal(descricao) VALUES " +
                "('Bezerro'),('Bezerra'),('Garrote'),('Novilha'),('Touro'),('Vaca')");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder mb)
        {
            mb.Sql("Delete from categanimal");
        }
    }
}
