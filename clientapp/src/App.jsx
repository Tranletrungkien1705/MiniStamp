import React, { useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation } from 'react-router-dom'
import { api, getSavedUser, saveUser } from './api'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import { Flash } from './components/UiKit'
import DashboardPage from './pages/DashboardPage'
import StampBatchesPage from './pages/StampBatchesPage'
import InventoryInPage from './pages/InventoryInPage'
import InventoryOutPage from './pages/InventoryOutPage'
import VerifyActivationPage from './pages/VerifyActivationPage'
import DealerDistributionPage from './pages/DealerDistributionPage'
import GenericModulePage from './pages/GenericModulePage'
import ReportsHubPage from './pages/ReportsHubPage'

const CORE_GROUPS = [
  {
    key: 'core',
    title: '1. Nghiệp vụ Cốt lõi (Đa dòng & Popup)',
    items: [
      { to: '/', label: 'Tổng quan MiniStamp', end: true },
      { to: '/stamp-batches', label: 'Sinh lô tem QR & InBrand' },
      { to: '/inventory-in', label: 'Phiếu nhập kho (InvF_InventoryIn)' },
      { to: '/inventory-out', label: 'Xuất kho & Phân phối ĐL (InvOut)' },
      { to: '/dealer-distribution', label: 'Đơn hàng tem & Khuyến mãi' },
      { to: '/verify', label: 'Kích hoạt BH & Tra cứu QR' },
      { to: '/reports', label: 'Trung tâm Báo cáo (Rpt*)', count: REPORTS_CATALOG.length },
    ]
  }
]

function LoginScreen({ onLoggedIn }) {
  const [userCode, setUserCode] = useState('admin@lamthao.vn')
  const [password, setPassword] = useState('123456')
  const [err, setErr] = useState('')
  const [busy, setBusy] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setBusy(true)
    try {
      const r = await api.login({ UserCodeLogin: userCode.trim(), PasswordLogin: password, RememberMe: true, RedirectUrl: '/' })
      saveUser(r)
      onLoggedIn(r)
    } catch (ex) { setErr(ex.message) }
    finally { setBusy(false) }
  }

  return (
    <div className="login-wrap">
      <div className="login-card">
        <h1>MiniStamp</h1>
        <p>Hệ thống Tem QR Chống Giả &amp; Truy Xuất Nguồn Gốc (InBrandCloud V21)</p>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <form onSubmit={submit}>
          <div style={{ marginBottom: 12 }}>
            <label>Tài khoản (UserCode / Email)</label>
            <input required value={userCode} onChange={e => setUserCode(e.target.value)} placeholder="admin@lamthao.vn" style={{ width: '100%' }} />
          </div>
          <div style={{ marginBottom: 16 }}>
            <label>Mật khẩu</label>
            <input type="password" required value={password} onChange={e => setPassword(e.target.value)} placeholder="••••••" style={{ width: '100%' }} />
          </div>
          <button type="submit" className="btn" style={{ width: '100%' }} disabled={busy}>
            {busy ? 'Đang đăng nhập...' : 'Đăng nhập hệ thống'}
          </button>
        </form>
        <div className="muted" style={{ marginTop: 14, fontSize: 12, display: 'flex', justifyContent: 'space-between' }}>
          <span>TK mẫu: <span className="mono">admin@lamthao.vn / 123456</span></span>
          <a href="/Verify" style={{ color: 'var(--primary)' }}>Tra cứu QR công khai</a>
        </div>
      </div>
    </div>
  )
}

