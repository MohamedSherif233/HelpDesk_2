using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class KPIsListUC : System.Web.UI.UserControl
    {
        private KPIsService _kpisService;

        protected void Page_Load(object sender, EventArgs e)
        {

            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();


            _kpisService = new KPIsService(context, contextGiza);

            BindMainGridView();

            if (!IsPostBack)
            {
                BindMainGridView();

            }

        }



        public void BindMainGridView()
        {
            var data = _kpisService.GetKPIsWithDetails();
            GridKPIsDetails.DataSource = data.ToList();
            GridKPIsDetails.DataBind();
        }





        protected void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                string kpiName = KPITxt.Text;
                string target = TargetTxt.Text; 
                int weight = int.Parse(WeightTxt.Text);

                _kpisService.AddKPI(kpiName, target, weight);

                string script = $@"
        <script>
            Swal.fire({{
                title: 'Success!',
                text: 'Data Was Saved Successfully.',
                icon: 'success',
                showConfirmButton: true,
                timer: 2000
            }})
        </script>";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
            }
            catch (Exception ex)
            {
                Response.Write("An error occurred: " + ex.Message);
            }
        }


        protected void bNew_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsolutePath);
        }

    }
}