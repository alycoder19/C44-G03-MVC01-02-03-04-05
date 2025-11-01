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
    internal class CategoryConfigration : IEntityTypeConfiguration<Categroy>
    {
        public void Configure(EntityTypeBuilder<Categroy> builder)
        {
            builder.Property(X => X.CategroyName)
               .HasColumnType("varchar")
               .HasMaxLength(50);



        }
    }
}
