using HelpDesk.Db;
using HelpDesk.Db.Membership;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace HelpDesk_v3
{
    public partial class NewUser : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


        }



        protected void btnCreateUser_Click(object sender, EventArgs e)
        {
            try
            {
                // تحقق إن اليوزر مش موجود
                if (Membership.GetUser(txtUsername.Text) != null)
                {
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    lblResult.Text = "❌ Username already exists.";
                    return;
                }

                MembershipCreateStatus status;

                Membership.CreateUser(
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    txtEmail.Text.Trim(),
                    txtQuestion.Text,
                    txtAnswer.Text,
                    true,   // IsApproved
                    out status
                );

                if (status == MembershipCreateStatus.Success)
                {
                    lblResult.ForeColor = System.Drawing.Color.Green;
                    lblResult.Text = "✅ User created successfully.";
                }
                else
                {
                    lblResult.ForeColor = System.Drawing.Color.Red;
                    lblResult.Text = "❌ Error: " + status.ToString();
                }
            }
            catch (Exception ex)
            {
                lblResult.ForeColor = System.Drawing.Color.Red;
                lblResult.Text = "❌ Unexpected error occurred.";
            }
        }
    }
}