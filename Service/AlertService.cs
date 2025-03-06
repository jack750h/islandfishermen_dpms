using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AlertService
    {
        private readonly AlertRepo repo;

        public AlertService()
        {
            repo = new AlertRepo();
        }

        public List<AlertContact> GetAlertContacts()
        {
            return repo.GetAlertContacts();
        }

        public List<AlertContact> GetAlertContactsForGroup(int groupID)
        {
            return repo.GetAlertContactsForGroup(groupID);
        }

        public AlertContact GetAlertContact(int contactID)
        {
            return repo.GetAlertContact(contactID);
        }

        public bool CreateAlertContact(AlertContact info)
        {
            return repo.CreateAlertContact(info);
        }

        public bool EditAlertContact(AlertContact info)
        {
            return repo.EditAlertContact(info);
        }

        public bool DeleteAlertContact(int contactID)
        {
            return repo.DeleteAlertContact(contactID);
        }

        public List<Group> GetGroups()
        {
            return repo.GetGroups();
        }

        public Group GetGroup(int groupID)
        {
            return repo.GetGroup(groupID);
        }

        public bool CreateGroup(Group info)
        {
            return repo.CreateGroup(info);
        }

        public bool EditGroup(Group info)
        {
            return repo.EditGroup(info);
        }

        public bool EnableDisableGroup(int groupID, bool value)
        {
            return repo.EnableDisableGroup(groupID, value);
        }

        public List<GroupMember> GetGroupMembers(int groupID)
        {
            return repo.GetGroupMembers(groupID);
        }

        public bool AddGroupMember(GroupMember info)
        {
            return repo.AddGroupMember(info);
        }

        public bool RemoveGroupMember(int memberID)
        {
            return repo.RemoveGroupMember(memberID);
        }
    }
}
