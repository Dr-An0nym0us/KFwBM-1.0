using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace ACTUALLYPersonalProject2
{
    internal class Music
    {
        public static void musicPlayer(string url) //this is the tab opener bc theres no way to play an mp3 so youtube hyperlink it is baby
        {
            try
            {
                Process.Start(new ProcessStartInfo("cmd", $"/c start {url}") { CreateNoWindow = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }
}
