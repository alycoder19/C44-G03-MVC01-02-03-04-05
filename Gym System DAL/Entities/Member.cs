using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.Entities
{
    public class Member:GymUser
    {
        public string? Photo { get; set; }




        #region 1 to 1 RS Between Member HealthRecord

        public HealthRecord HealthRecord { get; set; }


        #endregion


        #region 1 to 1 RS Between Member plan

        public ICollection<MemberShip> MemberShips { get; set; }


        #endregion



        public ICollection<MemberSession> MemberSession { get; set; }
        public string Status { get; set; }
        public object EndDate { get; set; }
        public int PlanId { get; set; }
    }
}
