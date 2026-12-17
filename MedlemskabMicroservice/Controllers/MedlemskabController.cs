using MedlemskabMicroservice.MedlemskabDTOer;
using MedlemskabMicroservice.MedlemskabServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MedlemskabMicroservice.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class MedlemskabController : ControllerBase
{
    private readonly IMedlemskabService _medlemskabService;
    private readonly ILogger<MedlemskabController> _logger;

    public MedlemskabController(IMedlemskabService medlemskabService, ILogger<MedlemskabController> logger)
    {
        _medlemskabService = medlemskabService;
        _logger = logger;
        
        var hostName = System.Net.Dns.GetHostName();
        var ips = System.Net.Dns.GetHostAddresses(hostName);
        var ipAddr = ips.First().MapToIPv4().ToString();
        _logger.LogInformation(1, $"MedlemskabMicroService svarer fra: {ipAddr}");
    }

    [HttpGet("{medlemsId:guid}")]
    public async Task<IActionResult> HentMedlemAsync(Guid medlemsId)
    {
        var medlem = await _medlemskabService.HentMedlemAsync(medlemsId);
        if (medlem == null)
        {
            _logger.LogInformation($"Medlem med Id: {medlemsId} ikke fundet");
            return NotFound();
        }
        _logger.LogInformation($"Henter medlemsId: {medlemsId} fra database");
        return Ok(medlem);
    }

    [HttpPost]
    public async Task<IActionResult> OpretMedlemAsync(OpretMedlemDTO dto)
    {
        var medlem = await _medlemskabService.OpretNytMedlemAsync(dto);
        _logger.LogInformation($"Nyt medlem oprettet med medlemsId: {medlem.MedlemsId}");
        return Created($"/Medlemskab/{medlem.MedlemsId}", medlem);
    }

    [HttpPut("{medlemsId:guid}")]
    public async Task<IActionResult> GemÆndringerAsync(Guid medlemsId, OpdaterProfilDTO dto)
    {
        var medlem = await _medlemskabService.GemÆndringerAsync(medlemsId, dto);
        if (medlem == null)
        {
            _logger.LogInformation($"Service kunne ikke opdatere medlem med Id: {medlemsId}");
            return NotFound();
        }
        _logger.LogInformation($"Gemmer opdatering af medlem med Id:  {medlemsId}");
        return Ok(medlem);
    }
}