using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auto_Clicker
{
    public static class Vars
    {
        public const uint ClickLeftDown = 0x02;
        public const uint ClickLeftUp = 0x04;
        public const int ActivateButton = 0x77; //F8

        public static bool Enabled = false;
        public static int ClickInterval = 160;
    }
}
