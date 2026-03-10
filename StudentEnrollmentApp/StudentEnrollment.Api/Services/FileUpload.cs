using StudentEnrollment.Api.DTO.Student;
using System.IO;
using System.Security.Policy;

namespace StudentEnrollment.Api.Services
{
    public class FileUpload : IFileUpload
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FileUpload(IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
        }

        public string UploadFile(byte[] file, string fileName)
        {
            if(file == null)
            {
                return string.Empty;
            }

            var folderPath = "studentPictures";
            var url = _httpContextAccessor.HttpContext?.Request.Host.Value;
            var ext = Path.GetExtension(fileName);
            var img_filename = $"{Guid.NewGuid()}{ext}";

            var path = $"{_webHostEnvironment.WebRootPath}\\{folderPath}\\{img_filename}\\";
            UploadImage(file, path);
            return $"https://{url}/{folderPath}/{fileName}";
        }

        private void UploadImage(byte[] fileBytes, string path)
        {
            FileInfo fileInfo = new(path);
            fileInfo?.Directory?.Create();
            var filestream = fileInfo?.Create();
            filestream?.Write(fileBytes, 0, fileBytes.Length);
            filestream?.Close();
        }
    }
}
