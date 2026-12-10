using System;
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
                name: "cartypes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cartypename = table.Column<string>(type: "character varying(10)", unicode: false, maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cartypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cities",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cityname = table.Column<string>(type: "character varying(60)", unicode: false, maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fueltypes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fueltypename = table.Column<string>(type: "character varying(15)", unicode: false, maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fueltypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "manufacturers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    manufacturername = table.Column<string>(type: "character varying(30)", unicode: false, maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_manufacturers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "transactiontypes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    transactiontype = table.Column<string>(type: "character varying(40)", unicode: false, maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transactiontypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "postalcodes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    postalcode = table.Column<string>(type: "character varying(5)", unicode: false, maxLength: 5, nullable: false),
                    city_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_postalcodes", x => x.id);
                    table.ForeignKey(
                        name: "FK_postalcodes_cities_city_id",
                        column: x => x.city_id,
                        principalTable: "cities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "models",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    modelname = table.Column<string>(type: "character varying(30)", unicode: false, maxLength: 30, nullable: false),
                    manufacturer_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_models", x => x.id);
                    table.ForeignKey(
                        name: "FK_models_manufacturers_manufacturer_id",
                        column: x => x.manufacturer_id,
                        principalTable: "manufacturers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "addresses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    addressline = table.Column<string>(type: "character varying(80)", unicode: false, maxLength: 80, nullable: false),
                    postalcode_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_addresses", x => x.id);
                    table.ForeignKey(
                        name: "FK_addresses_postalcodes_postalcode_id",
                        column: x => x.postalcode_id,
                        principalTable: "postalcodes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cars",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    regnumber = table.Column<string>(type: "character varying(15)", unicode: false, maxLength: 15, nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    color = table.Column<string>(type: "character varying(20)", unicode: false, maxLength: 20, nullable: true),
                    salesprice = table.Column<double>(type: "double precision", precision: 18, scale: 2, nullable: false),
                    mileage = table.Column<int>(type: "integer", nullable: false),
                    doors = table.Column<int>(type: "integer", nullable: false),
                    wintertyres = table.Column<bool>(type: "boolean", nullable: false),
                    model_id = table.Column<int>(type: "integer", nullable: false),
                    fueltype_id = table.Column<int>(type: "integer", nullable: false),
                    cartype_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cars", x => x.id);
                    table.CheckConstraint("CK_Car_Salesprice_NonNegative", "salesprice >= 0");
                    table.ForeignKey(
                        name: "FK_cars_cartypes_cartype_id",
                        column: x => x.cartype_id,
                        principalTable: "cartypes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cars_fueltypes_fueltype_id",
                        column: x => x.fueltype_id,
                        principalTable: "fueltypes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cars_models_model_id",
                        column: x => x.model_id,
                        principalTable: "models",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    firstname = table.Column<string>(type: "character varying(20)", unicode: false, maxLength: 20, nullable: false),
                    lastname = table.Column<string>(type: "character varying(40)", unicode: false, maxLength: 40, nullable: false),
                    email = table.Column<string>(type: "character varying(128)", unicode: false, maxLength: 128, nullable: false),
                    phone = table.Column<string>(type: "character varying(15)", unicode: false, maxLength: 15, nullable: true),
                    address_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.id);
                    table.ForeignKey(
                        name: "FK_customers_addresses_address_id",
                        column: x => x.address_id,
                        principalTable: "addresses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "transactions",
                columns: table => new
                {
                    customer_id = table.Column<int>(type: "integer", nullable: false),
                    car_id = table.Column<int>(type: "integer", nullable: false),
                    transactiondate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    transactiontype_id = table.Column<int>(type: "integer", nullable: false),
                    price = table.Column<double>(type: "double precision", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transactions", x => new { x.customer_id, x.car_id });
                    table.CheckConstraint("CK_Transaction_Price_NonNegative", "price >= 0");
                    table.ForeignKey(
                        name: "FK_transactions_cars_car_id",
                        column: x => x.car_id,
                        principalTable: "cars",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_transactions_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_transactions_transactiontypes_transactiontype_id",
                        column: x => x.transactiontype_id,
                        principalTable: "transactiontypes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_addresses_postalcode_id",
                table: "addresses",
                column: "postalcode_id");

            migrationBuilder.CreateIndex(
                name: "IX_cars_cartype_id",
                table: "cars",
                column: "cartype_id");

            migrationBuilder.CreateIndex(
                name: "IX_cars_fueltype_id",
                table: "cars",
                column: "fueltype_id");

            migrationBuilder.CreateIndex(
                name: "IX_cars_model_id",
                table: "cars",
                column: "model_id");

            migrationBuilder.CreateIndex(
                name: "IX_cars_regnumber",
                table: "cars",
                column: "regnumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cities_cityname",
                table: "cities",
                column: "cityname",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_customers_address_id",
                table: "customers",
                column: "address_id");

            migrationBuilder.CreateIndex(
                name: "IX_customers_email",
                table: "customers",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_manufacturers_manufacturername",
                table: "manufacturers",
                column: "manufacturername",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_models_manufacturer_id",
                table: "models",
                column: "manufacturer_id");

            migrationBuilder.CreateIndex(
                name: "IX_models_modelname",
                table: "models",
                column: "modelname",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_postalcodes_city_id",
                table: "postalcodes",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_postalcodes_postalcode",
                table: "postalcodes",
                column: "postalcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_transactions_car_id",
                table: "transactions",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_transactiontype_id",
                table: "transactions",
                column: "transactiontype_id");

            migrationBuilder.CreateIndex(
                name: "IX_transactiontypes_transactiontype",
                table: "transactiontypes",
                column: "transactiontype",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "transactions");

            migrationBuilder.DropTable(
                name: "cars");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "transactiontypes");

            migrationBuilder.DropTable(
                name: "cartypes");

            migrationBuilder.DropTable(
                name: "fueltypes");

            migrationBuilder.DropTable(
                name: "models");

            migrationBuilder.DropTable(
                name: "addresses");

            migrationBuilder.DropTable(
                name: "manufacturers");

            migrationBuilder.DropTable(
                name: "postalcodes");

            migrationBuilder.DropTable(
                name: "cities");
        }
    }
}
