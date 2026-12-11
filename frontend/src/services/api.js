const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

async function request(path, options = {}) {
  const token = localStorage.getItem('smart-building-token')
  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers: {
      ...(options.body ? { 'Content-Type': 'application/json' } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  })
  const raw = await response.text()
  let data = null
  try { data = raw ? JSON.parse(raw) : null } catch { data = raw }
  if (!response.ok) {
    const message = typeof data === 'string' ? data : data?.message || data?.title || `Request failed (${response.status})`
    throw new Error(message)
  }
  return data
}

const query = (params) => new URLSearchParams(params).toString()
export const api = {
  health: () => fetch(`${API_BASE_URL}/api/buildings`).then(r => { if (!r.ok) throw new Error(`API returned ${r.status}`); return r.json() }),
  login: (email, password) => request('/api/auth/login', { method: 'POST', body: JSON.stringify({ email, password }) }),
  register: (name, email, password) => request('/api/auth/register', { method: 'POST', body: JSON.stringify({ name, email, password }) }),
  buildings: () => request('/api/buildings'),
  floors: () => request('/api/floors'),
  rooms: () => request('/api/rooms'),
  devices: () => request('/api/devices'),
  alerts: () => request('/api/alerts'),
  readings: (deviceId) => request(`/api/devicereadings/${deviceId}`),
  buildingEnergy: (id, from, to) => request(`/api/energy/building/${id}?${query({ from, to })}`),
  latestReading: (deviceId) => request(`/api/energy/latest/${deviceId}`),
  turnDevice: (id, status) => request(`/api/devices/${id}/${status === 'On' ? 'on' : 'off'}`, { method: 'POST' }),
  updateAlert: (id, status) => request(`/api/alerts/${id}/status`, { method: 'PUT', body: JSON.stringify(status) }),
  predictions: (buildingId) => request(`/api/predictions/${buildingId}`),
  createPrediction: (buildingId, method = 'average') => request(`/api/predictions/${buildingId}?method=${method}`, { method: 'POST' }),
  reports: (buildingId) => request(`/api/reports/${buildingId}`),
  createReport: (buildingId) => request(`/api/reports/${buildingId}`, { method: 'POST' }),
  scores: (buildingId) => request(`/api/reports/${buildingId}/score`),
  calculateScore: (buildingId) => request(`/api/reports/${buildingId}/score`, { method: 'POST' }),
}
export { API_BASE_URL }
