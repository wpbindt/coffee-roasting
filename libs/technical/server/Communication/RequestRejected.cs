namespace CoffeeRoasting.Server.Communication;

public sealed class RequestRejected(string reason) : Exception(reason);
