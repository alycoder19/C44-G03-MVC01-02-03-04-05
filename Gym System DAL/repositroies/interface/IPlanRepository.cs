using Gym_System_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.repositroies.Interface
{
    public interface IPlanRepository
    {

        Plan? GetById(int id);
        IEnumerable<Plan> GetAll();
        int Update(Plan plan);
        object GetById(object planId);
    }
}
