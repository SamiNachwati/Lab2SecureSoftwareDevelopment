namespace Lab1SecureSoftwareDevelopment.Models
{
    /// <summary>
    /// Error View class
    /// </summary>
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
