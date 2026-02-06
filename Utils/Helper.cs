using Rage;

namespace AirportCalloutsRemastered.Utils;

internal class Helper
{
    internal static void Log(string message)
    {
        Game.LogTrivial($"[AirportCalloutsRem] {message}");
    }
}
