using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_System_BLL.views_model.PlanViewModel
{
    public class UpdatePlanViewModel
    {

        public string PlanName { get; set; } = null!;
        [Required (ErrorMessage ="Required!!!")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="You must Enter Description in Range 5:200 Chars !!!!")]

        public string Description { get; set; } = null!;
        [Required(ErrorMessage = "Required!!!")]
        [Range(1,365,ErrorMessage ="Dayes Must Be Greater Than 1 and Less Than 365!")]


        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Required!!!")]
        [Range(1, 10000, ErrorMessage = "Price Must Be Greater Than 1.")]

        public decimal Price { get; set; }

    }
}
