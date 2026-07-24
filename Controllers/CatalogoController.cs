using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GameShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameShop.Controllers
{
    // Só quem tiver sessão iniciada é que pode aceder a qualquer ação deste controller.
    // Quem não estiver autenticado é redirecionado automaticamente para /Account/Login.
    [Authorize]
    public class CatalogoController : Controller
    {
        private List<Jogo> ObterJogos()
        {
            return new List<Jogo>
            {
                new Jogo
                {
                    Id = 1,
                    Titulo = "Elden Ring",
                    Plataforma = "PC / PS5 / Xbox",
                    Genero = "RPG",
                    Preco = 49.99m,
                    PrecoAntigo = 69.99m,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1245620/header.jpg",
                    Descricao = "Elden Ring é um RPG de ação e mundo aberto, criado por FromSoftware em colaboração com George R. R. Martin. Explora as Terras Intermédias, enfrenta chefes brutais e descobre os segredos de um mundo em ruínas.",
                    Desenvolvedora = "FromSoftware",
                    Editora = "Bandai Namco",
                    DataLancamento = "25 de fevereiro de 2022",
                    RequisitosMinimos = "SO: Windows 10 | Processador: Intel Core i5-8400 | Memória: 12 GB RAM | Placa Gráfica: NVIDIA GTX 1060 3GB | Espaço: 60 GB",
                    RequisitosRecomendados = "SO: Windows 10/11 | Processador: Intel Core i7-8700K | Memória: 16 GB RAM | Placa Gráfica: NVIDIA GTX 1070 8GB | Espaço: 60 GB"
                },
                new Jogo
                {
                    Id = 2,
                    Titulo = "The Legend of Zelda: Tears of the Kingdom",
                    Plataforma = "Nintendo Switch",
                    Genero = "Aventura",
                    Preco = 59.99m,
                    PrecoAntigo = null,
                    ImagemUrl = "https://assets.nintendo.eu/image/upload/f_auto,c_limit,w_992,q_auto:low/MNS/NOE/70010000063715/1.1_ProductTile_Switch_TheLegendOfZeldaTearsOfTheKingdom_KeyArt_EN_NOE",
                    Descricao = "Explora os céus, a superfície e as profundezas de Hyrule nesta sequela do aclamado Breath of the Wild. Novas habilidades permitem construir veículos e resolver puzzles de formas criativas.",
                    Desenvolvedora = "Nintendo EPD",
                    Editora = "Nintendo",
                    DataLancamento = "12 de maio de 2023",
                    RequisitosMinimos = "Consola: Nintendo Switch | Espaço: 18,2 GB",
                    RequisitosRecomendados = "Consola: Nintendo Switch OLED | Espaço: 18,2 GB"
                },
                new Jogo
                {
                    Id = 3,
                    Titulo = "Grand Theft Auto V",
                    Plataforma = "PC / PS5 / Xbox",
                    Genero = "Ação",
                    Preco = 14.99m,
                    PrecoAntigo = 29.99m,
                    ImagemUrl = "https://gameojo.com/wp-content/uploads/2018/08/%E0%B9%80%E0%B8%81%E0%B8%A1%E0%B8%AA%E0%B9%8C-Grand-Theft-Auto-V-2.jpg",
                    Descricao = "Um dos jogos mais vendidos de sempre. Explora Los Santos através de três protagonistas diferentes, numa história de crime, ambição e traição.",
                    Desenvolvedora = "Rockstar North",
                    Editora = "Rockstar Games",
                    DataLancamento = "14 de abril de 2015 (PC)",
                    RequisitosMinimos = "SO: Windows 10 64-bit | Processador: Intel Core 2 Quad Q6600 | Memória: 4 GB RAM | Placa Gráfica: NVIDIA 9800 GT 1GB | Espaço: 72 GB",
                    RequisitosRecomendados = "SO: Windows 10 64-bit | Processador: Intel Core i5 3470 | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 660 2GB | Espaço: 72 GB"
                },
                new Jogo
                {
                    Id = 4,
                    Titulo = "EA Sports FC 25",
                    Plataforma = "PS5 / Xbox / PC",
                    Genero = "Desporto",
                    Preco = 39.99m,
                    PrecoAntigo = 79.99m,
                    ImagemUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQd7ZeLiKoZHP6GTX-7oF-DoIop-kGte0Oo80I8IzV2LVonk_Wt37LMyPo&s=10",
                    Descricao = "O simulador de futebol mais popular do mundo, com licenças oficiais de clubes, competições e jogadores reais. Inclui modos Carreira, Ultimate Team e clubes.",
                    Desenvolvedora = "EA Vancouver",
                    Editora = "Electronic Arts",
                    DataLancamento = "27 de setembro de 2024",
                    RequisitosMinimos = "SO: Windows 10 64-bit | Processador: Intel Core i5-6600K | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 1050 Ti | Espaço: 100 GB",
                    RequisitosRecomendados = "SO: Windows 10/11 64-bit | Processador: Intel Core i7-6700 | Memória: 12 GB RAM | Placa Gráfica: NVIDIA GTX 1660 | Espaço: 100 GB"
                },
                new Jogo
                {
                    Id = 5,
                    Titulo = "God of War Ragnarök",
                    Plataforma = "PS5",
                    Genero = "Ação",
                    Preco = 44.99m,
                    PrecoAntigo = 69.99m,
                    ImagemUrl = "https://gaming-cdn.com/images/products/16797/616x353/god-of-war-ragnarok-pc-steam-cover.jpg?v=1771319145",
                    Descricao = "Kratos e Atreus embarcam numa jornada mítica pelos nove reinos nórdicos, enfrentando o Ragnarök, o fim do mundo profetizado.",
                    Desenvolvedora = "Santa Monica Studio",
                    Editora = "Sony Interactive Entertainment",
                    DataLancamento = "9 de novembro de 2022",
                    RequisitosMinimos = "Consola: PS5 | Espaço: 90 GB",
                    RequisitosRecomendados = "Consola: PS5 | Espaço: 90 GB (SSD recomendado para tempos de carregamento mais rápidos)"
                },
                new Jogo
                {
                    Id = 6,
                    Titulo = "Minecraft",
                    Plataforma = "PC / Consolas / Mobile",
                    Genero = "Sandbox",
                    Preco = 26.95m,
                    PrecoAntigo = null,
                    ImagemUrl = "https://www.minecraft.net/content/dam/minecraftnet/games/minecraft/key-art/Homepage_Discover-our-games_MC-Vanilla-KeyArt_864x864.jpg",
                    Descricao = "Constrói, explora e sobrevive num mundo gerado proceduralmente feito de blocos. Um dos jogos mais vendidos de sempre, com modos Sobrevivência e Criativo.",
                    Desenvolvedora = "Mojang Studios",
                    Editora = "Microsoft Studios",
                    DataLancamento = "18 de novembro de 2011",
                    RequisitosMinimos = "SO: Windows 10 | Processador: Intel Core i3-3210 | Memória: 4 GB RAM | Placa Gráfica: Intel HD Graphics 4000 | Espaço: 1 GB",
                    RequisitosRecomendados = "SO: Windows 10/11 | Processador: Intel Core i5-4690 | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 700 Series | Espaço: 4 GB"
                },
                new Jogo
                {
                    Id = 7,
                    Titulo = "Hogwarts Legacy",
                    Plataforma = "PC / PS5 / Xbox",
                    Genero = "RPG",
                    Preco = 34.99m,
                    PrecoAntigo = 59.99m,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/990080/header.jpg",
                    Descricao = "Vive a tua própria aventura no mundo de Harry Potter durante o século XIX. Aprende feitiços, doma criaturas mágicas e desvenda um segredo antigo que ameaça o mundo bruxo.",
                    Desenvolvedora = "Avalanche Software",
                    Editora = "Warner Bros. Games",
                    DataLancamento = "10 de fevereiro de 2023",
                    RequisitosMinimos = "SO: Windows 10 64-bit | Processador: Intel Core i5-8400 | Memória: 16 GB RAM | Placa Gráfica: NVIDIA GTX 960 4GB | Espaço: 85 GB",
                    RequisitosRecomendados = "SO: Windows 10/11 64-bit | Processador: Intel Core i7-8700 | Memória: 16 GB RAM | Placa Gráfica: NVIDIA RTX 2080 | Espaço: 85 GB"
                },
                new Jogo
                {
                    Id = 8,
                    Titulo = "Mario Kart 8 Deluxe",
                    Plataforma = "Nintendo Switch",
                    Genero = "Corridas",
                    Preco = 49.99m,
                    PrecoAntigo = null,
                    ImagemUrl = "https://gaming-cdn.com/images/products/2615/orig/mario-kart-8-deluxe-switch-jogo-nintendo-eshop-europe-cover.jpg?v=1749052922",
                    Descricao = "O jogo de corridas mais vendido da Nintendo Switch. Compete em circuitos icónicos com personagens da franquia Mario, sozinho ou com amigos em modo multijogador local ou online.",
                    Desenvolvedora = "Nintendo EPD",
                    Editora = "Nintendo",
                    DataLancamento = "28 de abril de 2017",
                    RequisitosMinimos = "Consola: Nintendo Switch | Espaço: 7 GB",
                    RequisitosRecomendados = "Consola: Nintendo Switch OLED | Espaço: 7 GB"
                },
                new Jogo
                {
                    Id = 9,
                    Titulo = "Cyberpunk 2077",
                    Plataforma = "PC / PS5 / Xbox",
                    Genero = "RPG",
                    Preco = 29.99m,
                    PrecoAntigo = 59.99m,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1091500/header.jpg",
                    Descricao = "Night City é uma metrópole obcecada por poder, glamour e modificações corporais. Joga como V, um mercenário à procura de um implante único que é a chave para a imortalidade.",
                    Desenvolvedora = "CD Projekt Red",
                    Editora = "CD Projekt",
                    DataLancamento = "10 de dezembro de 2020",
                    RequisitosMinimos = "SO: Windows 10 64-bit | Processador: Intel Core i7-6700 | Memória: 12 GB RAM | Placa Gráfica: NVIDIA GTX 1060 6GB | Espaço: 70 GB",
                    RequisitosRecomendados = "SO: Windows 10/11 64-bit | Processador: Intel Core i7-12700 | Memória: 16 GB RAM | Placa Gráfica: NVIDIA RTX 2060 Super | Espaço: 70 GB SSD"
                },
                new Jogo
                {
                    Id = 10,
                    Titulo = "Red Dead Redemption 2",
                    Plataforma = "PC / PS5 / Xbox",
                    Genero = "Ação",
                    Preco = 39.99m,
                    PrecoAntigo = 59.99m,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1174180/header.jpg",
                    Descricao = "América, 1899. Arthur Morgan e a gangue Van der Linde são obrigados a fugir. Uma épica história de honra e lealdade num mundo aberto vasto e implacável.",
                    Desenvolvedora = "Rockstar Games",
                    Editora = "Rockstar Games",
                    DataLancamento = "5 de novembro de 2019 (PC)",
                    RequisitosMinimos = "SO: Windows 10 64-bit | Processador: Intel Core i5-2500K | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 770 2GB | Espaço: 150 GB",
                    RequisitosRecomendados = "SO: Windows 10 64-bit | Processador: Intel Core i7-4770K | Memória: 12 GB RAM | Placa Gráfica: NVIDIA GTX 1060 6GB | Espaço: 150 GB"
                },
                new Jogo
                {
                    Id = 11,
                    Titulo = "The Witcher 3: Wild Hunt",
                    Plataforma = "PC / PS5 / Xbox / Switch",
                    Genero = "RPG",
                    Preco = 19.99m,
                    PrecoAntigo = 39.99m,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/292030/header.jpg",
                    Descricao = "Geralt de Rívia, um caçador de monstros profissional, procura a sua filha adotiva num mundo devastado pela guerra. Um dos RPGs mais aclamados de sempre.",
                    Desenvolvedora = "CD Projekt Red",
                    Editora = "CD Projekt",
                    DataLancamento = "19 de maio de 2015",
                    RequisitosMinimos = "SO: Windows 7/8/10 64-bit | Processador: Intel Core i5-2500K | Memória: 6 GB RAM | Placa Gráfica: NVIDIA GTX 660 | Espaço: 50 GB",
                    RequisitosRecomendados = "SO: Windows 7/8/10 64-bit | Processador: Intel Core i7-3770 | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 770 | Espaço: 50 GB"
                },
                new Jogo
                {
                    Id = 12,
                    Titulo = "Baldur's Gate 3",
                    Plataforma = "PC / PS5 / Xbox",
                    Genero = "RPG",
                    Preco = 59.99m,
                    PrecoAntigo = null,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1086940/header.jpg",
                    Descricao = "Reúne o teu grupo e regressa aos Reinos Esquecidos numa história de companheirismo e traição, sacrifício e sobrevivência, e a atração do poder absoluto.",
                    Desenvolvedora = "Larian Studios",
                    Editora = "Larian Studios",
                    DataLancamento = "3 de agosto de 2023",
                    RequisitosMinimos = "SO: Windows 10 64-bit | Processador: Intel Core i5-4460 | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 970 4GB | Espaço: 150 GB",
                    RequisitosRecomendados = "SO: Windows 10/11 64-bit | Processador: Intel Core i7-8700K | Memória: 16 GB RAM | Placa Gráfica: NVIDIA RTX 2060 Super | Espaço: 150 GB SSD"
                },
                new Jogo
                {
                    Id = 13,
                    Titulo = "Spider-Man 2",
                    Plataforma = "PS5",
                    Genero = "Ação",
                    Preco = 49.99m,
                    PrecoAntigo = 79.99m,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/2651280/header.jpg",
                    Descricao = "Peter Parker e Miles Morales enfrentam juntos os maiores vilões de sempre nesta sequela exclusiva de PS5, com uma Nova Iorque ainda maior para explorar.",
                    Desenvolvedora = "Insomniac Games",
                    Editora = "Sony Interactive Entertainment",
                    DataLancamento = "20 de outubro de 2023",
                    RequisitosMinimos = "Consola: PS5 | Espaço: 85 GB",
                    RequisitosRecomendados = "Consola: PS5 | Espaço: 85 GB (SSD interno recomendado)"
                },
                new Jogo
                {
                    Id = 14,
                    Titulo = "Resident Evil 4 Remake",
                    Plataforma = "PC / PS5 / Xbox",
                    Genero = "Terror",
                    Preco = 34.99m,
                    PrecoAntigo = 59.99m,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/2050650/header.jpg",
                    Descricao = "Leon S. Kennedy é enviado numa missão de resgate a uma aldeia rural em Espanha. Um remake aclamado de um dos jogos de terror mais influentes de sempre.",
                    Desenvolvedora = "Capcom",
                    Editora = "Capcom",
                    DataLancamento = "24 de março de 2023",
                    RequisitosMinimos = "SO: Windows 10 64-bit | Processador: Intel Core i5-7500 | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 1050 Ti | Espaço: 60 GB",
                    RequisitosRecomendados = "SO: Windows 10/11 64-bit | Processador: Intel Core i7-8700 | Memória: 16 GB RAM | Placa Gráfica: NVIDIA GTX 1070 | Espaço: 60 GB"
                },
                new Jogo
                {
                    Id = 15,
                    Titulo = "Death Stranding 2: On the Beach",
                    Plataforma = "PS5",
                    Genero = "Aventura",
                    Preco = 59.99m,
                    PrecoAntigo = null,
                    ImagemUrl = "https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/3280350/4c0873ac29806d09215f16371dfde866bcd4caf1/capsule_616x353.jpg?t=1774022345",
                    Descricao = "Sam Bridges regressa numa nova e épica jornada para reconstruir uma sociedade fragmentada. Um jogo de ação e exploração único, criado por Hideo Kojima, com um mundo vasto e misterioso para atravessar.",
                    Desenvolvedora = "Kojima Productions",
                    Editora = "Sony Interactive Entertainment",
                    DataLancamento = "26 de junho de 2025",
                    RequisitosMinimos = "Consola: PS5 | Espaço: 90 GB",
                    RequisitosRecomendados = "Consola: PS5 | Espaço: 90 GB (SSD interno recomendado)"
                },
                new Jogo
                {
                    Id = 16,
                    Titulo = "Hollow Knight",
                    Plataforma = "PC / PS5 / Xbox / Switch",
                    Genero = "Indie",
                    Preco = 14.99m,
                    PrecoAntigo = null,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/367520/header.jpg",
                    Descricao = "Explora um vasto reino subterrâneo em ruínas neste aclamado jogo de plataformas e ação, com combate apurado e uma direção artística desenhada à mão.",
                    Desenvolvedora = "Team Cherry",
                    Editora = "Team Cherry",
                    DataLancamento = "24 de fevereiro de 2017",
                    RequisitosMinimos = "SO: Windows 7 64-bit | Processador: Intel Core i3 | Memória: 4 GB RAM | Placa Gráfica: 1 GB VRAM | Espaço: 9 GB",
                    RequisitosRecomendados = "SO: Windows 10 64-bit | Processador: Intel Core i5 | Memória: 8 GB RAM | Placa Gráfica: 2 GB VRAM | Espaço: 9 GB"
                },
                new Jogo
                {
                    Id = 17,
                    Titulo = "It Takes Two",
                    Plataforma = "PC / PS5 / Xbox",
                    Genero = "Aventura",
                    Preco = 24.99m,
                    PrecoAntigo = 39.99m,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1426210/header.jpg",
                    Descricao = "Um jogo de aventura cooperativa obrigatório a dois jogadores. Cody e May embarcam numa jornada fantástica para salvar o casamento, enfrentando desafios criativos a cada capítulo.",
                    Desenvolvedora = "Hazelight Studios",
                    Editora = "Electronic Arts",
                    DataLancamento = "26 de março de 2021",
                    RequisitosMinimos = "SO: Windows 10 64-bit | Processador: Intel Core i3-2100 | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 650 | Espaço: 20 GB",
                    RequisitosRecomendados = "SO: Windows 10 64-bit | Processador: Intel Core i5-4670K | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 1060 | Espaço: 20 GB"
                },
                new Jogo
                {
                    Id = 18,
                    Titulo = "Forza Horizon 5",
                    Plataforma = "PC / Xbox",
                    Genero = "Corridas",
                    Preco = 29.99m,
                    PrecoAntigo = 59.99m,
                    ImagemUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1551360/header.jpg",
                    Descricao = "Explora as paisagens vibrantes e diversas do México em centenas dos melhores carros do mundo, neste jogo de corrida em mundo aberto aclamado pela crítica.",
                    Desenvolvedora = "Playground Games",
                    Editora = "Xbox Game Studios",
                    DataLancamento = "9 de novembro de 2021",
                    RequisitosMinimos = "SO: Windows 10 64-bit | Processador: Intel Core i5-4460 | Memória: 8 GB RAM | Placa Gráfica: NVIDIA GTX 970 | Espaço: 110 GB",
                    RequisitosRecomendados = "SO: Windows 10/11 64-bit | Processador: Intel Core i5-8400 | Memória: 16 GB RAM | Placa Gráfica: NVIDIA GTX 1070 | Espaço: 110 GB"
                }
            };
        }

        public IActionResult Index(int pagina = 1)
        {
            ViewData["Title"] = "Catálogo";

            var todosOsJogos = ObterJogos();

            int jogosPorPagina = 6;
            int totalJogos = todosOsJogos.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalJogos / jogosPorPagina);

            if (pagina < 1) pagina = 1;
            if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

            var jogosDaPagina = todosOsJogos
                .Skip((pagina - 1) * jogosPorPagina)
                .Take(jogosPorPagina)
                .ToList();

            ViewBag.PaginaAtual = pagina;
            ViewBag.TotalPaginas = totalPaginas;

            return View(jogosDaPagina);
        }

        public IActionResult Detalhes(int id)
        {
            var jogo = ObterJogos().FirstOrDefault(j => j.Id == id);

            if (jogo == null)
            {
                return NotFound();
            }

            ViewData["Title"] = jogo.Titulo;
            return View(jogo);
        }
    }
}