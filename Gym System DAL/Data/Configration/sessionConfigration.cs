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
    internal class sessionConfigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {

            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("seesionCapacityCheck", "Capacity Between 1 and 25");
                Tb.HasCheckConstraint("seesionEnd DateCheck", "EndDate > StartDate ");
            });
            builder.HasOne(X => X.SessionCategroy)
                .WithMany(X => X.Session)
                .HasForeignKey(X => X.Categroyid);




            builder.HasOne(X => X.SessionTrainer)
                .WithMany(X => X.TrainerSession);
               // .WithMany(X => X.Trainid);







        }
    }
}
