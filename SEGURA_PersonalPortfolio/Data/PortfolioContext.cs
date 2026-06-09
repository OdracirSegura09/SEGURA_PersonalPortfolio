using Microsoft.EntityFrameworkCore;
using SEGURA_PersonalPortfolio.Models;

namespace SEGURA_PersonalPortfolio.Data
{
    public class PortfolioContext : DbContext
    {
        public PortfolioContext(DbContextOptions<PortfolioContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
    }
}