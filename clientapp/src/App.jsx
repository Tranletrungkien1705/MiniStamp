/**
 * App.jsx — Khung ứng dụng MiniStamp theo chuẩn eCore+ 2-Level Enterprise Layout.
 * - Top Navbar (56px, #be123c): Brand MiniStamp + 6 Module Tabs + Ctrl+K + Portal link.
 * - Left Sub-Sidebar (trắng, thu gọn được): Chỉ hiển thị 5–10 màn hình con thuộc Module đang chọn.
 * - Bảo toàn 100% route cốt lõi & 38 phân hệ danh mục, hỗ trợ lọc nhanh & Command Palette (Ctrl+K).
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

const PORTAL_URL = 'https://minisso.onrender.com/portal'

const CORE_ROUTES_META = {
  '/': { label: 'Tổng quan Điều hành', icon: 'dashboard', end: true },
  '/media': { label: 'Thư viện Media & Mẫu tem', icon: 'image' },
  '/license-templates': { label: 'Bản quyền, Mẫu HĐ & Email', icon: 'key' },
  '/stamp-batches': { label: 'Lô tem QR & Thiết kế Mẫu', icon: 'qr' },
  '/inventory-in': { label: 'Phiếu nhập kho', icon: 'warehouse' },
  '/inventory-out': { label: 'Xuất kho & Xuất chéo ĐL', icon: 'car' },
  '/dealer-distribution': { label: 'Đơn đặt hàng & Khuyến mãi', icon: 'order' },
  '/verify': { label: 'Xác thực QR & Bảo hành GPS', icon: 'shield' },
  '/reports': { label: 'Trung tâm Báo cáo', icon: 'chart', count: REPORTS_CATALOG.length },
}

const CATALOG_BY_ID = new Map(CATALOG_REGISTRY.map(m => [m.id, m]))

const MODULE_TABS = [
  {
    key: 'overview',
    label: 'Tổng quan',
    icon: 'dashboard',
    items: [
      { type: 'core', to: '/' },
      { type: 'core', to: '/media' },
      { type: 'core', to: '/license-templates' },
      { type: 'catalog', id: 'notifications', icon: 'mail' },
      { type: 'catalog', id: 'loyalty-programs', icon: 'finance' },
    ],
  },
  {
    key: 'issuance',
    label: 'Phát hành tem',
    icon: 'qr',
    items: [
      { type: 'core', to: '/stamp-batches' },
      { type: 'core', to: '/inventory-in' },
      { type: 'core', to: '/inventory-out' },
      { type: 'core', to: '/dealer-distribution' },
      { type: 'catalog', id: 'temp-print-temps', icon: 'printer' },
      { type: 'catalog', id: 'mst-inventories', icon: 'warehouse' },
      { type: 'catalog', id: 'inv-balances', icon: 'layers' },
      { type: 'catalog', id: 'inv-balance-lots', icon: 'layers' },
      { type: 'catalog', id: 'inv-balance-serials', icon: 'layers' },
    ],
  },
  {
    key: 'products',
    label: 'Sản phẩm & Kho',
    icon: 'layers',
    items: [
      { type: 'catalog', id: 'mst-products', icon: 'layers' },
      { type: 'catalog', id: 'prd-groups', icon: 'layers' },
      { type: 'catalog', id: 'os-brands', icon: 'shield' },
      { type: 'catalog', id: 'os-models', icon: 'wrench' },
      { type: 'catalog', id: 'os-specs', icon: 'wrench' },
      { type: 'catalog', id: 'os-units', icon: 'wrench' },
      { type: 'catalog', id: 'os-vat-rates', icon: 'finance' },
      { type: 'catalog', id: 'prd-boms', icon: 'layers' },
      { type: 'catalog', id: 'mst-inv-in-types', icon: 'warehouse' },
      { type: 'catalog', id: 'mst-inv-out-types', icon: 'car' },
    ],
  },
  {
    key: 'verify',
    label: 'Kích hoạt & Quét QR',
    icon: 'shield',
    items: [
      { type: 'core', to: '/verify' },
      { type: 'catalog', id: 'mst-customers', icon: 'users' },
      { type: 'catalog', id: 'mst-customer-types', icon: 'users' },
      { type: 'catalog', id: 'mst-customer-groups', icon: 'users' },
      { type: 'catalog', id: 'mst-customer-sources', icon: 'users' },
      { type: 'catalog', id: 'inv-in-fg', icon: 'warehouse' },
      { type: 'catalog', id: 'inv-out-fg', icon: 'car' },
    ],
  },
  {
    key: 'trace',
    label: 'Truy xuất & Địa bàn',
    icon: 'map',
    items: [
      { type: 'catalog', id: 'trace-events', icon: 'map' },
      { type: 'catalog', id: 'mst-ctes', icon: 'layers' },
      { type: 'catalog', id: 'mst-kdes', icon: 'layers' },
      { type: 'catalog', id: 'mst-glns', icon: 'map' },
      { type: 'catalog', id: 'mst-areas', icon: 'map' },
      { type: 'catalog', id: 'mst-market-areas', icon: 'map' },
      { type: 'catalog', id: 'mst-provinces', icon: 'map' },
      { type: 'catalog', id: 'mst-districts', icon: 'map' },
      { type: 'catalog', id: 'mst-wards', icon: 'map' },
    ],
  },
  {
    key: 'admin',
    label: 'Báo cáo & Quản trị',
    icon: 'chart',
    items: [
      { type: 'core', to: '/reports' },
      { type: 'catalog', id: 'dms-invoices', icon: 'finance' },
      { type: 'catalog', id: 'invoice-invoices', icon: 'finance' },
      { type: 'catalog', id: 'mst-nnt', icon: 'order' },
      { type: 'catalog', id: 'sys-users', icon: 'users' },
      { type: 'catalog', id: 'sys-groups', icon: 'settings' },
      { type: 'catalog', id: 'sys-modules', icon: 'settings' },
    ],
  },
]

function buildModules() {
  return MODULE_TABS.map(mod => {
    const resolved = mod.items
      .map(entry => {
        if (entry.type === 'core') {
          const meta = CORE_ROUTES_META[entry.to]
          return meta ? { to: entry.to, ...meta } : null
        }
        const cat = CATALOG_BY_ID.get(entry.id)
        if (!cat) return null
        return {
          to: `/catalog/${cat.id}`,
          label: cat.title.replace(/\s*\([^)]*\)\s*$/, ''),
          sub: cat.code,
          icon: entry.icon || mod.icon,
        }
      })
      .filter(Boolean)
    return { ...mod, items: resolved }
  })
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
            <h1>MiniStamp</h1>
            <div className="muted">InBrand QR Shield · Chống giả &amp; Bảo hành ĐT</div>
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
  const modules = useMemo(() => buildModules(), [])
  const [navQuery, setNavQuery] = useState('')
  const [collapsed, setCollapsed] = useState(false)
  const [cmdOpen, setCmdOpen] = useState(false)
  const [activeModKey, setActiveModKey] = useState('overview')
  const loc = useLocation()
  const nav = useNavigate()

  // Đồng bộ tab module trên topbar theo route hiện tại
  const matched = useMemo(() => {
    for (const m of modules) {
      const hit = m.items.find(it => it.to === loc.pathname)
      if (hit) return { mod: m, item: hit }
    }
    return null
  }, [modules, loc.pathname])

  useEffect(() => {
    if (matched) {
      setActiveModKey(matched.mod.key)
    }
  }, [matched])

  const activeModule = useMemo(
    () => modules.find(m => m.key === activeModKey) || modules[0],
    [modules, activeModKey]
  )

  const allCommandItems = useMemo(() => {
    const list = []
    for (const m of modules) {
      for (const it of m.items) {
        list.push({ label: it.sub ? `${it.label} (${it.sub})` : it.label, group: m.label, path: it.to })
      }
    }
    for (const r of REPORTS_CATALOG) {
      list.push({ label: `Báo cáo: ${r.title}`, group: 'Trung tâm Báo cáo', path: '/reports' })
    }
    return list
  }, [modules])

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
  const visibleItems = useMemo(() => {
    if (!q) return activeModule.items
    return activeModule.items.filter(it =>
      it.label.toLowerCase().includes(q) ||
      (it.sub || '').toLowerCase().includes(q) ||
      it.to.toLowerCase().includes(q)
    )
  }, [activeModule, q])

  const handleSelectTopTab = (mod) => {
    setActiveModKey(mod.key)
    setNavQuery('')
    const alreadyInMod = mod.items.some(it => it.to === loc.pathname)
    if (!alreadyInMod && mod.items.length > 0) {
      nav(mod.items[0].to)
    }
  }

  const activeBread = matched
    ? { module: matched.mod.label, page: matched.item.label }
    : { module: activeModule.label, page: 'Bảng điều hành' }

  return (
    <div className="ecore-shell">
      <header className="ecore-topbar">
        <NavLink to="/" className="ecore-brand">
          <div className="ecore-brand-mark"><Icon name="shield" size={18} /></div>
          <div>
            <div className="ecore-brand-name">MiniStamp</div>
            <div className="ecore-brand-sub">InBrand QR Shield</div>
          </div>
        </NavLink>

        <nav className="ecore-top-tabs" aria-label="Phân hệ chính">
          {modules.map(m => (
            <button
              key={m.key}
              type="button"
              className={`ecore-top-tab ${activeModule.key === m.key ? 'active' : ''}`}
              onClick={() => handleSelectTopTab(m)}
            >
              <Icon name={m.icon} size={15} />
              <span>{m.label}</span>
            </button>
          ))}
        </nav>

        <div className="ecore-top-right">
          <button type="button" className="ecore-top-btn" onClick={() => setCmdOpen(true)} title="Tìm nhanh toàn hệ thống (Ctrl+K)">
            <Icon name="search" size={14} />
            <span>Tìm nhanh</span>
            <span className="ecore-kbd">Ctrl+K</span>
          </button>
          <a href={PORTAL_URL} target="_blank" rel="noreferrer" className="ecore-top-btn">
            <span>Portal</span>
            <Icon name="external" size={13} />
          </a>
        </div>
      </header>

      <div className="ecore-body">
        <aside className={`ecore-sidebar ${collapsed ? 'collapsed' : ''}`} aria-label="Menu chức năng con">
          <div className="ecore-sidebar-head">
            <div className="ecore-sidebar-title" title={activeModule.label}>{activeModule.label}</div>
            <button
              type="button"
              className="ecore-collapse-btn"
              onClick={() => setCollapsed(v => !v)}
              title={collapsed ? 'Mở rộng menu trái' : 'Thu gọn menu trái'}
              aria-label="Thu gọn hoặc mở rộng thanh bên"
            >
              <Icon name="panel" size={15} />
            </button>
          </div>

          <div className="ecore-sidebar-search">
            <input
              placeholder={`Lọc trong ${activeModule.label}...`}
              value={navQuery}
              onChange={e => setNavQuery(e.target.value)}
            />
          </div>

          <nav className="ecore-subnav">
            {visibleItems.length === 0 && (
              <div className="muted center" style={{ padding: '14px 8px', fontSize: 12 }}>
                Không tìm thấy mục phù hợp.
              </div>
            )}
            {visibleItems.map(it => (
              <NavLink
                key={it.to}
                to={it.to}
                end={it.end}
                title={it.sub ? `${it.label} (${it.sub})` : it.label}
                className={({ isActive }) => `ecore-sublink ${isActive ? 'active' : ''}`}
              >
                <Icon name={it.icon || activeModule.icon} size={15} />
                <span className="ecore-sublink-label">{it.label}</span>
                {it.count !== undefined && <span className="ecore-sublink-badge">{it.count}</span>}
              </NavLink>
            ))}
          </nav>

          <div className="ecore-sidebar-foot">
            <a href="/Verify" target="_blank" rel="noreferrer">Cổng QR</a>
            <button type="button" className="link-btn" onClick={onLogout}>
              Đăng xuất ({user?.userCode || 'admin'})
            </button>
          </div>
        </aside>

        <div className="ecore-main">
          <div className="ecore-subbar">
            <div className="breadcrumb">
              <span>MiniStamp</span>
              <span>/</span>
              <span>{activeBread.module}</span>
              <span>/</span>
              <strong>{activeBread.page}</strong>
            </div>
            <div className="subbar-actions">
              <NavLink to="/stamp-batches" className="btn ghost sm">+ Sinh lô tem</NavLink>
              <NavLink to="/inventory-out" className="btn ghost sm">+ Xuất kho ĐL</NavLink>
              <NavLink to="/verify" className="btn sm">Xác thực &amp; QR</NavLink>
            </div>
          </div>

          <main className="content-body">
            <Outlet />
          </main>
        </div>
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
 * Thành phần gốc điều hướng toàn bộ ứng dụng MiniStamp (InBrand QR Shield).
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
