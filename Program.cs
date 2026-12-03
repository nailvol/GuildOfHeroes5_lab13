
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);

List<Hero> members = guild.GetMembers();

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.MemberCount}");

if (members.Count > 0) {
    Console.WriteLine($"Первый: {members[0].Name}");
    Console.WriteLine($"Последний: {members[members.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in members) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

Hero? found = guild.FindHeroByName(" аРтЁм ");
if (found != null) {
    Console.WriteLine($"Найден по запросу « аРтЁм »: {found.Name}");
} else {
    Console.WriteLine("По запросу « аРтЁм » никого нет.");
}

Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");
Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
Console.WriteLine($"Участников после проверок: {guild.MemberCount}");

Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");

Hero? strongest = guild.FindStrongest();
if (strongest != null) {
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}




Game cyberpunk = new Game("   Cyberpunk 2077   ", "2020", "RPG", -5);
Game witcher = new Game("The Witcher 3", "2015", "RPG", 9.5);
Game portal = new Game("Portal 2", "2011", "Puzzle", 9.8);
Game stalker = new Game("S.T.A.L.K.E.R.", "2007", "Shooter", 8.8);

cyberpunk.updateRating(8.5);

GameLibrary library = new GameLibrary("Моя коллекция игр");
library.AddGame(cyberpunk);
library.AddGame(witcher);
library.AddGame(portal);
library.AddGame(stalker);

Console.WriteLine($">>> {library.Name} <<<");
Console.WriteLine($"Игр до проверок: {library.GamesCount}");


Console.WriteLine($"Повтор Cyberpunk 2077 принят: {library.AddGame(cyberpunk)}");


Game? foundGame = library.FindGameByName("  the witcher 3  ");
if (foundGame != null) {
    Console.WriteLine($"Найдена игра: {foundGame.Name} (рейтинг: {foundGame.Rating})");
} else {
    Console.WriteLine("Игра не найдена.");
}

Game? missingGame = library.FindGameByName("Half-Life 3");
if (missingGame != null) {
    Console.WriteLine($"Найдена игра: {missingGame.Name}");
} else {
    Console.WriteLine("Игра Half-Life 3 не найдена в библиотеке.");
}


Console.WriteLine($"Удалена игра Portal 2: {library.RemoveGame("portal 2")}");
Console.WriteLine($"Игр после удаления: {library.GamesCount}");
Console.WriteLine($"Игр с рейтингом от 9.0: {library.CountTopRated(9.0)}");

Console.WriteLine();
foreach (Game game in library.GetGames()) {
    game.PrintInfo();
    Console.WriteLine();
}
