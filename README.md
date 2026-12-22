# WeatherApp 🌦️

A retro pixel-art cross-platform **Weather Station** application built with **.NET 10.0 MAUI** for the *Cross Platform Application Development* module (Year 2, BSc in Computing in Software Development).

The app retrieves live and forecasted weather data from the **Open-Meteo API**, stores user data and cached forecasts locally in JSON files, and lets users plan outdoor activities and compare weather across favorite cities.

---

## Navigation & App Structure

![WeatherApp Architecture and Navigation Map](docs/WeatherAppDiagram.jpg)


---

## Features

### Home Page (`MainPage`)
- Displays current weather conditions for the selected city (temperature, condition description, feels-like temperature, and last updated timestamp).
- Shows a **5-day forecast table** with high/low temperatures, precipitation probability, and wind speed.
- Features a **dynamic pixel-art character** portrait that adapts to the current weather.
- Includes quick access to **Profile Picture**, **★ Favorites**, **Settings**, **Activity Planner**, **Compare Weather**, and **UPDATE LOCATION**.
- Includes the required clickable **Open-Meteo** attribution link at the bottom of the page.

### Favorites (`FavoritesPage`)
- Browse a list of Irish and international cities (Galway, Dublin, Cork, Limerick, London, Paris, Madrid, New York, São Paulo, Tokyo).
- Toggle the **★** button to add or remove cities from favorites.
- Saved locally in `favourites.json` inside the app's data directory.

### Compare Weather (`ComparePage`)
- Displays the current (base) location alongside favorite cities with current conditions and 5-day forecast tables.
- Includes an **UPDATE FORECASTS** button to refresh cached data.

### Activity Planner (`ActivityPlannerPage` & `ActivityEditPage`)
- Create, edit, delete, and mark planned activities as completed (checkbox state persisted to disk).
- Each activity links to a favorite city, date, and optional notes.
- Fetches a 16-day forecast from Open-Meteo (with a **30-minute in-memory cache** per location) and displays weather status badges (e.g., high rain risk, strong wind, past date, or beyond 15 days).
- Saved locally in `activities.json`.

### Profile Picture (`ProfilePage`)
- Upload a custom avatar image from the device using the **.NET MAUI `FilePicker`**.
- Delete the custom image to revert to the default avatar (`cat_profile.jpeg`).
- Persisted across app restarts.

### Settings (`Settings`)
- **Select Character:** Choose between `CAT` and `ROBOT` to display on the Home Page.
- **Temperature Unit:** Switch between Celsius (`°C`) and Fahrenheit (`°F`).
- **Appearance:** Choose between `AUTO`, `LIGHT`, and `DARK` theme modes.

---

## Project Structure

```text
WeatherApp/
├── docs/
│   └── WeatherAppDiagram.jpg
├── Models/
│   ├── CityLocation.cs
│   ├── CompareCache.cs
│   ├── CompareCityCard.cs
│   ├── ForecastRow.cs
│   ├── PlannedActivity.cs
│   └── WeatherData.cs
├── Pages/
│   ├── ActivityEditPage.xaml / .cs
│   ├── ActivityPlannerPage.xaml / .cs
│   ├── ComparePage.xaml / .cs
│   ├── FavoritesPage.xaml / .cs
│   ├── MainPage.xaml / .cs
│   ├── ProfilePage.xaml / .cs
│   └── Settings.xaml / .cs
├── Platforms/
├── Properties/
├── Resources/
│   ├── AppIcon/
│   ├── Fonts/          # PressStart2P-Regular (PixelTitle), VT323-Regular (PixelText)
│   ├── Images/
│   ├── Raw/
│   └── Splash/
├── App.xaml / .cs
├── AppShell.xaml / .cs
├── MauiProgram.cs
└── WeatherAppTutorial.csproj
```
---

## Tech Stack & Data Source

- **Framework:** .NET 10.0 MAUI (standard MAUI libraries only)
- **Language:** C# / XAML
- **Persistence:** Local JSON files in `FileSystem.Current.AppDataDirectory` (`favourites.json`, `activities.json`, settings, and forecast caches) with safe error handling for missing or corrupted files
- **Weather API:** [Open-Meteo](https://open-meteo.com/) (`/v1/forecast`, no API key required)
  - Weather data by [Open-Meteo.com](https://open-meteo.com/), licensed under **CC BY 4.0**.

---

## How to Run

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/) with the MAUI workload installed (`dotnet workload install maui`).
- Android emulator/device and/or Windows machine (or MacCatalyst on macOS).

### Run on Android
```bash
dotnet build -t:Run -f net10.0-android
```

### Run on Windows
```bash
dotnet build -t:Run -f net10.0-windows10.0.19041.0
```

---

## Author

- **Name:** Claudio Junior
- **Repository:** [github.com/CmxJr/WeatherApp](https://github.com/CmxJr/WeatherApp)