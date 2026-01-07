using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class ScaleWeightService
    {
        private readonly ScaleWeightRepo repo;

        public ScaleWeightService()
        {
            repo = new ScaleWeightRepo();
            
        }

        public List<ScaleWeightGraphData> GetScaleWeightGraphData(string date)
        {
            return repo.GetScaleWeightListGraph(date);
        }

        public List<ScaleWeightBonus> GetScaleWeightBonus(string date)
        {
            return repo.GetScaleWeightBonusList(date);
        }

        public ScaleWeightSummary GetScaleWeightSummary(string date)
        {
            return repo.GetScaleWeightSummary(date);
        }

        public ScaleWeightSummary GetScaleWeightSummary2(DateTime? startDate, DateTime? endDate)
        {
            return repo.GetScaleWeightSummary2(startDate, endDate);
        }
        public List<ScaleWeightHourlyData> GetScaleWeightListData()
        {
            return repo.hourly_summaries;
        }

        
        public List<ScaleWeightByEmpl> GetScaleWeightDataByEmpl(string date)
        {
            return repo.GetScaleWeightDataByEmpl(date);
        }

        public List<ScaleWeightByEmpl> GetScaleWeightDataByEmpl2(DateTime? startDate, DateTime? endDate)
        {
            return repo.GetScaleWeightDataByEmpl2(startDate, endDate);
        }

    }
}
