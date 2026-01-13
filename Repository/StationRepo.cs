using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class StationRepo
    {
        private readonly DataAccess db;

        public StationRepo()
        {
            db = new DataAccess();
        }

        public decimal GetCurrentTemp(int stationID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@StationID", SqlDbType.Int, 0, stationID, ParameterDirection.Input)
            };

            return Convert.ToDecimal(db.GetValue("spGetCurrentTemp", parms));
        }

        public List<Station> GetStations()
        {
            List<Station> info = new List<Station>();

            DataTable dt = db.GetData("spGetStations");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateStationObj(row));
            }

            return info;
        }
        
        public List<Device> GetDeviceInfo()
        {
            List<Device> info = new List<Device>();

            DataTable dt = db.GetData("spGetEnabledDeviceInfo");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateDeviceObj(row));
            }

            return info;
        }

        public List<Station> GetStationsForPlantMap()
        {
            List<Station> info = new List<Station>();

            DataTable dt = db.GetData("spGetPlantMapStations");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateStationPlantMapObj(row));
            }

            return info;
        }

        public Station GetStation(int stationID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StationID", SqlDbType.Int, 0, stationID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetStation", parms);

            return PopulateStationObj(dt.Rows[0]);
        }

        public bool EditStation(Station info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StationID", SqlDbType.Int, 0, info.StationID, ParameterDirection.Input),
                new ParmStruct("@FrenchName", SqlDbType.VarChar, 0, info.FrenchName, ParameterDirection.Input),
                new ParmStruct("@EnglishName", SqlDbType.VarChar, 0, info.EnglishName, ParameterDirection.Input),
                new ParmStruct("@StationType", SqlDbType.Int, 0, info.StationType, ParameterDirection.Input),
                new ParmStruct("@OptimalHigh", SqlDbType.Decimal, 0, info.OptimalHigh, ParameterDirection.Input),
                new ParmStruct("@OptimalLow", SqlDbType.Decimal, 0, info.OptimalLow, ParameterDirection.Input),
                new ParmStruct("@WarningHigh", SqlDbType.Decimal, 0, info.WarningHigh, ParameterDirection.Input),
                new ParmStruct("@WarningLow", SqlDbType.Decimal, 0, info.WarningLow, ParameterDirection.Input),
                new ParmStruct("@TimeBeforeAlarm", SqlDbType.Int, 0, info.TimeBeforeAlarm, ParameterDirection.Input),
                new ParmStruct("@TimeBetweenAlarm", SqlDbType.Int, 0, info.TimeBetweenAlarm, ParameterDirection.Input),
                new ParmStruct("@LowerRedGroup", SqlDbType.Int, 0, info.LowerRedGroup, ParameterDirection.Input),
                new ParmStruct("@LowerYellowGroup", SqlDbType.Int, 0, info.LowerYellowGroup, ParameterDirection.Input),
                new ParmStruct("@UpperYellowGroup", SqlDbType.Int, 0, info.UpperYellowGroup, ParameterDirection.Input),
                new ParmStruct("@UpperRedGroup", SqlDbType.Int, 0, info.UpperRedGroup, ParameterDirection.Input),
                new ParmStruct("@AutoReEnableAlerts", SqlDbType.Bit, 0, info.AutoReEnableAlerts, ParameterDirection.Input),
                new ParmStruct("@AllowSilence", SqlDbType.Bit, 0, info.AllowSilence, ParameterDirection.Input)
            };

            return db.SendData("spEditStation", parms) > 0;
        }

        public void EnableDisableStation(int stationID, bool value)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StationID", SqlDbType.Int, 0, stationID, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Bit, 0, value, ParameterDirection.Input)
            };

            db.SendData("spEnableDisableStation", parms);
        }

        public void EnableDisableAlert(int stationID, bool value)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StationID", SqlDbType.Int, 0, stationID, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Bit, 0, value, ParameterDirection.Input)
            };

            db.SendData("spEnableDisableAlert", parms);
        }

        public List<StationType> GetStationTypes()
        {
            List<StationType> info = new List<StationType>();

            DataTable dt = db.GetData("spGetStationTypes");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateStationTypeObj(row));
            }

            return info;
        }

        private static StationType PopulateStationTypeObj(DataRow row)
        {
            return new StationType
            {
                StationTypeID = Convert.ToInt32(row["StationTypeID"]),
                StationTypeName = row["StationTypeName"].ToString()
            };
        }

        private static Station PopulateStationObj(DataRow row)
        {
            Station info = new Station
            {
                StationID = Convert.ToInt32(row["StationID"]),
                FrenchName = row["FrenchName"].ToString(),
                EnglishName = row["EnglishName"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"]),
                StationType = Convert.ToInt32(row["StationType"]),
                StationTypeName = row["StationTypeName"].ToString(),
                OptimalHigh = Convert.ToDecimal(row["OptimalHigh"]),
                OptimalLow = Convert.ToDecimal(row["OptimalLow"]),
                WarningHigh = Convert.ToDecimal(row["WarningHigh"]),
                WarningLow = Convert.ToDecimal(row["WarningLow"]),
                CameraLink = row["CameraLink"].ToString(),
                Points = row["Points"].ToString(),
                IPAddress = row["IPAddress"].ToString(),
                TimeBeforeAlarm = Convert.ToInt32(row["TimeBeforeAlarm"]),
                TimeBetweenAlarm = Convert.ToInt32(row["TimeBetweenAlarm"]),
                LowerRedGroup = Convert.ToInt32(row["LowerRedGroup"]),
                LowerYellowGroup = Convert.ToInt32(row["LowerYellowGroup"]),
                UpperYellowGroup = Convert.ToInt32(row["UpperYellowGroup"]),
                UpperRedGroup = Convert.ToInt32(row["UpperRedGroup"]),
                LowerRedGroupName = row["LowerRedGroupName"].ToString(),
                LowerYellowGroupName = row["LowerYellowGroupName"].ToString(),
                UpperYellowGroupName = row["UpperYellowGroupName"].ToString(),
                UpperRedGroupName = row["UpperRedGroupName"].ToString(),
                SilenceAlert = Convert.ToBoolean(row["SilenceAlert"]),
                AutoReEnableAlerts = Convert.ToBoolean(row["AutoReEnableAlerts"]),
                AllowSilence = Convert.ToBoolean(row["AllowSilence"])
            };

            return info;
        }

        private static Device PopulateDeviceObj(DataRow row)
        {
            Device info = new Device
            {
                IPAddress = row["IPAddress"].ToString(),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                DeviceName = row["DeviceName"].ToString(),
                DeviceType = row["DeviceType"].ToString(),
                FunctionNo = row["FunctionNo"].ToString(),
                FunctionName = row["FunctionName"].ToString(),
                Date_LastNoData = Convert.ToDateTime(row["Date_LastNoData"]),
                Date_LastData = Convert.ToDateTime(row["Date_LastData"]),
                DeviceTypeINT = Convert.ToInt32(row["DeviceTypeINT"]),
                Online = row["Online"].ToString()
            };

            return info;
        }

        private static Station PopulateStationPlantMapObj(DataRow row)
        {
            Station info = new Station
            {
                StationID = Convert.ToInt32(row["StationID"]),
                FrenchName = row["FrenchName"].ToString(),
                EnglishName = row["EnglishName"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"]),
                StationType = Convert.ToInt32(row["StationType"]),
                StationTypeName = row["StationTypeName"].ToString(),
                OptimalHigh = Convert.ToDecimal(row["OptimalHigh"]),
                OptimalLow = Convert.ToDecimal(row["OptimalLow"]),
                WarningHigh = Convert.ToDecimal(row["WarningHigh"]),
                WarningLow = Convert.ToDecimal(row["WarningLow"]),
                Temp = Convert.ToDecimal(row["Temp"]),
                BeltHertz = Convert.ToDecimal(row["BeltHertz"]),
                CameraLink = row["CameraLink"].ToString(),
                Points = row["Points"].ToString(),
                SilenceAlert = Convert.ToBoolean(row["SilenceAlert"])
            };

            return info;
        }
    }
}
