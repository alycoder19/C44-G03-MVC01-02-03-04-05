using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_DAL.Entities
{
    public class Categroy:BaseEntity
    {
        public string CategroyName { get; set; } = null!;



        #region 1:M RS Between SessionCategory

        public ICollection<Session> Session { get; set; }


        #endregion

    }
}
