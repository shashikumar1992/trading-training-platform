namespace TradingPlatform.Application.Interfaces;

public class CertificateDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string CertificateNumber { get; set; } = string.Empty;
    public DateTime IssuedDate { get; set; }
    public string? CertificateUrl { get; set; }
}

public class CertificateVerificationResult
{
    public bool IsValid { get; set; }
    public CertificateDto? Certificate { get; set; }
    public string? Message { get; set; }
}

public interface ICertificateService
{
    Task<CertificateDto?> GenerateCertificateAsync(int userId, int courseId);
    Task<List<CertificateDto>> GetUserCertificatesAsync(int userId);
    Task<CertificateVerificationResult> VerifyCertificateAsync(string certificateNumber);
    Task<byte[]> DownloadCertificateAsync(int certificateId);
}
