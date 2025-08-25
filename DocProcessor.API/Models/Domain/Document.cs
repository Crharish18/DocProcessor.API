namespace DocProcessor.API.Models.Domain
{
    public class Document
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public DateTime UploadDate { get; set; }
        public string Category { get; set; }
        public string StorageLocation { get; set; }
        public string ExtractedText { get; set; }
    }

}
