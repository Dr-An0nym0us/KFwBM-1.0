using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ACTUALLYPersonalProject2
{
    internal class Endings
    {
        public static void EndingTres() //this is just ending three where you escape
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nYou managed to flee the scene, barely escaping the grasp of the mysterious man as he tries to grab you.");
            Console.WriteLine("\nAs you drift into the city, bright lights and faint music fill your senses.");
            Console.WriteLine("\nYou walk into a small street, wading through crowds of people and delicious food gracing your nose.");
            Console.WriteLine("\nThe peace is nice, and the night feels eternal.");
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("\n*** ENDING STATS *** ");
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Total damage dealt: " + Variables.TotalBritDamage);
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Total damage taken: " + Variables.TotalPlayerDamage);
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Burgers eaten: " + Variables.TotalBurgersEaten);
            System.Threading.Thread.Sleep(750);
            File.WriteAllText(Variables.FilePath, "2");
            File.AppendAllText(Variables.FilePath, Variables.defendsUsed);
            File.AppendAllText(Variables.FilePath, Variables.AttemptsToRunAway);
            Music.musicPlayer("https://youtu.be/9oDZ2vN9XF0?si=crrxm7TxBT-Prlax");
            Credits();
            Environment.Exit(0);
        }

        public static void EndingDos() //this is ending 2 where you die
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nYour breathing grows heavier while you clothes are stained with blood.");
            Console.WriteLine("\nAs your vision fades, the stranger approaches you, quickly grabbing something off of you.");
            Console.WriteLine("\nYour eyes grow heavy, and the strange man walks away while you collapse on the ground.");
            Console.WriteLine("");
            Console.WriteLine("You died");
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("\n*** ENDING STATS *** ");
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Total damage dealt: " + Variables.TotalBritDamage);
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Total damage taken: " + Variables.TotalPlayerDamage);
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Burgers eaten: " + Variables.TotalBurgersEaten);
            System.Threading.Thread.Sleep(750);
            Music.musicPlayer("https://www.youtube.com/watch?v=KB2IpAHokK8");
            File.WriteAllText(Variables.FilePath, "1");
            File.AppendAllText(Variables.FilePath, Variables.defendsUsed);
            File.AppendAllText(Variables.FilePath, Variables.AttemptsToRunAway);
            Credits();
            Environment.Exit(0);
        }

        public static void EndingUno() //this is ending 1 where the brit dies
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nThe mysterious man starts bleeding profusely from the stab wounds.");
            Console.WriteLine("\nHe starts to run away, before collapsing on the ground.");
            Console.WriteLine("\nHe doesn't move.");
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("\n*** ENDING STATS *** ");
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Total damage dealt: " + Variables.TotalBritDamage);
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Total damage taken: " + Variables.TotalPlayerDamage);
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Burgers eaten: " + Variables.TotalBurgersEaten);
            System.Threading.Thread.Sleep(750);
            Music.musicPlayer("https://youtu.be/slVu4h97ark?si=v4eGmaVkmWyk1GOq");
            File.WriteAllText(Variables.FilePath, "0");
            File.AppendAllText(Variables.FilePath, Variables.defendsUsed);
            File.AppendAllText(Variables.FilePath, Variables.AttemptsToRunAway);
            Credits();
            Environment.Exit(0);
        }

        public static void Credits()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(""); 
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("Credits:");
            System.Threading.Thread.Sleep(1500);
            Console.WriteLine("Production, Programming, Writing, and a bunch of other things:");
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Dr_An0nym0us (Connor young)");
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("");
            System.Threading.Thread.Sleep(3000);
            Console.WriteLine("Music (in order of appearance):");
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("NONE OF THE MUSIC VIDEOS THAT POP UP ARE MINE THEY ARE OWNED BY OTHER PEOPLE PLEASE DONT SUE ME IM BEGGING YOU");
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("\"Color Your Night\" - Lotus Juice");
            System.Threading.Thread.Sleep(200);
            Console.WriteLine("\"Black Knife\" - Toby Fox");
            System.Threading.Thread.Sleep(200);
            Console.WriteLine("\"Ira de Baleia\" - Boggio & Crablooshi"); //use blueflipfloop for trey's credit
            System.Threading.Thread.Sleep(200);
            Console.WriteLine("\"The meow behind the slaughter\" - sonya XD");
            System.Threading.Thread.Sleep(200);
            Console.WriteLine("\"Field of hopes and dreams\" - toby fox"); //FINISH CREDITS SEQUENCE
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("");
            System.Threading.Thread.Sleep(3000);
            Console.WriteLine("People who helped me:");
            System.Threading.Thread.Sleep(200);
            Console.WriteLine("My computer science 1 teacher");
            System.Threading.Thread.Sleep(200);
            Console.WriteLine("@BlueFlipFloop");
            System.Threading.Thread.Sleep(200);
            Console.WriteLine(""); 
            Console.WriteLine("");
            System.Threading.Thread.Sleep(3000);
            Console.WriteLine("Thanks for playing my silly little game!");
            Console.WriteLine("Bye byeeee~!! :3");
        }
    }
}
