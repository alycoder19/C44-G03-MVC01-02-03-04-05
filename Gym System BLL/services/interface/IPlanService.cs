using Gym_System_BLL.views_model.PlanViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_BLL.services.Interface
{
    interface IPlanService
    {

        IEnumerable<PlanViewModel> GetAllPlans();
        PlanViewModel GEtPLanByID(int id);
        UpdatePlanViewModel? GetPlanToUpdate(int PlanID);
        bool UbdatePlan(int PlanID,UpdatePlanViewModel updatedPlan);

        bool TogleStayus(int PlanId);


    }
}
