using System.Collections.Generic;
using System.Globalization;

namespace HayChoriYPaty
{
    // Textos de la Ayuda del Barrio (2026-12-14, a pedido). Todo número que el juego ya sabe (precios, metas, tiempos,
    // permisos, tickets, ruleta) se lee de donde lo lee el juego, para que la Ayuda no quede vieja.
    public sealed partial class StreetView
    {
        private enum HelpIcon { None, Product, Worker, Coin, Ticket, Permit, Police, Star, Crest, Stall, Game, Stadium, Cart, Trophy, Medal, Bulb }

        private sealed class HelpBlock
        {
            public HelpIcon Icon;
            public int Id;
            public string Title, Body;
        }

        private sealed class HelpTopic
        {
            public string Tile, Title, Note; // Note: the line under the name in the index.
            public HelpIcon Icon;
            public int Id, Group;            // Group: the coloured section of the index (HelpGroupNames).
            public readonly List<HelpBlock> Blocks = new List<HelpBlock>();

            public HelpTopic Add(HelpIcon icon, int id, string title, string body)
            {
                Blocks.Add(new HelpBlock { Icon = icon, Id = id, Title = title, Body = body });
                return this;
            }
        }

        private static readonly string[] HelpProductNames = { "CHORI", "PATY", "BONDIOLA", "VACÍO", "COCA", "FERNET", "CERVEZA" };
        private static readonly int[] HelpProductCook = { 0, 0, 2, 2, 1, 3, 1 };

        private static string HelpMoney(long cents) =>
            "$" + (cents / 100m).ToString(cents % 100 == 0 ? "N0" : "N2", CultureInfo.GetCultureInfo("es-AR"));

        private static string HelpClock(float seconds)
        {
            int total = (int)seconds;
            return (total / 60) + ":" + (total % 60).ToString("00");
        }

        private const int HelpPlayGroup = 0, HelpMoneyGroup = 1, HelpPrizeGroup = 2;
        private static readonly string[] HelpGroupNames = { "PARA JUGAR", "PLATA Y MERCADO", "PREMIOS Y TRUCOS" };

        private static HelpTopic NewHelpTopic(string tile, string title, HelpIcon icon, int id, int group, string note) =>
            new HelpTopic { Tile = tile, Title = title, Icon = icon, Id = id, Group = group, Note = note };

        private List<HelpTopic> BuildHelpTopics()
        {
            StreetBalance balance = game.Balance;
            // The help opens before signing in too, so prices and permits come from a blank Mercado, not the player's.
            var prices = new StreetMarket(new StreetMarketData(), balance);
            var levels = new StreetSimulation[StreetSimulation.CampaignOrder.Length];
            for (int position = 0; position < levels.Length; position++)
                levels[position] = new StreetSimulation(balance, StreetSimulation.CampaignLevelAt(position), 5f);

            return new List<HelpTopic>
            {
                // Listed group by group: SIGUIENTE reads them in the order the index shows them.
                BuildHelpStand(), BuildHelpPlaying(), BuildHelpProducts(levels), BuildHelpTeam(), BuildHelpCourts(levels, prices),
                BuildHelpDefense(), BuildHelpMoney(), BuildHelpMarket(prices), BuildHelpTickets(), BuildHelpRanking(),
                BuildHelpBadges(), BuildHelpTips()
            };
        }

        private HelpTopic BuildHelpStand() => NewHelpTopic("TU PUESTO", "TU PUESTO", HelpIcon.Stall, 0, HelpPlayGroup, "Qué es y qué vendés")
            .Add(HelpIcon.Worker, 0, "¡BIENVENIDO!",
                "Tenés un puesto de choris en la puerta de la cancha. Atendés hinchas, juntás plata, armás tu equipo y " +
                "vas recorriendo las canchas, desde All Boys hasta Boca.")
            .Add(HelpIcon.Coin, 0, "EL BARRIO",
                "• JUGAR: elegís la cancha.\n• MERCADO: comprás mercadería y permisos.\n• INSIGNIAS: tus trofeos.\n" +
                "• RANKING: la tabla de la hinchada.\n• Tu tarjeta (arriba): apodo, puntos y estadísticas.\n" +
                "• Parlante: prende y apaga la música.\n• AYUDA: esto que estás leyendo.")
            .Add(HelpIcon.Star, 0, "TU CUENTA",
                "Para jugar entrás con tu cuenta de Google y tu progreso queda guardado. Tocando tu tarjeta podés " +
                "cambiar el apodo, ver tus números o cerrar sesión. El Ranking nunca muestra tu nombre ni tu mail.");

