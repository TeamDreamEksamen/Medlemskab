using MedlemskabMicroservice.Models;

namespace MedlemskabMicroservice.MedlemskabDTOer;

public record OpretMedlemDTO(
    Guid MedlemsId,
    string Navn,
    KontaktOplysninger KontaktOplysninger,
    MedlemskabsType MedlemskabsType
    );