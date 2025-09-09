using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aiden_Variables_HUDv1._0_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String CharName = "Garry";
            String EvilWizard = "Yrrag";

            int Level = 1;
            int Health = 100;
            int Attack = 23;
            string Spell = "Fireball";
            int Speed = 37;
            int Mana = 325;
            int Shield = 25;
            int Score = 0;

            Console.WriteLine("Press a key to start your adventure...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Welcome to...");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Garry The Totally NOT evil wizard");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("By Totally-A-Company!");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine($"Your Name is {CharName}, and you are here to defeat the Evil Wizard {EvilWizard}!");
            Console.WriteLine();
            Console.WriteLine("Press a key to play...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("{0,0}{1,15}{2,15}{3,15}{4,15}{5,15}{6,15}{7,15}", $"Name: {CharName}", $"Level: {Level}", $"HP: 100/{Health}", $"Shield: {Shield}", $"Attack: {Attack}", $"Speed: {Speed}", $"Mana: 325/{Mana}", $"Score: {Score}");
            Console.WriteLine();
            Console.WriteLine("You enter a dark cave and can't see anything...");
            Console.WriteLine();
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            Health -= 22;
            Shield -= 5;
            Console.WriteLine("{0,0}{1,15}{2,15}{3,15}{4,15}{5,15}{6,15}{7,15}", $"Name: {CharName}", $"Level: {Level}", $"HP: 100/{Health}", $"Shield: {Shield}", $"Attack: {Attack}", $"Speed: {Speed}", $"Mana: 325/{Mana}", $"Score: {Score}");
            Console.WriteLine();
            Console.WriteLine("Bam! You got attacked by something from the darkness!");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Damage Taken: 22");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("{0,0}{1,15}{2,15}{3,15}{4,15}{5,15}{6,15}{7,15}", $"Name: {CharName}", $"Level: {Level}", $"HP: 100/{Health}", $"Shield: {Shield}", $"Attack: {Attack}", $"Speed: {Speed}", $"Mana: 325/{Mana}", $"Score: {Score}");
            Console.WriteLine();
            Console.WriteLine("You light a torch to see what attacked you...");
            Console.WriteLine();
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("{0,0}{1,15}{2,15}{3,15}{4,15}{5,15}{6,15}{7,15}", $"Name: {CharName}", $"Level: {Level}", $"HP: 100/{Health}", $"Shield: {Shield}", $"Attack: {Attack}", $"Speed: {Speed}", $"Mana: 325/{Mana}", $"Score: {Score}");
            Console.WriteLine();
            Console.WriteLine("You light a torch to see what attacked you...");
            Console.WriteLine();
            Console.WriteLine($"It was {EvilWizard}! The Evil Wizard!");
            Console.WriteLine();
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            Score += 15;
            Mana -= 35;
            Console.WriteLine("{0,0}{1,15}{2,15}{3,15}{4,15}{5,15}{6,15}{7,15}", $"Name: {CharName}", $"Level: {Level}", $"HP: 100/{Health}", $"Shield: {Shield}", $"Attack: {Attack}", $"Speed: {Speed}", $"Mana: 325/{Mana}", $"Score: {Score}");
            Console.WriteLine();
            Console.WriteLine($"You attack {EvilWizard} with a {Spell}!");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Damage dealt: {Attack}");
            Console.WriteLine($"You inflict burn on {EvilWizard}!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            Health -= 27;
            Mana = Mana + 15;
            Score *= 3;
            Shield -= 7;
            Level += 1;
            Console.WriteLine("{0,0}{1,15}{2,15}{3,15}{4,15}{5,15}{6,15}{7,15}", $"Name: {CharName}", $"Level: {Level}", $"HP: 100/{Health}", $"Shield: {Shield}", $"Attack: {Attack}", $"Speed: {Speed}", $"Mana: 325/{Mana}", $"Score: {Score}");
            Console.WriteLine();
            Console.WriteLine($"{EvilWizard} attacks you back!");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Damage Taken: 27");
            Console.WriteLine($"{EvilWizard} takes burn damage: 5");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press a key...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine($"Congratulations {CharName}! You have defeated the mighty {EvilWizard}....");
            Console.WriteLine();
            Console.WriteLine("He died to burn, so was it REALLY your victory?");
            Console.WriteLine();
            Console.WriteLine("Press a key...");

        }
    }
}
