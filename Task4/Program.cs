namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player p1 = new Player();
            p1.playerName = "Hero";
            p1.level = 1;
            p1.health = 100;

            Console.WriteLine($"Player 1: {p1.playerName}, {p1.level}, {p1.health}");

            Player p2 = new Player("Warrior", 5, 300);
            Console.WriteLine($"Player 2: {p2.playerName}, {p2.level}, {p2.health}");
        }
    }
}
