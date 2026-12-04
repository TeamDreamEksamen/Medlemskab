using MedlemskabMicroservice.MedlemskabDTOer;
using MedlemskabMicroservice.MedlemskabServices;
using Microsoft.AspNetCore.Mvc;

namespace MedlemskabMicroservice.Controllers;

[ApiController]
[Route("[controller]")]
public class MedlemskabController : ControllerBase
{
    private readonly IMedlemskabService _medlemskabService;

    public MedlemskabController(IMedlemskabService medlemskabService)
    {
        _medlemskabService = medlemskabService;
    }

    [HttpGet("{medlemsId:guid}")]
    public async Task<IActionResult> HentMedlemAsync(Guid medlemsId)
    {
        var medlem = await _medlemskabService.HentMedlemAsync(medlemsId);
        return medlem == null ? NotFound() : Ok(medlem);
    }

    [HttpPost]
    public async Task<IActionResult> OpretMedlemAsync(OpretMedlemDTO dto)
    {
        var medlem = await _medlemskabService.OpretNytMedlemAsync(dto);
        return Created($"/Medlemskab/{medlem.MedlemsId}", medlem);
    }

    [HttpPut("{medlemsId:guid}")]
    public async Task<IActionResult> GemÆndringerAsync(Guid medlemsId, OpdaterProfilDTO dto)
    {
        var medlem = await _medlemskabService.GemÆndringerAsync(medlemsId, dto);
        return medlem == null ? NotFound() : Ok(medlem);
    }
}