using CoffeeRoasting.Backend.App;

var app = new CoffeeRoastingApp();
await app.Initialize(args);
app.Serve();
