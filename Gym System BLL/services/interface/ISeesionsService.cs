using Gym_System_BLL.ViewModels.SessionViewModel;
using Gym_System_BLL.views_model.SessionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_BLL.services.Interface
{
   public interface ISeesionsService
    {


        IEnumerable<SessionViewModel> GetAllSessions();

        SessionViewModel? GetSessionById(int sessionId);
        bool creatSession(CreateSessionViewModel createdSession);








    }
}
