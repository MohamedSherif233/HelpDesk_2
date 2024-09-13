using HelpDesk.BL.MembershipServises;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v2
{
    public partial class Users : System.Web.UI.Page
    {
        private MembershipServise _membershipServise;

        protected void Page_Load(object sender, EventArgs e)
        {
            _membershipServise = new MembershipServise(new HelpDesk.Db.Giza());
           // BindMainGridView();
        }

        //public void BindMainGridView()
        //{
        //    var data = _membershipServise.GetAllUsers();
        //    GridView.DataSource = data.ToList();
        //    GridView.DataBind();
        //}



        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            MembershipCreateStatus createStatus;
            MembershipUser user = Membership.CreateUser(txtUserName.Text, txtPwd.Text, txtEmail.Text, txtQuestion.Text, txtAnswer.Text, true, out createStatus);
            if (createStatus == MembershipCreateStatus.Success)
            {
                // Get the UserId of the newly created user
                Guid userId = (Guid)user.ProviderUserKey;

                // Update the Full Name in the database
                using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                {
                    var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserId == userId);
                    if (userProfile != null)
                    {
                       // userProfile.FullName = txtFullName.Text;
                        context.SaveChanges();
                    }
                }

                // Rest of your success code remains the same
            }

            switch (createStatus)
            {

                //This Case Occured whenver User Created Successfully in database  
                case MembershipCreateStatus.Success:
                    // Roles.AddUserToRole(txtUserName.Text, "Visitor");
                    lblResult.ForeColor = Color.Green;
                   // txtFullName.Text = string.Empty;
                    txtUserName.Text = string.Empty;
                    txtEmail.Text = string.Empty;
                    txtQuestion.Text = string.Empty;
                    txtAnswer.Text = string.Empty;
                    lblResult.Text = "The user account was successfully created";
                    Response.Redirect("~/Login.aspx");
                    break;
                // This Case Occured whenver we send duplicate UserName  
                case MembershipCreateStatus.DuplicateUserName:
                    lblResult.ForeColor = Color.Red;
                    lblResult.Text = "The user with the same UserName already exists!";
                    break;
                //This Case Occured whenver we give duplicate mail id  
                case MembershipCreateStatus.DuplicateEmail:
                    lblResult.ForeColor = Color.Red;
                    lblResult.Text = "The user with the same email address already exists!";
                    break;
                //This Case Occured whenver we send invalid mail format  
                case MembershipCreateStatus.InvalidEmail:
                    lblResult.ForeColor = Color.Red;
                    lblResult.Text = "The email address you provided is invalid.";
                    break;
                //This Case Occured whenver we send empty data or Invalid Data  
                case MembershipCreateStatus.InvalidAnswer:
                    lblResult.ForeColor = Color.Red;
                    lblResult.Text = "The security answer was invalid.";
                    break;
                // This Case Occured whenver we supplied weak password  
                case MembershipCreateStatus.InvalidPassword:
                    lblResult.ForeColor = Color.Red;
                    lblResult.Text = "The password you provided is invalid. It must be 7 characters long and have at least 1 special character.";
                    break;
                default:
                    lblResult.ForeColor = Color.Red;
                    lblResult.Text = "There was an unknown error; the user account was NOT created.";
                    break;
            }
        }

        protected void CreateNewUser_Click(object sender, EventArgs e)
        {
            PopupControl.ShowOnPageLoad = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Users.aspx");
        }
    }
}