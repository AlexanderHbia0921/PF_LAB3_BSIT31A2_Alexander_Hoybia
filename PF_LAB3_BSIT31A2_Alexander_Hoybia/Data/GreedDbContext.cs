using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A2_Alexander_Hoybia.Models;
using System.Collections.Generic;

namespace PF_LAB3_BSIT31A2_Alexander_Hoybia.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options)
            : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; }
    }
}
