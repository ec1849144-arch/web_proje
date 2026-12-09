using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Migrations;

[DbContext(typeof(KlinikContext))]
[Migration("20261209000100_IlkKurulum")]
public class IlkKurulum : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Hizmetler",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                Ad = table.Column<string>(nullable: false),
                SureDakika = table.Column<int>(nullable: false),
                Ucret = table.Column<decimal>(nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Hizmetler", x => x.Id));

        migrationBuilder.Sql("""
            INSERT INTO Hizmetler (Ad, SureDakika, Ucret)
            VALUES ('Genel muayene', 30, '500'), ('Aşı uygulaması', 15, '300');
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Hizmetler");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0");
        modelBuilder.Entity("VeterinerKlinigi.Models.Hizmet", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Ad").IsRequired().HasColumnType("TEXT");
            b.Property<int>("SureDakika").HasColumnType("INTEGER");
            b.Property<decimal>("Ucret").HasColumnType("TEXT");
            b.HasKey("Id");
            b.ToTable("Hizmetler");
        });
    }
}
