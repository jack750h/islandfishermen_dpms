using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class AlertContact
    {
        [Display(Name = "Alert Contact")]
        public int ContactID { get; set; }

        [Display(Name = "Alert Contact Name")]
        public string ContactName { get; set; }

        [Display(Name = "Contact Number (+12223334444)")]
        public string ContactNumber { get; set; }

        [Display(Name = "Contact Email")]
        public string ContactEmail { get; set; }
    }

    public class Group
    {
        [Display(Name = "Group")]
        public int GroupID { get; set; }

        [Display(Name = "Group Name")]
        public string GroupName { get; set; }

        [Display(Name = "Enabled?")]
        public bool Enabled { get; set; }
    }

    public class GroupMember
    {
        [Display(Name = "Member")]
        public int MemberID { get; set; }

        [Display(Name = "Group")]
        public int GroupID { get; set; }

        [Display(Name = "Contact")]
        public int ContactID { get; set; }

        [Display(Name = "Contact Name")]
        public string ContactName { get; set; }
    }
}
