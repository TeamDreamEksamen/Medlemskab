using MedlemskabMicroservice.Models;

namespace MedlemskabMicroservice.MedlemskabDTOer;

public record OpretMedlemDTO(
    string Navn,
    KontaktOplysninger KontaktOplysninger,
    MedlemskabsType MedlemskabsType
    );