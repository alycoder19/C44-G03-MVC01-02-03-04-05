using Gym_System_DAL.Data.ConText;
using Gym_System_DAL.Entities;
using Gym_System_DAL.repositroies.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.repositroies.classes
{
    public class SessionRepository : GenericReposioty<Session>, ISessionRepository
    {
        private readonly Gym_SystemDPCONTEX _dbcontext;

        public SessionRepository(Gym_SystemDPCONTEX dbcontext):base(dbcontext) 
        {
            _dbcontext = dbcontext;
        }


        public IEnumerable<Session> GetAllSessionWithTrinerAndCategory()
        {

            return _dbcontext.Sessions.Include(X => X.SessionTrainer)
                .Include(X => X.SessionCategroy)
                .ToList();

        }

        public int GetCountOfBookedSlots(int sessionId)
        {
            return _dbcontext.MemberSession.Count(X=>X.SessionId==sessionId);
        }
    }
}
