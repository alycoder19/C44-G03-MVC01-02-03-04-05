using Gym_System_DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.Data.ConText
{
    public class Gym_SystemDPCONTEX : DbContext
    {

        public Gym_SystemDPCONTEX(DbContextOptions<Gym_SystemDPCONTEX>options):base(options) 
        {



        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymSystem;Trusted_Connection=True;TrustServerCertificate=True;");
        //}



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


        public DbSet<Member> Members { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plan> plans { get; set; }
        public DbSet<Categroy> Categroy { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<MemberShip> Membership { get; set; }
        public DbSet<MemberSession> MemberSession { get; set; }

        





    }

}
