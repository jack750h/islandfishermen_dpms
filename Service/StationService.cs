using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class StationService
    {
        private readonly StationRepo repo;

        public StationService()
        {
            repo = new StationRepo();
        }

        public decimal GetCurrentTemp(int stationID)
        {
            return repo.GetCurrentTemp(stationID);
        }

        public List<Station> GetStations()
        {
            return repo.GetStations();
        }

        public List<Device> GetDeviceInfo()
        {
            return repo.GetDeviceInfo();
        }
        

        public List<Station> GetStationsForPlantMap()
        {
            return repo.GetStationsForPlantMap();
        }

        public Station GetStation(int stationID)
        {
            return repo.GetStation(stationID);
        }

        public bool EditStation(Station info)
        {
            return repo.EditStation(info);
        }

        public void EnableDisableStation(int stationID, bool value)
        {
            repo.EnableDisableStation(stationID, value);
        }

        public void EnableDisableAlert(int stationID, bool value)
        {
            repo.EnableDisableAlert(stationID, value);
        }

        public List<StationType> GetStationTypes()
        {
            return repo.GetStationTypes();
        }
    }
}
