using Gym_System_BLL.services.Interface;
using Gym_System_BLL.views_model.PlanViewModel;
using Gym_System_DAL.Entities;
using Gym_System_DAL.repositroies.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_BLL.services.classes
{
    internal class PlanServices : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PlanServices(IUnitOfWork unitofwork)
        {

            _unitOfWork = unitofwork;

        }

        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var plans=_unitOfWork.GetRepository<Plan>().GetAll();
            if (plans is null || !plans.Any())
                return [];
            return plans.Select(p => new PlanViewModel
            {

                Id=p.id,
                Name=p.Name,
                Description=p.Description,
                DurationDays=p.DurationDays,
                Price=p.price,
                IsActive=p.IsActive
            });
        }

        public PlanViewModel GEtPLanByID(int id)
        {
           var Plan=_unitOfWork.GetRepository<Plan>().GetById(id);
            if (Plan is null) return null;
            return new PlanViewModel
            {
                Id = Plan.id,
                Name = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.price,
                IsActive = Plan.IsActive

            };
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int PlanID)
        {
            var plan=_unitOfWork.GetRepository<Plan>().GetById(PlanID);
            if (plan is null || plan.IsActive==false|| HaseActiveMembership(PlanID)) return null;
            return new UpdatePlanViewModel()
            {
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.price,
               PlanName = plan.Name

            };


        }

        public bool TogleStayus(int PlanId)
        {
           var Repo=_unitOfWork.GetRepository<Plan>();
            var Plan=Repo.GetById(PlanId);
            if (Plan is null||HaseActiveMembership(PlanId)) return false;
            Plan.IsActive = Plan.IsActive==true? false:true;
            Plan.UpdatedAT = DateTime.Now;
            try
            {
                Repo.Update(Plan);
                return _unitOfWork.saveChanges() > 0;

            }
            catch (Exception)
            {

                return false;
            }


        }

        public bool UbdatePlan(int PlanID, UpdatePlanViewModel updatedPlan)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(PlanID);
            if (plan is null ||  HaseActiveMembership(PlanID)) return false;

            try
            {
                //plan.Description = updatedPlan.Description;

                (plan.Description,plan.DurationDays ,plan.price ,plan.UpdatedAT) =
                    (updatedPlan.Description,updatedPlan.DurationDays,updatedPlan.Price,DateTime.Now);
                _unitOfWork.GetRepository<Plan>().Update(plan);
                return _unitOfWork.saveChanges()>0;

            }
            catch (Exception)
            {

               return false;
            }

        }

        private bool HaseActiveMembership(int PlanID)
        {

            var ActiveMembership=_unitOfWork.GetRepository<MemberShip>()
                .GetAll(X=>X.planId==PlanID && X.Status=="Active");
            return ActiveMembership.Any();
        }


    }
}
