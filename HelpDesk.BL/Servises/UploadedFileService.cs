using HelpDesk.Db;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace HelpDesk.BL.Servises
{
    public class UploadedFileService
    {
        private readonly HelpDesk.Db.Giza _context;

        public UploadedFileService(HelpDesk.Db.Giza context)
        {
            _context = context;
        }


        public List<string> TicketUploadedFiles(IEnumerable<HttpPostedFile> files, Guid? ticket_ID, Guid createdby)
        {
            List<string> errorMessages = new List<string>();

            foreach (var file in files)
            {
                if (file != null && file.ContentLength > 0)
                {
                    string originalFileName = Path.GetFileName(file.FileName);
                    string fileExtension = Path.GetExtension(originalFileName).ToLower();

                    if (fileExtension != ".pdf" && fileExtension != ".msg" && fileExtension != ".png" && fileExtension != ".jpg")
                    {
                        errorMessages.Add($"The system only accepts files with the .pdf, .msg, .png, or .jpg extension. '{originalFileName}' was not uploaded.");
                        continue;
                    }

                    byte[] fileContent;
                    using (var memoryStream = new MemoryStream())
                    {
                        file.InputStream.CopyTo(memoryStream);
                        fileContent = memoryStream.ToArray();
                    }

                    string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string randomString = Guid.NewGuid().ToString("N").Substring(0, 8);
                    string uniqueHashFileName = $"TK_{timeStamp}_{randomString}{fileExtension}";

                    UploadedFile uploadedFile = new UploadedFile
                    {
                        UploadedFileID = Guid.NewGuid(),
                        FileName = originalFileName,
                        Extension = fileExtension,
                        Createdby = createdby,
                        CreatedDate = DateTime.Now,
                        HashFileName = uniqueHashFileName,
                        FileContent = fileContent,
                        Ticket_ID = ticket_ID,
                        FileCategory = 1
                    };

                    _context.UploadedFiles.Add(uploadedFile);
                    _context.SaveChanges();
                }
            }

            return errorMessages;
        }

        public List<string> RequestUploadedFiles(IEnumerable<HttpPostedFile> files, Guid? request_ID, Guid createdby)
        {
            List<string> errorMessages = new List<string>();

            foreach (var file in files)
            {
                if (file != null && file.ContentLength > 0)
                {
                    string originalFileName = Path.GetFileName(file.FileName);
                    string fileExtension = Path.GetExtension(originalFileName).ToLower();

                    if (fileExtension != ".pdf" && fileExtension != ".msg" && fileExtension != ".png" && fileExtension != ".jpg")
                    {
                        errorMessages.Add($"The system only accepts files with the .pdf, .msg, .png, or .jpg extension. '{originalFileName}' was not uploaded.");
                        continue;
                    }

                    byte[] fileContent;
                    using (var memoryStream = new MemoryStream())
                    {
                        file.InputStream.CopyTo(memoryStream);
                        fileContent = memoryStream.ToArray();
                    }

                    string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string randomString = Guid.NewGuid().ToString("N").Substring(0, 8);
                    string uniqueHashFileName = $"REQ_{timeStamp}_{randomString}{fileExtension}";

                    UploadedFile uploadedFile = new UploadedFile
                    {
                        UploadedFileID = Guid.NewGuid(),
                        FileName = originalFileName,
                        Extension = fileExtension,
                        Createdby = createdby,
                        CreatedDate = DateTime.Now,
                        HashFileName = uniqueHashFileName,
                        FileContent = fileContent,
                        Request_ID = request_ID,
                        FileCategory = 1
                    };

                    _context.UploadedFiles.Add(uploadedFile);
                    _context.SaveChanges();
                }
            }

            return errorMessages;
        }

        public List<string> ReplyUplodeddFiles(IEnumerable<HttpPostedFile> files, Guid? ticket_ID, Guid reply_ID, Guid createdby)
        {
            List<string> errorMessages = new List<string>();

            foreach (var file in files)
            {
                if (file != null && file.ContentLength > 0)
                {
                    string originalFileName = Path.GetFileName(file.FileName);
                    string fileExtension = Path.GetExtension(originalFileName).ToLower();

                    if (fileExtension != ".pdf" && fileExtension != ".msg" && fileExtension != ".png" && fileExtension != ".jpg")
                    {
                        errorMessages.Add($"The system only accepts files with the .pdf, .msg, .png, or .jpg extension. '{originalFileName}' was not uploaded.");
                        continue;
                    }

                    byte[] fileContent;
                    using (var memoryStream = new MemoryStream())
                    {
                        file.InputStream.CopyTo(memoryStream);
                        fileContent = memoryStream.ToArray();
                    }

                    string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string randomString = Guid.NewGuid().ToString("N").Substring(0, 8);
                    string uniqueHashFileName = $"Reply_{timeStamp}_{randomString}{fileExtension}";

                    UploadedFile uploadedFile = new UploadedFile
                    {
                        UploadedFileID = Guid.NewGuid(),
                        FileName = originalFileName,
                        Extension = fileExtension,
                        Createdby = createdby,
                        CreatedDate = DateTime.Now,
                        HashFileName = uniqueHashFileName,
                        FileContent = fileContent,
                        Ticket_ID = ticket_ID,
                        Reply_ID = reply_ID,
                        FileCategory = 2
                    };

                    _context.UploadedFiles.Add(uploadedFile);
                    _context.SaveChanges();
                }
            }

            return errorMessages;
        }

    }
}