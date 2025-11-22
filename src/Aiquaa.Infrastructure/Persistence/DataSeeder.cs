using Aiquaa.Domain.Entities;
using Aiquaa.Domain.Enums;

namespace Aiquaa.Infrastructure.Persistence;

public static class DataSeeder
{
    public static void Seed(AiquaaDbContext context)
    {
        if (context.Myths.Any())
        {
            return;
        }

        var myths = new List<Myth>
        {
            new Myth
            {
                Id = Guid.NewGuid(),
                Name = "Tau y Kerana (Los 7 Mitos)",
                OriginRegion = "Yaguarón",
                Era = MythEra.Precolombino,
                Category = MythCategory.Mito,
                DangerLevel = DangerLevel.High,
                IsNatureGuardian = false,
                ShortSummary = "El origen de los 7 monstruos legendarios del Paraguay.",
                FullStory = "Tau, un espíritu maléfico, se enamoró de Kerana, una bella mujer guaraní. De su unión nacieron siete hijos monstruosos, cada uno con una maldición diferente: Teju Jagua, Mboi Tu'i, Moñai, Jasy Jatere, Kurupi, Ao Ao y Luisón.",
                Characters = new List<Character>
                {
                    new Character { Name = "Tau", Type = CharacterType.Espiritu, Role = "Padre de los monstruos", Description = "Espíritu del mal.", Powers = new List<string> { "Inmortalidad", "Cambio de forma" } },
                    new Character { Name = "Kerana", Type = CharacterType.Humano, Role = "Madre", Description = "Bella mujer guaraní." },
                    new Character { Name = "Teju Jagua", Type = CharacterType.Hibrido, Role = "Primer hijo", Description = "Lagarto con 7 cabezas de perro.", Powers = new List<string> { "Mirada de fuego" } },
                    new Character { Name = "Jasy Jatere", Type = CharacterType.Hibrido, Role = "Cuarto hijo", Description = "Niño rubio que rapta niños.", Powers = new List<string> { "Hipnosis", "Invisibilidad" } },
                    new Character { Name = "Luisón", Type = CharacterType.Hibrido, Role = "Séptimo hijo", Description = "Hombre lobo paraguayo.", Powers = new List<string> { "Transformación en perro" } }
                }
            },
            new Myth
            {
                Id = Guid.NewGuid(),
                Name = "Pombero",
                OriginRegion = "Todo el Paraguay",
                Era = MythEra.Colonia,
                Category = MythCategory.Mito,
                DangerLevel = DangerLevel.Medium,
                IsNatureGuardian = true,
                ShortSummary = "El duende protector de los pájaros y el monte.",
                FullStory = "El Pombero es un duende bajo y peludo que protege la naturaleza. Si se le deja tabaco y caña, puede ser amigo; si se le imita o molesta, puede ser muy peligroso.",
                Characters = new List<Character>
                {
                    new Character { Name = "Pombero", Type = CharacterType.Espiritu, Role = "Guardián", Description = "Duende nocturno.", Powers = new List<string> { "Invisibilidad", "Imitar sonidos de aves", "Desorientar viajeros" } }
                }
            },
            new Myth
            {
                Id = Guid.NewGuid(),
                Name = "Mala Visión",
                OriginRegion = "Chaco",
                Era = MythEra.Colonia,
                Category = MythCategory.Leyenda,
                DangerLevel = DangerLevel.High,
                IsNatureGuardian = false,
                ShortSummary = "Espíritu de una mujer celosa que enloquece a quien la ve.",
                FullStory = "Se dice que fue una mujer hermosa que mató a su marido por celos. Ahora vaga como un espíritu blanco y lamentoso. Quien la ve pierde el habla o la razón.",
                Characters = new List<Character>
                {
                    new Character { Name = "Mala Visión", Type = CharacterType.Espiritu, Role = "Vengadora", Description = "Espectro femenino.", Powers = new List<string> { "Grito ensordecedor", "Causar locura" } }
                }
            }
        };

        context.Myths.AddRange(myths);
        context.SaveChanges();
    }
}
