using Gym_System_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.repositroies.Interface
{
    public interface IUnitOfWork
    {

        IgenericRepositories<TEntity>GetRepository<TEntity>()where TEntity : BaseEntity,new();
        int saveChanges();

        public ISessionRepository SessionRepository { get; set; }


    }
}
