using Gym_System_DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.Data.Configration
{
    internal class MembersessionConfigration : IEntityTypeConfiguration<MemberSession>
    {
        public void Configure(EntityTypeBuilder<MemberSession> builder)
        {

            builder.Ignore(X => X.id);
            builder.HasKey(X => new {X.SessionId,X.MemberId});
            builder.Property(X => X.CreatedAT)
                .HasColumnName("BookingId")
                .HasDefaultValueSql("GetDATE()");

        }
    }
}
