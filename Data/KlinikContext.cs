using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public class KlinikContext(DbContextOptions<KlinikContext> options) : DbContext(options)
{
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
}
