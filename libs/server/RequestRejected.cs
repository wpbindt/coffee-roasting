namespace CoffeeRoasting.Server;

public sealed class RequestRejected(string reason) : Exception(reason);
