using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "postalcodes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    postalcode = table.Column<string>(type: "character varying(5)", unicode: false, maxLength: 5, nullable: false),
                    city = table.Column<string>(type: "character varying(40)", unicode: false, maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_postalcodes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "suppliers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    suppliername = table.Column<string>(type: "character varying(80)", unicode: false, maxLength: 80, nullable: false),
                    contactperson = table.Column<string>(type: "character varying(60)", unicode: false, maxLength: 60, nullable: false),
                    phone = table.Column<string>(type: "character varying(15)", unicode: false, maxLength: 15, nullable: false),
                    email = table.Column<string>(type: "character varying(128)", unicode: false, maxLength: 128, nullable: false),
                    addressline = table.Column<string>(type: "character varying(60)", unicode: false, maxLength: 60, nullable: false),
                    postalcode_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_suppliers", x => x.id);
                    table.ForeignKey(
                        name: "FK_suppliers_postalcodes_postalcode_id",
                        column: x => x.postalcode_id,
                        principalTable: "postalcodes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ingredients",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    itemnumber = table.Column<string>(type: "character varying(15)", unicode: false, maxLength: 15, nullable: false),
                    ingredientname = table.Column<string>(type: "character varying(80)", unicode: false, maxLength: 80, nullable: false),
                    priceperkg = table.Column<double>(type: "double precision", nullable: false),
                    stock = table.Column<double>(type: "double precision", nullable: false),
                    minstock = table.Column<double>(type: "double precision", nullable: false),
                    supplier_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ingredients", x => x.id);
                    table.ForeignKey(
                        name: "FK_ingredients_suppliers_supplier_id",
                        column: x => x.supplier_id,
                        principalTable: "suppliers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ingredients_itemnumber",
                table: "ingredients",
                column: "itemnumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ingredients_supplier_id",
                table: "ingredients",
                column: "supplier_id");

            migrationBuilder.CreateIndex(
                name: "IX_postalcodes_postalcode",
                table: "postalcodes",
                column: "postalcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_suppliers_email",
                table: "suppliers",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_suppliers_postalcode_id",
                table: "suppliers",
                column: "postalcode_id");

            migrationBuilder.CreateIndex(
                name: "IX_suppliers_suppliername",
                table: "suppliers",
                column: "suppliername",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ingredients");

            migrationBuilder.DropTable(
                name: "suppliers");

            migrationBuilder.DropTable(
                name: "postalcodes");
        }
    }
}
