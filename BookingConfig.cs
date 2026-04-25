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
    internal class BookingConfig
    {
        #region
        //public void Configure(EntityTypeBuilder<Booking> builder)
        //{
        //    builder.HasKey(x => new { x.VisitorId, x.MeetingId });

        //    builder.Property(x => x.ReservedAt)
        //           .HasDefaultValueSql("GETDATE()");
        //}
        #endregion
    }
}
