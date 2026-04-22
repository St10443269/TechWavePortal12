namespace TechWavePortal.Services
{
    public class FileValidationService
    {
        public bool IsAllowedAgreementFile(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLower();

            return extension == ".pdf";
        }
    }
}