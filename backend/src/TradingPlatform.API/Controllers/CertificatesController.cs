using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.Interfaces;

namespace TradingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CertificatesController : ControllerBase
{
    private readonly ICertificateService _certificateService;
    private readonly ILogger<CertificatesController> _logger;

    public CertificatesController(ICertificateService certificateService, ILogger<CertificatesController> logger)
    {
        _certificateService = certificateService;
        _logger = logger;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("generate/{courseId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<CertificateDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GenerateCertificate(int courseId)
    {
        try
        {
            var certificate = await _certificateService.GenerateCertificateAsync(GetUserId(), courseId);
            if (certificate == null)
                return BadRequest(ApiResponse<CertificateDto>.FailureResponse("Cannot generate certificate. Course not completed."));
            return Ok(ApiResponse<CertificateDto>.SuccessResponse(certificate, "Certificate generated"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<CertificateDto>.FailureResponse(ex.Message));
        }
    }

    [HttpGet("my-certificates")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<List<CertificateDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyCertificates()
    {
        var certificates = await _certificateService.GetUserCertificatesAsync(GetUserId());
        return Ok(ApiResponse<List<CertificateDto>>.SuccessResponse(certificates));
    }

    [HttpGet("verify/{certificateNumber}")]
    [ProducesResponseType(typeof(ApiResponse<CertificateVerificationResult>), StatusCodes.Status200OK)]
    public async Task<IActionResult> VerifyCertificate(string certificateNumber)
    {
        var result = await _certificateService.VerifyCertificateAsync(certificateNumber);
        return Ok(ApiResponse<CertificateVerificationResult>.SuccessResponse(result));
    }

    [HttpGet("{certificateId}/download")]
    [Authorize]
    public async Task<IActionResult> DownloadCertificate(int certificateId)
    {
        try
        {
            var pdfBytes = await _certificateService.DownloadCertificateAsync(certificateId);
            return File(pdfBytes, "application/pdf", $"certificate_{certificateId}.pdf");
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ApiResponse<byte[]>.FailureResponse(ex.Message));
        }
    }
}
