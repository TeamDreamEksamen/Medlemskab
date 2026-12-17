using MedlemskabMicroservice.MedlemskabDTOer;
using MedlemskabMicroservice.MedlemskabMessaging;
using MedlemskabMicroservice.MedlemskabRepositories;
using MedlemskabMicroservice.MedlemskabServices;
using MedlemskabMicroservice.Models;
using Moq;

namespace MedlemskabMicroservice.Tests;

[TestClass]
public class MedlemskabServiceTests
{
    private Mock<IMedlemskabRepository> _repositoryMock = null!;
    private MedlemskabService _service = null!;
    private Mock<IRabbitMqPublisher> _producerMock = null;

    // Kører før hver test, så hver test får en frisk mock og service.
    [TestInitialize]
    public void Setup()
    {
        _repositoryMock = new Mock<IMedlemskabRepository>();
        _producerMock = new Mock<IRabbitMqPublisher>();
        _service = new MedlemskabService(_repositoryMock.Object, _producerMock.Object);
    }

    private static KontaktOplysninger LavKontaktOplysninger() => new()
    {
        Email = "test@fitlife.dk",
        TelefonNummer = "12345678",
        Adresse = "Testvej 1, 8000 Aarhus C"
    };

    // Tester at service'en returnerer det medlem, som repository'et finder ud fra id'et,
    // og at repository'et kun bliver kaldt én gang.
    [TestMethod]
    public async Task HentMedlemAsync_MedlemFindes_ReturnererMedlem()
    {
        // Arrange
        var medlemsId = Guid.NewGuid();
        var forventetMedlem = new Medlemskab
        {
            MedlemsId = medlemsId,
            Navn = "Anders Andersen",
            KontaktOplysninger = LavKontaktOplysninger(),
            MedlemskabsType = MedlemskabsType.Core,
            MedlemsStatus = MedlemsStatus.Aktivt
        };
        _repositoryMock
            .Setup(r => r.HentMedlemAsync(medlemsId))
            .ReturnsAsync(forventetMedlem);

        // Act
        var resultat = await _service.HentMedlemAsync(medlemsId);

        // Assert
        Assert.IsNotNull(resultat);
        Assert.AreSame(forventetMedlem, resultat);
        _repositoryMock.Verify(r => r.HentMedlemAsync(medlemsId), Times.Once);
    }

    // Tester at service'en returnerer null, når repository'et ikke kan finde et medlem
    // med det givne id (controlleren bruger det til at svare 404 Not Found).
    [TestMethod]
    public async Task HentMedlemAsync_MedlemFindesIkke_ReturnererNull()
    {
        // Arrange
        var medlemsId = Guid.NewGuid();
        _repositoryMock
            .Setup(r => r.HentMedlemAsync(medlemsId))
            .ReturnsAsync((Medlemskab)null!);

        // Act
        var resultat = await _service.HentMedlemAsync(medlemsId);

        // Assert
        Assert.IsNull(resultat);
        _repositoryMock.Verify(r => r.HentMedlemAsync(medlemsId), Times.Once);
    }

    // Tester at hvert nyt medlem får sit eget unikke MedlemsId, også når der oprettes
    // to medlemmer med samme data, og at hvert medlem bliver sendt til repository'et.
    [TestMethod]
    public async Task OpretNytMedlemAsync_ToOprettelser_GiverForskelligeMedlemsId()
    {
        // Arrange
        var dto = new OpretMedlemDTO(new Guid(), "Carl Carlsen", LavKontaktOplysninger(), MedlemskabsType.Digital);

        // Act
        var forste = await _service.OpretNytMedlemAsync(dto);
        var anden = await _service.OpretNytMedlemAsync(dto);

        // Assert
        Assert.AreNotEqual(forste.MedlemsId, anden.MedlemsId);
        _repositoryMock.Verify(r => r.OpretNytMedlemAsync(It.IsAny<Medlemskab>()), Times.Exactly(2));
    }
}
