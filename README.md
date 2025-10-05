# OSRM HTTP API for .NET

This project exposes the [OSRM HTTP API](http://project-osrm.org/docs/v5.5.1/api/) in C#.  
Plug your own routing engine behind the API for full OSRM compatibility.

## Features

- OSRM endpoints: `/route`, `/table`, `/nearest`, etc.
- C# models for all OSRM request/response types
- Snake_case JSON output for API compatibility
- Ready to extend with your own engine logic
- Swagger UI for quick API testing

## Usage

1. Clone this repo.
2. Add your routing logic into the controller methods.
3. Run:
    ```sh
    dotnet run
    ```
4. Browse [http://localhost:5000/swagger](http://localhost:5000/swagger) for documentation and testing.

## References

- [Project OSRM HTTP API Docs](http://project-osrm.org/docs/v5.5.1/api/)