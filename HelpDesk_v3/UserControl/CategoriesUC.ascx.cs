using DevExpress.Web;
using HelpDesk.BL.Servises;
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;

namespace HelpDesk_v1.UserControl
{
    public partial class CategoriesUC : System.Web.UI.UserControl
    {
        private TicketService _ticketService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            _ticketService = new TicketService(context, contextGiza);
            if (!IsPostBack)
            {
                if (!UserIsAuthorized())
                {
                    Response.Redirect("~/AccessDenied.aspx");
                }
                CategoryList();
            }
            CategoryList();
        }


        private bool UserIsAuthorized()
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return false;
            }

            string username = HttpContext.Current.User.Identity.Name;

            if (Roles.IsUserInRole(username, "Administrators") || Roles.IsUserInRole(username, "IS"))
            {
                return true;
            }

            return false;
        }

        private void CategoryList()
        {
            var categories = _ticketService.GetCategory();

            LitCategory.DataSource = categories;
            LitCategory.ValueField = "CategoryId";
            LitCategory.TextField = "CategoryName";
            LitCategory.DataBind();
            LitCategory.Items.Insert(0, new ListEditItem("--Select Category--", 0));
        }

        protected void bSaveCategory_Click(object sender, EventArgs e)
        {
            try
            {
                var category = Category.Text;
                _ticketService.AddCategory(
                  category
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
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bSaveSubCategory_Click(object sender, EventArgs e)
        {
            try
            {
                int category = Convert.ToInt32(LitCategory.SelectedItem.Value);
                var supCategory = SubCategory.Text;
                _ticketService.AddSubCategory(
                supCategory,
                category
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
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }
    }
}