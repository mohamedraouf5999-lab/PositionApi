# Positions API

This is a simple ASP.NET Core Web API for managing geographic positions and calculating distances between them.

## Features

* Add a new position
* Retrieve all positions
* Calculate distance between a position and all other positions
* Input validation
* Prevent duplicate position names

## Technologies

* .NET 8 Web API
* C#
* SQL Server
* ADO.NET
* Swagger (OpenAPI)

## Database

Table structure:


CREATE TABLE positions (
    pos_name NVARCHAR(64) PRIMARY KEY,
    pos_lat FLOAT NOT NULL,
    pos_lon FLOAT NOT NULL
);


## API Endpoints

### Get all positions

GET /api/positions

### Add a new position

POST /api/positions

Example request body:


{
  "name": "Cairo",
  "lat": 30.0444,
  "lon": 31.2357
}


### Get distance

GET /api/positions/{name}/distance

Example:
GET /api/positions/Cairo/distance

## Distance Calculation

Distance is calculated using the Haversine formula.

## Validation

* Name must not be empty
* Latitude must be between -90 and 90
* Longitude must be between -180 and 180
* Position name must be unique

## How to Run

1. Clone the repository
2. Update the connection string in appsettings.json
3. Run the project
dotnet run


4. Open Swagger:

http://localhost:5252/swagger

## Author:
Mohamed Raouf
