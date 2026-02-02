# 🎮 High-Performance Distributed Matchmaking System

> **Estado:** En desarrollo | **Stack:** .NET 10, Redis, SignalR, Docker, gRPC

Este proyecto implementa un motor de emparejamiento (Matchmaking) escalable y de baja latencia, diseñado para entornos de videojuegos competitivos. Simula la carga de miles de jugadores simultáneos, gestiona colas de espera basadas en habilidades (ELO) y orquesta partidas en tiempo real utilizando una arquitectura distribuida.

---

## 🏗 Arquitectura del Sistema

El sistema sigue un patrón de **Productor-Consumidor Desacoplado** para garantizar que la recepción de jugadores no bloquee el procesamiento de las partidas.

### Diagrama de Flujo de Datos
1.  **Client (Simulador/Dashboard):** Se conecta vía **WebSockets (SignalR)**.
2.  **Matchmaking Server (API):** Recibe la solicitud y coloca al jugador en **Redis (Sorted Set)** usando su ELO como "score".
3.  **Matchmaking Worker (Background Service):** Monitorea Redis continuamente. Extrae grupos de jugadores con ELO similar.
4.  **gRPC Communication:** El Worker notifica al Server que el match está listo.
5.  **Notification:** El Server avisa a los clientes conectados: *"Partida Encontrada"*.

### Tech Stack
* **Core:** .NET 9 (C#)
* **Tiempo Real:** ASP.NET Core SignalR
* **Persistencia/Cola:** Redis (Sorted Sets para clasificación O(log N))
* **Comunicación Interna:** gRPC (Protobuf)
* **Infraestructura:** Docker & Docker Compose
* **Testing:** xUnit + Moq

---

## 📂 Estructura del Proyecto

```text
/matchmaking-system
│
├── /src
│   ├── /Matchmaking.Server       # API & SignalR Hub (Entry Point)
│   ├── /Matchmaking.Worker       # Servicio de fondo (Lógica de Matching)
│   ├── /Matchmaking.Client       # Aplicación de Consola (Simulador de carga)
│   └── /Matchmaking.Shared       # DTOs, Modelos y Contratos gRPC (.proto)
│
├── /tests                        # Pruebas unitarias e integración
├── docker-compose.yml            # Orquestación de infraestructura
└── README.md                     # Documentación

```

---

## 🚀 Guía de Inicio Rápido

### Prerrequisitos

* .NET SDK 9.0
* Docker Desktop

### 1. Configuración del Entorno (Infraestructura)

El proyecto incluye un archivo `docker-compose.yml` preconfigurado para levantar Redis y RedisInsight (GUI).

**Archivo: `docker-compose.yml**`

```yaml
services:
  redis:
    image: redis:alpine
    container_name: matchmaking-redis
    ports:
      - "6379:6379"
    restart: always

  redis-insight:
    image: redislabs/redisinsight:latest
    container_name: redis-insight
    ports:
      - "8001:8001"
    depends_on:
      - redis

```

Ejecuta el entorno:

```bash
docker-compose up -d

```

*Accede a RedisInsight en: http://localhost:8001*

### 2. Inicialización de Proyectos

Si aún no has creado los proyectos, ejecuta este script en tu terminal (PowerShell/Bash):

```bash
# Crear solución
dotnet new sln -n MatchmakingSystem

# Crear proyectos
dotnet new webapi -n Matchmaking.Server
dotnet new worker -n Matchmaking.Worker
dotnet new console -n Matchmaking.Client
dotnet new classlib -n Matchmaking.Shared

# Agregar a la solución
dotnet sln add src/Matchmaking.Server/Matchmaking.Server.csproj
dotnet sln add src/Matchmaking.Worker/Matchmaking.Worker.csproj
dotnet sln add src/Matchmaking.Client/Matchmaking.Client.csproj
dotnet sln add src/Matchmaking.Shared/Matchmaking.Shared.csproj

# Agregar referencias
dotnet add src/Matchmaking.Server reference src/Matchmaking.Shared
dotnet add src/Matchmaking.Worker reference src/Matchmaking.Shared
dotnet add src/Matchmaking.Client reference src/Matchmaking.Shared

# Instalar Paquetes NuGet Críticos
dotnet add src/Matchmaking.Server package StackExchange.Redis
dotnet add src/Matchmaking.Worker package StackExchange.Redis
dotnet add src/Matchmaking.Server package Grpc.AspNetCore

```

---

## 💻 Detalles de Implementación (Snippets Clave)

### A. Estrategia de Redis (Sorted Sets)

Usamos `ZADD` para insertar jugadores. El `Score` es el ELO y el `Value` es el PlayerID.

**Comando Conceptual:**
`ZADD matchmaking_queue 1500 "Player_A"`
`ZADD matchmaking_queue 1510 "Player_B"`

**Código C# (Infrastructure Layer):**

```csharp
public async Task AddPlayerToQueueAsync(Guid playerId, int elo)
{
    var db = _redis.GetDatabase();
    // Agrega al jugador al Sorted Set "queue" con su ELO como score
    await db.SortedSetAddAsync("matchmaking_queue", playerId.ToString(), elo);
}

```

### B. Algoritmo de Emparejamiento (Worker)

El worker busca rangos. Si encuentra suficientes jugadores en un rango de ELO, crea el match.

```csharp
public async Task ProcessQueueAsync()
{
    var db = _redis.GetDatabase();
    
    // Busca 2 jugadores con el rango más bajo (Top 2 del ranking)
    // Esto es muy eficiente O(log(N)+M)
    var candidates = await db.SortedSetRangeByRankWithScoresAsync("matchmaking_queue", 0, 1);

    if (candidates.Length == 2)
    {
        var player1 = candidates[0];
        var player2 = candidates[1];

        // Regla de negocio: Diferencia máxima de 100 ELO
        if (Math.Abs(player1.Score - player2.Score) <= 100)
        {
            await CreateMatch(player1.Element, player2.Element);
            await db.SortedSetRemoveAsync("matchmaking_queue", new[] { player1.Element, player2.Element });
        }
    }
}
```

## 🧪 Cómo probar el sistema

1. Abre 3 terminales.
2. Terminal 1: `dotnet run --project src/Matchmaking.Server`
3. Terminal 2: `dotnet run --project src/Matchmaking.Worker`
4. Terminal 3 (Simulador): `dotnet run --project src/Matchmaking.Client`

El cliente simulará la conexión de 50 jugadores. Verás en los logs del Worker cómo se van formando los pares.


## 📝 Roadmap & Futuras Mejoras

* [ ] Implementar autenticación JWT en SignalR.
* [ ] Agregar métricas de OpenTelemetry (Prometheus/Grafana).
* [ ] Containerizar los servicios .NET con Dockerfiles.
* [ ] Implementar "Party Matching" (Grupos de amigos).
