
string staffPin = "1234";

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();


List<MenuItem> menu = new List<MenuItem>();
menu.Add(new MenuItem { Id = 1, Name = "Vegetable Pasta", Price = 20, Icon = "food2.jpg" });
menu.Add(new MenuItem { Id = 2, Name = "Food Platter", Price = 24, Icon = "food4.png" });
menu.Add(new MenuItem { Id = 3, Name = "Steak and Potatoes", Price = 42, Icon = "food.jpg" });
menu.Add(new MenuItem { Id = 4, Name = "Chicken Curry Rice", Price = 30, Icon = "food5.jpg" });
menu.Add(new MenuItem { Id = 5, Name = "Burger", Price = 35, Icon = "food3.jpg" });

List<Order> orders = new List<Order>();
int counter = 1;



app.MapGet("/api/menu", () => menu);



app.MapPost("/api/order", (Order o) =>
{
    if (string.IsNullOrWhiteSpace(o.Name) || string.IsNullOrWhiteSpace(o.Items))
    {
        return Results.BadRequest("Please enter your name and pick at least one item.");
    }

    o.Number = counter;
    counter = counter + 1;
    o.Code = o.Name.Trim() + " #" + o.Number.ToString("D2");
    o.Status = "Preparing";
    orders.Add(o);

    return Results.Ok(o);
});



app.MapGet("/api/order/{number:int}", (int number) =>
{
    foreach (Order o in orders)
    {
        if (o.Number == number)
        {
            return Results.Ok(o);
        }
    }
    return Results.NotFound();
});



app.MapGet("/api/orders", (string pin) =>
{
    if (pin != staffPin)
    {
        return Results.Unauthorized();
    }
    return Results.Ok(orders);
});



app.MapPost("/api/order/{number:int}/status", (int number, string pin, string status) =>
{
    if (pin != staffPin)
    {
        return Results.Unauthorized();
    }

    foreach (Order o in orders)
    {
        if (o.Number == number)
        {
            o.Status = status;
            return Results.Ok(o);
        }
    }
    return Results.NotFound();
});


Console.WriteLine("Open http://localhost:5000 on this PC, or http://YOUR-PC-IP:5000 on a phone.");
app.Run("http://0.0.0.0:5000");



class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public string Icon { get; set; }
}

class Order
{
    public int Number { get; set; }
    public string Name { get; set; }
    public string Items { get; set; }
    public int Total { get; set; }
    public string PickupTime { get; set; }
    public string Status { get; set; }
    public string Code { get; set; }
}