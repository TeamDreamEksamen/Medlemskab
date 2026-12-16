using MedlemskabMicroservice.Models;

namespace MedlemskabMicroservice.MessageEvents;

public class OpretMedlemEvent
{
    public Guid MedlemsId { get; set; }
    public string Email {get; set;}
}