global using LSPD_First_Response.Mod.API;
global using LSPD_First_Response.Mod.Callouts;
global using Rage;
global using System;
global using System.Collections.Generic;
global using System.Windows.Forms;
global using Object = Rage.Object;
global using AirportCalloutsRemastered.Utils;
global using Rage.Native;
global using System.Drawing;
global using System.Linq;
global using AirportCalloutsRemastered.Utils.Extentions;

namespace AirportCalloutsRemastered.Utils
{
    internal class Globals
    {
        internal static Ped Player => Game.LocalPlayer.Character;
    }
}
