namespace UserManagement.API.Models
{
    public class ApiLog
    {
        public string Controller { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string Method { get; set; } = null!;
        public int StatusCode { get; set; }
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
