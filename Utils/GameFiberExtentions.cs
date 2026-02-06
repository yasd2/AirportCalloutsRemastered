using Rage;

namespace AirportCalloutsRemastered.Utils;

internal static class GameFiberExtentions
{
    internal static void SafeAbort(this GameFiber gamefiber)
    {
        if (gamefiber != null && gamefiber.IsAlive) gamefiber.Abort();
    }
}
