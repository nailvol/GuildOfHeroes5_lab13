public class GameLibrary {
    private List<Game> _games = new List<Game>();

    public string Name { get; private set; }

    public int GamesCount {
        get { return _games.Count; }
    }

    public GameLibrary(string name) {
        Name = name;
    }

    public bool AddGame(Game game) {
        if (FindGameByName(game.Name) != null) {
            return false;
        }

        _games.Add(game);
        return true;
    }

    public Game? FindGameByName(string name) {
        if (string.IsNullOrWhiteSpace(name)) {
            return null;
        }

        string searchName = name.Trim();

        foreach (Game game in _games) {
            if (string.Equals(game.Name, searchName, StringComparison.OrdinalIgnoreCase)) {
                return game;
            }
        }

        return null;
    }

    public bool RemoveGame(string name) {
        Game? game = FindGameByName(name);
        if (game == null) {
            return false;
        }
        return _games.Remove(game);
    }

    public List<Game> GetGames() {
        List<Game> result = new List<Game>();
        foreach (Game game in _games) {
            result.Add(game);
        }
        return result;
    }

    public int CountTopRated(double minRating) {
        int count = 0;
        foreach (Game game in _games) {
            if (game.Rating >= minRating) {
                count += 1;
            }
        }
        return count;
    }
}
