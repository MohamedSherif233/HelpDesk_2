using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1
{
    public partial class TicketList_API : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDataAsync().GetAwaiter().GetResult();
               
            }
            BindDataAsync().GetAwaiter().GetResult();
          
        }

     

        private async Task BindDataAsync()
        {
            string apiUrl = "http://localhost:8050/API/Tickets/TicketsList";

            using (HttpClient httpClient = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await httpClient.GetAsync(apiUrl).ConfigureAwait(false);

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResult = await response.Content.ReadAsStringAsync();
                        var employees = JsonConvert.DeserializeObject<List<TicketType>>(jsonResult);
                        GridView.DataSource = employees;
                        GridView.DataBind();
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"API Request failed. Status: {response.StatusCode}");
                    }


                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                }
            }
        }

        private class TicketType
        {
            public Guid Ticket_Id { get; set; }
            public string Ticket_NO { get; set; }
            public string Createdby { get; set; }
            public string Approvedby { get; set; }
            public string Requestedby { get; set; }
            public string Modifyby { get; set; }
            public DateTime? CreatedOn { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? DueDate { get; set; }
            public DateTime? ModifyOn { get; set; }
            public DateTime? ApprovedOn { get; set; }
            public string CategoryName { get; set; }
            public string SubCategoryName { get; set; }
            public string BTxt { get; set; }
            public string DeptTxt { get; set; }
            public string ToDeptTxt { get; set; }
            public string PriorityTxt { get; set; }
            public string StateTxt { get; set; }
            public string Subject { get; set; }
            public List<string> AssignedUsers { get; set; }
            public string AssignedUsersDisplay
            {
                get
                {
                    return AssignedUsers != null ? string.Join(" & ", AssignedUsers) : "N/A";
                }
            }

        }
   


        



    }
}