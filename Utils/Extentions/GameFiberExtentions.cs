namespace AirportCalloutsRemastered.Utils;

internal static class GameFiberExtentions
{
    internal static bool SafeAbort(this GameFiber gamefiber)
    {
        if (gamefiber != null && gamefiber.IsAlive) 
        { 
            gamefiber.Abort();
            Helper.Log("Aborting running gamefiber...");
            return true;
        }

        return false;
    }
}
