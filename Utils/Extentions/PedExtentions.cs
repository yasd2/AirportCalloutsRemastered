namespace AirportCalloutsRemastered.Utils.Extentions;

internal class MCPed : Ped
{
    internal MCPed(string model, Vector4 position) : base(model, position.ToVector3(), position.W)
    {
        IsPersistent = true;
        BlockPermanentEvents = true;
    }

    internal MCPed(string model, Vector3 position, float heading) : base(model, position, heading)
    {
        IsPersistent = true;
        BlockPermanentEvents = true;
    }
}
