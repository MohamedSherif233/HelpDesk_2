using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1
{
    public partial class test : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void ButtonConvertSingle_Click(object sender, EventArgs e)
        {
            // الحصول على قيمة Ticket_Id من المدخل
            string ticketIdInput = TextBoxTicketId.Text.Trim();

            // تحقق من أن Ticket_Id ليس فارغًا
            if (string.IsNullOrEmpty(ticketIdInput))
            {
                // عرض رسالة خطأ أو التعامل مع الخطأ هنا
                return;
            }

            // إنشاء الاتصال بقاعدة البيانات
            string connectionString = ConfigurationManager.ConnectionStrings["Giza"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // استعلام لجلب السجل الذي يحمل Ticket_Id المدخل
                string selectQuery = "SELECT Description FROM Tickets WHERE Ticket_Id = @Ticket_Id";
                SqlCommand selectCommand = new SqlCommand(selectQuery, connection);

                selectCommand.Parameters.AddWithValue("@Ticket_Id", Guid.Parse(ticketIdInput));

                string htmlContent = selectCommand.ExecuteScalar()?.ToString();

                if (htmlContent != null)
                {
                    // تحويل الـ HTML إلى نص عادي مع الحفاظ على الأسطر الأصلية
                    string plainTextContent = System.Text.RegularExpressions.Regex.Replace(htmlContent, "<.*?>", string.Empty);

                    // إزالة المسافات الزائدة أو التنسيق غير المرغوب فيه من كل سطر
                    plainTextContent = System.Web.HttpUtility.HtmlDecode(plainTextContent).Trim();

                    // إزالة العلامات < و > من النص
                    plainTextContent = plainTextContent.Replace("<", "").Replace(">", "");

                    // تحديث السجل في الجدول باستخدام العمود الصحيح Ticket_Id
                    string updateQuery = "UPDATE Tickets SET DescriptionText = @DescriptionText WHERE Ticket_Id = @Ticket_Id";
                    SqlCommand updateCommand = new SqlCommand(updateQuery, connection);

                    updateCommand.Parameters.AddWithValue("@DescriptionText", plainTextContent);
                    updateCommand.Parameters.AddWithValue("@Ticket_Id", Guid.Parse(ticketIdInput));

                    updateCommand.ExecuteNonQuery();
                }
                else
                {
                    // عرض رسالة إذا لم يتم العثور على السجل
                }
            }
        }

        protected void ButtonConvertAll_Click(object sender, EventArgs e)
        {
            // إنشاء الاتصال بقاعدة البيانات
            string connectionString = ConfigurationManager.ConnectionStrings["Giza"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // استعلام لجلب جميع السجلات من جدول Tickets
                string selectQuery = "SELECT Ticket_Id, Description FROM Tickets";
                SqlCommand selectCommand = new SqlCommand(selectQuery, connection);

                SqlDataReader reader = selectCommand.ExecuteReader();

                while (reader.Read())
                {
                    // قراءة Ticket_Id من نوع Guid
                    Guid ticketId = reader.GetGuid(0);
                    string htmlContent = reader.GetString(1);

                    // تحويل الـ HTML إلى نص عادي مع الحفاظ على الأسطر الأصلية
                    string plainTextContent = System.Text.RegularExpressions.Regex.Replace(htmlContent, "<.*?>", string.Empty);

                    // إزالة المسافات الزائدة أو التنسيق غير المرغوب فيه من كل سطر
                    plainTextContent = System.Web.HttpUtility.HtmlDecode(plainTextContent).Trim();

                    // إزالة العلامات < و > من النص
                    plainTextContent = plainTextContent.Replace("<", "").Replace(">", "");

                    // أغلق القارئ قبل بدء التحديث
                    reader.Close();

                    // تحديث السجل في الجدول باستخدام العمود الصحيح Ticket_Id
                    string updateQuery = "UPDATE Tickets SET DescriptionText = @DescriptionText WHERE Ticket_Id = @Ticket_Id";
                    SqlCommand updateCommand = new SqlCommand(updateQuery, connection);

                    updateCommand.Parameters.AddWithValue("@DescriptionText", plainTextContent);
                    updateCommand.Parameters.AddWithValue("@Ticket_Id", ticketId);

                    updateCommand.ExecuteNonQuery();

                    // إعادة فتح القارئ لاستكمال القراءة
                    reader = selectCommand.ExecuteReader();
                }

                reader.Close();
            }
        }


    }
}