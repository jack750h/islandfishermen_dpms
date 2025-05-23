using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class TemperatureService
    {
        private readonly TemperatureRepo repo;

        public TemperatureService()
        {
            repo = new TemperatureRepo();
        }

        public List<Temperature> GetTemperatures(string startDate, string endDate)
        {
            return repo.GetTemperatures(startDate, endDate);
        }

        public List<GaugeTemperatures> GetStationTemperatures()
        {
            return repo.GetStationTemperatures();
        }

        public List<Temperature> GetTemperatureByPort(string date, int port)
        {
            return repo.GetTemperatureByPort(date, port);
        }
    }
}
