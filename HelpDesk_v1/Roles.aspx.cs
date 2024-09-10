using HelpDesk.BL.MembershipServises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1
{
    public partial class Rloes : System.Web.UI.Page
    {
        private MembershipServise _membershipServise;

        protected void Page_Load(object sender, EventArgs e)
        {
            _membershipServise = new MembershipServise(new HelpDesk.Db.Giza());
            ApplicationsList();
            BindMainGridView();
        }

        public void BindMainGridView()
        {
            var data = _membershipServise.GetAllRoles();
            GridView.DataSource = data.ToList();
            GridView.DataBind();
        }

        private void ApplicationsList()
        {
            Application.DataSource = _membershipServise.GetApplications();
            Application.TextField = "ApplicationName";
            Application.ValueField = "ApplicationId";
            Application.DataBind();
        }


        protected void bCreate_Click(object sender, EventArgs e)
        {
            Guid newID = _membershipServise.CreateRole(
                new Guid(Application.SelectedItem.Value.ToString()),
                RoleName.Text,
                LoweredRoleName.Text,
                Description.Text
            );
            Response.Redirect("Roles.aspx");
        }

        protected void CreateNewRole_Click(object sender, EventArgs e)
        {
            PopupControl.ShowOnPageLoad = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Roles.aspx");
        }
    }
}