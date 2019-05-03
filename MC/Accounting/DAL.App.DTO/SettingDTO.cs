namespace DAL.App.DTO
{
    public class SettingDTO
    {
        public SettingDTO(int id, string fileName, string contentType, string filePath)
        {
            Id = id;
            FileName = fileName;
            ContentType = contentType;
            FilePath = filePath;
        }

        public int Id { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string FilePath { get; set; }        
    }
}