using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Activation;
using System.Text;
using System.Threading.Tasks;

namespace Aiden_Variables_HUDv1._0_
{
    internal class Program
    {
        static String CharName = "Garry";
        static String EvilWizard = "Yrrag";

        static int Level = 1;
        static int Health = 100;
        static int Attack = 23;
        static string Spell = "Fireball";
        static int Speed = 37;
        static int Mana = 325;
        static int Shield = 25;
        static int Score = 0;
        static int damageTaken;
        static int scoreAdded;
        static int scoreMult;

        static void showHud()
        {
            Console.WriteLine("{0,0}{1,15}{2,15}{3,15}{4,15}{5,15}{6,15}{7,15}", $"Name: {CharName}", $"Level: {Level}", $"HP: 100/{Health}", $"Shield: {Shield}", $"Attack: {Attack}", $"Speed: {Speed}", $"Mana: 325/{Mana}", $"Score: {Score}");
        }

        static void skipLine()
        {
            Console.WriteLine();
        }

        static void takeDamage()
        {
            Random randomDamage = new Random();
            damageTaken = randomDamage.Next(5, 48);
            Health -= damageTaken;
        }

        static void writeDamage()
        {
            Console.WriteLine($"Damage taken: {damageTaken}");
        }

        static void addScore()
        {
            Random scoreAddRnd = new Random();
            Random scoreMultRnd = new Random();

            scoreAdded = scoreAddRnd.Next(49);
            scoreMult = scoreMultRnd.Next(1, 4);

            Score += scoreAdded;
            Score *= scoreMult;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Press a key to start your adventure...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Welcome to...");
            skipLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Garry The Totally NOT evil wizard");
            skipLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("By Totally-A-Company!");
            skipLine();
            Console.Clear();

            Console.WriteLine($"Your Name is {CharName}, and you are here to defeat the Evil Wizard {EvilWizard}!");
            skipLine();
            Console.WriteLine("Press a key to play...");
            Console.ReadKey();
            Console.Clear();

            showHud();
            skipLine();
            Console.WriteLine("You enter a dark cave and can't see anything...");
            skipLine();
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            takeDamage();
            Shield -= 5;
            showHud();
            skipLine();
            Console.WriteLine("Bam! You got attacked by something from the darkness!");
            skipLine();
            Console.ForegroundColor = ConsoleColor.Red;
            writeDamage();
            skipLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            showHud();
            skipLine();
            Console.WriteLine("You light a torch to see what attacked you...");
            skipLine();
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            showHud();
            skipLine();
            Console.WriteLine("You light a torch to see what attacked you...");
            skipLine();
            Console.WriteLine($"It was {EvilWizard}! The Evil Wizard!");
            skipLine();
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            addScore();
            Mana -= 35;
            showHud();
            skipLine();
            Console.WriteLine($"You attack {EvilWizard} with a {Spell}!");
            skipLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Damage dealt: {Attack}");
            Console.WriteLine($"You inflict burn on {EvilWizard}!");
            Console.ForegroundColor = ConsoleColor.White;
            skipLine();
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            takeDamage();
            Mana = Mana + 15;
            addScore();
            Shield -= 7;
            Level += 1;
            showHud();
            skipLine();
            Console.WriteLine($"{EvilWizard} attacks you back!");
            skipLine();
            Console.ForegroundColor = ConsoleColor.Red;
            writeDamage();
            Console.WriteLine($"{EvilWizard} takes burn damage: 5");
            skipLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine($"Congratulations {CharName}! You have defeated the mighty {EvilWizard}....");
            skipLine();
            Console.WriteLine("He died to burn, so was it REALLY your victory?");
            skipLine();
            Console.WriteLine($"Your Final Score Was: {Score}");
            skipLine();
            Console.WriteLine("Press a key to exit...");
            Console.ReadKey();

        }
    }
}
