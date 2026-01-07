using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACTUALLYPersonalProject2
{
    internal class EnemyStuffs
    {
        public static void EnemyTurn() //the stuff controlling the enemy turn
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Random actionUsedNum = new Random();
            int actionUsed = actionUsedNum.Next(1, 4);
            switch (actionUsed)
            {
                case 1:
                    EnemyAttack();
                    break;
                case 2:
                    EnemyStun();
                    break;
                case 3:
                    EnemyHeal();
                    break;
            }
            Console.WriteLine("*****************");
            Variables.playerStunned = false;
        }
        public static void EnemyStun() //enemy stun move (flashbang)
        {
            Random stunAttempt = new Random();
            int stunChance = stunAttempt.Next(1, 4);
            if (stunChance == 1)
            {
                Variables.playerStunned = true;
                Console.WriteLine("\nHe pulls a flashbang and pulls the pin. \nIt bursts, stunning you with a flash and a deafening bang (wait a minute)");
            }
            else
            {
                Console.WriteLine("\nHe tries to pull something out of his coat, but fumbles his hands");
            }
            Console.WriteLine("");
        }
        public static void EnemyAttack() //function that makes a random int and depending on its result, it deals according damage to player
        {
            Random chanceHit = new Random();
            int actualHit = chanceHit.Next(1, 101);
            double hitDmg;
            if (actualHit <= 20) //critical hit on player
            {
                Console.WriteLine("\nThe man stabs you with his knife...");
                hitDmg = 20;
                if (Variables.perfectParry == true)
                {
                    hitDmg = 0;
                    Console.WriteLine("...But you reflect his blade perfectly.");
                }
                else if (Variables.greatDefend == true)
                {
                    hitDmg *= 0.5;
                    Console.WriteLine("...You almost perfectly deflect his blade, but it cuts your hand.");
                }
                else if (Variables.badDefend == true)
                {
                    hitDmg *= 0.75;
                    Console.WriteLine("...You poorly defend against his attack, but it misses your vital organs");
                }
                Variables.playerHealth -= hitDmg;
                Console.WriteLine("\nYou are currently at " + Variables.playerHealth + " hp");
                Variables.TotalPlayerDamage += hitDmg;
            }
            else if (actualHit <= 70) //medium attack
            {
                Console.WriteLine("\nThe man slices you with his knife...");
                hitDmg = 10;
                if (Variables.perfectParry == true)
                {
                    hitDmg = 0;
                    Console.WriteLine("...But you swiftly dodge his blade.");
                }
                else if (Variables.greatDefend == true)
                {
                    hitDmg *= 0.5;
                    Console.WriteLine("...You nearly dodged in time, but he cuts your arm.");
                }
                else if (Variables.badDefend == true)
                {
                    hitDmg *= 0.75;
                    Console.WriteLine("...But you poorly dodge, and he cuts your leg.");
                }
                Variables.playerHealth -= hitDmg;
                Console.WriteLine("\nYou are currently at " + Variables.playerHealth + " hp");
                Variables.TotalPlayerDamage += hitDmg;
            }
            else if (actualHit <= 100) //the weakest attack he can do
            {
                Console.WriteLine("\nThe man grazes you with his knife...");
                hitDmg = 5;
                if (Variables.perfectParry == true)
                {
                    hitDmg = 0;
                    Console.WriteLine("...And misses completely.");
                }
                else if (Variables.greatDefend == true)
                {
                    hitDmg *= 0.5;
                    Console.WriteLine("...And gently scratches you finger.");
                }
                else if (Variables.badDefend == true)
                {
                    hitDmg *= 0.75;
                    Console.WriteLine("...And slices a minor cut into your skin.");
                }
                Variables.playerHealth -= hitDmg;
                Console.WriteLine("\nYou are currently at " + Variables.playerHealth + " hp");
                Variables.TotalPlayerDamage += hitDmg;
            }
            Console.WriteLine(""); //for text separation
            Variables.perfectParry = false;
            Variables.badDefend = false;
            Variables.greatDefend = false;
        }

        public static void EnemyHeal() //this is his healing mechanism for fairness
        {
            if (Variables.NumStims > 0)
            {
                Console.WriteLine("\nThe man takes a small syringe out of his pocket and stabs himself with it forcefully.");
                Console.WriteLine("\nHe gains +30 Hp");
                Variables.EnemyHealth += 30;
                Variables.NumStims--;
            }
            else
            {
                Console.WriteLine("\nHis eyes and arm twitch, an infernal hatred in his eyes.");
            }
            Console.WriteLine("");
        }
    }
}
