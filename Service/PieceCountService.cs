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
    public class PieceCountService
    {
        private readonly PieceCountRepo repo;
        private readonly CubePieceCountRepo cube_repo;

        public PieceCountService()
        {
            repo = new PieceCountRepo();
            cube_repo = new CubePieceCountRepo();
        }

        public List<PieceCountEmplTotals> GetPieceCountEmplTotals(string date)
        {
            return repo.GetPieceCountEmplTotals(date);
        }

        public List<PieceCountProdTotals> GetPieceCountProdTotals(string date)
        {
            return repo.GetPieceCountProdTotals(date);
        }

        public PiceCountGraphData RetrievePieceCount(string date1, string date2)
        {
            var chartObject = repo.GetGraphData(date1,date2);
            chartObject.GraphData_1.Select(x => new
            {
                QuarterHourStart = x.QuarterHourSeries.ToString("yyyy-MM-ddTHH:mm:ss"),
                x.Today
            }).ToList();
            chartObject.GraphData_2.Select(x => new
            {
                QuarterHourStart = x.QuarterHourSeries.ToString("yyyy-MM-ddTHH:mm:ss"),
                x.Today
            }).ToList();
            return chartObject;
        }

        public CubePieceCount RetrieveCubePieceCount(string date1)
        {
            var chartObject = cube_repo.GetCubePieceCount(date1);
            chartObject.GraphData_1.Select(x => new
            {
                TimeStart = x.GroupTimeStamp.ToString("yyyy-MM-ddTHH:mm:ss"),
                x.TotalPieceCount
            }).ToList();
            
            return chartObject;
        }
    }
}
