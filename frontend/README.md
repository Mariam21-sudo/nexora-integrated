# Nexora Smart Building Frontend

A React + Vite dashboard preview for the Smart Building backend.

## Run locally
1. Install Node.js (LTS).
2. Extract this folder.
3. Open a terminal in this folder and run:

```bash
npm install
npm run dev
```

4. Open the local URL printed by Vite (usually http://localhost:5173).

## What's included
- Responsive dark futuristic dashboard
- Building overview visual and interactive floor plan
- Energy consumption and forecast charts
- Device list with local on/off controls
- Alerts with resolve actions
- Buildings, Energy, Predictions, Reports and Settings navigation
- API helper in `src/services/api.js`

## Backend connection
The UI currently uses sample data so it can be previewed immediately without requiring the API to be running.
To configure the API base URL, create `.env` in the project root:

```env
VITE_API_BASE_URL=https://localhost:7001
```

Update the API route mappings in `src/services/api.js` to match the exact routes in your Swagger document. The current API routes are only starter mappings; device toggling, report generation, predictions and authentication need their actual backend request contracts connected.
