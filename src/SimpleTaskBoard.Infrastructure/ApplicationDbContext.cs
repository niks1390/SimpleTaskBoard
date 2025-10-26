using Microsoft.EntityFrameworkCore;
using SimpleTaskBoard.src.SimpleTaskBoard.Core.Models;
using System.Collections.Generic;
using System.Reflection.Emit;


namespace SimpleTaskBoard.src.SimpleTaskBoard.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }


        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Column> Columns { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Column>().HasData(
            new Column { Id = Guid.NewGuid(), Name = "To Do", SortOrder = 1 },
            new Column { Id = Guid.NewGuid(), Name = "In Progress", SortOrder = 2 },
            new Column { Id = Guid.NewGuid(), Name = "Done", SortOrder = 3 }
            );

        //    modelBuilder.Entity<Column>().HasData(
        //    new Column { Id = new Guid("11111111-1111-1111-1111-111111111111"), Name = "To Do" },
        //    new Column { Id = new Guid("22222222-2222-2222-2222-222222222222"), Name = "In Progress" },
        //    new Column { Id = new Guid("33333333-3333-3333-3333-333333333333"), Name = "Done" }
        //);
        }
    }
}