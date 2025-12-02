# WireMock Admin Server

A WireMock server with full admin API support for dynamic mapping management.

## Quick Start

```bash
dotnet run
# or specify a port
dotnet run 8080
```

## Admin API Endpoints

Base URL: `http://localhost:8080/__admin`

### Mapping Management

#### Create a Mapping
```bash
curl -X POST http://localhost:8080/__admin/mappings \
  -H "Content-Type: application/json" \
  -d '{ "request": { "method": "GET", "urlPath": "/get/this" }, "response": { "status": 200, "body": "Here it is!" } }'
```

#### Get All Mappings
```bash
curl http://localhost:8080/__admin/mappings
```

#### Get Specific Mapping
```bash
curl http://localhost:8080/__admin/mappings/{guid}
```

#### Delete Specific Mapping
```bash
curl -X DELETE http://localhost:8080/__admin/mappings/{guid}
```

#### Delete All Mappings
```bash
curl -X DELETE http://localhost:8080/__admin/mappings
```

### Request Logging

#### Get All Requests
```bash
curl http://localhost:8080/__admin/requests
```

#### Clear Request Logs
```bash
curl -X DELETE http://localhost:8080/__admin/requests
```

#### Find Requests by Criteria
```bash
curl -X POST http://localhost:8080/__admin/requests/find \
  -H "Content-Type: application/json" \
  -d '{ "method": "GET", "urlPath": "/api/users" }'
```

## Mapping JSON Format

### Basic Mapping
```json
{
  "request": {
    "method": "GET",
    "urlPath": "/api/users"
  },
  "response": {
    "status": 200,
    "body": "Hello World"
  }
}
```

### With Headers
```json
{
  "request": {
    "method": "GET",
    "urlPath": "/api/users"
  },
  "response": {
    "status": 200,
    "headers": {
      "Content-Type": "application/json"
    },
    "body": "{\"users\":[{\"id\":1,\"name\":\"John\"}]}"
  }
}
```

### With URL Pattern (Regex)
```json
{
  "request": {
    "method": "GET",
    "urlPattern": "/api/users/.*"
  },
  "response": {
    "status": 200,
    "body": "User found"
  }
}
```

### With Request Body Matching
```json
{
  "request": {
    "method": "POST",
    "urlPath": "/api/users",
    "bodyPatterns": [
      {
        "contains": "email"
      }
    ]
  },
  "response": {
    "status": 201,
    "body": "{\"id\":123,\"message\":\"User created\"}"
  }
}
```

### With Query Parameters
```json
{
  "request": {
    "method": "GET",
    "urlPath": "/api/search",
    "queryParameters": {
      "query": {
        "equalTo": "test"
      }
    }
  },
  "response": {
    "status": 200,
    "body": "{\"results\":[]}"
  }
}
```

### With Request Headers
```json
{
  "request": {
    "method": "GET",
    "urlPath": "/api/secure",
    "headers": {
      "Authorization": {
        "matches": "Bearer .*"
      }
    }
  },
  "response": {
    "status": 200,
    "body": "{\"secure\":\"data\"}"
  }
}
```

### With Priority (Lower number = higher priority)
```json
{
  "priority": 1,
  "request": {
    "method": "GET",
    "urlPath": "/api/special"
  },
  "response": {
    "status": 200,
    "body": "Special response"
  }
}
```

## Real Examples

### Example 1: Simple Text Response
```bash
curl -X POST http://localhost:8080/__admin/mappings \
  -H "Content-Type: application/json" \
  -d '{"request":{"method":"GET","urlPath":"/hello"},"response":{"status":200,"body":"Hello World"}}'

# Test it
curl http://localhost:8080/hello
```

### Example 2: JSON Response
```bash
curl -X POST http://localhost:8080/__admin/mappings \
  -H "Content-Type: application/json" \
  -d '{"request":{"method":"GET","urlPath":"/api/users"},"response":{"status":200,"headers":{"Content-Type":"application/json"},"body":"{\"users\":[{\"id\":1,\"name\":\"John\"}]}"}}'

# Test it
curl http://localhost:8080/api/users
```

### Example 3: POST Endpoint
```bash
curl -X POST http://localhost:8080/__admin/mappings \
  -H "Content-Type: application/json" \
  -d '{"request":{"method":"POST","urlPath":"/api/users"},"response":{"status":201,"headers":{"Content-Type":"application/json"},"body":"{\"id\":999,\"message\":\"User created\"}"}}'

# Test it
curl -X POST http://localhost:8080/api/users -d '{"name":"Jane"}'
```

### Example 4: Wildcard Path
```bash
curl -X POST http://localhost:8080/__admin/mappings \
  -H "Content-Type: application/json" \
  -d '{"request":{"method":"GET","urlPattern":"/api/users/[0-9]+"},"response":{"status":200,"body":"{\"id\":1,\"name\":\"User\"}"}}'

# Test it
curl http://localhost:8080/api/users/123
```

### Example 5: Delayed Response
```bash
curl -X POST http://localhost:8080/__admin/mappings \
  -H "Content-Type: application/json" \
  -d '{"request":{"method":"GET","urlPath":"/slow"},"response":{"status":200,"body":"Slow response","fixedDelayMilliseconds":3000}}'

# Test it (waits 3 seconds)
curl http://localhost:8080/slow
```

## Important Notes

- **Always include `-H "Content-Type: application/json"`** header in POST requests
- Use **`urlPath`** for exact path matching
- Use **`urlPattern`** for regex pattern matching
- Use **`url`** for exact URL matching (including query params)
- Response body must be a string (escape quotes for JSON)
- Lower priority number = higher priority (default is 0)

## Default Mappings

The server starts with these example mappings:
- `GET /api/hello` - Simple hello message
- `GET /api/users/*` - User by ID with wildcard
- `POST /api/users` - Create user
- `DELETE /api/users/*` - Delete user

## Troubleshooting

### "No matching mapping found"
1. Check if you included the `Content-Type: application/json` header
2. Verify you're using `urlPath`, `urlPattern`, or `url` (not just any field name)
3. Check the method matches (GET, POST, etc.)
4. View all mappings: `curl http://localhost:8080/__admin/mappings`

### Mapping Created but 404 on Request
1. Check the exact path you're requesting matches the mapping
2. Check the HTTP method matches
3. View request logs: `curl http://localhost:8080/__admin/requests`
4. Check if a higher priority mapping is matching first

## Resources

- [WireMock.Net Documentation](https://github.com/WireMock-Net/WireMock.Net/wiki)
- [WireMock Admin API](https://wiremock.org/docs/api/)
