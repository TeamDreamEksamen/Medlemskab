using MedlemskabMicroservice.Models;

namespace MedlemskabMicroservice.MedlemskabDTOer;

public record ProfilDTO(
    Guid MedlemsId,
    string Navn,
    KontaktOplysninger KontaktOplysninger,
    MedlemskabsType MedlemskabsType,
    MedlemsStatus MedlemsStatus
    );