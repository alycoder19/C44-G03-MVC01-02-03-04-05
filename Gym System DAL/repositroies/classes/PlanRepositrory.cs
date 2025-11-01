using Gym_System_DAL.Data.ConText;
using Gym_System_DAL.Entities;
using Gym_System_DAL.repositroies.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.repositroies.classes
{
    public class PlanRepositrory : IPlanRepository
    {

        private readonly Gym_SystemDPCONTEX _dbContext; 
        public PlanRepositrory(Gym_SystemDPCONTEX dbcontext)
        { 
        _dbContext = dbcontext;
        
        
        }
        public IEnumerable<Plan> GetAll()
        {
            return _dbContext.plans.ToList();
        }

        public Plan? GetById(int id)
        {
            return _dbContext.plans.Find(id);
        }

        public object GetById(object planId)
        {
            throw new NotImplementedException();
        }

        public int Update(Plan plan)
        {
            _dbContext.plans.Update(plan);
            return _dbContext.SaveChanges();
        }
    }
}
