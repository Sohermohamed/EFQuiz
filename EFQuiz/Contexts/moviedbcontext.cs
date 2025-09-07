using EFQuiz.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFQuiz.Contexts
{
   public class moviedbcontext : DbContext
    {
         protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        
          => optionsBuilder.UseSqlServer("Server=.;Database=moviedb;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<TapeDVD>().HasKey(m => m.CopyID);

            modelBuilder.Entity<Member>().Property(m => m.MemberId).UseIdentityColumn(1, 1);
            modelBuilder.Entity<TapeDVD>().Property(m => m.CopyID).UseIdentityColumn(1, 1);
            modelBuilder.Entity<Rent>().Property(m => m.RentID).UseIdentityColumn(1, 1);
            modelBuilder.Entity<Supplier>().Property(m => m.SupplierId).UseIdentityColumn(1, 1);
            modelBuilder.Entity<Movie>().Property(m => m.MovieId).UseIdentityColumn(1, 1);

            modelBuilder.Entity<Rent>().HasOne(m => m.Member).WithMany(r => r.Rents).HasForeignKey(m => m.MemberID);
            modelBuilder.Entity<Rent>().HasOne(t => t.TapeDVD).WithMany(r => r.Rents).HasForeignKey(t => t.CopyID);
            modelBuilder.Entity<TapeDVD>().HasOne(s => s.Supplier).WithMany(t => t.CopiesId).HasForeignKey(s => s.SupplierID);
            modelBuilder.Entity<TapeDVD>().HasOne(m => m.Movie).WithMany(t => t.Copies).HasForeignKey(m => m.MovieID);

        }
        public DbSet<Models.Member> Members { get; set; }
        public DbSet<Models.Movie> Movies { get; set; }
        public DbSet<Models.Rent> Rents { get; set; }
        public DbSet<Models.Supplier> Suppliers { get; set; }
        public DbSet<Models.TapeDVD> Copies { get; set; }

    }

}
