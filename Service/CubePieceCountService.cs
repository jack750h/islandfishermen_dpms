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

        public List<CubePieceCountSummary> GetCubePieceCountSummary(string date1)
        {
            var data = cube_repo.GetCubePieceCountSummary(date1);
            return data;
        }

        public List<CubeStations> GetCubeCountPerStation(string date1)
        {
            return cube_repo.GetCubeCountPerStation(date1);
        }

        public List<CubeStations2> GetCubeCountPerStation2(DateTime? startDate, DateTime? endDate)
        {
            return cube_repo.GetCubeCountPerStation2(startDate, endDate);
        }

        public (List<CubePieceCountSummary>, List<CubePieceCountSummary>, List<CubePieceCountSummary>) RetrieveCubePieceCountSummary(string date1)
        {
            var cubeData = cube_repo.GetCubePieceCountSummary(date1);
            var totalPieces = cubeData;
            var averagePieces = cubeData;
            totalPieces.Select(x => new
            {
                TimeStart = x.GroupTimeStamp.ToString("yyyy-MM-ddTHH:mm:ss"),
                x.TotalPieceCount

            }).ToList();

            averagePieces.Select(x => new
            {
                TimeStart = x.GroupTimeStamp.ToString("yyyy-MM-ddTHH:mm:ss"),
                x.AveragePieceCount

            }).ToList();

            return (cubeData, totalPieces, averagePieces);
        }
        
    }
}
