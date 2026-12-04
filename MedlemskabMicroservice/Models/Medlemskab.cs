using MongoDB.Bson.Serialization.Attributes;

namespace MedlemskabMicroservice.Models;

public class Medlemskab
{
    [BsonId]
    public Guid MedlemsId { get; set; }
    public string Navn { get; set; }
    public DateTime OprettelsesDato { get; set; } = DateTime.Now;
    public KontaktOplysninger KontaktOplysninger { get; set; }
    public MedlemskabsType MedlemskabsType { get; set; }
    public MedlemsStatus MedlemsStatus { get; set; }
}