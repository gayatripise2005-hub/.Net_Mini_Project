using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using UserProfileDto8.Entity;

namespace UserProfileDto8.Data
{
    public class ApplictionDbContext : DbContext
    {
        public ApplictionDbContext
           (DbContextOptions<ApplictionDbContext> options)
           : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
    }
}
