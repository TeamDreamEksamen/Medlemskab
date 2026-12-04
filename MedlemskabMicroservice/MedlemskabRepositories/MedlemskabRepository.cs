using MedlemskabMicroservice.Models;
using MongoDB.Driver;

namespace MedlemskabMicroservice.MedlemskabRepositories;

public class MedlemskabRepository : IMedlemskabRepository
{
    //Adgang til database via DI
    private readonly IMongoCollection<Medlemskab> _medlemmer;

    public MedlemskabRepository(IMongoDatabase database)
    {
        _medlemmer = database.GetCollection<Medlemskab>("Medlemskab");
    }
    
    //Metoder
    public async Task<Medlemskab> HentMedlemAsync(Guid medlemsId)
    {
        return await  _medlemmer.Find(m =>  m.MedlemsId == medlemsId).FirstOrDefaultAsync();
    }

    public async Task OpretNytMedlemAsync(Medlemskab medlemskab)
    {
        await  _medlemmer.InsertOneAsync(medlemskab);
    }

    public async Task GemÆndringerAsync(Medlemskab medlemskab)
    {
        var filter = Builders<Medlemskab>.Filter.Eq("MedlemsId", medlemskab.MedlemsId);
        await  _medlemmer.ReplaceOneAsync(filter, medlemskab);
    }
}