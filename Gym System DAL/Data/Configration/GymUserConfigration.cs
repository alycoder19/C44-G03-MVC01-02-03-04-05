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
    internal class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            
            builder.Property(X => X.name)
                .HasColumnType("varchar")
                .HasMaxLength(50);
            
            builder.Property(X => X.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(X => X.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("GymUserVallidEmailCheck","Emali Linke '_%@_%._&'");
                Tb.HasCheckConstraint("GymUserVallidPhoneCheck","Phone Like '01%'and Phone Not Like '%[^0-9]'");
            }
            );
            builder.HasIndex(X => X.Email).IsUnique();
            builder.HasIndex(X => X.Phone).IsUnique();

            builder.OwnsOne(X => X.Adrress,  AddrressBuilder =>
            { 
             AddrressBuilder.Property(X=>X.Street)
                .HasColumnName("Street")
                .HasColumnType("varchar")
                .HasMaxLength (30);
            AddrressBuilder.Property (X => X.City)
                .HasColumnName("Street")
                .HasColumnType("varchar")
                .HasMaxLength(30);
            AddrressBuilder.Property (X => X.BuildingNumber)
                .HasColumnName("BuildingNumber")
                .HasColumnType("varchar")
                .HasMaxLength(30);


            });


            

        }

        internal void Configure(EntityTypeBuilder<Member> builder)
        {
            throw new NotImplementedException();
        }
    }
}
