using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.Entities
{
    public class MemberShip:BaseEntity
    {
        public int memberId { get; set; }
        public Member member { get; set; }
        public Plan plan { get; set; }
        public int planId { get; set; }
        public DateTime EndDate { get; set; }

        public string Status
        {

            get
            {

                if (EndDate <= DateTime.Now)
                    return "Expired !";
                else
                    return "Active";

            }


            }

    }
}
