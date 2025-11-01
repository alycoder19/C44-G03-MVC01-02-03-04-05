using Gym_System_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.repositroies.Interface
{
     public interface ISessionRepository:IgenericRepositories<Session>
    {


        IEnumerable<Session> GetAllSessionWithTrinerAndCategory();
        int GetCountOfBookedSlots(int sessionId);

       // Session?GetSessoinWith

    }
}
