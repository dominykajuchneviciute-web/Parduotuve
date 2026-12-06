using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EShop.Api.Migrations
{
    /// <inheritdoc />
    public partial class SplitItemsByCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "ItemSequence");

            migrationBuilder.CreateTable(
                name: "ClothingItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"ItemSequence\"')"),
                    OwnerId = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Condition = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Size = table.Column<int>(type: "integer", nullable: true),
                    Color = table.Column<string>(type: "text", nullable: true),
                    Manufacturer = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_ClothingItems", x => x.Id));

            migrationBuilder.CreateTable(
                name: "ElectronicsItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"ItemSequence\"')"),
                    OwnerId = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Condition = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Manufacturer = table.Column<string>(type: "text", nullable: true),
                    Model = table.Column<string>(type: "text", nullable: true),
                    Color = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_ElectronicsItems", x => x.Id));

            migrationBuilder.CreateTable(
                name: "FootwearItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"ItemSequence\"')"),
                    OwnerId = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Condition = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    ShoeSize = table.Column<int>(type: "integer", nullable: true),
                    Color = table.Column<string>(type: "text", nullable: true),
                    Manufacturer = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_FootwearItems", x => x.Id));

            migrationBuilder.CreateTable(
                name: "FurnitureItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"ItemSequence\"')"),
                    OwnerId = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Condition = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Material = table.Column<string>(type: "text", nullable: true),
                    Color = table.Column<string>(type: "text", nullable: true),
                    Dimensions = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_FurnitureItems", x => x.Id));

            migrationBuilder.CreateTable(
                name: "InstrumentItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"ItemSequence\"')"),
                    OwnerId = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Condition = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    InstrumentType = table.Column<string>(type: "text", nullable: true),
                    Manufacturer = table.Column<string>(type: "text", nullable: true),
                    Year = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_InstrumentItems", x => x.Id));

            migrationBuilder.CreateTable(
                name: "TransportItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"ItemSequence\"')"),
                    OwnerId = table.Column<string>(type: "text", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Condition = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Manufacturer = table.Column<string>(type: "text", nullable: true),
                    Model = table.Column<string>(type: "text", nullable: true),
                    Year = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_TransportItems", x => x.Id));

            migrationBuilder.Sql(
                """
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1
                        FROM "Items"
                        WHERE "ItemType" NOT IN ('Clothing', 'Electronics', 'Footwear', 'Furniture', 'Instrument', 'Transport')
                    ) THEN
                        RAISE EXCEPTION 'Cannot split Items: an unsupported ItemType value exists.';
                    END IF;
                END
                $$;
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO "ClothingItems" ("Id", "OwnerId", "Name", "Condition", "Description", "Size", "Color", "Manufacturer")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", "Size", "Color", "Manufacturer"
                FROM "Items"
                WHERE "ItemType" = 'Clothing';

                INSERT INTO "ElectronicsItems" ("Id", "OwnerId", "Name", "Condition", "Description", "Manufacturer", "Model", "Color")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", "Electronics_Manufacturer", "Model", "Electronics_Color"
                FROM "Items"
                WHERE "ItemType" = 'Electronics';

                INSERT INTO "FootwearItems" ("Id", "OwnerId", "Name", "Condition", "Description", "ShoeSize", "Color", "Manufacturer")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", "ShoeSize", "Footwear_Color", "Footwear_Manufacturer"
                FROM "Items"
                WHERE "ItemType" = 'Footwear';

                INSERT INTO "FurnitureItems" ("Id", "OwnerId", "Name", "Condition", "Description", "Material", "Color", "Dimensions")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", "Material", "Furniture_Color", "Dimensions"
                FROM "Items"
                WHERE "ItemType" = 'Furniture';

                INSERT INTO "InstrumentItems" ("Id", "OwnerId", "Name", "Condition", "Description", "InstrumentType", "Manufacturer", "Year")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", "InstrumentType", "Instrument_Manufacturer", "Year"
                FROM "Items"
                WHERE "ItemType" = 'Instrument';

                INSERT INTO "TransportItems" ("Id", "OwnerId", "Name", "Condition", "Description", "Manufacturer", "Model", "Year")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", "Transport_Manufacturer", "Transport_Model", "Transport_Year"
                FROM "Items"
                WHERE "ItemType" = 'Transport';

                SELECT setval('"ItemSequence"', COALESCE(MAX("Id"), 1), MAX("Id") IS NOT NULL)
                FROM "Items";
                """);

            migrationBuilder.DropTable(
                name: "Items");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Condition = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Size = table.Column<int>(type: "integer", nullable: true),
                    Manufacturer = table.Column<string>(type: "text", nullable: true),
                    Color = table.Column<string>(type: "text", nullable: true),
                    OwnerId = table.Column<string>(type: "text", nullable: true),
                    Dimensions = table.Column<string>(type: "text", nullable: true),
                    Electronics_Color = table.Column<string>(type: "text", nullable: true),
                    Electronics_Manufacturer = table.Column<string>(type: "text", nullable: true),
                    Footwear_Color = table.Column<string>(type: "text", nullable: true),
                    Footwear_Manufacturer = table.Column<string>(type: "text", nullable: true),
                    Furniture_Color = table.Column<string>(type: "text", nullable: true),
                    InstrumentType = table.Column<string>(type: "text", nullable: true),
                    Instrument_Manufacturer = table.Column<string>(type: "text", nullable: true),
                    ItemType = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    Material = table.Column<string>(type: "text", nullable: true),
                    Model = table.Column<string>(type: "text", nullable: true),
                    ShoeSize = table.Column<int>(type: "integer", nullable: true),
                    Transport_Manufacturer = table.Column<string>(type: "text", nullable: true),
                    Transport_Model = table.Column<string>(type: "text", nullable: true),
                    Transport_Year = table.Column<int>(type: "integer", nullable: true),
                    Year = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_Items", x => x.Id));

            migrationBuilder.Sql(
                """
                INSERT INTO "Items" ("Id", "OwnerId", "Name", "Condition", "Description", "ItemType", "Size", "Color", "Manufacturer")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", 'Clothing', "Size", "Color", "Manufacturer"
                FROM "ClothingItems";

                INSERT INTO "Items" ("Id", "OwnerId", "Name", "Condition", "Description", "ItemType", "Model", "Electronics_Color", "Electronics_Manufacturer")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", 'Electronics', "Model", "Color", "Manufacturer"
                FROM "ElectronicsItems";

                INSERT INTO "Items" ("Id", "OwnerId", "Name", "Condition", "Description", "ItemType", "ShoeSize", "Footwear_Color", "Footwear_Manufacturer")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", 'Footwear', "ShoeSize", "Color", "Manufacturer"
                FROM "FootwearItems";

                INSERT INTO "Items" ("Id", "OwnerId", "Name", "Condition", "Description", "ItemType", "Material", "Furniture_Color", "Dimensions")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", 'Furniture', "Material", "Color", "Dimensions"
                FROM "FurnitureItems";

                INSERT INTO "Items" ("Id", "OwnerId", "Name", "Condition", "Description", "ItemType", "InstrumentType", "Instrument_Manufacturer", "Year")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", 'Instrument', "InstrumentType", "Manufacturer", "Year"
                FROM "InstrumentItems";

                INSERT INTO "Items" ("Id", "OwnerId", "Name", "Condition", "Description", "ItemType", "Transport_Manufacturer", "Transport_Model", "Transport_Year")
                SELECT "Id", "OwnerId", "Name", "Condition", "Description", 'Transport', "Manufacturer", "Model", "Year"
                FROM "TransportItems";

                SELECT setval(pg_get_serial_sequence('"Items"', 'Id'), COALESCE(MAX("Id"), 1), MAX("Id") IS NOT NULL)
                FROM "Items";
                """);

            migrationBuilder.DropTable(
                name: "ClothingItems");
            migrationBuilder.DropTable(
                name: "ElectronicsItems");
            migrationBuilder.DropTable(
                name: "FootwearItems");
            migrationBuilder.DropTable(
                name: "FurnitureItems");
            migrationBuilder.DropTable(
                name: "InstrumentItems");
            migrationBuilder.DropTable(
                name: "TransportItems");

            migrationBuilder.DropSequence(
                name: "ItemSequence");
        }
    }
}
