using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Migrations;

[DbContext(typeof(KlinikContext))]
[Migration("20261213000100_Randevular")]
public class Randevular : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE Randevular (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                HayvanId INTEGER NOT NULL,
                HekimId INTEGER NOT NULL,
                HizmetId INTEGER NOT NULL,
                SureDakika INTEGER NOT NULL,
                Ucret TEXT NOT NULL,
                Baslangic TEXT NOT NULL,
                Bitis TEXT NOT NULL,
                Durum TEXT NOT NULL,
                HayvanAdi TEXT NOT NULL,
                HekimAdi TEXT NOT NULL,
                HizmetAdi TEXT NOT NULL,
                FOREIGN KEY(HayvanId) REFERENCES Hayvanlar(Id) ON DELETE RESTRICT,
                FOREIGN KEY(HekimId) REFERENCES Hekimler(Id) ON DELETE RESTRICT,
                FOREIGN KEY(HizmetId) REFERENCES Hizmetler(Id) ON DELETE RESTRICT);
            CREATE INDEX IX_Randevular_HayvanId ON Randevular(HayvanId);
            CREATE INDEX IX_Randevular_HekimId ON Randevular(HekimId);
            CREATE INDEX IX_Randevular_HizmetId ON Randevular(HizmetId);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Randevular");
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
        modelBuilder.Entity("VeterinerKlinigi.Models.Randevu", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<int>("HayvanId").HasColumnType("INTEGER");
            b.Property<int>("HekimId").HasColumnType("INTEGER");
            b.Property<int>("HizmetId").HasColumnType("INTEGER");
            b.Property<int>("SureDakika").HasColumnType("INTEGER");
            b.Property<decimal>("Ucret").HasColumnType("TEXT");
            b.Property<DateTime>("Baslangic").HasColumnType("TEXT");
            b.Property<DateTime>("Bitis").HasColumnType("TEXT");
            b.Property<string>("Durum").IsRequired().HasColumnType("TEXT");
            b.Property<string>("HayvanAdi").IsRequired().HasColumnType("TEXT");
            b.Property<string>("HekimAdi").IsRequired().HasColumnType("TEXT");
            b.Property<string>("HizmetAdi").IsRequired().HasColumnType("TEXT");
            b.HasKey("Id");
            b.ToTable("Randevular");
            b.HasIndex("HayvanId");
            b.HasOne("VeterinerKlinigi.Models.Hayvan", null).WithMany()
                .HasForeignKey("HayvanId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.HasIndex("HekimId");
            b.HasOne("VeterinerKlinigi.Models.Hekim", null).WithMany()
                .HasForeignKey("HekimId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.HasIndex("HizmetId");
            b.HasOne("VeterinerKlinigi.Models.Hizmet", null).WithMany()
                .HasForeignKey("HizmetId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
    }
}
