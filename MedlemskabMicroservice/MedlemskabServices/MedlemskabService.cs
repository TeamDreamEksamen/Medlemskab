using MedlemskabMicroservice.MedlemskabDTOer;
using MedlemskabMicroservice.MedlemskabMessaging;
using MedlemskabMicroservice.MedlemskabRepositories;
using MedlemskabMicroservice.MessageEvents;
using MedlemskabMicroservice.Models;


namespace MedlemskabMicroservice.MedlemskabServices;

public class MedlemskabService : IMedlemskabService
{
    
    private readonly IMedlemskabRepository _medlemskabRepository;
    private readonly IRabbitMqPublisher _publisher;

    public MedlemskabService(IMedlemskabRepository medlemskabRepository,  IRabbitMqPublisher publisher)
    {
        _medlemskabRepository = medlemskabRepository;
        _publisher = publisher;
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
            MedlemsId = dto.MedlemsId != Guid.Empty ? dto.MedlemsId : Guid.NewGuid(),
            Navn = dto.Navn,
            KontaktOplysninger = dto.KontaktOplysninger,
            MedlemskabsType = dto.MedlemskabsType
            
        };
        await _medlemskabRepository.OpretNytMedlemAsync(medlem);
        var evt = new OpretMedlemEvent()
        {
            MedlemsId = medlem.MedlemsId,
            Email = medlem.KontaktOplysninger.Email
        };
        await _publisher.PublishAsync(evt, "medlem-oprettet");
            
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