using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SakilaBackend.API.Data
{
    public class SakilaAuthDbContext : IdentityDbContext
    {
        public SakilaAuthDbContext(DbContextOptions<SakilaAuthDbContext> options)
            : base(options)
        {
        }
    }
}