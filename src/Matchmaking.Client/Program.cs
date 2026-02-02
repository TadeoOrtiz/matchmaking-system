using Microsoft.AspNetCore.SignalR.Client;
using Matchmaking.Shared;

// 1. Configurar la conexión (Asegúrate de poner el puerto correcto de tu Server)
var hubUrl = "http://localhost:5253/matchhub"; // <--- CAMBIA EL PUERTO AQUÍ

var connection = new HubConnectionBuilder()
    .WithUrl(hubUrl)
    .WithAutomaticReconnect()
    .Build();

// 2. Escuchar respuestas del servidor
connection.On<string>("OnQueueJoined", (msg) =>
{
  Console.ForegroundColor = ConsoleColor.Green;
  Console.WriteLine($"[Server]: {msg}");
  Console.ResetColor();
});

// 3. Conectar
try
{
  Console.WriteLine("Conectando al servidor de Matchmaking...");
  await connection.StartAsync();
  Console.WriteLine($"Conectado. ID: {connection.ConnectionId}");
}
catch (Exception ex)
{
  Console.WriteLine($"Error al conectar: {ex.Message}");
  return;
}

// 4. Simular Loop del Juego
Console.WriteLine("Presiona ENTER para buscar partida (Simular 'Play Button')...");
while (true)
{
  var key = Console.ReadKey(true);
  if (key.Key == ConsoleKey.Enter)
  {
    var randomElo = 1000;
    Console.WriteLine($"Enviando solicitud... (ELO: {randomElo})");

    // Llamada RPC al servidor
    await connection.InvokeAsync("JoinMatchmaking", randomElo, "Latam");
  }
}
