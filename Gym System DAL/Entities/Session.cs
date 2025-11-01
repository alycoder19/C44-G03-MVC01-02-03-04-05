using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.Entities
{
    public class Session : BaseEntity
    {

        public string Description { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        #region 1:M RS Between SessionCategory



        public int Categroy { get; set; }
        public Categroy SessionCategroy { get; set; }
        public int Categroyid { get; set; }
        public int Traniner { get; set; }
        public Trainer SessionTrainer { get; set; }

        #endregion

        public ICollection<MemberShip> SessionMember { get; set; }
       // public int age { get; set; }





    }
}
