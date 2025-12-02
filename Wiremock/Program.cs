using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Settings;
using System.Collections.Concurrent;

int port;
if (args.Length == 0 || !int.TryParse(args[0], out port))
    port = 8080;

var server = WireMockServer.Start(new WireMockServerSettings
{
    Port = port,
    StartAdminInterface = true,
    ReadStaticMappings = false,
    WatchStaticMappings = false
});

Console.WriteLine("WireMockServer running at {0}", string.Join(",", server.Ports));
Console.WriteLine("\n=== WireMock Admin Server ===");
Console.WriteLine("Admin API available at: http://localhost:{0}/__admin", port);
Console.WriteLine("\nAvailable Admin Endpoints:");
Console.WriteLine("  POST   /__admin/mappings        - Create a new mapping");
Console.WriteLine("  GET    /__admin/mappings        - Get all mappings");
Console.WriteLine("  GET    /__admin/mappings/{guid} - Get a specific mapping");
Console.WriteLine("  DELETE /__admin/mappings/{guid} - Delete a specific mapping");
Console.WriteLine("  DELETE /__admin/mappings        - Delete all mappings");
Console.WriteLine("  POST   /__admin/mappings/reset  - Reset to default mappings");
Console.WriteLine("  GET    /__admin/requests        - Get all logged requests");
Console.WriteLine("  DELETE /__admin/requests        - Clear request logs");
Console.WriteLine("  POST   /__admin/requests/find   - Find requests by criteria");

Console.WriteLine("\n=== Example Curl Commands ===");
Console.WriteLine("\n1. Create a simple GET mapping:");
Console.WriteLine("curl -X POST http://localhost:{0}/__admin/mappings \\", port);
Console.WriteLine("  -H \"Content-Type: application/json\" \\");
Console.WriteLine("  -d '{ \"request\": { \"method\": \"GET\", \"urlPath\": \"/get/this\" }, \"response\": { \"status\": 200, \"body\": \"Here it is!\" } }'");

Console.WriteLine("\n2. Create a mapping with JSON response:");
Console.WriteLine("curl -X POST http://localhost:{0}/__admin/mappings \\", port);
Console.WriteLine("  -H \"Content-Type: application/json\" \\");
Console.WriteLine("  -d '{ \"request\": { \"method\": \"GET\", \"urlPath\": \"/api/users\" }, \"response\": { \"status\": 200, \"headers\": { \"Content-Type\": \"application/json\" }, \"body\": \"{\\\"users\\\":[{\\\"id\\\":1}]}\" } }'");

Console.WriteLine("\n3. Get all mappings:");
Console.WriteLine("curl http://localhost:{0}/__admin/mappings", port);

Console.WriteLine("\n4. Get all requests:");
Console.WriteLine("curl http://localhost:{0}/__admin/requests", port);

Console.WriteLine("\n5. Delete all mappings:");
Console.WriteLine("curl -X DELETE http://localhost:{0}/__admin/mappings", port);

Console.WriteLine("\n=== Mapping JSON Format ===");
Console.WriteLine(@"{
  ""request"": {
    ""method"": ""GET"",
    ""urlPath"": ""/api/users""
  },
  ""response"": {
    ""status"": 200,
    ""headers"": {
      ""Content-Type"": ""application/json""
    },
    ""body"": ""{\""users\"":[{\""id\"":1,\""name\"":\""John\""}]}"",
  }
}");

Console.WriteLine("\nNOTE: Use 'urlPath' for exact path match, or 'urlPattern' for regex patterns.");

// Add some default example mappings
SetupDefaultMappings(server);

Console.WriteLine("\n=================================");
Console.WriteLine("Press any key to stop the server");
Console.ReadKey();

Console.WriteLine("\n\nDisplaying all captured requests:");
var allRequests = server.LogEntries;
Console.WriteLine(JsonConvert.SerializeObject(allRequests, Formatting.Indented));

Console.WriteLine("\nPress any key to quit");
Console.ReadKey();

server.Stop();

static void SetupDefaultMappings(WireMockServer server)
{
    Console.WriteLine("\nSetting up default example mappings...");
    
    // Example 1: Simple GET endpoint
    server
        .Given(Request.Create().WithPath("/api/hello").UsingGet())
        .RespondWith(Response.Create()
            .WithStatusCode(200)
            .WithHeader("Content-Type", "application/json")
            .WithBody(@"{ ""message"": ""Hello from WireMock!"" }"));
    
    // Example 2: Path with wildcard
    server
        .Given(Request.Create().WithPath("/api/users/*").UsingGet())
        .RespondWith(Response.Create()
            .WithStatusCode(200)
            .WithHeader("Content-Type", "application/json")
            .WithBody(@"{ ""userId"": ""{{request.path.[2]}}"", ""name"": ""User"" }"));
    
    // Example 3: POST endpoint
    server
        .Given(Request.Create().WithPath("/api/users").UsingPost())
        .RespondWith(Response.Create()
            .WithStatusCode(201)
            .WithHeader("Content-Type", "application/json")
            .WithBody(@"{ ""id"": ""123"", ""message"": ""User created"" }"));
    
    // Example 4: DELETE endpoint
    server
        .Given(Request.Create().WithPath("/api/users/*").UsingDelete())
        .RespondWith(Response.Create()
            .WithStatusCode(200)
            .WithHeader("Content-Type", "application/json")
            .WithBody(@"{ ""message"": ""User deleted"" }"));
    
    Console.WriteLine("Default mappings created. Total mappings: {0}", server.Mappings.Count());
}
