namespace MedlemskabMicroservice.Models;

public class Medlem
{
    public Guid MedlemsId { get; set; }
    public string Navn { get; set; }
    public DateTime OprettelsesDato {get; set;}
    public KontaktOplysninger KontaktOplysninger { get; set; }
    public MedlemSkabsType MedlemSkabsType { get; set; }
    public MedlemsStatus MedlemsStatus { get; set; }
}