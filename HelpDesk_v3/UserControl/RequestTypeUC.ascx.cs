using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class RequestTypeUC : System.Web.UI.UserControl
    {
        private RequestService _requestService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            _requestService = new RequestService(context, contextGiza);

            BindMainGridView();

            if (!IsPostBack)
            {
                BindMainGridView();

            }
        }

        private Guid GetLoggedInUserId()
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                string username = HttpContext.Current.User.Identity.Name;
                Guid userId = GetUserIdByUsername(username);
                return userId;
            }
            else
            {
                return Guid.Empty;
            }
        }

        private Guid GetUserIdByUsername(string username)
        {
            using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                return userProfile?.UserId ?? Guid.Empty;
            }
        }
        public void BindMainGridView()
        {
            var data = _requestService.GetRequestTypeList();
            GridView.DataSource = data.ToList();
            GridView.DataBind();
        }


        protected void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();

                var requesttype = RequestTypeTxt.Text;
                var description = DescriptionTxt.Text;
                _requestService.AddRequestType(
                  requesttype,
                  description,
                  loggedInUserId

               );
                string script = $@"
                    <script>
                        Swal.fire({{
                            title: 'Success!',
                            text: 'Data Was Saved Successfully.',
                            icon: 'success',
                            showConfirmButton: true,
                            timer: 2000
                        }})
                    </script>
                ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
                BindMainGridView();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void GridView_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            try
            {
                int RequestTypeId = (int)e.Keys[0];

                string RequestTypeName = e.NewValues["RequestTypeName"] != null ? e.NewValues["RequestTypeName"].ToString() : string.Empty;
                string Description = e.NewValues["Description"] != null ? e.NewValues["Description"].ToString() : string.Empty;
                bool IsActive = e.NewValues["IsActive"] != null && (bool)e.NewValues["IsActive"];

                _requestService.EditRequestType(RequestTypeId, RequestTypeName, Description, IsActive);

                e.Cancel = true;  
                GridView.CancelEdit();
                BindMainGridView(); 
            }
            catch (Exception ex)
            {
                Response.Write("An error occurred: " + ex.Message);
            }
        }

    }
}