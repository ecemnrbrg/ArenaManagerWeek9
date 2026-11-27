using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
       

      
        Hero[] heroes = new Hero[5];
        heroes[0] = new Hero("Ecem", 100, 15);
        heroes[1] = new Hero("Belen", 100, 12);
        heroes[2] = new Hero("Nazlı", 100, 18);
        heroes[3] = new Hero("Esma", 100, 10);
        heroes[4] = new Hero("Ömer", 100, 14);

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1) List 2) Duel 3) Heal 4) Champion");
            Console.WriteLine("0) Exit");
            Console.Write("> ");

           
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                choice = -1;
            }

            switch (choice)
            {
                case 1:
                    ListAll(heroes);
                    break;
                case 2:
                    Duel(heroes);
                    break;
                case 3:
                    HealAll(heroes);
                    break;
                case 4:
                    Champion(heroes);
                    break;
                case 0:
                    running = false;
                    Console.WriteLine("Bye!");
                    break;
                default:
                    Console.WriteLine("Wrong choice, try again.");
                    break;
            }
        }
    }


    static void ListAll(Hero[] heroes)
    {
        for (int i = 0; i < heroes.Length; i++)
        {
            Console.Write(i + ") ");
            heroes[i].ShowInfo();
        }
    }

   
    static void Duel(Hero[] heroes)
    {
        int first = AskHeroNumber("Hero 1 (0-4)? ");
        int second = AskHeroNumber("Hero 2? ");

        if (first == second)
        {
            Console.WriteLine("A hero can't fight itself!");
            return;
        }

        Hero h1 = heroes[first];
        Hero h2 = heroes[second];

        if (!h1.IsAlive() || !h2.IsAlive())
        {
            Console.WriteLine("One of them is down. Heal first (3)!");
            return;
        }

        while (h1.IsAlive() && h2.IsAlive())
        {
            h1.Attack(h2);
            if (h2.IsAlive())
            {
                h2.Attack(h1);
            }
        }

        Hero winner;
        if (h1.IsAlive())
        {
            winner = h1;
        }
        else
        {
            winner = h2;
        }

        winner.wins++;
        Console.WriteLine($"🏆 {winner.name} wins! (wins: {winner.wins})");
    }

    
    static void HealAll(Hero[] heroes)
    {
        for (int i = 0; i < heroes.Length; i++)
        {
            heroes[i].Heal();
        }
        Console.WriteLine("All heroes are healed! ❤");
    }

   
    static void Champion(Hero[] heroes)
    {
        Hero best = heroes[0];

        for (int i = 1; i < heroes.Length; i++)
        {
            if (heroes[i].wins > best.wins)
            {
                best = heroes[i];
            }
        }

        if (best.wins == 0)
        {
            Console.WriteLine("No duels yet!");
        }
        else
        {
            Console.WriteLine($"👑 Champion: {best.name} ({best.wins} wins)");
        }
    }

    static int AskHeroNumber(string question)
    {
        Console.Write(question);
        int number;
        while (!int.TryParse(Console.ReadLine(), out number) || number < 0 || number > 4)
        {
            Console.Write("Please write a number from 0 to 4: ");
        }
        return number;
    }
}