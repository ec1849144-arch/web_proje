using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Data;

public class UyelikContext(DbContextOptions<UyelikContext> options) : IdentityDbContext(options)
{
}
