using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EventHubApp.Models;

namespace G_NET_7_EF02
{
    internal class MeetingConfig : IEntityTypeConfiguration<Meeting>
    {
        #region
        //public void Configure(EntityTypeBuilder<Meeting> builder)
        //{
        //    builder.Property(x => x.Subject)
        //           .IsRequired()
        //           .HasMaxLength(150);

        //    builder.HasOne(x => x.MainMeeting)
        //           .WithMany(x => x.SubMeetings)
        //           .HasForeignKey(x => x.MainMeetingId)
        //           .OnDelete(DeleteBehavior.Restrict);

        //    builder.Property<DateTime>("InsertedAt");
        //    builder.Property<DateTime>("UpdatedAt");
        //}
        #endregion
    }
}
