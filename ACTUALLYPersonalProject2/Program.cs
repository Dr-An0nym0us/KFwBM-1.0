using System; //and so hell begins
using System.Diagnostics;
using System.Text.Json;
using System.Xml.Linq;
using System.Linq;

namespace ACTUALLYPersonalProject2
{
    class GameStart
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello there, What's your name?");
            Variables.playerName = Console.ReadLine(); //gets player name
            Console.WriteLine("Intersting... " + Variables.playerName + ", huh? Nice to meet you, I'm a &*#(@)!$");
            DevCheck();
            Music.musicPlayer("https://youtu.be/j9Sn1nFGQQ8?si=WcKnJCpIvznb60Cu");

            bool booDec = false;

            while (booDec == false)
            {
                Console.WriteLine($"\nSo, What do you want to do now {Variables.playerName}? It's your call \n1. Play. \n2. Rename yourself. \n3. Exit the game. \n");
                string decision = Console.ReadLine();

                if (decision == "3")
                {  //checks if player says 'leave', so, it ends the program
                    Console.WriteLine("bye bye~~");
                    Environment.Exit(0);

                }
                else if (decision == "2")
                {  //the player wants to edit their name, so let them
                    Console.WriteLine("Alrighty, what do you want me to call you then?");
                    Variables.playerName = Console.ReadLine();
                    Console.WriteLine($"\n{Variables.playerName}, huh? interesting...");
                    booDec = false;
                    DevCheck();
                }
                else if (decision == "1") //lets the player play the game
                {
                    Console.WriteLine("\nAlrighty then, lets play a little game, shall we?");
                    booDec = true;
                    foreach (char c in Variables.SaveData)
                    {
                        string d = c.ToString();
                        int a = int.Parse(d);
                        meList.Insert(0, a);

                    }
                    GameSaveCheck();
                    System.Threading.Thread.Sleep(10000);
                    Console.Clear();
                }

            }

            

            string message = "You awaken in an unfamiliar city, blinding lights fill your vision and thousands of sounds pervade your ears.";
            TypeEffect(message, 30);
            Console.WriteLine("");
            message = "As you explore around, you notice a man in full black clothing tailing you around every corner you turn.";
            TypeEffect(message, 30);
            Console.WriteLine("");
            message = "The mysterious man approaches you, his hand gripping something in his pocket.";
            TypeEffect(message, 30);
            Console.WriteLine("");
            message = "\"Give me your wallet!\" He loudly exclaims, a knife pointed in your direction from his hand.";
            TypeEffect(message, 30);
            Console.WriteLine("");
            message = "You feel something in your pocket, and your hand draws it.";
            TypeEffect(message, 30);
            Console.WriteLine("");
            message = "Its a knife.";
            TypeEffect(message, 30);
            Console.WriteLine("");
            System.Threading.Thread.Sleep(1500);
            Music.musicPlayer("https://www.youtube.com/watch?v=B8Us0DZgexw");


            while (Variables.endingTrue == false) //et voila, my main turn system
            {
                PlayerStuffs.PlayerTurn();

                if (Variables.EnemyHealth <= 0) //checks if brit dies
                {
                    Endings.EndingUno();
                }
                System.Threading.Thread.Sleep(2000);

                EnemyStuffs.EnemyTurn();

                if (Variables.playerHealth <= 0) //checks if player dies
                {
                    Endings.EndingDos();
                }
                System.Threading.Thread.Sleep(2000);

            }

        }
        public static void DevCheck() //dev mode check
        {
            if (Variables.playerName == "dev")
            {
                Variables.devMode = true;
                Console.WriteLine("Dev mode active.");
            }
            else
            {
                Variables.devMode = false;
            }
        }
        private static List<int> meList = new List<int>();
        public static void GameSaveCheck() //checks if theres save data and gives witty line depending on previous run
        {
            if (meList.ElementAt(0) == 2)
            {
                Console.WriteLine("\nMaybe you'll actually fight him this time");
            }
            else if (meList.ElementAt(0) == 1)
            {
                Console.WriteLine("\nAnd try to survive this time, your previous performance was humiliating");
            }
            else if (meList.ElementAt(0) == 0)
            {
                Console.WriteLine("\nImpressive performance, lets go for that again this time");
            }
            else
            {

            }
        }

        public static void TypeEffect(string message, int time) //added thing for text flair 'typewriter effect'
        {
            foreach (char character in message)
            {
                Console.Write(character);
                Thread.Sleep(time);
            }
        }

        public static void NarratorAdvice()
        {
            if (meList != null)
            {

                Random thinger = new Random();
                int oth = thinger.Next(1, 11);
                switch (oth)
                {
                    case 1:
                        if (meList.ElementAt(1) < 5)
                        {
                            Random meow = new Random();
                            int fgh = thinger.Next(1, 3);
                            switch (fgh)
                            {
                                case 1:
                                    Console.WriteLine("\nA voice calls to you: \"Try defending yourself for once\"");
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    case 2:
                        if (meList.ElementAt(2) < 5)
                        {
                            Random meow = new Random();
                            int fgh = thinger.Next(1, 3);
                            switch (fgh)
                            {
                                case 1:
                                    Console.WriteLine("\nA voice calls to you: \"Try running away, cowardice can end in survival y'know\"");
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                }
            }
            else
            {

            }
        }
    }
}