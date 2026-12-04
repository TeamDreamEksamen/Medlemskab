using MedlemskabMicroservice.Models;

namespace MedlemskabMicroservice.MedlemskabDTOer;

public record OpdaterProfilDTO(
    string Navn,
    KontaktOplysninger KontaktOplysninger,
    MedlemskabsType MedlemskabsType,
    MedlemsStatus MedlemsStatus
    );