        private HelpTopic BuildHelpPlaying() => NewHelpTopic("CÓMO SE JUEGA", "CÓMO SE JUEGA", HelpIcon.Game, 0, HelpPlayGroup, "El partido paso a paso")
            .Add(HelpIcon.Crest, 0, "1. ELEGÍ LA CANCHA",
                "Cada cancha que ganás abre la siguiente. Antes de entrar comprá en el Mercado lo que pida " +
                "(en All Boys ya viene).")
            .Add(HelpIcon.Coin, 0, "2. LA PIZARRA",
                "Antes de arrancar ves la pizarra con los precios y la cuenta 3, 2, 1.")
            .Add(HelpIcon.Product, 0, "3. ATENDÉ LA FILA",
                "Cada hincha muestra su pedido. Tus trabajadores lo preparan y lo entregan solos: vos decidís a quién " +
                "contratar y cuándo mejorar. Cobrás cada producto que entregás.")
            .Add(HelpIcon.Star, 0, "4. CUMPLÍ LOS OBJETIVOS",
                "Arriba ves cuánto te falta de cada producto. Para ganar tenés que completar TODOS: no alcanza con la " +
                "suma. El partido termina apenas los cumplís.")
            .Add(HelpIcon.Star, 0, "5. MIRÁ EL RELOJ",
                "Cada cancha tiene su tiempo. Si se acaba y falta algo, perdés. Cuanto más tiempo te sobre, más estrellas.")
            .Add(HelpIcon.Worker, 1, "SI TE FALTA GENTE",
                "Si un hincha pide algo y no tenés quién lo prepare, espera 5 segundos adelante y se va. Si ya no te " +
                "puede entrar más plata y no llegás a pagar al que falta, el partido termina antes.")
            .Add(HelpIcon.Police, 0, "SI SALÍS A MITAD",
                "Abandonar un partido cuenta como derrota. Si solo minimizás la app, el partido sigue: al volver se " +
                "juega el tiempo que estuviste afuera (hasta 1 hora).");

        private HelpTopic BuildHelpProducts(StreetSimulation[] levels)
        {
            HelpTopic topic = NewHelpTopic("PRODUCTOS", "PRODUCTOS Y PRECIOS", HelpIcon.Product, 4, HelpPlayGroup, "Precios y quién los hace");
            string[] cooks = { "el Parrillero", "el Cocacolero", "el Parrillero Premium", "el Fernetero" };
            foreach (int product in new[] { 0, 4, 1, 6, 2, 3, 5 })
            {
                string from = "";
                for (int position = 0; position < levels.Length && from.Length == 0; position++)
                    for (int slot = 0; slot < levels[position].ProductCount; slot++)
                        if (levels[position].GetAvailableProduct(slot) == product)
                            from = StreetSimulation.LevelDisplayNames[StreetSimulation.CampaignLevelAt(position)].Split('/', '-', '–', '—')[0].Trim();
                topic.Add(HelpIcon.Product, product,
                    HelpProductNames[product] + " · " + HelpMoney((long)(StreetSimulation.OfficialProductPrice(product) * 100f)),
                    "Lo prepara " + cooks[HelpProductCook[product]] + ". Aparece desde " + from + ".");
            }
            return topic;
        }

        private HelpTopic BuildHelpTeam() => NewHelpTopic("TU EQUIPO", "TU EQUIPO", HelpIcon.Worker, 0, HelpPlayGroup, "Quién hace cada cosa")
            .Add(HelpIcon.Worker, 0, "PARRILLERO", "Hace choris y patys en la parrilla.")
            .Add(HelpIcon.Worker, 1, "COCACOLERO", "Entrega la Coca y la cerveza.")
            .Add(HelpIcon.Worker, 2, "PARRILLERO PREMIUM",
                "Hace bondiola y vacío en su propia parrilla. En Boca podés tener hasta " +
                StreetSimulation.BocaMaxPremiumParrilleros + ".")
            .Add(HelpIcon.Worker, 3, "FERNETERO", "Prepara el Fernet con Coca.")
            .Add(HelpIcon.Worker, 4, "MOZO", "En las canchas con cocina activa lleva los sándwiches de la mesa al hincha.")
            .Add(HelpIcon.Coin, 0, "CONTRATAR",
                "Tocá la tarjeta de abajo. Cada contratación del mismo puesto sale más cara. El equipo se arma de " +
                "nuevo en cada partido; en muchas canchas ya empezás con alguien gratis.")
            .Add(HelpIcon.Coin, 0, "VELOCIDAD",
                "Cada mejora hace a tu equipo un 10 % más rápido; a los que cocinan, un 6 %. Vale para cocinar, servir, " +
                "caminar y entregar. Hay 9 mejoras. Valen solo para ese partido.")
            .Add(HelpIcon.Product, 1, "DOS COCINAS",
                "COCINA PASIVA: la parrilla cocina sola y las mesas están siempre llenas.\n" +
                "COCINA ACTIVA (Racing, San Lorenzo, River, Boca, Los Redondos y Luján): el parrillero cocina cada " +
                "sándwich, lo deja en la mesa y el Mozo lo lleva.");

