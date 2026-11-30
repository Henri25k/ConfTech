using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:5080");
builder.Services.Configure<JsonOptions>(o => o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseCors();
var store = new JsonStore(Path.Combine(app.Environment.ContentRootPath, "data", "conftech.json"));
await store.Initialize();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", app = "ConfTech API" }));
app.MapGet("/api/products", async (bool? active) => Results.Ok((await store.Read()).Products.Where(p => active != true || p.Active).OrderBy(p => p.Name)));
app.MapPost("/api/products", async (ProductInput input) => {
    if (string.IsNullOrWhiteSpace(input.Name) || input.Price < 0 || string.IsNullOrWhiteSpace(input.Unit)) return Results.BadRequest(new { message = "Informe nome, preço válido e unidade." });
    var db = await store.Read(); var product = new Product(Guid.NewGuid(), input.Name.Trim(), input.Description?.Trim() ?? "", input.Price, input.Unit.Trim(), input.Category?.Trim() ?? "", true);
    db.Products.Add(product); await store.Write(db); return Results.Created($"/api/products/{product.Id}", product);
});
app.MapPut("/api/products/{id:guid}", async (Guid id, ProductInput input) => {
    var db = await store.Read(); var index = db.Products.FindIndex(x => x.Id == id); if (index < 0) return Results.NotFound();
    db.Products[index] = db.Products[index] with { Name = input.Name.Trim(), Description = input.Description?.Trim() ?? "", Price = input.Price, Unit = input.Unit.Trim(), Category = input.Category?.Trim() ?? "", Active = input.Active };
    await store.Write(db); return Results.Ok(db.Products[index]);
});
app.MapGet("/api/customers", async () => Results.Ok((await store.Read()).Customers));
app.MapGet("/api/customers/by-cnpj/{cnpj}", async (string cnpj) => {
    var key = Digits(cnpj); var item = (await store.Read()).Customers.FirstOrDefault(c => Digits(c.Cnpj) == key); return item is null ? Results.NotFound() : Results.Ok(item);
});
app.MapPost("/api/customers", async (CustomerInput input) => {
    if (string.IsNullOrWhiteSpace(input.LegalName) || Digits(input.Cnpj).Length != 14) return Results.BadRequest(new { message = "Informe a razão social e um CNPJ com 14 dígitos." });
    var db = await store.Read(); if (db.Customers.Any(c => Digits(c.Cnpj) == Digits(input.Cnpj))) return Results.Conflict(new { message = "Este CNPJ já está cadastrado." });
    var customer = new Customer(Guid.NewGuid(), input.LegalName.Trim(), input.TradeName?.Trim() ?? "", Digits(input.Cnpj), input.ContactName?.Trim() ?? "", input.Email?.Trim() ?? "", input.Phone?.Trim() ?? "", input.City?.Trim() ?? "", input.State?.Trim() ?? "", DateTimeOffset.UtcNow);
    db.Customers.Add(customer); await store.Write(db); return Results.Created($"/api/customers/{customer.Id}", customer);
});
app.MapGet("/api/sellers", async () => Results.Ok((await store.Read()).Sellers));
app.MapPost("/api/sellers", async (SellerInput input) => {
    if (string.IsNullOrWhiteSpace(input.Name)) return Results.BadRequest(new { message = "Informe o nome do vendedor." });
    var db = await store.Read(); var seller = new Seller(Guid.NewGuid(), input.Name.Trim(), input.Email?.Trim() ?? "", input.Phone?.Trim() ?? "", input.Active);
    db.Sellers.Add(seller); await store.Write(db); return Results.Created($"/api/sellers/{seller.Id}", seller);
});
app.MapGet("/api/orders", async (Guid? customerId, string? status) => {
    var list = (await store.Read()).Orders.AsEnumerable(); if (customerId is not null) list = list.Where(o => o.CustomerId == customerId); if (!string.IsNullOrWhiteSpace(status)) list = list.Where(o => o.Status.Equals(status, StringComparison.OrdinalIgnoreCase)); return Results.Ok(list.OrderByDescending(o => o.CreatedAt));
});
app.MapGet("/api/customers/{id:guid}/orders/last", async (Guid id) => {
    var order = (await store.Read()).Orders.Where(o => o.CustomerId == id).OrderByDescending(o => o.CreatedAt).FirstOrDefault(); return order is null ? Results.NotFound() : Results.Ok(order);
});
app.MapPost("/api/orders", async (OrderInput input) => {
    var db = await store.Read(); var customer = db.Customers.FirstOrDefault(c => c.Id == input.CustomerId); if (customer is null) return Results.BadRequest(new { message = "Cliente não encontrado." });
    if (input.Items is null || input.Items.Count == 0 || input.Items.Any(i => i.Quantity <= 0 || !db.Products.Any(p => p.Id == i.ProductId && p.Active))) return Results.BadRequest(new { message = "Inclua produtos ativos com quantidades maiores que zero." });
    var lines = input.Items.Select(i => { var p = db.Products.Single(x => x.Id == i.ProductId); return new OrderLine(p.Id, p.Name, p.Unit, i.Quantity, p.Price, decimal.Round(p.Price * i.Quantity, 2)); }).ToList();
    var name = string.IsNullOrWhiteSpace(customer.TradeName) ? customer.LegalName : customer.TradeName;
    var order = new Order(Guid.NewGuid(), input.CustomerId, name, input.SellerId, input.PaymentTerms?.Trim() ?? "A combinar", "Recebido", DateTimeOffset.UtcNow, lines, lines.Sum(l => l.Total));
    db.Orders.Add(order); await store.Write(db); return Results.Created($"/api/orders/{order.Id}", order);
});
app.Run();

static string Digits(string? value) => new((value ?? "").Where(char.IsDigit).ToArray());
record Product(Guid Id, string Name, string Description, decimal Price, string Unit, string Category, bool Active);
record ProductInput(string Name, string? Description, decimal Price, string Unit, string? Category, bool Active = true);
record Customer(Guid Id, string LegalName, string TradeName, string Cnpj, string ContactName, string Email, string Phone, string City, string State, DateTimeOffset CreatedAt);
record CustomerInput(string LegalName, string? TradeName, string Cnpj, string? ContactName, string? Email, string? Phone, string? City, string? State);
record Seller(Guid Id, string Name, string Email, string Phone, bool Active);
record SellerInput(string Name, string? Email, string? Phone, bool Active = true);
record OrderLine(Guid ProductId, string ProductName, string Unit, decimal Quantity, decimal UnitPrice, decimal Total);
record Order(Guid Id, Guid CustomerId, string CustomerName, Guid? SellerId, string PaymentTerms, string Status, DateTimeOffset CreatedAt, List<OrderLine> Items, decimal Total);
record OrderInput(Guid CustomerId, Guid? SellerId, string? PaymentTerms, List<OrderItemInput>? Items);
record OrderItemInput(Guid ProductId, decimal Quantity);
sealed class Database { public List<Product> Products { get; set; } = []; public List<Customer> Customers { get; set; } = []; public List<Seller> Sellers { get; set; } = []; public List<Order> Orders { get; set; } = []; }
sealed class JsonStore(string path) {
    private readonly SemaphoreSlim gate = new(1, 1); private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    public async Task Initialize() { Directory.CreateDirectory(Path.GetDirectoryName(path)!); if (!File.Exists(path)) { var db = new Database { Products = [new(Guid.NewGuid(), "Farinha de trigo especial", "Saco para uso profissional", 119.90m, "saco 25 kg", "Farinhas", true), new(Guid.NewGuid(), "Fubá mimoso", "Fubá fino para panificação", 68.50m, "saco 25 kg", "Farinhas", true), new(Guid.NewGuid(), "Fermento biológico", "Fermento para panificação", 22.90m, "pacote 500 g", "Fermentos", true), new(Guid.NewGuid(), "Mistura para bolo", "Mistura profissional para bolo", 89.90m, "saco 5 kg", "Misturas", true), new(Guid.NewGuid(), "Margarina para folhados", "Margarina para massas folhadas", 158.00m, "caixa 20 kg", "Gorduras", true)] }; await Write(db); } }
    public async Task<Database> Read() { await gate.WaitAsync(); try { return File.Exists(path) ? JsonSerializer.Deserialize<Database>(await File.ReadAllTextAsync(path), Options) ?? new() : new(); } finally { gate.Release(); } }
    public async Task Write(Database db) { await gate.WaitAsync(); try { Directory.CreateDirectory(Path.GetDirectoryName(path)!); await File.WriteAllTextAsync(path, JsonSerializer.Serialize(db, Options)); } finally { gate.Release(); } }
}
