# Nexora Smart Building — Integrated Edition

## Requirements
- .NET 10 SDK
- SQL Server
- Node.js 20+ (recommended)

## 1. Start the backend
1. Open `backend/Smart Building/Smart Building.csproj` in Visual Studio.
2. Check `appsettings.json` and update `ConnectionStrings:DefaultConnection` if your SQL Server instance is not `Server=.`.
3. Ensure the database schema is created. If this is a fresh database, open Package Manager Console and run:
   `Update-Database`
4. Run the API using the **http** profile. The API listens at `http://localhost:5077`.
5. Swagger is available at `https://localhost:7087/swagger` when using the https profile, or the configured development Swagger URL.

The backend has a development CORS policy for Vite at `http://localhost:5173` and `http://127.0.0.1:5173`.

## 2. Start the frontend
Open a terminal in the `frontend` folder:

```bash
npm install
npm run dev
```

Open `http://localhost:5173`.

The default API URL is `http://localhost:5077`. To change it, copy `.env.example` to `.env` and set `VITE_API_BASE_URL` to your backend URL, then restart Vite.

## Connected features
- Live buildings, floors, rooms, devices, and alerts
- Device ON/OFF controls persisted through the API
- Alerts close/reopen status updates persisted through the API
- 90-day building energy total and 7-day meter reading chart
- Prediction generation and history (`average` / `trend`)
- Monthly reports and building score calculation/history
- Register/login using `/api/auth/register` and `/api/auth/login`

## Notes
- The dashboard's CO₂ metric is intentionally shown as unavailable because the current backend does not expose a CO₂ calculation endpoint.
- Login is wired to the existing authentication endpoints. The current backend controllers do not apply `[Authorize]` to the data endpoints, so signing in is not yet required to access dashboard data.
- No database tables or records are deleted by the frontend. Device and alert actions only update the selected record through existing API endpoints.
- The floor visualization is a 2D interactive floor plan based on the rooms returned by the API; it is not a 3D building model.
