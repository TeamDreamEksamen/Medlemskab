using MedlemskabMicroservice.Models;

namespace MedlemskabMicroservice.MedlemskabServices;

public class MedlemskabService : IMedlemskabService
{
    public async Task<IEnumerable<Medlemskab>> HentMedlemAsync(Guid medlemsId)
    {
        throw new NotImplementedException();
    }

    public async Task<Medlemskab> OpretNytMedlemAsync(Guid medlemsId)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<Medlemskab>> GemÆndringerAsync(Guid medlemsId)
    {
        throw new NotImplementedException();
    }
}