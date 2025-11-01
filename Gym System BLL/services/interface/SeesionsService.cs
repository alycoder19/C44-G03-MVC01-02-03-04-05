using AutoMapper;
using Gym_System_BLL.services.Interface;
using Gym_System_BLL.ViewModels.SessionViewModel;
using Gym_System_BLL.views_model.SessionViewModel;
using Gym_System_DAL.Entities;
using Gym_System_DAL.repositroies.classes;
using Gym_System_DAL.repositroies.Interface;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace Gym_System_BLL.services.classes
{
    public class SeesionsService : ISeesionsService
    {
        private readonly IUnitOfWork _unitofwork;
        private readonly IMapper _maper;
        private object sessions;

        public SeesionsService(IUnitOfWork unitofwork , IMapper maper) 
        {
            _unitofwork = unitofwork;
            _maper = maper;
        }

        public bool creatSession(CreateSessionViewModel createdSession)
        {
            try
            {



            }
            catch (Exception)
            {

                throw;
            }
        }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {


            // var sessions = _unitofwork.GetRepository<Session>().GetAll();
            var Sessions = _unitofwork.SessionRepository.GetAllSessionWithTrinerAndCategory();
            if (!Sessions.Any()) return [];
            return Sessions.Select(S => new SessionViewModel

            {

                Id = S.id,
                Description = S.Description,
                StartDate = S.StartDate,
                EndDate = S.EndDate,
                Capacity = S.Capacity,
                TrainerName = S.SessionTrainer.name,
                CategoryName = S.SessionCategroy.CategroyName,
                AvailableSlot=S.Capacity-_unitofwork.SessionRepository.GetCountOfBookedSlots(S.id)



            });


        }

        public SessionViewModel? GetSessionById(int sessionId)
        {
            var session = _unitofwork.SessionRepository.GetSessionWithTrainerAndCategory(sessionId);
            
            if (session == null) return null;
            //return new SessionViewModel
            //{

            //    Id = session.Id,
            //    Description = session.Description,
            //    StartDate = session.StartDate,
            //    EndDate = session.EndDate,
            //    Capacity = session.Capacity,
            //    TrainerName = session.SessionTrainer.name,
            //    CategoryName = session.SessionCategroy.CategroyName,
            //    AvailableSlot = session.Capacity - _unitofwork.SessionRepository.GetCountOfBookedSlots(session.id)




            //};



            var MappedSessoin = _maper.Map<Session, SessionViewModel>(session);
            MappedSessoin.AvailableSlot = MappedSessoin.Capacity - _unitofwork.SessionRepository.GetCountOfBookedSlots(MappedSessoin.Id);
            return MappedSessoin;




          




        }


        private bool isTrainerExist(int TrainerId)
        {
            return _unitofwork.GetRepository<Trainer>().GetById(TrainerId) is not null;


        }


        private bool isCategoryExist(int CategoryId)
        {
            return _unitofwork.GetRepository<Categroy>().GetById(CategoryId) is not null;


        }



    }
}
