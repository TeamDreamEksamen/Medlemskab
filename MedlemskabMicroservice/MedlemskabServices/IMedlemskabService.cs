using MedlemskabMicroservice.Models;

namespace MedlemskabMicroservice.MedlemskabServices;

public interface IMedlemskabService
{
    Task<IEnumerable<Medlemskab>> HentMedlemAsync(Guid medlemsId);
    Task<Medlemskab> OpretNytMedlemAsync(Guid medlemsId);
    Task<IEnumerable<Medlemskab>> GemÆndringerAsync(Guid medlemsId);
}