function Shell({ user, onLogout }) {
  const [navQuery, setNavQuery] = useState('')
  const [openGroups, setOpenGroups] = useState({
    core: true,
    '2. Sản phẩm, Đại lý & Kho': true,
    '3. Product Center & Phân loại': false,
    '4. Truy xuất Nguồn gốc & Địa bàn': false,
    '5. Hóa đơn, Tích điểm & Hệ thống': false,
  })
  const loc = useLocation()

  const dynamicGroups = useMemo(() => {
    const map = new Map()
    for (const m of CATALOG_REGISTRY) {
      if (!map.has(m.group)) map.set(m.group, [])
      map.get(m.group).push(m)
    }
    return Array.from(map.entries()).map(([title, items]) => ({
      key: title,
      title,
      items: items.map(m => ({ to: `/catalog/${m.id}`, label: m.title, sub: m.code }))
    }))
  }, [])

  const q = navQuery.trim().toLowerCase()
  const filterItems = (items) => {
    if (!q) return items
    return items.filter(it => it.label.toLowerCase().includes(q) || (it.sub || '').toLowerCase().includes(q) || it.to.toLowerCase().includes(q))
  }

  const toggleGroup = (k) => setOpenGroups(p => ({ ...p, [k]: !p[k] }))

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="sidebar-brand">
          <h1>MiniStamp</h1>
          <span>React SPA</span>
        </div>
        <div className="sidebar-search">
          <input
            placeholder="Tìm nhanh phân hệ MiniStamp..."
            value={navQuery}
            onChange={e => setNavQuery(e.target.value)}
          />
        </div>
        <nav className="sidebar-nav">
          {[...CORE_GROUPS, ...dynamicGroups].map(g => {
            const visible = filterItems(g.items)
            if (visible.length === 0) return null
            const isOpen = q ? true : Boolean(openGroups[g.key])
            return (
              <div key={g.key}>
                <div className="nav-group-title" onClick={() => toggleGroup(g.key)}>
                  <span>{g.title}</span>
                  <span>{isOpen ? '▾' : '▸'} {visible.length}</span>
                </div>
                {isOpen && visible.map(it => (
                  <NavLink key={it.to} to={it.to} end={it.end} className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}>
                    <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{it.label}</span>
                    {it.count !== undefined && <span className="cnt">{it.count}</span>}
                  </NavLink>
                ))}
              </div>
            )
          })}
        </nav>
        <div className="sidebar-footer">
          <a href="/Legacy">Chế độ Razor cũ</a>
          <button type="button" className="link-btn" onClick={onLogout}>Đăng xuất ({user?.userCode || 'admin'})</button>
        </div>
      </aside>

      <div className="main-col">
        <header className="topbar">
          <div className="topbar-title">
            <span>Hệ thống Tem QR Chống Giả &amp; Truy Xuất Nguồn Gốc</span>
            <span className="pill">{loc.pathname}</span>
          </div>
          <div className="topbar-actions">
            <NavLink to="/stamp-batches" className="btn ghost sm">+ Sinh lô tem</NavLink>
            <NavLink to="/inventory-out" className="btn ghost sm">+ Xuất kho ĐL</NavLink>
            <NavLink to="/verify" className="btn ghost sm">Kích hoạt &amp; QR</NavLink>
            <NavLink to="/reports" className="btn sm">{REPORTS_CATALOG.length} Báo cáo</NavLink>
          </div>
        </header>
        <main className="content">
          <Outlet />
        </main>
      </div>
    </div>
  )
}

export default function App() {
  const [user, setUser] = useState(() => getSavedUser())

  if (!user) {
    return <LoginScreen onLoggedIn={u => setUser(u)} />
  }

  const handleLogout = () => {
    saveUser(null)
    setUser(null)
  }

  return (
    <Routes>
      <Route element={<Shell user={user} onLogout={handleLogout} />}>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/stamp-batches" element={<StampBatchesPage />} />
        <Route path="/inventory-in" element={<InventoryInPage />} />
        <Route path="/inventory-out" element={<InventoryOutPage />} />
        <Route path="/dealer-distribution" element={<DealerDistributionPage />} />
        <Route path="/verify" element={<VerifyActivationPage />} />
        <Route path="/reports" element={<ReportsHubPage />} />
        <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
        <Route path="*" element={<DashboardPage />} />
      </Route>
    </Routes>
  )
}
