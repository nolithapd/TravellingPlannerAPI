# 🧭 TravelPlannerAPI

TravellingPlannerAPI is a C# ASP.NET Core GraphQL API that integrates with the Open-Meteo API to provide weather information and travel activity recommendations.

It allows consumers to:

- Search for cities dynamically
- Get weather forecasts for selected cities
- Rank activities like skiing, surfing, or sightseeing based on the weather

---

## ⚙️ Project Structure

```text
TravelPlannerAPI/
├── GraphQL/
│   └── Query.cs                
├── Models/
│   ├── GeocodingResponse.cs
│   ├── GeocodingResult.cs
│   ├── WeatherResponse.cs
│   ├── HourlyData.cs
│   ├── Weather.cs
│   └── ActivityRanking.cs
├── Services/
│   └── OpenMeteoService.cs     
├── Program.cs                   
├── TravelPlannerAPI.csproj
└── README.md
```
---

## Setup Instructions

1️⃣ Prerequisites

- Visual Studio 2022 or VS Code
- .NET 6 SDK or later
- Internet connection (for Open-Meteo API calls)

2️⃣ Clone Repository
```text
git clone https://github.com/nolithapd/TravellingPlannerAPI.git
cd TravelPlannerAPI
```

3️⃣ Restore Packages
```text
dotnet restore
```

4️⃣ Run the Application
```text
dotnet run
```
By default, the API will run at:
```text
https://localhost:5001
http://localhost:5000
```
🔍 GraphQL Endpoint

GraphQL Playground (Banana Cake Pop) is available at:
https://localhost:5001/graphql

---
## 📘 Example Queries
## 🔎 Search Cities
```text
query {
  searchCities(input: "Cape Town") {
    name
    country
    latitude
    longitude
  }
}

```
## 🌤 Get Weather
```text
query {
  weather(latitude: -33.918861, longitude: 18.4233, timezone: "Africa/Johannesburg") {
    temperature
    precipitation
    windSpeed
    description
  }
}

```
## 🧭 Plan For City
```text
query {
  planForCity(latitude: -33.918861, longitude: 18.4233, timezone: "Africa/Johannesburg") {
    activity
    score
  }
}
```
---
##🧠 How It Works

- The user queries GraphQL using searchCities, weather, or planForCity.
- OpenMeteoService fetches data from the Open-Meteo API.
- JSON responses are deserialized into C# models.
- PlanForCity calculates activity rankings based on: Temperature, Wind speed and Precipitation

---
## 🛠 Future Improvements

- Add caching for repeated city/weather requests
- Include forecast range selection (hourly, daily)
- Support favorite destinations and user preferences
- Improve activity ranking logic with AI or ML models

  ---
  ## 👨‍💻 Author

Nolitha Portia Dyani
- 💬 Built with ❤️ using C# and GraphQL
