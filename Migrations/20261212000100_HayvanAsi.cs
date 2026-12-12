using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Migrations;

[DbContext(typeof(KlinikContext))]
[Migration("20261212000100_HayvanAsi")]
public class HayvanAsi : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE Hayvanlar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT, SahipId TEXT NOT NULL,
                Ad TEXT NOT NULL, Tur TEXT NOT NULL, Irk TEXT NOT NULL,
                Dogum TEXT NOT NULL, Kilo TEXT NOT NULL);
            CREATE INDEX IX_Hayvanlar_SahipId ON Hayvanlar(SahipId);
            CREATE TABLE Asilar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                HayvanId INTEGER NOT NULL REFERENCES Hayvanlar(Id) ON DELETE CASCADE,
                Ad TEXT NOT NULL, Tarih TEXT NOT NULL, SonrakiDoz TEXT);
            CREATE INDEX IX_Asilar_HayvanId ON Asilar(HayvanId);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TABLE Asilar; DROP TABLE Hayvanlar;");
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
        modelBuilder.Entity("VeterinerKlinigi.Models.Hayvan", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("SahipId").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Ad").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Tur").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Irk").IsRequired().HasColumnType("TEXT");
            b.Property<DateOnly>("Dogum").HasColumnType("TEXT");
            b.Property<decimal>("Kilo").HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("SahipId");
            b.ToTable("Hayvanlar");
        });
        modelBuilder.Entity("VeterinerKlinigi.Models.Asi", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<int>("HayvanId").HasColumnType("INTEGER");
            b.Property<string>("Ad").IsRequired().HasColumnType("TEXT");
            b.Property<DateOnly>("Tarih").HasColumnType("TEXT");
            b.Property<DateOnly?>("SonrakiDoz").HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("HayvanId");
            b.ToTable("Asilar");
            b.HasOne("VeterinerKlinigi.Models.Hayvan", null).WithMany("Asilar")
                .HasForeignKey("HayvanId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        });
    }
}
