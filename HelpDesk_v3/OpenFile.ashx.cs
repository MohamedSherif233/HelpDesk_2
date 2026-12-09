using HelpDesk.Db;
using System.Linq;
using System.Web;

namespace HelpDesk_v3
{
    public class OpenFile : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            string uploadedFileID = context.Request.QueryString["UploadedFileID"];
            if (!string.IsNullOrEmpty(uploadedFileID))
            {
                using (var dbContext = new Giza())
                {
                    var file = dbContext.UploadedFiles.FirstOrDefault(f => f.UploadedFileID.ToString() == uploadedFileID);
                    if (file != null && file.FileContent != null)
                    {
                        string fileExtension = System.IO.Path.GetExtension(file.FileName).ToLower();

                        switch (fileExtension)
                        {
                            case ".pdf":
                                context.Response.ContentType = "application/pdf";
                                break;

                            case ".msg":
                                context.Response.ContentType = "application/vnd.ms-outlook";
                                break;

                            case ".png":
                                context.Response.ContentType = "image/png";
                                break;

                            case ".jpg":
                            case ".jpeg":
                                context.Response.ContentType = "image/jpeg";
                                break;

                            default:
                                context.Response.StatusCode = 415; 
                                context.Response.Write("Unsupported file type.");
                                return;
                        }

                        context.Response.AddHeader("Content-Disposition", "inline; filename=" + file.FileName);
                        context.Response.BinaryWrite(file.FileContent);
                        context.ApplicationInstance.CompleteRequest();
                    }
                    else
                    {
                        context.Response.StatusCode = 404;
                        context.Response.Write("File not found.");
                    }
                }
            }
            else
            {
                context.Response.StatusCode = 400;
                context.Response.Write("Invalid request.");
            }
        }

        public bool IsReusable => false;
    }
}