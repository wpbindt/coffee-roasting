namespace CoffeeRoasting.Repository;

public interface ITenantScoped<TTenantId> where TTenantId : notnull;
