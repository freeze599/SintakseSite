using SintakseSite.Models;

namespace SintakseSite.Data;

public static class GalleryData
{
    public static List<GalleryViewModel> Galleries => new()
    {
        new GalleryViewModel
        {
            Slug = "cesu-pilsetas-svetki-2026",
            Title = "Cēsu pilsētas svētki",
            Description = "Sintakses Stupora uzstāšanās Cēsu pilsētas svētkos.",
            Date = new DateTime(2026, 7, 18),

            CoverImage = "/images/Gallery/Cesis2026/CesisCover.jpg",

            Images = new()
            {
                "/images/Gallery/Cesis2026/Cesis1.jpg",
                "/images/Gallery/Cesis2026/Cesis2.jpg",
                "/images/Gallery/Cesis2026/Cesis3.jpg",
                "/images/Gallery/Cesis2026/Cesis4.jpg",
                "/images/Gallery/Cesis2026/Cesis5.jpg",
                "/images/Gallery/Cesis2026/Cesis6.jpg",
                "/images/Gallery/Cesis2026/Cesis7.jpg"
            }
        },
        new GalleryViewModel
        {
            Slug = "vienkarsi-sarezgiti-2026",
            Title = "Vienkārši sarežģīti",
            Description = "Sintakses Stupora uzstāšanās RAA mākslas centrā, Veldzes kvartālā.",
            Date = new DateTime(2026, 7, 23),

            CoverImage = "/images/Events/Vnksarezgiti2026/VnksarezgitiMain.jpg",

            Images = new()
            {
                "/images/Events/Vnksarezgiti2026/Vnksarezgiti1.jpg",
                "/images/Events/Vnksarezgiti2026/Vnksarezgiti2.jpg",
                "/images/Events/Vnksarezgiti2026/Vnksarezgiti3.jpg",
                "/images/Events/Vnksarezgiti2026/Vnksarezgiti4.jpg",
                "/images/Events/Vnksarezgiti2026/Vnksarezgiti5.jpg",
                "/images/Events/Vnksarezgiti2026/Vnksarezgiti6.jpg",
                "/images/Events/Vnksarezgiti2026/Vnksarezgiti7.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti8.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti9.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti10.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti11.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti12.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti13.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti14.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti15.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti16.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti17.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti18.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti19.jpg",
                "/images/Gallery/Vnksarezgiti2026/Vnksarezgiti20.jpg"
            },

            Videos = new()
            {
                "/images/Gallery/VnkSarezgiti2026/Veronika-web.mp4",

            }
        },

        new GalleryViewModel
        {
            Slug = "sintakses-stupors-kalejos-2026",

            Title = "Sintakses Stupors Kalējos 2026",

            Description =
        "Dzejas grupas \"Sintakses Stupors\" pasākums Kalējos 2026. gada 6. jūnijā.",

            Date = new DateTime(2026, 6, 6),

            CoverImage =
        "/images/Gallery/StuporsKaleji2026/KalejiCover.jpg",

            Images = new()
            {
                "/images/Gallery/StuporsKaleji2026/Kaleji1.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji2.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji3.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji4.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji5.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji6.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji7.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji8.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji9.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji10.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji11.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji12.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji13.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji14.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji15.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji16.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji17.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji18.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji19.jpg",

                "/images/Gallery/StuporsKaleji2026/Kaleji21.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji22.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji23.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji24.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji25.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji26.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji27.jpg",
                "/images/Gallery/StuporsKaleji2026/Kaleji28.jpg",



            }
        },
        new GalleryViewModel
        {
            Slug = "Vel-apmacies-2026",

            Title = "Andra Alpa dzejas krājuma \"Vēl apmācies\" atklāšana",

            Description =
        "Andra Alpa dzejas krājuma \"Vēl apmācies\" atklāšana 2026. gada 8. augustā.",

            Date = new DateTime(2026, 8, 8),

            CoverImage =
        "/images/Gallery/VelApmacies2026/VelApmaciesCover.jpg",

            Images = new()
            {
                "/images/Gallery/VelApmacies2026/1.jpg",
                "/images/Gallery/VelApmacies2026/2.jpg",
                "/images/Gallery/VelApmacies2026/3.jpg",
                "/images/Gallery/VelApmacies2026/4.jpg",
                "/images/Gallery/VelApmacies2026/5.jpg",
                "/images/Gallery/VelApmacies2026/6.jpg",
                "/images/Gallery/VelApmacies2026/7.jpg",
                "/images/Gallery/VelApmacies2026/8.jpg",
                "/images/Gallery/VelApmacies2026/9.jpg",
                "/images/Gallery/VelApmacies2026/10.jpg",
                "/images/Gallery/VelApmacies2026/11.jpg",
                "/images/Gallery/VelApmacies2026/12.jpg",
                "/images/Gallery/VelApmacies2026/13.jpg",
                "/images/Gallery/VelApmacies2026/14.jpg",
                "/images/Gallery/VelApmacies2026/15.jpg",
                "/images/Gallery/VelApmacies2026/16.jpg",
                "/images/Gallery/VelApmacies2026/17.jpg",
                "/images/Gallery/VelApmacies2026/18.jpg",
                "/images/Gallery/VelApmacies2026/19.jpg",
                "/images/Gallery/VelApmacies2026/20.jpg",
                "/images/Gallery/VelApmacies2026/21.jpg",

            }
        },

        new GalleryViewModel
        {
            Slug = "dzejas-nakts-pargajiens-2026",

            Title = "Dzejas nakts pārgājiens 2026",

            Description =
        "Dzejas grupa \"Sintakses Stupors\" performē Dzejas nakts pārgājienā 2026.",

            Date = new DateTime(2026, 8, 31),

            CoverImage =
        "/images/Gallery/DzejasNaktsPargajiens2026/dzgCover.jpg" +
            "",

            Images = new()
            {
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg1.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg2.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg3.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg4.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg5.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg6.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg7.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg8.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg9.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg10.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg11.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg12.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg13.jpg",
                "/images/Gallery/DzejasNaktsPargajiens2026/dzg14.jpg",

            }
        },

        new GalleryViewModel
        {
            Slug = "dzejas-npieturzimes-tumsa-2026",

            Title = "Tumšās pieturzīmes",

            Description =
        "Dzejas grupa \"Sintakses Stupors\" un Veronika Usas maldās tuneļos.",

            Date = new DateTime(2026, 10, 2),

            CoverImage =
        "/images/Events/Tuneli2026/tuneli.jpg" +
            "",

            Images = new()
            {
                "/images/Gallery/Tuneli2026/tuneli1.jpeg",
                "/images/Gallery/Tuneli2026/tuneli2.jpeg",
                "/images/Gallery/Tuneli2026/tuneli3.jpeg",
                "/images/Gallery/Tuneli2026/tuneli4.jpeg",
                "/images/Gallery/Tuneli2026/tuneli5.jpeg",
                "/images/Gallery/Tuneli2026/tuneli6.jpeg",
                "/images/Gallery/Tuneli2026/tuneli7.jpeg",
                "/images/Gallery/Tuneli2026/tuneli8.jpeg",
                "/images/Gallery/Tuneli2026/tuneli9.jpeg",
                "/images/Gallery/Tuneli2026/tuneli10.jpeg",
                "/images/Gallery/Tuneli2026/tuneli11.jpeg",
                "/images/Gallery/Tuneli2026/tuneli12.jpeg",
                "/images/Gallery/Tuneli2026/tuneli13.jpeg",
                "/images/Gallery/Tuneli2026/tuneli14.jpeg",
                "/images/Gallery/Tuneli2026/tuneli15.jpeg",
                "/images/Gallery/Tuneli2026/tuneli16.jpeg",
                "/images/Gallery/Tuneli2026/tuneli17.jpeg",
                "/images/Gallery/Tuneli2026/tuneli18.jpeg",
                "/images/Gallery/Tuneli2026/tuneli19.jpeg",
                "/images/Gallery/Tuneli2026/tuneli20.jpeg",
                "/images/Gallery/Tuneli2026/tuneli21.jpeg",
                "/images/Gallery/Tuneli2026/tuneli22.jpeg",
                "/images/Gallery/Tuneli2026/tuneli23.jpeg",
                "/images/Gallery/Tuneli2026/tuneli24.jpeg",
                "/images/Gallery/Tuneli2026/tuneli25.jpeg",
                "/images/Gallery/Tuneli2026/tuneli26.jpeg",
                "/images/Gallery/Tuneli2026/tuneli27.jpeg",
                "/images/Gallery/Tuneli2026/tuneli28.jpeg",
                "/images/Gallery/Tuneli2026/tuneli29.jpeg",
                "/images/Gallery/Tuneli2026/tuneli30.jpeg",
                "/images/Gallery/Tuneli2026/tuneli31.jpeg",
                "/images/Gallery/Tuneli2026/tuneli32.jpeg",
                "/images/Gallery/Tuneli2026/tuneli33.jpeg",
                "/images/Gallery/Tuneli2026/tuneli34.jpeg",


            },
            Videos = new()
            {
                "/images/Gallery/Tuneli2026/tuneliVideo.mp4",

            }

        },
        new GalleryViewModel
        {
            Slug = "sbardaka_vezk_2026",

            Title = "Sbardaka Vezk",

            Description =
        "Dzejas, mūzikas un mākslas pasākums Valkas novada Centrālajā bibliotēkā",

            Date = new DateTime(2026, 11, 17),

            CoverImage =
        "/images/Gallery/SbardakaVezk2026/Svezkcover.jpeg" +
            "",

            Images = new()
            {
                "/images/Gallery/SbardakaVezk2026/Svezk2.jpeg",
                "/images/Gallery/SbardakaVezk2026/Svezk3.jpeg",
                  "/images/Gallery/SbardakaVezk2026/Svezk4.jpeg"



            },

        } };
}