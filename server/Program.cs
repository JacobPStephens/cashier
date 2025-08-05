using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Security.Cryptography;
using System.Globalization;

using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Let localhost:4200 through
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngularDevClient", policy => {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddOpenApi();
builder.Services.AddHttpClient();


// establish connection with sql server using hidden connection string 
string json = File.ReadAllText("connection.json");
string connectionString = JsonDocument.Parse(json).RootElement.GetProperty("connectionString").GetString();
SqlConnection connection = new SqlConnection(connectionString);

var app = builder.Build();

app.UseCors("AllowAngularDevClient");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapGet("/api/check-password", (string username, string password) => {

    Console.WriteLine("Comparing password against database...");
    connection.Open();
    string query = $@"
        SELECT hashed_password
        FROM CLIENT
        WHERE username = @username;

    ";

    SqlCommand cmd = new SqlCommand(query, connection);
    cmd.Parameters.AddWithValue("@username", username);
    cmd.Parameters.AddWithValue("@password", password);
    
    string enteredPassword = HashPassword(password);
    string truePassword = Convert.ToString(cmd.ExecuteScalar());
    Console.WriteLine($"entered: {enteredPassword}\ntrue: {truePassword}");
    connection.Close();

    if (enteredPassword != truePassword) {
        return Results.Conflict(new {error = "wrong password"});
    }
    return Results.Ok(new {success = "logged in"});

    


});
app.MapGet("/api/user-exists", (string username) => {
    connection.Open();

    Console.WriteLine($"Checking if user exits {username}");
    string query = $@"
        SELECT COUNT(*) FROM Client
        WHERE username = @username;
    ";

    SqlCommand command = new SqlCommand(query, connection);
    command.Parameters.AddWithValue("@username", username);

    int numUsers = Convert.ToInt32(command.ExecuteScalar());
    Console.WriteLine($"{numUsers} exist with username={username}");

    connection.Close();

    if (numUsers == 1) {
        return Results.Ok(new {response = true});
    }
    return Results.Conflict(new {error = "username does not exist"});

});

app.MapPost("/api/on-signup", (clientSignupRequest req) =>
{   


    
    string hashedPassword = HashPassword(req.password);
    Console.WriteLine($"Hashed Password {hashedPassword}");

    bool exists = CheckUserExistsInDB(req.username);
    if (exists) {
        return Results.Conflict(new {error = "account already exists"});

    }

    AddClientToDB(req.username, hashedPassword);
    return Results.Ok(new {success = true });


    // var info = new LoginInfo(username, hashedPassword);
    // string json = JsonSerializer.Serialize(info);
    // return Results.Accepted;(json, "application/json");



});

app.Run();


void AddClientToDB(string username, string hashedPassword) {

    connection.Open();

    DateTime time = DateTime.Now;
    string query = $@"
        INSERT INTO Client (username, hashed_password, time_created)
        VALUES (@username, @hashed_password, @time_created);
    ";

    SqlCommand command = new SqlCommand(query, connection);
    command.Parameters.AddWithValue("@username", username);
    command.Parameters.AddWithValue("@hashed_password", hashedPassword);
    command.Parameters.AddWithValue("@time_created", time);

    int rowsInserted = command.ExecuteNonQuery();
    Console.WriteLine($"{rowsInserted} rows inserted into Client");

    connection.Close();

}

bool CheckUserExistsInDB(string username) {
    connection.Open();

    string query = $@"
        SELECT COUNT(*) FROM Client
        WHERE username = @username;
    ";

    SqlCommand command = new SqlCommand(query, connection);
    command.Parameters.AddWithValue("@username", username);


    int numUsers = Convert.ToInt32(command.ExecuteScalar());
    Console.WriteLine($"{numUsers} exist with username={username}");

    connection.Close();

    return (numUsers > 0);
}
static string HashPassword(string password) {
    
    //SHA256 sha256 = SHA256.Create();
    byte[] bytes = Encoding.ASCII.GetBytes(password);
    byte[] hashedBytes = SHA256.HashData(bytes);
    string hex = BitConverter.ToString(hashedBytes);
    return hex;

}

record LoginInfo(string username, string password);
record clientSignupRequest(string username, string password);




// record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
// {
//     public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
// }
// var summaries = new[]
// {
//     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };
// app.MapGet("/weatherforecast", () =>
// {
//     var forecast =  Enumerable.Range(1, 5).Select(index =>
//         new WeatherForecast
//         (
//             DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//             Random.Shared.Next(-20, 55),
//             summaries[Random.Shared.Next(summaries.Length)]
//         ))
//         .ToArray();
//     return forecast;
// })
// .WithName("GetWeatherForecast");

// app.MapGet("/externaldata", async () =>
// {
//     using HttpClient client = new HttpClient();

//     string url = "https://random-d.uk/api/v2/random";

//     HttpResponseMessage response = await client.GetAsync(url);

//     if (response.IsSuccessStatusCode) {
        
//         // Return content and type of content
//         string json = await response.Content.ReadAsStringAsync();
//         return Results.Content(json, "application/json");

//     }
//     else {

//         return Results.Problem(
//             title: "Error received from external API"
//         );

//     }

     
// });
