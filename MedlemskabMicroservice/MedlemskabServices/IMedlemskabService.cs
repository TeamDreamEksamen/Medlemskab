using MedlemskabMicroservice.MedlemskabDTOer;
using MedlemskabMicroservice.Models;

namespace MedlemskabMicroservice.MedlemskabServices;

public interface IMedlemskabService
{
    Task<Medlemskab?> HentMedlemAsync(Guid medlemsId);
    Task<Medlemskab> OpretNytMedlemAsync( OpretMedlemDTO dto);
    Task<Medlemskab?> GemÆndringerAsync(Guid medlemsId, OpdaterProfilDTO dto);
}