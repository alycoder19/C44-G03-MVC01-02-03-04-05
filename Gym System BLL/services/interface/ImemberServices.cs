using Gym_System_BLL.views_model;
using Gym_System_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_BLL.services. Interface
{
   public interface ImemberServices
    {
      internal  IEnumerable<member_view_model> GetAllMembers();


        bool createMembers(creatMemberViewModel createdMember);



        member_view_model? GetMemberDatails(int memberid);



        HealthViewModel? GetMemberHealthRecordDetails(int MemberId);

        //Apply Update
        MemberToUpdateViewModel? GetMemberToUpdate(int MemberId);

        bool UbdateMemberDetails(int id,MemberToUpdateViewModel Updatemember);

        //Remove

        bool RemoveMember(int MemberId);








    }
}
