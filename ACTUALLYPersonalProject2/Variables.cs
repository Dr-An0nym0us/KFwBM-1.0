using System.Xml.Linq;

namespace ACTUALLYPersonalProject2
{
    internal class Variables
    {
        //almost all of my important variables for this entire project
        public static string playerName = "";
        public static double playerHealth = 100;
        public static int EnemyHealth = 100;

        public static bool endingTrue = false;

        public static bool defendAvailable = true;
        public static bool badDefend = false;
        public static bool greatDefend = false;
        public static bool perfectParry = false;

        public static bool playerStunned = false;

        public static byte burgerNum = 3;
        public static int TotalBurgersEaten = 0;

        public static int NumStims = 3;

        public static double TotalPlayerDamage;
        public static double TotalBritDamage;

        public static bool devMode = false;

        public static string FilePath = ".\\GameSaveData2.txt";
        public static string SaveData = File.ReadAllText(FilePath);

        public static int DefendsUsed = 0;
        public static int attemptsToRunAway = 0;

        public static string defendsUsed = Convert.ToString(DefendsUsed);
        public static string AttemptsToRunAway = Convert.ToString(attemptsToRunAway);


        //STUPID PROJECT REQUIREMENTS THAT I HATE BC WHY DID VISUAL STUDIO MAKE ME USE ATTRIBUTETARGETS AAAAGAGHHGAHGHAGHGHGH
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public Variables()
        {
            //constructor for project requirements
            //i think
            //i have no clue what a constructor is for i just need one
            //meow
        }
    }
}
