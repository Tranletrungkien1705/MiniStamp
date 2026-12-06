/**
 * App.jsx — Khung ứng dụng quản trị InBrand QR Shield (Chống giả, Bảo hành điện tử & Truy xuất nguồn gốc).
 * Bao gồm Sidebar phân nhóm có Icon SVG, Topbar dính với Breadcrumb động, và Command Palette (Ctrl+K).
 */
import React, { useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { api, getSavedUser, saveUser } from './api'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
import { Flash } from './components/UiKit'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import DashboardPage from './pages/DashboardPage'
import DealerDistributionPage from './pages/DealerDistributionPage'
import GenericModulePage from './pages/GenericModulePage'
import InventoryInPage from './pages/InventoryInPage'
import InventoryOutPage from './pages/InventoryOutPage'
import LicenseTemplatesPage from './pages/LicenseTemplatesPage'
import MediaLibraryPage from './pages/MediaLibraryPage'
import ReportsHubPage from './pages/ReportsHubPage'
import StampBatchesPage from './pages/StampBatchesPage'
import VerifyActivationPage from './pages/VerifyActivationPage'

const CORE_GROUPS = [
  {
    key: 'core',
    title: '1. Nghiệp vụ Cốt lõi',
    icon: 'shield',
    items: [
      { to: '/', label: 'Tổng quan Điều hành', icon: 'dashboard', end: true },
      { to: '/stamp-batches', label: 'Lô tem QR & Thiết kế Mẫu', icon: 'qr' },
      { to: '/inventory-in', label: 'Phiếu nhập kho', icon: 'warehouse' },
      { to: '/inventory-out', label: 'Xuất kho & Xuất chéo ĐL', icon: 'car' },
      { to: '/dealer-distribution', label: 'Đơn đặt hàng & Khuyến mãi', icon: 'order' },
      { to: '/verify', label: 'Xác thực QR & Bảo hành GPS', icon: 'shield' },
      { to: '/media', label: 'Thư viện Media & Mẫu tem', icon: 'image' },
      { to: '/license-templates', label: 'Bản quyền, Mẫu HĐ & Email', icon: 'key' },
      { to: '/reports', label: 'Trung tâm Báo cáo', icon: 'chart', count: REPORTS_CATALOG.length },
    ]
  }
]

const GROUP_ICONS = {
  '2. Sản phẩm, Đại lý & Kho': 'layers',
  '3. Product Center & Phân loại': 'wrench',
  '4. Truy xuất Nguồn gốc & Địa bàn': 'map',
  '5. Hóa đơn, Tích điểm & Hệ thống': 'settings',
}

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
        <div className="login-logo">
          <div className="brand-mark"><Icon name="shield" size={20} /></div>
          <div>
            <h1>InBrand QR Shield</h1>
            <div className="muted">Nền tảng Chống giả &amp; Bảo hành Điện tử</div>
          </div>
        </div>
        <p>Đăng nhập hệ thống quản trị phát hành tem xác thực, phân phối đại lý và truy xuất nguồn gốc.</p>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <form onSubmit={submit}>
          <div style={{ marginBottom: 12 }}>
            <label>Tài khoản (UserCode / Email)</label>
            <input required value={userCode} onChange={e => setUserCode(e.target.value)} placeholder="admin@lamthao.vn" />
          </div>
          <div style={{ marginBottom: 16 }}>
            <label>Mật khẩu</label>
            <input type="password" required value={password} onChange={e => setPassword(e.target.value)} placeholder="••••••" />
          </div>
          <button type="submit" className="btn" style={{ width: '100%' }} disabled={busy}>
            {busy ? 'Đang xác thực...' : 'Đăng nhập hệ thống'}
          </button>
        </form>
        <div className="muted" style={{ marginTop: 14, fontSize: 12, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <span>TK mẫu: <span className="mono">admin@lamthao.vn / 123456</span></span>
          <a href="/Verify" style={{ color: 'var(--brand)', fontWeight: 600 }}>Tra cứu QR công khai</a>
        </div>
      </div>
    </div>
  )
}

function Shell({ user, onLogout }) {
  const [navQuery, setNavQuery] = useState('')
  const [cmdOpen, setCmdOpen] = useState(false)
  const [openGroups, setOpenGroups] = useState({
    core: true,
    '2. Sản phẩm, Đại lý & Kho': true,
    '3. Product Center & Phân loại': false,
    '4. Truy xuất Nguồn gốc & Địa bàn': false,
    '5. Hóa đơn, Tích điểm & Hệ thống': false,
  })
  const loc = useLocation()
  const nav = useNavigate()

  const dynamicGroups = useMemo(() => {
    const map = new Map()
    for (const m of CATALOG_REGISTRY) {
      if (!map.has(m.group)) map.set(m.group, [])
      map.get(m.group).push(m)
    }
    return Array.from(map.entries()).map(([title, items]) => ({
      key: title,
      title,
      icon: GROUP_ICONS[title] || 'layers',
      items: items.map(m => ({ to: `/catalog/${m.id}`, label: m.title, sub: m.code, icon: GROUP_ICONS[title] || 'layers' }))
    }))
  }, [])

  const allCommandItems = useMemo(() => {
    const list = []
    for (const g of [...CORE_GROUPS, ...dynamicGroups]) {
      for (const it of g.items) {
        list.push({ label: it.label, group: g.title, path: it.to })
      }
    }
    for (const r of REPORTS_CATALOG) {
      list.push({ label: `Báo cáo: ${r.title}`, group: 'Trung tâm Báo cáo', path: '/reports' })
    }
    return list
  }, [dynamicGroups])

  const activeBreadcrumb = useMemo(() => {
    for (const g of [...CORE_GROUPS, ...dynamicGroups]) {
      const hit = g.items.find(it => it.to === loc.pathname)
      if (hit) return { group: g.title, page: hit.label }
    }
    return { group: 'InBrand QR Shield', page: 'Bảng điều hành' }
  }, [loc.pathname, dynamicGroups])

  useEffect(() => {
    const onKey = (e) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault()
        setCmdOpen(v => !v)
      } else if (e.key === 'Escape') {
        setCmdOpen(false)
      }
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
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
          <div className="brand-mark"><Icon name="shield" size={19} /></div>
          <div className="brand-info">
            <div className="brand-title">InBrand QR Shield</div>
            <div className="brand-sub">Chống giả &amp; Bảo hành QR</div>
          </div>
        </div>
        <div className="sidebar-search">
          <input
            placeholder="Lọc nhanh phân hệ..."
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
              <div key={g.key} className="nav-group">
                <button type="button" className="nav-group-btn" onClick={() => toggleGroup(g.key)}>
                  <span>{g.title}</span>
                  <span>{isOpen ? '▾' : '▸'} {visible.length}</span>
                </button>
                {isOpen && visible.map(it => (
                  <NavLink key={it.to} to={it.to} end={it.end} className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}>
                    <Icon name={it.icon || g.icon || 'layers'} size={15} />
                    <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{it.label}</span>
                    {it.count !== undefined && <span className="nav-badge">{it.count}</span>}
                  </NavLink>
                ))}
              </div>
            )
          })}
        </nav>
        <div className="sidebar-footer">
          <a href="/Verify" target="_blank" rel="noreferrer">Cổng tra cứu QR</a>
          <button type="button" className="link-btn" onClick={onLogout}>Đăng xuất ({user?.userCode || 'admin'})</button>
        </div>
      </aside>

      <div className="main-area">
        <header className="topbar">
          <div className="topbar-left">
            <div className="breadcrumb">
              <span>{activeBreadcrumb.group}</span>
              <span>/</span>
              <strong>{activeBreadcrumb.page}</strong>
            </div>
          </div>
          <div className="topbar-right">
            <button type="button" className="cmd-trigger" onClick={() => setCmdOpen(true)}>
              <Icon name="search" size={14} />
              <span>Tìm nhanh chức năng...</span>
              <span className="kbd">Ctrl+K</span>
            </button>
            <NavLink to="/stamp-batches" className="btn ghost sm">+ Sinh lô tem</NavLink>
            <NavLink to="/inventory-out" className="btn ghost sm">+ Xuất kho ĐL</NavLink>
            <NavLink to="/verify" className="btn sm">Xác thực &amp; QR</NavLink>
          </div>
        </header>
        <main className="content-body">
          <Outlet />
        </main>
      </div>

      <CommandPalette
        open={cmdOpen}
        onClose={() => setCmdOpen(false)}
        items={allCommandItems}
        onNavigate={(path) => nav(path)}
      />
    </div>
  )
}

/**
 * Thành phần gốc điều hướng toàn bộ ứng dụng InBrand QR Shield.
 */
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
        <Route path="/media" element={<MediaLibraryPage />} />
        <Route path="/license-templates" element={<LicenseTemplatesPage />} />
        <Route path="/reports" element={<ReportsHubPage />} />
        <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
        <Route path="*" element={<DashboardPage />} />
      </Route>
    </Routes>
  )
}