        private HelpTopic BuildHelpCourts(StreetSimulation[] levels, StreetMarket prices)
        {
            HelpTopic topic = NewHelpTopic("LAS CANCHAS", "LAS CANCHAS", HelpIcon.Stadium, 0, HelpPlayGroup, "Tiempos y objetivos")
                .Add(HelpIcon.Star, 0, "EL CAMINO",
                    "Son " + levels.Length + " paradas, en este orden. Las que ganaste se pueden repetir. La primera " +
                    "victoria en Boca tiene una sorpresa al final.");
            for (int position = 0; position < levels.Length; position++)
            {
                int id = StreetSimulation.CampaignLevelAt(position);
                StreetSimulation level = levels[position];
                string body;
                if (StreetSimulation.IsTowerDefenseLevel(id))
                    body = "Tower Defense · sin reloj\n" + TowerDefenseLevelConfig.TotalFanCountForCampaignLevel(id) +
                        " hinchas para atender\nSin permisos · Premio: tickets";
                else
                {
                    var goals = new List<string>();
                    for (int slot = 0; slot < level.ProductCount; slot++)
                    {
                        int product = level.GetAvailableProduct(slot);
                        goals.Add(HelpProductNames[product].ToLowerInvariant() + " " + level.GetProductGoal(product));
                    }
                    long permits = prices.PreparationPermitsTotalCents(id);
                    body = "Tiempo " + HelpClock(level.LevelDurationSeconds(id)) + "\nObjetivos: " + string.Join(", ", goals) +
                        "\nPermisos: " + (permits > 0L ? HelpMoney(permits) : "no pide");
                }
                topic.Add(HelpIcon.Crest, id, (position + 1) + ". " + StreetSimulation.LevelDisplayNames[id].ToUpperInvariant(), body);
            }
            return topic;
        }

        private HelpTopic BuildHelpMoney()
        {
            var multipliers = new List<string>();
            for (int sector = 0; sector < 7; sector++)
            {
                string label = StreetChulengo.MultiplierLabel(StreetChulengo.MultiplierNumerator(sector)).Replace('.', ',');
                if (!multipliers.Contains(label)) multipliers.Add(label);
            }
            return NewHelpTopic("LA PLATA", "LA PLATA", HelpIcon.Coin, 0, HelpMoneyGroup, "Cómo se gana y se gasta")
                .Add(HelpIcon.Coin, 0, "HAY DOS BOLSILLOS",
                    "• MONEDAS DEL PARTIDO: las ganás vendiendo y sirven para contratar y mejorar en ese partido.\n" +
                    "• SALDO DEL MERCADO: tu plata guardada, para mercadería y permisos. Arrancás con " +
                    HelpMoney(game.Balance.market.startingBalanceCents) + ".")
                .Add(HelpIcon.Star, 0, "CUANDO GANÁS",
                    "Cobrás el " + StreetMarket.VictorySalesPercent + " % de todo lo que vendiste, más las monedas que te sobraron, " +
                    "más el TIEMPO: cada segundo que quede en el reloj vale $" + StreetMarket.TimeBonusPesosPerSecondPerLevel +
                    " × el número de la cancha.\nRepetir una cancha paga igual.")
                .Add(HelpIcon.Coin, 0, "LA RULETA",
                    "Al ganar podés tocar COBRAR, o MULTIPLICAR: mirás un video y frenás la aguja. Puede salir " +
                    string.Join(", ", multipliers) + ". Nunca perdés lo ganado.")
                .Add(HelpIcon.Police, 0, "CUANDO PERDÉS",
                    "No cobrás nada y la mercadería comprada se pierde.")
                .Add(HelpIcon.Ticket, 0, "EN LOS TOWER DEFENSE",
                    "No dan plata para el Mercado: dan tickets.");
        }

