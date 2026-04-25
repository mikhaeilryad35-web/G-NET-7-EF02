using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EventHubApp.Models;
using EventHubApp.Configurations;

namespace G_NET_7_EF02
{
    internal class AppDbContext : DbContext
    {
        #region
        //public DbSet<Host> Hosts { get; set; }
        //public DbSet<HostPage> HostPages { get; set; }
        //public DbSet<Meeting> Meetings { get; set; }
        //public DbSet<Visitor> Visitors { get; set; }
        //public DbSet<Pass> Passes { get; set; }
        //public DbSet<Booking> Bookings { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder options)
        //{
        //    options.UseSqlServer(
        //        "Server=.;Database=ConferenceDB;Trusted_Connection=True;TrustServerCertificate=True");
        //}

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.ApplyConfiguration(new MeetingConfig());
        //    modelBuilder.ApplyConfiguration(new BookingConfig());

        //    modelBuilder.Entity<Host>()
        //        .HasOne(x => x.Page)
        //        .WithOne(x => x.Host)
        //        .HasForeignKey<HostPage>(x => x.HostId);

        //    modelBuilder.Entity<Visitor>()
        //        .OwnsOne(x => x.Residence);

        //    modelBuilder.Entity<Visitor>()
        //        .HasOne(x => x.Pass)
        //        .WithOne(x => x.Visitor)
        //        .HasForeignKey<Pass>(x => x.VisitorId);
        //}
        #endregion
    }
}
