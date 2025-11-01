using Gym_System_BLL.services.Interface;
using Gym_System_BLL.views_model;
using Gym_System_DAL.Entities;
using Gym_System_DAL.Entities.Enums;
using Gym_System_DAL.repositroies.classes;
using Gym_System_DAL.repositroies.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_BLL.services.classes
{
    internal class memberServices : ImemberServices
    {
        private readonly IUnitOfWork _unitOfWork;

        public memberServices(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }


        //public memberServices(
        //    IgenericRepositories<Member> memberRepository,
        //    IgenericRepositories<MemberShip> memberShipRepository,
        //    IPlanRepository planRepository,
        //    IgenericRepositories<HealthRecord>healthRecordRepository,
        //    IgenericRepositories<MemberSession>membersessionRepository
        //    )

        //{
        //    _memberRepository = memberRepository;
        //    _memberShipRepository = memberShipRepository;
        //    _planRepository = planRepository;
        //    _healthRecordRepository = healthRecordRepository;
        //    _membersessionRepository = membersessionRepository;
        //}

        public bool createMembers(creatMemberViewModel createdMember)
        {
            try
            {
                if (IsEmailExist(createdMember.Email) || IsPhoneExist(createdMember.Phone)) return false;
                var member = new Member()
                {

                    name = createdMember.Name,
                    Email = createdMember.Email,
                    Phone = createdMember.Phone,
                    Gender = createdMember.Gender,
                    DateOfBirth = createdMember.DateOfBirth,
                    Adrress = new Adrress()
                    {
                        BuildingNumber = createdMember.BuildingNumber,
                        Street = createdMember.Street,
                        City = createdMember.City,

                    },
                    HealthRecord = new HealthRecord()
                    {
                        Height = createdMember.HealthViewModel.Height,
                        Weight = createdMember.HealthViewModel.Weight,
                        BloodType = createdMember.HealthViewModel.BloodType,
                        Note = createdMember.HealthViewModel.Note,

                    }
                };
                 _unitOfWork.GetRepository<Member>().Add(member);
                return _unitOfWork.saveChanges() > 0;
            }
            catch (Exception)
            {


               return false;
            }

        }

        public IEnumerable<member_view_model> GetAllMembers()
        {
            #region First way of Mapping

            ////  var Members = _memberRepository.GetAll()??[];
            //var Members = _memberRepository.GetAll();
            //if (Members is null || Members.Any()) return [];
            //var MemberViewModels = new List<member_view_model>();
            //foreach (var Member in Members)
            //{
            //    var memberViewModel = new member_view_model()
            //    {
            //        id = Member.id,
            //        Name = Member.name,
            //        Email = Member.Email,
            //        Phone = Member.Phone,
            //        gender = Member.Gender.ToString(),

            //    };
            //    MemberViewModels.Add(memberViewModel);

            //}
            //return MemberViewModels;
            #endregion


            var Members = _unitOfWork.GetRepository<Member>().GetAll()??[];
            if (Members is null || Members.Any()) return [];
            var MemberViewModels = Members.Select(X => new member_view_model
            {
                id=X.id,
                Name=X.name,
                Email=X.Email,
                Phone=X.Phone,
                photo=X.Photo,
                gender=X.Gender.ToString()

            });
            return MemberViewModels;





        }

        #region GetMemberDatails
        public member_view_model? GetMemberDatails(int memberid)
        {

            var member = _unitOfWork.GetRepository<Member>().GetById(memberid);
            if (member == null) return null;
            var viewmodel = new member_view_model()
            {

                Name = member.name,
                Email = member.Email,
                Phone = member.Phone,
                photo = member.Photo,
                gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Adrress.BuildingNumber}-{member.Adrress.Street}-{member.Adrress.City}",

            };

            var ActiveMemberShip = _unitOfWork.GetRepository<MemberShip>()
    .GetAll(x => x.memberId == memberid && x.Status == "Active")
    .FirstOrDefault();

            if (ActiveMemberShip is not null)
            {

                viewmodel.MemberShipStartDate = ActiveMemberShip.CreatedAT.ToShortDateString();
                viewmodel.MemberShipEndDate = ActiveMemberShip.EndDate.ToShortDateString();

                var Plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMemberShip.planId);
                viewmodel.PlanName = Plan?.Name;


            }
            return viewmodel;

        }

        #endregion


        #region GetMemberHealthRecordDetails
        public HealthViewModel? GetMemberHealthRecordDetails(int MemberId)
        {

            var MemberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(MemberId);
            if (MemberHealthRecord is null) return null;
            return new HealthViewModel()
            {

                BloodType = MemberHealthRecord.BloodType,
                Height = MemberHealthRecord.Height,
                Weight = MemberHealthRecord.Weight,
                Note = MemberHealthRecord.Note,
            };

        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
            var member= _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if(member is null) return null;
            return new MemberToUpdateViewModel()
            {

                Email = member.Email,
                Phone = member.Phone,
                Photo = member.Photo,
                Name = member.name,
                BuildingNumber = member.Adrress.BuildingNumber,
                City = member.Adrress.City,
                Street = member.Adrress.Street,


            };
        }

        public bool RemoveMember(int MemberId)
        {

            var MemberRepo = _unitOfWork.GetRepository<Member>();
            var MemberSessionRepo = _unitOfWork.GetRepository<MemberSession>();
            var MemberShipRepo = _unitOfWork.GetRepository<MemberShip>();
            var Member = MemberRepo.GetById(MemberId);
            if (Member is null) return false;
            var HasActiveMemberSessions = MemberSessionRepo.GetAll(X=>X.MemberId == MemberId &&X.Session.StartDate >DateTime.Now ).Any();
            if (HasActiveMemberSessions) return false;
            var membership = MemberShipRepo.GetAll(X => X.memberId == MemberId);
            try
            {
                if (membership.Any())
                {
                    foreach (var member in membership) { 
                    
                    MemberShipRepo.Delete(member);
                    }


                }
                 MemberRepo.Delete(Member) ;
                return _unitOfWork.saveChanges()>0 ;
            }
            catch (Exception)
            {

                return false;
            }
        }
        #endregion

        #region UbdateMemberDetails
        public bool UbdateMemberDetails(int id, MemberToUpdateViewModel Updatemember)
        {
            try
            {
                var memberRepo = _unitOfWork.GetRepository<Member>();

                if (IsEmailExist(Updatemember.Email) || IsPhoneExist(Updatemember.Phone)) return false;

                var member = memberRepo.GetById(id);
                if (member is null) return false;
                member.Email = Updatemember.Email;
                member.Phone = Updatemember.Phone;
                member.Adrress.BuildingNumber = Updatemember.BuildingNumber;
                member.Adrress.Street = Updatemember.Street;
                member.Adrress.City = Updatemember.City;
                member.UpdatedAT = DateTime.Now;
                 memberRepo.Update(member);
                return _unitOfWork.saveChanges() > 0;
            }
            catch (Exception)
            {

                return false;
            }

        }

        #endregion

        #region Helper Methods

        private bool IsEmailExist(string email)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(x => x.Email == email).Any();

        }
        private bool IsPhoneExist(string phone)
        {
            return  _unitOfWork.GetRepository<Member>().GetAll(x => x.Phone == phone).Any();

        }


        #endregion





    }

}
    