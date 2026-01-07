using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACTUALLYPersonalProject2
{
    internal class PlayerStuffs
    {
        public static void PlayerTurn() //player decisions and stuff for their turn
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            if (Variables.playerStunned == true)
            {
                Console.WriteLine("\nYou tried to fight, but you were too stunned. (turn skipped)");
                System.Threading.Thread.Sleep(1000);
                Console.WriteLine("\n*****************");
                EnemyStuffs.EnemyTurn();
            }
            else
            {
                GameStart.NarratorAdvice();
                Console.WriteLine("\nIt's your turn " + Variables.playerName + ", what do you do?");
                Console.WriteLine("Your Hp: " + Variables.playerHealth + "   His Hp: " + Variables.EnemyHealth);
                Console.WriteLine("\n1. Fight back \n2. Eat a burger in your pocket(?) \n3. Defend \n4. Run away");
                string turnDec = Console.ReadLine();
                string turnDecUsed = turnDec.ToLower(); //this is just what's used for the switch statement
                Console.WriteLine("");                  //for text separation
                switch (turnDecUsed)
                {
                    case "1":
                        PlayerStuffs.EnemyDamaged();
                        break;
                    case "2":
                        PlayerStuffs.BurgerOption();
                        break;
                    case "3":
                        PlayerStuffs.DefendOption();
                        break;
                    case "4":
                        PlayerStuffs.FleeOption();
                        break;
                    case "5":
                        if (Variables.devMode == true)
                        {
                            PlayerStuffs.PlayerDeath();
                        }
                        else
                        {
                            PlayerStuffs.PlayerTurn();
                        }
                        break;
                    case "6":
                        if (Variables.devMode == true)
                        {
                            PlayerStuffs.EnemyDeath();
                        }
                        else
                        {
                            PlayerStuffs.PlayerTurn();
                        }
                        break;
                    case "7":
                        if (Variables.devMode == true)
                        {
                            AightImOuttaHere();
                        }
                        else
                        {
                            PlayerStuffs.PlayerTurn();
                        }
                        break;
                    default:
                        PlayerStuffs.PlayerTurn();
                        break;
                }
                Variables.defendAvailable = true;
                Console.WriteLine("*****************");
            }
        }
        public static void EnemyDamaged() //USE THIS FOR DAMAGING THE ENEMY
        {
            Random random1 = new Random();
            int hitDmg = random1.Next(1, 21);
            if (hitDmg <= 20 && hitDmg >= 15)
            {
                Console.WriteLine("\nYou got a critical hit! he lost 20 hp.");
                Variables.EnemyHealth -= 20;
                Variables.TotalBritDamage += 20;
            }
            else if (hitDmg < 15 && hitDmg >= 5)
            {
                Console.WriteLine("\nYou got a pretty good hit on him. he lost 10 hp");
                Variables.EnemyHealth -= 10;
                Variables.TotalBritDamage += 10;
            }
            else
            {
                Console.WriteLine("\nYou hit the stranger. he lost 5 hp.");
                Variables.EnemyHealth -= 5;
                Variables.TotalBritDamage += 5;
            }
            Console.WriteLine("\nHe's now at " + Variables.EnemyHealth + " hp");
            Console.WriteLine(""); //for text seperation

        }

        public static void BurgerOption() //burger healing item for player
        {
            if (Variables.burgerNum >= 1)
            {
                Console.WriteLine("\nYou ate a weird burger you found in your pocket. +30 hp");
                Variables.playerHealth += 30;
                Variables.burgerNum--;
                Variables.TotalBurgersEaten++;
                Console.WriteLine(" ");
            }
            else
            {
                Console.WriteLine("\nYou reach into your pockets for another burger, but find you pockets empty except for a strange crystal");
                Console.WriteLine("");
            }

        }

        public static void DefendOption() //defending option for your player
        {
            if (Variables.defendAvailable == true)
            {
                Random random3 = new Random();
                int defendChance = random3.Next(1, 71);
                if (defendChance >= 56)
                {
                    Variables.perfectParry = true;
                }
                else if (defendChance >= 26)
                {
                    Variables.greatDefend = true;
                }
                else
                {
                    Variables.badDefend = true;
                }
                Console.WriteLine("\nYou take a defensive stance");
            }
            else
            {
                Console.WriteLine("\nYou were too tired from defending your previous turn that you couldn't defend this turn");
            }
            Variables.defendAvailable = false;
            Variables.DefendsUsed++;
            Console.WriteLine("");
        }

        public static void FleeOption() //makes a value for fleeChance, and if its equal to or below 30, it succeeds and gives the player ending 3
        {
            Random random1 = new Random();
            int fleeChance = random1.Next(1, 101);
            if (fleeChance <= 30)
            {
                Endings.EndingTres();
            }
            else
            {
                Console.WriteLine("\nOof, you attempted escape from the battle, but tripped and failed.");
                Console.WriteLine(""); //for text seperation
            }
            Variables.attemptsToRunAway++;
        }
        public static void PlayerDeath() //immediate player death
        {
            Variables.playerHealth -= 999;
        }
        public static void EnemyDeath() //immediate enemy death
        {
            Variables.EnemyHealth -= 999;
        }
        public static void AightImOuttaHere() //immediate 'run away' ending
        {
            Endings.EndingTres();
        }
    }
}
