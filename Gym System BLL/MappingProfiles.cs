using AutoMapper;
using Gym_System_BLL.views_model.SessionViewModel;
using Gym_System_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_BLL
{
    public class MappingProfiles:Profile
    {


        public MappingProfiles() {
            //  CreateMap<Session, SessionViewModel>();

            CreateMap<Session, SessionViewModel>()
                .ForMember(des => des.CategoryName, Options => Options.MapFrom(src => src.SessionCategroy.CategroyName))
                .ForMember(des => des.TrainerName, Options => Options.MapFrom(src => src.SessionTrainer.name))
                .ForMember(des => des.AvailableSlot, Options => Options.Ignore());


                
               
        
        }




    }
}
