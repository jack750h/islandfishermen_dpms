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
    public class CheckWeightService
    {
        private readonly CheckWeightRepo repo;

        public CheckWeightService()
        {
            repo = new CheckWeightRepo();

        }

        public List<CheckWeight> GetCheckWeightGraphData(string date)
        {
            return repo.GetCheckWeightGraphData(date);
        }
    }
}