        private HelpTopic BuildHelpMarket(StreetMarket prices)
        {
            var recipes = new List<string>();
            foreach (int product in new[] { 0, 1, 2, 3, 4, 6, 5 })
            {
                var parts = new List<string>();
                foreach (int ingredient in StreetIngredientCatalog.Recipe(product))
                {
                    int pack = StreetIngredientCatalog.PackUnits[ingredient];
                    parts.Add(StreetIngredientCatalog.Names[ingredient].ToLowerInvariant() + " " +
                        HelpMoney(prices.PackPriceCents(ingredient)) + (pack > 1 ? " (rinde " + pack + ")" : ""));
                }
                recipes.Add("• " + HelpProductNames[product] + ": " + string.Join(" + ", parts));
            }
            return NewHelpTopic("EL MERCADO", "EL MERCADO", HelpIcon.Cart, 0, HelpMoneyGroup, "Ingredientes y permisos")
                .Add(HelpIcon.Product, 0, "INGREDIENTES",
                    "Para arrancar tenés que tener mercadería para TODOS los objetivos. COMPRAR FALTANTES compra justo " +
                    "lo que falta; también podés comprar de a uno o de más. La columna FALTAN te dice qué falta.")
                .Add(HelpIcon.Coin, 0, "QUÉ LLEVA CADA COSA", string.Join("\n", recipes))
                .Add(HelpIcon.Police, 0, "NO SE GUARDA",
                    "Al terminar un partido, ganes o pierdas, el stock queda en cero. Si sobró, se perdió: comprá lo justo.")
                .Add(HelpIcon.Star, 0, "REPETIR UNA CANCHA",
                    "Una cancha que ya ganaste se juega sin comprar mercadería ni permisos.")
                .Add(HelpIcon.Crest, 0, "ALL BOYS",
                    "Antes de cada intento el puesto te repone chorizos y pan.")
                .Add(HelpIcon.Permit, 0, "PERMISOS",
                    "Habilitación Municipal y Contribución Policial: hacen falta LOS DOS hasta ganar la cancha. " +
                    "COMPRAR FALTANTES los paga juntos. Si cambiás de cancha o perdés, no se devuelven. " +
                    "All Boys y los Tower Defense no piden.")
                .Add(HelpIcon.Ticket, 0, "EXTRAS",
                    "Canjeás 3 tickets por un trabajador de regalo para el próximo partido. Sirve en Racing, San Lorenzo, River y Boca.");
        }

        private HelpTopic BuildHelpDefense() => NewHelpTopic("TOWER DEFENSE", "TOWER DEFENSE", HelpIcon.Crest, 9, HelpPlayGroup, "Que nadie se vaya sin comer")
            .Add(HelpIcon.Crest, 9, "DEFENDÉ EL PUESTO",
                "Son 4: CGT, La Renga, Los Redondos y la Peregrinación a Luján. No hay reloj ni objetivos por producto: " +
                "una tanda de hinchas avanza y tenés que atenderlos a todos.")
            .Add(HelpIcon.Police, 0, "CUÁNDO SE PIERDE",
                "Si UN SOLO hincha llega a la salida sin su pedido, se cierra el puesto.")
            .Add(HelpIcon.Star, 0, "CADA VEZ MÁS RÁPIDO",
                "La fila acelera a medida que avanza. Sumá gente y velocidad antes de que te pase por arriba.")
            .Add(HelpIcon.Coin, 0, "CONTRATAR",
                "Las monedas de un Tower Defense solo sirven dentro de esa partida. En la CGT el tope es 4 de cada puesto. " +
                "No se compran permisos ni mercadería.")
            .Add(HelpIcon.Ticket, 0, "EL PREMIO",
                "Ganes o pierdas, cobrás tickets por el tiempo jugado. Con MULTIPLICAR mirás un video y elegís una " +
                "figurita: " + HelpFiguritaOdds() + ".");

        private static string HelpFiguritaOdds()
        {
            var parts = new List<string>();
            for (int index = 0; index < StreetTowerDefenseTickets.FiguritaCount; index++)
            {
                int numerator = StreetTowerDefenseTickets.FiguritaNumerator(index);
                parts.Add(StreetTowerDefenseTickets.FiguritaName(numerator).ToLowerInvariant() + " " +
                    StreetTowerDefenseTickets.FormatMultiplier(numerator) + " (" +
                    StreetTowerDefenseTickets.FiguritaWeightPercent(index) + " % de las veces)");
            }
            return string.Join(", ", parts);
        }

