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
    public class CubePieceCountService
    {
        private readonly CubePieceCountRepo cube_repo;

        public CubePieceCountService()
        {
            cube_repo = new CubePieceCountRepo();
        }

        public List<CubeGraphData> GetPieceCountStationTotals(string date)
        {
            return cube_repo.GetCubeListPieceCount(date);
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
