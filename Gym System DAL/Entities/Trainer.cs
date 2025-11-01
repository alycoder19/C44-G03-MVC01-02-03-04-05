using Gym_System_DAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.Entities
{
    public class Trainer : GymUser
    {
        public Specialites Specialites { get; set; }

        public ICollection<Session> TrainerSession { get; set; }



    }
}
