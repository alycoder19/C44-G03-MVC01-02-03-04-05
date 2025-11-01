using Gym_System_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.repositroies.Interface
{
   public interface IgenericRepositories<TEntity> where TEntity : BaseEntity , new()
    {



        TEntity?GetById(int id);
        IEnumerable<TEntity> GetAll(Func<TEntity,bool>?condition=null);
        void Add(TEntity entity);
        void Update(TEntity entity);
       void Delete(TEntity entity);




    }

}
