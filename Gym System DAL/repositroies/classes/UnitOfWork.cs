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
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<Type,object>_repositiors = new Dictionary<Type,object>();

        private readonly Gym_SystemDPCONTEX _dbcontext;
        public UnitOfWork(Gym_SystemDPCONTEX dbcontext,ISessionRepository SessionRepository)
        {
            _dbcontext = dbcontext;
            SessionRepository = SessionRepository;

        }

        public ISessionRepository SessionRepository { get; }
        ISessionRepository IUnitOfWork.SessionRepository { get => SessionRepository; set => throw new NotImplementedException(); }

        //{ get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public IgenericRepositories<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var EntityType=typeof(TEntity);
            if (_repositiors.TryGetValue(EntityType, out var Repo))
                return (IgenericRepositories<TEntity>) Repo;
            var NewRepo=new GenericReposioty<TEntity>(_dbcontext);
                _repositiors[EntityType] = NewRepo;
            return NewRepo;
        }

        public int saveChanges()
        {
           return _dbcontext.SaveChanges();
        }
    }
}
