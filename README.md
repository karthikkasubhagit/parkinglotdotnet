# Parking Lot (Dotnet 8)

A .NET 8 port of the parking lot ticketing logic, with in-memory repositories, strategies, and xUnit tests.

## Structure

- `ParkingLot/` - Core domain models, repositories, strategies, services, and controller.
- `ParkingLot.Tests/` - xUnit tests mirroring the Java test cases.
- `ParkingLot.App/` - Small console app to exercise the ticket flow.

## Prerequisites

- .NET SDK 8.x

## Build

```bash
dotnet build ParkingLot.sln
```

## Test

```bash
dotnet test ParkingLot.sln
```

## Run the Console App

```bash
dotnet run --project ParkingLot.App/ParkingLot.App.csproj
```

This seeds a sample parking lot, issues one ticket, and prints the result.

## Run the Minimal API

```bash
dotnet run --project ParkingLot.Api/ParkingLot.Api.csproj
```

Example request:

```bash
curl -X POST http://localhost:5000/tickets \
  -H "Content-Type: application/json" \
  -d '{"gateId":1,"registrationNumber":"KA-01-HH-1234","vehicleType":"CAR"}'
```
