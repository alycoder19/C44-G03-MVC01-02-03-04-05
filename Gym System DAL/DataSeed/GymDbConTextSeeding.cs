using Gym_System_DAL.Data.ConText;
using Gym_System_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Gym_System_DAL.DataSeed
{
    public class GymDbConTextSeeding
    {

        public static bool SeedData(Gym_SystemDPCONTEX dbcontext)
        {

			try
			{
				var Hasplans = dbcontext.plans.Any();
				var HasCategoris = dbcontext.Categroy.Any();
				if (Hasplans && HasCategoris) return false;
				if (!Hasplans)
				{
					var Plans = LoadDataFromJsonFiles<Plan>("plans.json");
					if(Plans.Any())
						dbcontext.plans.AddRange(Plans);
					


                }
				if (!HasCategoris)
				{
                    var Categoris = LoadDataFromJsonFiles<Categroy>("categories.json");
                    if (Categoris.Any())
                        dbcontext.Categroy.AddRange(Categoris);


                }


				return dbcontext.SaveChanges()>0;

			}
			catch (Exception)
			{

				return false;
			}
        }
		private static List<T> LoadDataFromJsonFiles<T>(string FileName)
		{
			var FilePath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\Files",FileName);
			if(!File.Exists(FilePath))
				throw new FileNotFoundException();
			string Data=File.ReadAllText(FilePath);
			var Options = new JsonSerializerOptions()

			{
                PropertyNameCaseInsensitive = true,	

            };
			return JsonSerializer.Deserialize<List<T>>(Data, Options)?? new List<T>();

		}




    }
}
