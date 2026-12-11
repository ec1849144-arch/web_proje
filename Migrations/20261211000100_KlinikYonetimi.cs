using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Migrations;

[DbContext(typeof(KlinikContext))]
[Migration("20261211000100_KlinikYonetimi")]
public class KlinikYonetimi : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE Hekimler (Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT NOT NULL,
                Uzmanlik TEXT NOT NULL, Hesap TEXT NOT NULL);
            CREATE UNIQUE INDEX IX_Hekimler_Hesap ON Hekimler(Hesap);
            CREATE TABLE Yetkiler (
                HekimId INTEGER NOT NULL REFERENCES Hekimler(Id) ON DELETE CASCADE,
                HizmetId INTEGER NOT NULL REFERENCES Hizmetler(Id) ON DELETE CASCADE,
                PRIMARY KEY(HekimId, HizmetId));
            CREATE INDEX IX_Yetkiler_HizmetId ON Yetkiler(HizmetId);
            CREATE TABLE Saatler (Id INTEGER PRIMARY KEY AUTOINCREMENT,
                HekimId INTEGER REFERENCES Hekimler(Id) ON DELETE CASCADE,
                Gun INTEGER NOT NULL, Baslangic TEXT NOT NULL, Bitis TEXT NOT NULL);
            CREATE INDEX IX_Saatler_HekimId ON Saatler(HekimId);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TABLE Saatler; DROP TABLE Yetkiler; DROP TABLE Hekimler;");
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
        modelBuilder.Entity("VeterinerKlinigi.Models.Hekim", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Ad").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Uzmanlik").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Hesap").IsRequired().HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("Hesap").IsUnique();
            b.ToTable("Hekimler");
        });
        modelBuilder.Entity("VeterinerKlinigi.Models.Yetkinlik", b =>
        {
            b.Property<int>("HekimId").HasColumnType("INTEGER");
            b.Property<int>("HizmetId").HasColumnType("INTEGER");
            b.HasKey("HekimId", "HizmetId");
            b.HasIndex("HizmetId");
            b.ToTable("Yetkiler");
        });
        modelBuilder.Entity("VeterinerKlinigi.Models.Mesai", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<int?>("HekimId").HasColumnType("INTEGER");
            b.Property<int>("Gun").HasColumnType("INTEGER");
            b.Property<TimeOnly>("Baslangic").HasColumnType("TEXT");
            b.Property<TimeOnly>("Bitis").HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("HekimId");
            b.ToTable("Saatler");
        });
        modelBuilder.Entity("VeterinerKlinigi.Models.Yetkinlik")
            .HasOne("VeterinerKlinigi.Models.Hekim", null).WithMany()
            .HasForeignKey("HekimId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("VeterinerKlinigi.Models.Yetkinlik")
            .HasOne("VeterinerKlinigi.Models.Hizmet", null).WithMany()
            .HasForeignKey("HizmetId").OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity("VeterinerKlinigi.Models.Mesai")
            .HasOne("VeterinerKlinigi.Models.Hekim", null).WithMany()
            .HasForeignKey("HekimId").OnDelete(DeleteBehavior.Cascade);
    }
}
