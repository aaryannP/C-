using System;

class Player
{
    public int PlayerID;
    public string Name;
    public int Score;

    public Player(int id, string name, int score)
    {
        PlayerID = id;
        Name = name;
        Score = score;
    }

    public void UpdateScore(int value) => Score += value;

    public virtual void DisplayPlayer()
    {
        Console.WriteLine($"ID:{PlayerID}, Name:{Name}, Score:{Score}");
    }
}

class ProPlayer : Player
{
    public int Rank;

    public ProPlayer(int id, string name, int score, int rank)
        : base(id, name, score)
    {
        Rank = rank;
    }

    public override void DisplayPlayer()
    {
        Console.WriteLine($"ID:{PlayerID}, Name:{Name}, Score:{Score}, Rank:{Rank}");
    }
}

class Program10
{
    static void Main()
    {
        Player p1 = new Player(1, "Aryan", 100);
        ProPlayer p2 = new ProPlayer(2, "Karan", 500, 2);

        p1.UpdateScore(50);
        p2.UpdateScore(200);

        p1.DisplayPlayer();
        p2.DisplayPlayer();
    }
}
