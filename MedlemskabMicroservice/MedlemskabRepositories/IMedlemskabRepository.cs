using MedlemskabMicroservice.Models;

namespace MedlemskabMicroservice.MedlemskabRepositories;

public interface IMedlemskabRepository
{
   Task<Medlemskab> HentMedlemAsync(Guid medlemsId);
   Task OpretNytMedlemAsync(Medlemskab medlemskab);
   Task GemÆndringerAsync(Medlemskab medlemskab);
}