        private HelpTopic BuildHelpTickets()
        {
            string step = HelpClock(StreetTowerDefenseTickets.MillisecondsPerTicket / 1000f);
            return NewHelpTopic("TICKETS", "TICKETS", HelpIcon.Ticket, 0, HelpPrizeGroup, "Cómo se ganan y para qué")
                .Add(HelpIcon.Ticket, 0, "CÓMO SE GANAN",
                    "Solo en los Tower Defense: 1 ticket cada " + step + " minutos de juego, ganes o pierdas. La pausa y " +
                    "los carteles no cuentan. Las canchas comunes no dan tickets.")
                .Add(HelpIcon.Coin, 0, "NADA SE PIERDE",
                    "El tiempo que no llegó a completar un ticket se guarda para la próxima partida. " +
                    "Pero si abandonás, esa partida no paga. El máximo por partida son 4 horas.")
                .Add(HelpIcon.Star, 0, "MULTIPLICARLOS",
                    "Con las figuritas: " + HelpFiguritaOdds() + ".")
                .Add(HelpIcon.Worker, 4, "PARA QUÉ SIRVEN",
                    "3 tickets = 1 trabajador de regalo (el puesto que quieras de los que use la cancha) para el próximo " +
                    "partido. Se canjean en Mercado → EXTRAS, en Racing, San Lorenzo, River y Boca. No encarece las otras contrataciones.");
        }

        private HelpTopic BuildHelpRanking() => NewHelpTopic("PUNTOS", "PUNTOS Y RANKING", HelpIcon.Trophy, 0, HelpPrizeGroup, "Estrellas y ranking")
            .Add(HelpIcon.Star, 0, "ESTRELLAS",
                "Al ganar:\n• 3 estrellas si te sobra el " + (int)(StreetLeague.ExcellentWinTimeLeft * 100f) + " % del tiempo o más.\n" +
                "• 2 estrellas si te sobra el " + (int)(StreetLeague.GoodWinTimeLeft * 100f) + " %.\n• 1 estrella si ganás justo.\n" +
                "Un Tower Defense ganado vale 3.")
            .Add(HelpIcon.Coin, 0, "PUNTOS DE LIGA",
                "Cada victoria suma ESTRELLAS × NÚMERO DE LA CANCHA. Por ejemplo, 3 estrellas en Boca (la 15) son 45 puntos. " +
                "Las repeticiones también suman.")
            .Add(HelpIcon.Crest, 8, "RANKING GENERAL",
                "La hinchada ordenada por puntos: los tres primeros, el Top 10 y tu puesto. Necesitás un apodo de " +
                StreetLeague.NicknameMinLength + " a " + StreetLeague.NicknameMaxLength + " caracteres.")
            .Add(HelpIcon.Crest, 0, "RANKING POR NIVEL",
                "Las mejores marcas de cada cancha: el menor tiempo. En los Tower Defense, más hinchas atendidos y, " +
                "si hay empate, menos tiempo.");

        private HelpTopic BuildHelpBadges() => NewHelpTopic("INSIGNIAS", "INSIGNIAS", HelpIcon.Medal, 0, HelpPrizeGroup, "Premios por vender")
            .Add(HelpIcon.Product, 0, "POR VENDER",
                "Cada producto tiene tres trofeos: bronce al vender " + BadgeNumber(StreetSalesBadges.Threshold(0)) +
                ", plata a las " + BadgeNumber(StreetSalesBadges.Threshold(1)) + " y oro a las " +
                BadgeNumber(StreetSalesBadges.Threshold(2)) + ". Las ventas se suman al cerrar cada partido.")
            .Add(HelpIcon.Crest, 8, "DE CAMPAÑA",
                "Dos desafíos especiales: pasar todos los niveles, y pasarlos todos sin usar extras.")
            .Add(HelpIcon.Star, 0, "PARA LUCIR",
                "Son trofeos: no dan plata ni ventajas.");

        private HelpTopic BuildHelpTips() => NewHelpTopic("TRUCOS", "TRUCOS DEL PARRILLERO", HelpIcon.Bulb, 0, HelpPrizeGroup, "Para ganar más fácil")
            .Add(HelpIcon.Worker, 1, "ARRANCÁ CONTRATANDO",
                "Apenas juntes monedas sumá al que te falta. Un producto sin quién lo prepare frena la fila.")
            .Add(HelpIcon.Star, 0, "MIRÁ LOS OBJETIVOS",
                "Si uno va atrasado, reforzá a quien lo prepara.")
            .Add(HelpIcon.Coin, 0, "VELOCIDAD",
                "Rinde más cuando ya tenés equipo, porque mejora a todos a la vez.")
            .Add(HelpIcon.Police, 0, "ANTES DE COMPRAR",
                "Comprá permisos de la cancha que vas a jugar ya: si cambiás de cancha, se pierden.")
            .Add(HelpIcon.Ticket, 0, "¿CANCHA DIFÍCIL?",
                "Jugá un Tower Defense, juntá tickets y canjealos por ayuda.");
    }
}
