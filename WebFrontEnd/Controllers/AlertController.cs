using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using Group = Model.Group;

namespace WebFrontEnd.Controllers
{
    public class AlertController : Controller
    {
        private readonly AlertService service = new AlertService();

        public ActionResult ListContacts()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetAlertContacts());
        }

        public ActionResult EditContact(int contactID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetAlertContact(contactID));
        }

        [HttpPost]
        public ActionResult EditContact(AlertContact info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.ContactName) || string.IsNullOrWhiteSpace(info.ContactName) || info.ContactName.Length > 100)
            {
                ViewBag.Msg = "Contact Name is required and cannot be more than 100 characters.";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.ContactNumber) || string.IsNullOrWhiteSpace(info.ContactNumber) || info.ContactNumber.Length > 12)
            {
                ViewBag.Msg = "Contact Phone Number is required and cannnot be more than 12 characters";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.ContactEmail) || string.IsNullOrWhiteSpace(info.ContactEmail) || info.ContactEmail.Length > 50)
            {
                ViewBag.Msg = "Contact Email is required and cannot be more than 50 characters.";
                return View(info);
            }
            Regex rx = new Regex(@"^\+[0-9]{11}$");
            if (!rx.IsMatch(info.ContactNumber))
            {
                ViewBag.Msg = "Contact Phone Number must be in the format of +12223334444";
                return View(info);
            }
            if (!service.EditAlertContact(info))
            {
                ViewBag.Msg = "There was a problem editing that contact, please try again or contact your system administrator!";
                return View(info);
            }

            return RedirectToAction("ListContacts");
        }

        public ActionResult CreateContact()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(new AlertContact());
        }

        [HttpPost]
        public ActionResult CreateContact(AlertContact info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.ContactName) || string.IsNullOrWhiteSpace(info.ContactName) || info.ContactName.Length > 100)
            {
                ViewBag.Msg = "Contact Name is required and cannot be more than 100 characters.";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.ContactNumber) || string.IsNullOrWhiteSpace(info.ContactNumber) || info.ContactNumber.Length > 12)
            {
                ViewBag.Msg = "Contact Phone Number is required and cannnot be more than 12 characters";
                return View(info);
            }
            Regex rx = new Regex(@"^\+[0-9]{11}$");
            if (!rx.IsMatch(info.ContactNumber))
            {
                ViewBag.Msg = "Contact Phone Number must be in the format of +12223334444";
                return View(info);
            }
            if (!service.CreateAlertContact(info))
            {
                ViewBag.Msg = "There was a problem creating that contact, please try again or contact your system administrator!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.ContactEmail) || string.IsNullOrWhiteSpace(info.ContactEmail) || info.ContactEmail.Length > 50)
            {
                ViewBag.Msg = "Contact Email is required and cannot be more than 50 characters.";
                return View(info);
            }

            return RedirectToAction("ListContacts");
        }

        public ActionResult DeleteContact(int contactID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.DeleteAlertContact(contactID);

            return RedirectToAction("ListContacts");

        }

        public ActionResult ListGroups()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetGroups());
        }

        public ActionResult CreateGroup()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(new Group());
        }

        [HttpPost]
        public ActionResult CreateGroup(Group info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.GroupName) || string.IsNullOrWhiteSpace(info.GroupName) || info.GroupName.Length > 50)
            {
                ViewBag.Msg = "Group Name is required and cannot be more than 50 characters.";
                return View(info);
            }
            if (!service.CreateGroup(info))
            {
                ViewBag.Msg = "There was a problem creating that group, please try again or contact your system administrator!";
                return View(info);
            }

            return RedirectToAction("ListGroups");
        }

        public ActionResult EditGroup(int groupID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetGroup(groupID));
        }

        [HttpPost]
        public ActionResult EditGroup(Group info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.GroupName) || string.IsNullOrWhiteSpace(info.GroupName) || info.GroupName.Length > 50)
            {
                ViewBag.Msg = "Group Name is required and cannot be more than 50 characters.";
                return View(info);
            }
            if (!service.EditGroup(info))
            {
                ViewBag.Msg = "There was a problem creating that group, please try again or contact your system administrator!";
                return View(info);
            }

            return RedirectToAction("ListGroups");
        }

        public ActionResult EnableDisableGroup(int groupID, bool value)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.EnableDisableGroup(groupID, value);

            return RedirectToAction("ListGroups");
        }

        public ActionResult GroupDetails(int groupID, string groupName)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.GroupID = groupID;
            ViewBag.GroupName = groupName;

            return View(service.GetGroupMembers(groupID));
        }

        public ActionResult AddGroupMember(int groupID, string groupName)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.AlertContacts = service.GetAlertContactsForGroup(groupID);
            ViewBag.GroupID = groupID;
            ViewBag.GroupName = groupName;

            return View(new GroupMember() { GroupID = groupID });
        }

        [HttpPost]
        public ActionResult AddGroupMember(GroupMember info, string groupName)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.AlertContacts = service.GetAlertContactsForGroup(info.GroupID);
            ViewBag.GroupID = info.GroupID;
            ViewBag.GroupName = groupName;

            if (info.ContactID == -1)
            {
                ViewBag.Msg = "You cannot add nobody as a member to this group!";
                return View(info);
            }

            service.AddGroupMember(info);

            return RedirectToAction("GroupDetails", new { groupID = info.GroupID, groupName });
        }

        public ActionResult RemoveGroupMember(int memberID, int groupID, string groupName)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.RemoveGroupMember(memberID);

            return RedirectToAction("GroupDetails", new { groupID, groupName });
        }
    }
}