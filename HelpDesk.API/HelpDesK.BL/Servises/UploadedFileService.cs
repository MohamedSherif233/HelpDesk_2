using HelpDesk.CORE;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace HelpDesk.BL.Servises
{
    public class UploadedFileService
    {
        private readonly HelpDesk.DAL.HelpDesk_DbContext _context;
        public UploadedFileService(HelpDesk.DAL.HelpDesk_DbContext context)
        {
            _context = context;
        }

        public List<string> TicketUploadedFiles(IEnumerable<IFormFile> files, Guid? ticket_ID, Guid createdby)
        {
            List<string> errorMessages = new List<string>();

            foreach (var file in files)
            {
                if (file != null && file.Length > 0)
                {
                    string originalFileName = Path.GetFileName(file.FileName);
                    string fileExtension = Path.GetExtension(originalFileName).ToLower();

                    if (fileExtension != ".pdf" && fileExtension != ".msg" && fileExtension != ".png" && fileExtension != ".jpg")
                    {
                        errorMessages.Add($"The system only accepts files with the .pdf, .msg, .png, or .jpg extension. '{originalFileName}' was not uploaded.");
                        continue;
                    }

                    string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string randomString = Guid.NewGuid().ToString("N").Substring(0, 8);
                    string uniqueHashFileName = $"TK_{timeStamp}_{randomString}{fileExtension}";

                    string filePath = Path.Combine("Attachments/HelpDesk/Ticket/", uniqueHashFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    UploadedFile uploadedFile = new UploadedFile
                    {
                        UploadedFileID = Guid.NewGuid(),
                        FileName = originalFileName,
                        Extension = fileExtension,
                        Createdby = createdby,
                        CreatedDate = DateTime.Now,
                        HashFileName = uniqueHashFileName,
                        filepath = filePath,
                        Ticket_ID = ticket_ID
                    };
                    _context.UploadedFiles.Add(uploadedFile);
                    _context.SaveChanges();
                }
            }

            return errorMessages;
        }



        public List<string> ReplyUploadedFiles(IEnumerable<IFormFile> files, Guid? ticket_ID, Guid reply_ID, Guid createdby)
        {
            List<string> errorMessages = new List<string>();

            foreach (var file in files)
            {
                if (file != null && file.Length > 0)
                {
                    string originalFileName = Path.GetFileName(file.FileName);
                    string fileExtension = Path.GetExtension(originalFileName).ToLower();

                    if (fileExtension != ".pdf")
                    {
                        errorMessages.Add($"The system only accepts files with the .pdf extension. '{originalFileName}' was not uploaded.");
                        continue;
                    }

                    string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string randomString = Guid.NewGuid().ToString("N").Substring(0, 8);
                    string uniqueHashFileName = $"Reply_{timeStamp}_{randomString}{fileExtension}";

                    string filePath = Path.Combine("Attachments/HelpDesk/Reply/", uniqueHashFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    UploadedFile uploadedFile = new UploadedFile
                    {
                        UploadedFileID = Guid.NewGuid(),
                        FileName = originalFileName,
                        Extension = fileExtension,
                        Createdby = createdby,
                        CreatedDate = DateTime.Now,
                        HashFileName = uniqueHashFileName,
                        filepath = filePath,
                        Ticket_ID = ticket_ID,
                        Reply_ID = reply_ID
                    };
                    _context.UploadedFiles.Add(uploadedFile);
                    _context.SaveChanges();
                }
            }

            return errorMessages;
        }
        public List<UploadedFile> GetUploadedFilesByTicketID(Guid ticket_ID)
        {
            var uploadedFiles = _context.UploadedFiles.Where(file => file.Ticket_ID == ticket_ID).ToList();
            return uploadedFiles;
        }

     




    }
}
