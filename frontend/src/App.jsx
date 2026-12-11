import { useEffect, useMemo, useState } from 'react'
import { api, API_BASE_URL } from './services/api'
import {
  Activity, AlertTriangle, ArrowDownRight, ArrowRight, ArrowUpRight,
  Bell, Building2, CalendarDays, Check, ChevronDown, ChevronLeft,
  ChevronRight, CircleHelp, Cloud, Droplets, Gauge, Home, Leaf,
  Lightbulb, LogOut, Menu, Moon, MoreHorizontal, Search, Settings,
  ShieldCheck, SlidersHorizontal, Sparkles, Thermometer, TrendingUp,
  Users, Wind, Zap, X, Cpu, FileText, Play, Power, LayoutDashboard
} from 'lucide-react'
import {
  Area, AreaChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis
} from 'recharts'

function Brand() {
  return <div className="brand">
    <div className="brand-mark"><Building2 size={25}/><span className="brand-leaf"><Leaf size={13}/></span></div>
    <div><b>nex<span>ora</span></b><small>SMART BUILDING OS</small></div>
  </div>
}
function NavItem({ icon: Icon, label, active, count, onClick }) {
  return <button className={`nav-item ${active ? 'active' : ''}`} onClick={onClick}>
    <Icon size={18}/><span>{label}</span>{count ? <i>{count}</i> : null}
  </button>
}
function Metric({ icon: Icon, label, value, change, tone, note }) {
  return <div className="metric glass-card">
    <div className={`metric-icon ${tone}`}><Icon size={21}/></div>
    <div className="metric-copy"><span>{label}</span><strong>{value}</strong><small className={change.startsWith('↓') ? 'positive' : 'positive'}>{change} <em>{note}</em></small></div>
    <div className={`sparkline ${tone}`}><svg viewBox="0 0 100 36" preserveAspectRatio="none"><path d="M0 30 C12 28 13 18 25 22 S40 31 52 17 S72 20 82 9 S93 12 100 2" /></svg></div>
  </div>
}
function BuildingScene({ roomCount = 0, deviceCount = 0 }) {
  return <div className="scene">
    <div className="scene-grid"></div><div className="scene-orb orb-one"></div><div className="scene-orb orb-two"></div>
    <div className="scene-city"><i/><i/><i/><i/><i/><i/><i/><i/></div>
    <div className="scene-building">
      <div className="building-roof"></div>
      <div className="building-floor floor-top"><span/><span/><span/><span/></div>
      <div className="building-floor floor-mid"><span/><span/><span/><span/></div>
      <div className="building-floor floor-low"><span/><span/><span/><span/></div>
      <div className="building-base"></div>
    </div>
    <div className="scene-ring ring-a"></div><div className="scene-ring ring-b"></div>
    <div className="scene-label label-temp"><Home size={15}/><b>{roomCount}</b><small>Connected rooms</small></div>
    <div className="scene-label label-air"><Cpu size={15}/><b>{deviceCount}</b><small>Registered devices</small></div>
    <div className="scene-caption"><span className="live-dot"></span> LIVE BUILDING VIEW <span>·</span> ALEXANDRIA, EG</div>
  </div>
}
function FloorPlan({ selectedRoom, setSelectedRoom, rooms = [] }) {
  const positions = [
    { x: 15, y: 17, w: 31, h: 36 },
    { x: 48, y: 17, w: 34, h: 36 },
    { x: 15, y: 56, w: 31, h: 27 },
    { x: 48, y: 56, w: 34, h: 27 },
  ]
  return <div className="floorplan-wrap">
    <div className="floorplan" role="img" aria-label="Interactive floor plan">
      {rooms.slice(0,4).map((r, i) => <button key={r.id} className={`room room-${i} ${selectedRoom === r.id ? 'room-selected' : ''}`} style={{left:`${positions[i].x}%`,top:`${positions[i].y}%`,width:`${positions[i].w}%`,height:`${positions[i].h}%`}} onClick={() => setSelectedRoom(r.id)}>
        <span className="room-furniture">{['▤  ▫','▰  ◫','▦  ▫','◉  ▱'][i]}</span>
        <b>{r.name}</b><small>{r.devices?.length ?? 0} devices</small>
        <i className={`room-dot ${r.devices?.some(d => d.status === 'Fault') ? 'amber' : ''}`}></i>
      </button>)}
      <div className="plan-corridor">MAIN CORRIDOR</div>
    </div>
    <div className="floor-legend"><span><i className="legend-dot green"></i>Online</span><span><i className="legend-dot amber"></i>Needs attention</span><span><i className="legend-dot gray"></i>Offline</span></div>
  </div>
}
function ChartTooltip({ active, payload, label }) {
  if (!active || !payload?.length) return null
  return <div className="chart-tooltip"><small>{label}</small><b>{payload[0].value} kWh</b></div>
}
function App() {
  const [page, setPage] = useState('Dashboard')
  const [devices, setDevices] = useState([])
  const [alerts, setAlerts] = useState([])
  const [selectedRoom, setSelectedRoom] = useState('living')
  const [period, setPeriod] = useState('This week')
  const [search, setSearch] = useState('')
  const [mobileNav, setMobileNav] = useState(false)
  const [toast, setToast] = useState('')
  const [simulating, setSimulating] = useState(false)
  const [floor, setFloor] = useState('Ground floor')
  const [building, setBuilding] = useState(null)
  const [rooms, setRooms] = useState([])
  const [floors, setFloors] = useState([])
  const [energyTotal, setEnergyTotal] = useState(null)
  const [readings, setReadings] = useState([])
  const [predictions, setPredictions] = useState([])
  const [reports, setReports] = useState([])
  const [scores, setScores] = useState([])
  const [apiState, setApiState] = useState('connecting')
  const [apiError, setApiError] = useState('')
  const [busy, setBusy] = useState(false)
  const [authOpen, setAuthOpen] = useState(false)
  const [authMode, setAuthMode] = useState('login')
  const [authForm, setAuthForm] = useState({ name: '', email: '', password: '' })
  const [currentUser, setCurrentUser] = useState(() => {
    try { return JSON.parse(localStorage.getItem('smart-building-user') || 'null') } catch { return null }
  })
  const [predictionMethod, setPredictionMethod] = useState('average')
  const [lastPrediction, setLastPrediction] = useState(null)
  const [lastReport, setLastReport] = useState(null)
  const refreshData = async () => {
    setApiState('connecting')
    setApiError('')
    try {
      const [buildingRows, floorRows, roomRows, deviceRows, alertRows] = await Promise.all([
        api.buildings(), api.floors(), api.rooms(), api.devices(), api.alerts()
      ])
      const selectedBuilding = buildingRows?.[0] || null
      setBuilding(selectedBuilding)
      setFloors(floorRows || [])
      setRooms(roomRows || []); if (roomRows?.length) setSelectedRoom(roomRows[0].id)
      const mappedDevices = (deviceRows || []).map(d => {
        const type = d.typeName || 'Device'
        const roomName = d.roomName || 'Unassigned'
        const Icon = /meter/i.test(type) ? Gauge : /light/i.test(type) ? Lightbulb : /air|climate/i.test(type) ? Wind : Activity
        return { id: d.id, name: `${d.vendor || type} ${type}`, room: roomName, type, status: d.status, serial: d.serial, icon: Icon, roomId: d.roomId }
      })
      setDevices(mappedDevices)
      setAlerts((alertRows || []).filter(a => (a.status || '').toLowerCase() === 'open').map(a => ({
        id: a.id, title: a.message, detail: `${a.deviceSerial || `Device ${a.deviceId}`} · ${a.severity || 'Alert'}`,
        time: a.createdAt ? new Date(a.createdAt).toLocaleString() : 'Recently',
        level: /critical|high/i.test(a.severity || '') ? 'critical' : /warning|medium/i.test(a.severity || '') ? 'warning' : 'info',
        status: a.status
      })))
      setApiState('connected')
      if (selectedBuilding) {
        const from = new Date(Date.now() - 90 * 86400000).toISOString().slice(0,10)
        const to = new Date().toISOString().slice(0,10)
        const optional = await Promise.allSettled([
          api.buildingEnergy(selectedBuilding.id, from, to),
          ...mappedDevices.filter(d => /meter/i.test(d.type)).map(d => api.readings(d.id)),
          api.predictions(selectedBuilding.id),
          api.reports(selectedBuilding.id),
          api.scores(selectedBuilding.id)
        ])
        if (optional[0]?.status === 'fulfilled') setEnergyTotal(optional[0].value?.totalConsumption ?? 0)
        const meterReadings = optional.slice(1, 1 + mappedDevices.filter(d => /meter/i.test(d.type)).length)
          .filter(x => x.status === 'fulfilled').flatMap(x => x.value || [])
        setReadings(meterReadings)
        const offset = 1 + mappedDevices.filter(d => /meter/i.test(d.type)).length
        if (optional[offset]?.status === 'fulfilled') setPredictions(optional[offset].value || [])
        if (optional[offset + 1]?.status === 'fulfilled') setReports(optional[offset + 1].value || [])
        if (optional[offset + 2]?.status === 'fulfilled') setScores(optional[offset + 2].value || [])
      }
    } catch (error) {
      setApiState('offline')
      setApiError(error.message || 'Could not connect to the backend.')
    }
  }
  useEffect(() => { refreshData() }, [])
  const online = devices.filter(d => d.status === 'On').length
  const filteredDevices = useMemo(() => devices.filter(d => `${d.name} ${d.room} ${d.serial}`.toLowerCase().includes(search.toLowerCase())), [devices, search])
  const notify = (message) => { setToast(message); window.clearTimeout(window.__toastTimer); window.__toastTimer = window.setTimeout(() => setToast(''), 2600) }
  const toggleDevice = async id => {
    const device = devices.find(d => d.id === id)
    if (!device) return
    try { await api.turnDevice(id, device.status === 'On' ? 'Off' : 'On'); await refreshData(); notify('Device status updated in the database.') }
    catch (e) { notify(`Device update failed: ${e.message}`) }
  }
  const closeAlert = async id => {
    try { await api.updateAlert(id, 'Closed'); await refreshData(); notify('Alert closed successfully.') }
    catch (e) { notify(`Could not update alert: ${e.message}`) }
  }
  const runPrediction = async () => {
    if (!building) return
    setBusy(true)
    try { const result = await api.createPrediction(building.id, predictionMethod); setLastPrediction(result); await refreshData(); notify('Prediction saved successfully.') }
    catch (e) { notify(`Prediction failed: ${e.message}`) }
    finally { setBusy(false) }
  }
  const generateReport = async () => {
    if (!building) return
    setBusy(true)
    try { const result = await api.createReport(building.id); setLastReport(result); await refreshData(); notify('Report generated from live database readings.') }
    catch (e) { notify(`Report failed: ${e.message}`) }
    finally { setBusy(false) }
  }
  const calculateScore = async () => {
    if (!building) return
    setBusy(true)
    try { await api.calculateScore(building.id); await refreshData(); notify('Building score calculated.') }
    catch (e) { notify(`Score calculation failed: ${e.message}`) }
    finally { setBusy(false) }
  }
  const submitAuth = async (event) => {
    event.preventDefault(); setBusy(true)
    try {
      if (authMode === 'register') {
        await api.register(authForm.name, authForm.email, authForm.password)
        setAuthMode('login'); notify('Account created. Sign in to continue.')
      } else {
        const result = await api.login(authForm.email, authForm.password)
        localStorage.setItem('smart-building-token', result.token)
        localStorage.setItem('smart-building-user', JSON.stringify(result.user))
        setCurrentUser(result.user); setAuthOpen(false); notify(`Welcome, ${result.user.name}`)
      }
    } catch (e) { notify(e.message) }
    finally { setBusy(false) }
  }
  const signOut = () => { localStorage.removeItem('smart-building-token'); localStorage.removeItem('smart-building-user'); setCurrentUser(null); notify('Signed out.') }
  const weeklyLive = useMemo(() => {
    const days = [...Array(7)].map((_, i) => { const d = new Date(); d.setDate(d.getDate() - (6-i)); return d })
    return days.map(d => {
      const key = d.toISOString().slice(0,10)
      const value = readings.filter(r => String(r.ts).slice(0,10) === key && String(r.unit).toLowerCase() === 'kwh').reduce((sum,r) => sum + Number(r.value || 0), 0)
      return { day: d.toLocaleDateString('en-US',{weekday:'short'}), usage: Number(value.toFixed(1)) }
    })
  }, [readings])
  const weeklyChart = weeklyLive
  const totalDevices = devices.length
  const roomsWithDevices = rooms.map(r => ({...r, devices: devices.filter(d => d.roomId === r.id)}))
  const selectedRoomName = rooms.find(r => r.id === Number(selectedRoom))?.name || ({living:'Living room',office:'Office',meeting:'Meeting room',utility:'Utility room'})[selectedRoom] || 'Select a room'

  const nav = [
    ['Dashboard', LayoutDashboard], ['Buildings', Building2], ['Devices', Cpu],
    ['Energy', Zap], ['Predictions', TrendingUp], ['Alerts', Bell],
    ['Reports', FileText], ['Settings', Settings],
  ]
  const title = page === 'Dashboard' ? 'Command center' : page
  return <div className="app-shell">
    <aside className={`sidebar ${mobileNav ? 'sidebar-open' : ''}`}>
      <Brand/>
      <div className="workspace"><span className="workspace-icon"><Building2 size={15}/></span><div><b>{building?.name || 'Smart Building'}</b><small>{building?.address || 'Live workspace'}</small></div><ChevronDown size={14}/></div>
      <div className="nav-label">WORKSPACE</div>
      <nav>{nav.map(([label, Icon]) => <NavItem key={label} icon={Icon} label={label} active={page === label} count={label === 'Alerts' && alerts.length ? alerts.length : null} onClick={() => {setPage(label);setMobileNav(false)}} />)}</nav>
      <div className="sidebar-bottom">
        <div className="eco-card"><div className="eco-icon"><Leaf size={18}/></div><b>Building greener.</b><p>Smarter decisions today create a lighter footprint tomorrow.</p><div className="eco-progress"><span/></div><small>Energy goal <b>72%</b></small></div>
        <div className="profile-mini" onClick={() => currentUser ? signOut() : setAuthOpen(true)} style={{cursor:"pointer"}}><div className="avatar">{(currentUser?.name || "G").slice(0,1).toUpperCase()}</div><div><b>{currentUser?.name || "Guest"}</b><small>{currentUser?.role || "Connect account"}</small></div><MoreHorizontal size={17}/></div>
      </div>
    </aside>
    {mobileNav && <button className="mobile-scrim" onClick={() => setMobileNav(false)} aria-label="Close menu"/>}
    <main className="main">
      <header className="topbar">
        <button className="mobile-menu icon-button" onClick={() => setMobileNav(true)}><Menu size={19}/></button>
        <div className="crumb"><span>Workspace</span><ChevronRight size={14}/><b>{title}</b></div>
        <div className="top-actions">
          <label className="searchbox"><Search size={16}/><input placeholder="Search devices, rooms..." value={search} onChange={e => setSearch(e.target.value)}/><kbd>⌘ K</kbd></label>
          <button className="icon-button" onClick={() => notify('You are all caught up.')}><Bell size={18}/>{alerts.length > 0 && <i className="notification-dot"/>}</button>
          <div className="top-divider"></div><button className="user-chip" onClick={() => currentUser ? signOut() : setAuthOpen(true)}><div className="avatar">{(currentUser?.name || "G").slice(0,1).toUpperCase()}</div><div><b>{currentUser?.name || "Connect"}</b><small>{currentUser?.role || "Sign in"}</small></div><ChevronDown size={14}/></button>
        </div>
      </header>
      <div className="content">
        <div className={`api-status ${apiState}`}><i/>{apiState === 'connected' ? `Backend connected · ${API_BASE_URL}` : apiState === 'offline' ? `Backend unavailable · ${apiError}` : 'Connecting to Smart Building API…'}<button onClick={refreshData}>Refresh</button></div>
        <div className="page-heading"><div><div className="eyebrow"><span className="live-dot"/> SYSTEM OVERVIEW <span className="eyebrow-line"/></div><h1>{title}<span className="heading-period">.</span></h1><p>Here’s what’s happening across your building today.</p></div><div className="heading-actions"><button className="outline-button"><CalendarDays size={15}/> Dec 11, 2026 <ChevronDown size={14}/></button><button className="primary-button" onClick={generateReport} disabled={busy}><Sparkles size={15}/> Generate report</button></div></div>
        {page === 'Dashboard' ? <>
          <section className="metrics-grid">
            <Metric icon={Zap} label="Total energy usage" value={`${energyTotal == null ? "—" : Number(energyTotal).toFixed(1)} kWh`} change="LIVE" note="last 90 days" tone="violet"/>
            <Metric icon={Leaf} label="Energy saved" value={`${reports[0]?.savedKwh == null ? "—" : Number(reports[0].savedKwh).toFixed(1)} kWh`} change="REPORT" note="saved vs previous month" tone="mint"/>
            <Metric icon={Cloud} label="CO₂ emissions" value="—" change="N/A" note="not calculated by API" tone="blue"/>
            <Metric icon={ShieldCheck} label="Building health" value={`${scores[0]?.score == null ? "—" : Number(scores[0].score).toFixed(1) + "%"}`} change="SCORE" note="latest calculated score" tone="pink"/>
          </section>
          <section className="hero-grid">
            <div className="hero-card glass-card"><div className="hero-top"><div><span className="section-kicker">YOUR BUILDING, AT A GLANCE</span><h2>Good evening, Mariam <span className="wave">✦</span></h2><p>Your building is running smoothly. Here's the live overview.</p></div><span className="online-pill"><i/> All systems operational</span></div><BuildingScene roomCount={rooms.length} deviceCount={devices.length}/></div>
            <div className="chart-card glass-card"><div className="card-heading"><div><span className="section-kicker">PERFORMANCE</span><h3><Zap size={17}/> Energy consumption</h3></div><select value={period} onChange={e => setPeriod(e.target.value)}><option>This week</option><option>This month</option><option>Last 90 days</option></select></div><div className="chart-summary"><b>{weeklyChart.reduce((sum,d)=>sum+d.usage,0).toFixed(1)} <small>kWh</small></b><span className="trend">LIVE</span><small>meter readings · last 7 days</small></div><div className="chart-area"><ResponsiveContainer width="100%" height="100%"><AreaChart data={weeklyChart} margin={{top:10,right:4,left:-22,bottom:0}}><defs><linearGradient id="usageFill" x1="0" y1="0" x2="0" y2="1"><stop offset="0%" stopColor="#8175ff" stopOpacity={0.34}/><stop offset="100%" stopColor="#8175ff" stopOpacity={0}/></linearGradient></defs><CartesianGrid stroke="#293250" strokeDasharray="3 5" vertical={false}/><XAxis dataKey="day" axisLine={false} tickLine={false} tick={{fill:'#77819f',fontSize:10}} dy={9}/><YAxis axisLine={false} tickLine={false} tick={{fill:'#77819f',fontSize:10}}/><Tooltip content={<ChartTooltip/>}/><Area type="monotone" dataKey="usage" stroke="#8a7dff" strokeWidth={2.5} fill="url(#usageFill)" activeDot={{r:5,fill:'#b8aaff',stroke:'#171b38',strokeWidth:3}}/></AreaChart></ResponsiveContainer></div><div className="chart-foot"><span><i className="legend-line violet-line"/> Energy usage</span><span>Peak <b>{Math.max(0,...weeklyChart.map(d=>d.usage)).toFixed(1)} kWh</b></span></div></div>
          </section>
          <section className="lower-grid">
            <div className="panel glass-card floor-panel"><div className="card-heading"><div><span className="section-kicker">SPATIAL OVERVIEW</span><h3><Building2 size={17}/> Building & rooms</h3></div><select value={floor} onChange={e => setFloor(e.target.value)}><option>Ground floor</option><option>Floor 1</option></select></div><div className="floor-subtitle"><span>{floor} · {rooms.length} spaces</span><span className="floor-link" onClick={() => setPage('Buildings')}>Explore building <ArrowRight size={13}/></span></div><FloorPlan selectedRoom={selectedRoom} setSelectedRoom={setSelectedRoom} rooms={roomsWithDevices}/><div className="selected-room"><div className="room-mini-icon"><Home size={17}/></div><div><b>{selectedRoomName}</b><small>Selected space · View room details</small></div><button onClick={() => setPage('Devices')}><ArrowRight size={16}/></button></div></div>
            <div className="panel glass-card device-panel"><div className="card-heading"><div><span className="section-kicker">CONNECTED HARDWARE</span><h3><Cpu size={17}/> Device status</h3></div><button className="text-button" onClick={() => setPage('Devices')}>View all <ArrowRight size={13}/></button></div><div className="device-health"><div className="donut" style={{'--pct':`${online/devices.length*100}%`}}><div><b>{Math.round(online/devices.length*100)}%</b><small>online</small></div></div><div className="device-counts"><div><span><i className="count-dot mint-dot"/> Online</span><b>{online}</b></div><div><span><i className="count-dot gray-dot"/> Offline</span><b>{devices.length-online}</b></div><div><span><i className="count-dot violet-dot"/> Total devices</span><b>{devices.length}</b></div></div></div><div className="device-mini-list">{devices.slice(0,3).map(d => <div key={d.id}><span className="device-mini-name"><d.icon size={14}/>{d.name}</span><span className={`status-text ${d.status==='On'?'is-on':'is-off'}`}><i/>{d.status}</span></div>)}</div></div>
            <div className="panel glass-card prediction-panel"><div className="card-heading"><div><span className="section-kicker">AI-POWERED INSIGHT</span><h3><Sparkles size={17}/> Energy forecast</h3></div><span className="ai-tag">AI MODEL</span></div><div className="forecast-value"><b>{predictions[0]?.predictedKwh == null ? "—" : Number(predictions[0].predictedKwh).toFixed(1)} <small>kWh</small></b><span className="trend">{predictions[0]?.method || "No prediction"}</span></div><p className="muted">Latest saved monthly forecast</p><div className="forecast-chart"><ResponsiveContainer width="100%" height="100%"><AreaChart data={predictions.slice(0,6).map((p,i)=>({day:new Date(p.period).toLocaleDateString("en-US",{month:"short"}),value:Number(p.predictedKwh)})).reverse()}><defs><linearGradient id="forecastFill" x1="0" y1="0" x2="0" y2="1"><stop offset="0%" stopColor="#35d8bd" stopOpacity={0.22}/><stop offset="100%" stopColor="#35d8bd" stopOpacity={0}/></linearGradient></defs><Area type="monotone" dataKey="value" stroke="#35d8bd" strokeWidth={2.5} fill="url(#forecastFill)" dot={false}/></AreaChart></ResponsiveContainer></div><div className="forecast-bottom"><span><i className="legend-line mint-line"/> Expected usage</span><span>Method <b>{predictions[0]?.method || "—"}</b></span></div></div>
            <div className="panel glass-card alerts-panel"><div className="card-heading"><div><span className="section-kicker">NEEDS YOUR ATTENTION</span><h3><Bell size={17}/> Recent alerts <span className="alert-count">{alerts.length}</span></h3></div><button className="text-button" onClick={() => setPage('Alerts')}>View all <ArrowRight size={13}/></button></div><div className="alert-list">{alerts.slice(0,3).map(a => <div className="alert-row" key={a.id}><div className={`alert-symbol ${a.level}`}>{a.level==='critical'?<AlertTriangle size={15}/>:a.level==='warning'?<Activity size={15}/>:<CircleHelp size={15}/>}</div><div className="alert-text"><b>{a.title}</b><small>{a.detail}</small></div><span className="alert-time">{a.time}</span></div>)}</div>{alerts.length===0 && <div className="empty-state"><Check size={18}/> No active alerts</div>}</div>
          </section>
          <section className="bottom-strip"><div className="bottom-message"><div className="bottom-icon"><Leaf size={18}/></div><div><b>A more efficient building starts with better insight.</b><small>Your energy performance is trending in the right direction this week.</small></div></div><button className="text-button" onClick={() => setPage('Energy')}>Explore energy insights <ArrowRight size={14}/></button></section>
        </> : page === 'Devices' ? <section className="panel glass-card full-panel"><div className="card-heading"><div><span className="section-kicker">CONNECTED HARDWARE</span><h3>All devices <span className="sub-count">{devices.length} total</span></h3></div><button className="outline-button" onClick={() => notify('Device list is up to date.')}><SlidersHorizontal size={15}/> Filter</button></div><div className="table-wrap"><table><thead><tr><th>DEVICE</th><th>ROOM</th><th>SERIAL NUMBER</th><th>STATUS</th><th>CONTROL</th></tr></thead><tbody>{filteredDevices.map(d => <tr key={d.id}><td><span className="table-device"><span className="table-device-icon"><d.icon size={16}/></span><b>{d.name}</b></span></td><td>{d.room}</td><td className="mono">{d.serial}</td><td><span className={`status-text ${d.status==='On'?'is-on':'is-off'}`}><i/>{d.status}</span></td><td><button className={`toggle ${d.status==='On'?'toggle-on':''}`} onClick={() => toggleDevice(d.id)} aria-label={`Turn ${d.name} ${d.status==='On'?'off':'on'}`}><span/></button></td></tr>)}</tbody></table></div></section> : page === 'Alerts' ? <section className="panel glass-card full-panel"><div className="card-heading"><div><span className="section-kicker">SYSTEM NOTIFICATIONS</span><h3>Alerts & events</h3></div><span className="online-pill"><i/> Monitoring active</span></div>{alerts.map(a => <div className="alert-row alert-row-large" key={a.id}><div className={`alert-symbol ${a.level}`}>{a.level==='critical'?<AlertTriangle size={16}/>:a.level==='warning'?<Activity size={16}/>:<CircleHelp size={16}/>}</div><div className="alert-text"><b>{a.title}</b><small>{a.detail}</small></div><span className="alert-time">{a.time}</span><button className="resolve-button" onClick={() => closeAlert(a.id)}><Check size={14}/> Resolve</button></div>)}{alerts.length===0 && <div className="empty-state"><Check size={20}/> All clear. No active alerts.</div>}</section> : page === 'Buildings' ? <section className="panel glass-card full-panel building-detail"><div className="card-heading"><div><span className="section-kicker">PROPERTY OVERVIEW</span><h3>{building?.name || "Smart Building"} · {building?.address || "—"}</h3></div><span className="online-pill"><i/> Operational</span></div><BuildingScene roomCount={rooms.length} deviceCount={devices.length}/><div className="building-facts"><div><small>FLOORS</small><b>{floors.length}</b></div><div><small>ROOMS</small><b>{rooms.length}</b></div><div><small>REGISTERED DEVICES</small><b>{devices.length}</b></div><div><small>BUILDING SCORE</small><b>{scores[0]?.score == null ? "—" : Number(scores[0].score).toFixed(1)}</b></div></div></section> : page === 'Energy' ? <section className="panel glass-card full-panel"><div className="card-heading"><div><span className="section-kicker">LIVE DATABASE READINGS</span><h3>Energy intelligence</h3></div><span className="online-pill"><i/> Connected</span></div><div className="building-facts"><div><small>90-DAY TOTAL</small><b>{energyTotal == null ? "—" : Number(energyTotal).toFixed(2)+" kWh"}</b></div><div><small>METER DEVICES</small><b>{devices.filter(d=>/meter/i.test(d.type)).length}</b></div><div><small>READINGS</small><b>{readings.length}</b></div><div><small>LAST 7 DAYS</small><b>{weeklyChart.reduce((a,d)=>a+d.usage,0).toFixed(2)} kWh</b></div></div><div className="chart-area energy-page-chart"><ResponsiveContainer width="100%" height="100%"><AreaChart data={weeklyChart}><CartesianGrid stroke="#293250" strokeDasharray="3 5" vertical={false}/><XAxis dataKey="day" axisLine={false} tickLine={false} tick={{fill:'#77819f',fontSize:11}}/><YAxis axisLine={false} tickLine={false} tick={{fill:'#77819f',fontSize:11}}/><Tooltip content={<ChartTooltip/>}/><Area type="monotone" dataKey="usage" stroke="#8a7dff" strokeWidth={2.5} fill="#8175ff22"/></AreaChart></ResponsiveContainer></div><div className="table-wrap"><table><thead><tr><th>DEVICE</th><th>ROOM</th><th>STATUS</th><th>RECENT READING</th></tr></thead><tbody>{devices.filter(d=>/meter/i.test(d.type)).map(d=><tr key={d.id}><td>{d.serial}</td><td>{d.room}</td><td>{d.status}</td><td>{readings.filter(r=>r.deviceId===d.id).slice(-1)[0]?.value ?? "—"} kWh</td></tr>)}</tbody></table></div></section>
      : page === 'Predictions' ? <section className="panel glass-card full-panel"><div className="card-heading"><div><span className="section-kicker">PREDICTIVE ANALYTICS</span><h3>Energy predictions</h3></div><span className="ai-tag">BACKEND MODEL</span></div><div className="heading-actions"><select value={predictionMethod} onChange={e=>setPredictionMethod(e.target.value)}><option value="average">Average strategy</option><option value="trend">Trend strategy</option></select><button className="primary-button" onClick={runPrediction} disabled={busy || !building}><Sparkles size={15}/> {busy ? "Calculating…" : "Run prediction"}</button></div>{lastPrediction && <div className="selected-room"><div><b>New forecast: {Number(lastPrediction.predictedKwh).toFixed(2)} kWh</b><small>{lastPrediction.method} · {new Date(lastPrediction.period).toLocaleDateString()}</small></div></div>}<div className="table-wrap"><table><thead><tr><th>PERIOD</th><th>PREDICTED KWH</th><th>ACTUAL KWH</th><th>METHOD</th><th>CREATED</th></tr></thead><tbody>{predictions.map(p=><tr key={p.id}><td>{new Date(p.period).toLocaleDateString()}</td><td>{Number(p.predictedKwh).toFixed(2)}</td><td>{p.actualKwh == null ? "—" : Number(p.actualKwh).toFixed(2)}</td><td>{p.method}</td><td>{new Date(p.createdAt).toLocaleString()}</td></tr>)}</tbody></table></div>{predictions.length===0 && <div className="empty-state">No predictions yet. Run a prediction to create one.</div>}</section>
      : page === 'Reports' ? <section className="panel glass-card full-panel"><div className="card-heading"><div><span className="section-kicker">BUILDING PERFORMANCE</span><h3>Reports & building score</h3></div><button className="primary-button" onClick={generateReport} disabled={busy}><FileText size={15}/> Generate monthly report</button></div><div className="heading-actions"><button className="outline-button" onClick={calculateScore} disabled={busy}>Calculate building score</button>{lastReport && <span className="online-pill"><i/> Report saved</span>}</div><div className="building-facts"><div><small>LATEST TOTAL</small><b>{reports[0]?.totalKwh == null ? "—" : Number(reports[0].totalKwh).toFixed(2)+" kWh"}</b></div><div><small>SAVED ENERGY</small><b>{reports[0]?.savedKwh == null ? "—" : Number(reports[0].savedKwh).toFixed(2)+" kWh"}</b></div><div><small>BUILDING SCORE</small><b>{scores[0]?.score == null ? "—" : Number(scores[0].score).toFixed(1)+"/100"}</b></div><div><small>SCORE HISTORY</small><b>{scores.length}</b></div></div><div className="table-wrap"><table><thead><tr><th>PERIOD</th><th>TOTAL KWH</th><th>SAVED KWH</th></tr></thead><tbody>{reports.map(r=><tr key={r.id}><td>{new Date(r.period).toLocaleDateString()}</td><td>{Number(r.totalKwh).toFixed(2)}</td><td>{Number(r.savedKwh).toFixed(2)}</td></tr>)}</tbody></table></div><div className="table-wrap"><table><thead><tr><th>SCORE PERIOD</th><th>TOTAL</th><th>CONSUMPTION</th><th>UPTIME</th><th>ALERTS</th></tr></thead><tbody>{scores.map(sc=><tr key={sc.id}><td>{new Date(sc.period).toLocaleDateString()}</td><td>{sc.score}</td><td>{sc.consumptionPts}</td><td>{sc.uptimePts}</td><td>{sc.alertsPts}</td></tr>)}</tbody></table></div></section>
      : <section className="panel glass-card full-panel placeholder-page"><div className="placeholder-icon"><Settings/></div><span className="section-kicker">SYSTEM SETTINGS</span><h2>Account & connection</h2><p>API: {API_BASE_URL}</p><p>Backend status: {apiState}</p><button className="primary-button" onClick={refreshData}>Refresh live data <ArrowRight size={15}/></button></section>}
        <footer className="footer"><span>© 2026 NEXORA SMART BUILDING</span><span><i className="live-dot"/> All systems nominal</span><span>Built for a smarter tomorrow</span></footer>
      </div>
    </main>
    {authOpen && <div className="auth-backdrop"><form className="auth-card" onSubmit={submitAuth}><button type="button" className="auth-close" onClick={()=>setAuthOpen(false)}><X size={18}/></button><div className="brand-mark"><Building2 size={25}/></div><span className="section-kicker">NEXORA ACCOUNT</span><h2>{authMode === 'login' ? 'Welcome back' : 'Create your account'}</h2><p>Authenticate with the Smart Building API.</p>{authMode === 'register' && <input required placeholder="Full name" value={authForm.name} onChange={e=>setAuthForm({...authForm,name:e.target.value})}/>}<input required type="email" placeholder="Email address" value={authForm.email} onChange={e=>setAuthForm({...authForm,email:e.target.value})}/><input required type="password" placeholder="Password" value={authForm.password} onChange={e=>setAuthForm({...authForm,password:e.target.value})}/><button className="primary-button" disabled={busy}>{busy ? 'Please wait…' : authMode === 'login' ? 'Sign in' : 'Create account'}</button><button type="button" className="text-button" onClick={()=>setAuthMode(authMode==='login'?'register':'login')}>{authMode==='login' ? 'Need an account? Register' : 'Already registered? Sign in'}</button></form></div>}
    {toast && <div className="toast"><Check size={16}/>{toast}<button onClick={() => setToast('')}><X size={14}/></button></div>}
  </div>
}
export default App
