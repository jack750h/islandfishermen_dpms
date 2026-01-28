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
    public class LobsterPieceCountService
    {
        private readonly LobsterPieceCountRepo cube_repo;

        public LobsterPieceCountService()
        {
            cube_repo = new LobsterPieceCountRepo();
        }

        
        public List<LobsterPieceCount> RetrieveLobsterPieceCount(string date1)
        {
            var chartObject = cube_repo.GetLobsterGraphCount(date1);
            chartObject.Select(x => new
            {
                TimeStart = x.IntervalTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                x.ButcheringSum
            }).ToList();

            return chartObject;
        }

        public List<LobsterPieceCount> RetrieveLobsterPieceCountCumulative(string date1)
        {
            var chartObject = cube_repo.GetLobsterGraphCountCumulative(date1);
            chartObject.Select(x => new
            {
                TimeStart = x.IntervalTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                x.ButcheringSum
            }).ToList();

            return chartObject;
        }

        public List<LobsterStationPieceCount> GetLobsterStationCount(string date)
        {
            return cube_repo.GetLobsterStationCount(date);
        }

        public List<LobsterStationPieceCount> GetLobsterStationCount2(DateTime? startDate, DateTime? endDate)
        {
            return cube_repo.GetLobsterStationCount2(startDate, endDate);
        }
    }
}
