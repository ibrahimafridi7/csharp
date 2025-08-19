# RadarDashboard

## Overview
RadarDashboard is a Blazor Server application designed for tracking radar targets. It provides a user-friendly interface to visualize radar data, manage settings, and monitor active targets in real-time.

## Features
- **Real-time Radar Visualization**: Displays radar targets on a map with their respective angles and distances.
- **Target Management**: Lists active radar targets with details such as Id, Angle, Distance, and Speed.
- **Settings Configuration**: Allows users to configure application settings related to radar tracking.
- **Responsive Design**: Built with TailwindCSS for a modern and responsive user interface.

## Project Structure
```
RadarDashboard
├── src
│   ├── RadarDashboard
│   │   ├── Program.cs
│   │   ├── Startup.cs
│   │   ├── App.razor
│   │   ├── MainLayout.razor
│   │   ├── Pages
│   │   │   ├── Index.razor
│   │   │   ├── Dashboard.razor
│   │   │   └── Settings.razor
│   │   ├── Components
│   │   │   ├── RadarMap.razor
│   │   │   ├── Sidebar.razor
│   │   │   └── TrackerList.razor
│   │   ├── Services
│   │   │   └── RadarService.cs
│   │   ├── Models
│   │   │   └── RadarTrack.cs
│   │   ├── wwwroot
│   │   │   ├── css
│   │   │   │   └── tailwind.css
│   │   │   └── js
│   │   │       └── radar.js
│   │   └── appsettings.json
│   └── RadarDashboard.Tests
│       └── RadarServiceTests.cs
├── tailwind.config.js
├── package.json
└── README.md
```

## Setup Instructions
1. Clone the repository:
   ```
   git clone <repository-url>
   ```
2. Navigate to the project directory:
   ```
   cd RadarDashboard
   ```
3. Install the required npm packages:
   ```
   npm install
   ```
4. Build the TailwindCSS styles:
   ```
   npm run build
   ```
5. Run the application:
   ```
   dotnet run --project src/RadarDashboard/RadarDashboard.csproj
   ```

## Deployment
To deploy the RadarDashboard application, ensure that the server environment has the .NET 8 SDK installed. You can publish the application using the following command:
```
dotnet publish -c Release -o ./publish
```
Then, deploy the contents of the `./publish` directory to your web server.

## Screenshots
(Include sample screenshots of the application here)

## License
This project is licensed under the MIT License. See the LICENSE file for details.