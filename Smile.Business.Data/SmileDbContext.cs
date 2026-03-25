using Microsoft.EntityFrameworkCore;

namespace Smile.Business.Data
{
    public class SmileDbContext : DbContext
    {
        public SmileDbContext(DbContextOptions<SmileDbContext> options) : base(options)
        {
        }
    }
}
