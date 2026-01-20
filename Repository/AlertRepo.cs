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
    public class AlertRepo
    {
        private readonly DataAccess db;

        public AlertRepo()
        {
            db = new DataAccess();
        }

        public List<AlertContact> GetAlertContacts()
        {
            List<AlertContact> info = new List<AlertContact>();

            DataTable dt = db.GetData("spGetContacts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateAlertContactObj(row));
            }

            return info;
        }

        public List<AlertContact> GetAlertContactsForGroup(int groupID)
        {
            List<AlertContact> info = new List<AlertContact>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@GroupID", SqlDbType.Int, 0, groupID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetContactsForGroup", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateAlertContactObj(row));
            }

            if (info.Count() == 0)
                info.Add(new AlertContact() { ContactID = -1, ContactName = "No Results." });

            return info;
        }

        public AlertContact GetAlertContact(int contactID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ContactID", SqlDbType.Int, 0, contactID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetContact", parms);

            return PopulateAlertContactObj(dt.Rows[0]);
        }

        public bool CreateAlertContact(AlertContact info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ContactName", SqlDbType.VarChar, 100, info.ContactName, ParameterDirection.Input),
                new ParmStruct("@ContactNumber", SqlDbType.VarChar, 12, info.ContactNumber, ParameterDirection.Input),
                new ParmStruct("@ContactEmail", SqlDbType.VarChar, 50, info.ContactEmail, ParameterDirection.Input)
            };

            return db.SendData("spCreateContact", parms) > 0;
        }

        public bool EditAlertContact(AlertContact info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ContactID", SqlDbType.Int, 0, info.ContactID, ParameterDirection.Input),
                new ParmStruct("@ContactName", SqlDbType.VarChar, 100, info.ContactName, ParameterDirection.Input),
                new ParmStruct("@ContactNumber", SqlDbType.VarChar, 12, info.ContactNumber, ParameterDirection.Input),
                new ParmStruct("@ContactEmail", SqlDbType.VarChar, 50, info.ContactEmail, ParameterDirection.Input)
            };

            return db.SendData("spEditContact", parms) > 0;
        }

        public bool DeleteAlertContact(int contactID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ContactID", SqlDbType.Int, 0, contactID, ParameterDirection.Input)
            };

            return db.SendData("spDeleteContact", parms) > 0;
        }

        private static AlertContact PopulateAlertContactObj(DataRow row)
        {
            return new AlertContact
            {
                ContactID = Convert.ToInt32(row["ContactID"]),
                ContactName = row["ContactName"].ToString(),
                ContactNumber = row["ContactNumber"].ToString(),
                ContactEmail = row["ContactEmail"].ToString()
            };
        }

        public List<Group> GetGroups()
        {
            List<Group> info = new List<Group>();

            DataTable dt = db.GetData("spGetGroups");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateGroupObj(row));
            }

            return info;
        }

        public Group GetGroup(int groupID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@GroupID", SqlDbType.Int, 0, groupID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetGroup", parms);

            return PopulateGroupObj(dt.Rows[0]);
        }

        public bool CreateGroup(Group info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@GroupName", SqlDbType.VarChar, 50, info.GroupName, ParameterDirection.Input)
            };

            return db.SendData("spCreateGroup", parms) > 0;
        }

        public bool EditGroup(Group info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@GroupID", SqlDbType.Int, 0, info.GroupID, ParameterDirection.Input),
                new ParmStruct("@GroupName", SqlDbType.VarChar, 50, info.GroupName, ParameterDirection.Input)
            };

            return db.SendData("spEditGroup", parms) > 0;
        }

        public bool EnableDisableGroup(int groupID, bool value)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@GroupID", SqlDbType.Int, 0, groupID, ParameterDirection.Input),
                new ParmStruct("@Value", SqlDbType.Bit, 0, value, ParameterDirection.Input)
            };

            return db.SendData("spEnableDisableGroup", parms) > 0;
        }

        private static Group PopulateGroupObj(DataRow row)
        {
            return new Group
            {
                GroupID = Convert.ToInt32(row["GroupID"]),
                GroupName = row["GroupName"].ToString(),
                Enabled = Convert.ToBoolean(row["Enabled"])
            };
        }

        public List<GroupMember> GetGroupMembers(int groupID)
        {
            List<GroupMember> info = new List<GroupMember>();

            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@GroupID", SqlDbType.Int, 0, groupID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetGroupMembers", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateGroupMemberObj(row));
            }

            return info;
        }

        public bool AddGroupMember(GroupMember info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@GroupID", SqlDbType.Int, 0, info.GroupID, ParameterDirection.Input),
                new ParmStruct("@ContactID", SqlDbType.VarChar, 50, info.ContactID, ParameterDirection.Input)
            };

            return db.SendData("spAddGroupMember", parms) > 0;
        }

        public bool RemoveGroupMember(int memberID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@MemberID", SqlDbType.Int, 0, memberID, ParameterDirection.Input)
            };

            return db.SendData("spRemoveGroupMember", parms) > 0;
        }

        private static GroupMember PopulateGroupMemberObj(DataRow row)
        {
            return new GroupMember
            {
                MemberID = Convert.ToInt32(row["MemberID"]),
                GroupID = Convert.ToInt32(row["GroupID"]),
                ContactID = Convert.ToInt32(row["ContactID"]),
                ContactName = row["ContactName"].ToString()
            };
        }
    }
}
