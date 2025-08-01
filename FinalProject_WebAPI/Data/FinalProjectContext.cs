using FinalProject_WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_WebAPI.Data
{
    public class FinalProjectContext : DbContext
    {
        public FinalProjectContext(DbContextOptions<FinalProjectContext> options) : base(options) 
        {

        }

        //DbSets
        public DbSet<Question1> Question1s { get; set; }
        public DbSet<Question2> Question2s { get; set; }
        public DbSet<Question3> Question3s { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Question5> Question5s { get; set; }
        public DbSet<Proposal> Proposals { get; set; }

        public DbSet<MasterAnswer> MasterAnswers { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //Prevent Cascade accidental Deletes of questions if they are being used in an Answer.
            //in Current Dev unecessary as API is read-only
            modelBuilder.Entity<MasterAnswer>()
               .HasMany(p => p.Question1s)
               .WithOne(p => p.MasterAnswers)
               .OnDelete(DeleteBehavior.Restrict);
                

            modelBuilder.Entity<MasterAnswer>()
               .HasMany(p => p.Question2s)
               .WithOne(p => p.MasterAnswers)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MasterAnswer>()
                .HasMany(p => p.Question3s)
                .WithOne(p => p.MasterAnswers)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MasterAnswer>()
                .HasMany(p => p.Proposals)
                .WithOne(p => p.MasterAnswers)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MasterAnswer>()
                .HasMany(p => p.Question5s)
                .WithOne(p => p.MasterAnswers)
                .OnDelete(DeleteBehavior.Restrict);

            //base.OnModelCreating(modelBuilder);
        }

    }//Class
}//Namespace
