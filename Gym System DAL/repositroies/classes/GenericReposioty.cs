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
    public class GenericReposioty<Tentity> : IgenericRepositories<Tentity> where Tentity : BaseEntity, new()
    {

        private readonly Gym_SystemDPCONTEX _dbcontext;
        public GenericReposioty(Gym_SystemDPCONTEX dbcontext)
        {

            _dbcontext = dbcontext;

        }
        public void Add(Tentity entity)
        {
            _dbcontext.Set<Tentity>().Add(entity);
            //return _dbcontext.SaveChanges();
        }

        public void Delete(Tentity entity)
        {
            _dbcontext.Set<Tentity>().Remove(entity);
           // return _dbcontext.SaveChanges();
        }

        public IEnumerable<Tentity> GetAll(Func<Tentity,bool>?condition=null)
        {
            //return _dbcontext.Set<Tentity>().ToList();
            if (condition == null)
                return _dbcontext.Set<Tentity>().ToList();
            else
                return _dbcontext.Set<Tentity>().Where(condition).ToList();

        }

        public Tentity? GetById(int id)
        {
            return _dbcontext.Set<Tentity>().Find(id);
        }

        public void Update(Tentity entity)
        {
            _dbcontext.Set<Tentity>().Update(entity);
           // return _dbcontext.SaveChanges();
        }
    }
}
