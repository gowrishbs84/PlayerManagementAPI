    using Microsoft.EntityFrameworkCore;
    using PlayerManagement.Domain.Entities;
    using System;
    using System.Collections.Generic;
    using System.Text;
    namespace PlayerManagement.Infrastructure.Persistance
    {
        public sealed class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
            {
            }

            public DbSet<Player> Players => Set<Player>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.ApplyConfigurationsFromAssembly(
                    typeof(ApplicationDbContext).Assembly);

                base.OnModelCreating(modelBuilder);
            }
        }
    }
