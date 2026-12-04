using MedlemskabMicroservice.MedlemskabDTOer;
using MedlemskabMicroservice.MedlemskabRepositories;
using MedlemskabMicroservice.Models;


namespace MedlemskabMicroservice.MedlemskabServices;

public class MedlemskabService : IMedlemskabService
{
    
    private readonly IMedlemskabRepository _medlemskabRepository;

    public MedlemskabService(IMedlemskabRepository medlemskabRepository)
    {
        _medlemskabRepository = medlemskabRepository;
    }
    
    
    public async Task<Medlemskab?> HentMedlemAsync(Guid medlemsId)
    {
       var medlem = await _medlemskabRepository.HentMedlemAsync(medlemsId);
       return medlem;
    }

    public async Task<Medlemskab> OpretNytMedlemAsync(OpretMedlemDTO dto)
    {
        var medlem = new Medlemskab
        {
            MedlemsId = Guid.NewGuid(),
            KontaktOplysninger = dto.KontaktOplysninger,
            MedlemskabsType = dto.MedlemskabsType,
            Navn = dto.Navn
        };
        await _medlemskabRepository.OpretNytMedlemAsync(medlem);
        return medlem;
    }

    public async Task<Medlemskab?> GemÆndringerAsync(Guid medlemsId, OpdaterProfilDTO dto)
    {
        var medlem = await _medlemskabRepository.HentMedlemAsync(medlemsId);
        if (medlem == null)
        {
            return null;
        }
        medlem.Navn = dto.Navn;
        medlem.KontaktOplysninger = dto.KontaktOplysninger;
        medlem.MedlemskabsType = dto.MedlemskabsType;
        medlem.MedlemsStatus = dto.MedlemsStatus;

        await _medlemskabRepository.GemÆndringerAsync(medlem);
        return medlem;
    }
}