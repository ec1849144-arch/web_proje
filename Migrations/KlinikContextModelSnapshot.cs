using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Migrations;

[DbContext(typeof(KlinikContext))]
public class KlinikContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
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
