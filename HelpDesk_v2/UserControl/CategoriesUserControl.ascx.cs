using DevExpress.Web;
using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class CategoriesUserControl : System.Web.UI.UserControl
    {
        private TicketService _ticketService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            // Pass both instances to the TicketService constructor
            _ticketService = new TicketService(context, contextGiza);

            CategoryList();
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
                        }}).then(function() {{
                            window.location.href = 'Categories.aspx';
                        }});
                    </script>
                ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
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
                        }}).then(function() {{
                            window.location.href = 'Categories.aspx';
                        }});
                    </script>
                ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }



    }
}