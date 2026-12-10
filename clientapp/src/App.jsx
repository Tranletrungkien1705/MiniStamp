/**
 * App.jsx — Khung ứng dụng MiniStamp (Single Clean Left Sidebar + Mobile Drawer + Per-Screen Export + MiniSSO OIDC).
 * - Một thanh điều hướng trái duy nhất (6 phân hệ nghiệp vụ + 25 Danh mục Master) + Top Context Breadcrumb.
 * - Xuất Excel (.xlsx) & In / Tải PDF động theo từng màn hình qua VinaPageExportContext.
 * - Tích hợp MiniSSO OAuth2/OIDC; tuyệt đối không hiển thị checkbox NĐ 13/2023 trên màn hình Đăng nhập.
 */
import React, { useEffect, useMemo, useRef, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { api, getSavedUser, saveUser } from './api'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
import { Flash, Modal } from './components/UiKit'
import {
  VinaConsentCheckbox,
  VinaAppRail,
  VinaCopilotDrawer,
  VinaPageExportProvider,
  submitVinaConsent,
  useVinaPageExportContext,
} from './vinacore-ui'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import DashboardPage from './pages/DashboardPage'
import DealerDistributionPage from './pages/DealerDistributionPage'
import FraudAndLifecyclePage from './pages/FraudAndLifecyclePage'
import GenericModulePage from './pages/GenericModulePage'
import InBrandAppPage from './pages/InBrandAppPage'
import InventoryInPage from './pages/InventoryInPage'
import InventoryOutPage from './pages/InventoryOutPage'
import JobSyncAndIntegrationPage from './pages/JobSyncAndIntegrationPage'
import LicenseTemplatesPage from './pages/LicenseTemplatesPage'
import MediaLibraryPage from './pages/MediaLibraryPage'
import PrinterMngPage from './pages/PrinterMngPage'
import PublicVerifyPortalPage from './pages/PublicVerifyPortalPage'
import ReportsHubPage from './pages/ReportsHubPage'
import ScreensCatalogPage from './pages/ScreensCatalogPage'
import StampBatchesPage from './pages/StampBatchesPage'
import ToolSupportAndDvpPage from './pages/ToolSupportAndDvpPage'
import VerifyActivationPage from './pages/VerifyActivationPage'

const PORTAL_URL = 'https://minisso.onrender.com/portal'

const isPublicPath = (p) => p.startsWith('/public-verify') || p.startsWith('/scan')

const CORE_ROUTES_META = {
  '/': { label: 'Tổng quan Điều hành', icon: 'dashboard', end: true },
  '/media': { label: 'Thư viện Media & Mẫu tem', icon: 'image' },
  '/license-templates': { label: 'Bản quyền, Mẫu HĐ & Email', icon: 'key' },
  '/stamp-batches': { label: 'Lô tem QR & Thiết kế Mẫu', icon: 'qr' },
  '/inventory-in': { label: 'Phiếu nhập kho', icon: 'warehouse' },
  '/inventory-out': { label: 'Xuất kho & Xuất chéo ĐL', icon: 'car' },
  '/dealer-distribution': { label: 'Đơn đặt hàng & Khuyến mãi', icon: 'order' },
  '/verify': { label: 'Xác thực QR & Bảo hành GPS', icon: 'shield' },
  '/fraud-bi': { label: 'Chống giả GPS & Vòng đời QR', icon: 'shield' },
  '/printer-mng': { label: 'Máy in Honeywell & Spooler', icon: 'printer' },
  '/job-sync': { label: 'Đồng bộ Blockchain & ELTS', icon: 'layers' },
  '/inbrand-app': { label: 'InBrandApp · Voucher · DL/SO', icon: 'order' },
  '/tool-support': { label: 'ToolSupport 13 · DVP · Block', icon: 'wrench' },
  '/screens-catalog': { label: 'Danh mục 209 Màn hình 1:1', icon: 'layers', count: 209 },
  '/reports': { label: 'Trung tâm Báo cáo', icon: 'chart', count: REPORTS_CATALOG.length },
}

const CATALOG_BY_ID = new Map(CATALOG_REGISTRY.map(m => [m.id, m]))

const MASTER_IDS = [
  'mst-ctes',
  'mst-kdes',
  'mst-customers',
  'mst-products',
  'mst-units',
  'mst-inventories',
  'mst-inventory-types',
  'mst-inventory-level-types',
  'mst-inv-in-types',
  'mst-inv-out-types',
  'loyalty-programs',
  'mst-nnt',
  'mst-template-nw-types',
  'mst-tpl-view-events',
  'mst-user-map-inventory',
  'mst-column-config-groups',
  'mst-areas',
  'mst-provinces',
  'mst-districts',
  'mst-wards',
  'mst-gov-id-types',
  'mst-gov-tax-ids',
  'sys-groups',
  'sys-users',
  'sys-access',
]

const MASTER_ITEMS = MASTER_IDS.map(id => {
  const cat = CATALOG_BY_ID.get(id)
  if (!cat) return null
  return {
    to: `/catalog/${cat.id}`,
    label: cat.title.replace(/\s*\([^)]*\)\s*$/, ''),
    sub: cat.code,
    icon: id.startsWith('sys-') ? 'settings' : id.includes('area') || id.includes('province') || id.includes('district') || id.includes('ward') ? 'map' : 'layers',
  }
}).filter(Boolean)

const MODULE_TABS = [
  {
    key: 'overview',
    label: 'Luồng Tem (4 Tầng)',
    icon: 'dashboard',
    items: [
      { type: 'link', to: '/', label: 'Tổng quan Chống giả', icon: 'dashboard', end: true, section: 'Tầng 1 · Sản phẩm & Sinh Lô Tem (B1–B2)' },
      { type: 'link', to: '/catalog/mst-products', label: 'B1. Sản phẩm Dán tem', icon: 'layers', section: 'Tầng 1 · Sản phẩm & Sinh Lô Tem (B1–B2)' },
      { type: 'link', to: '/stamp-batches?tab=gentimes', label: 'B2. Sinh Lô Serial & PIN', icon: 'qr', section: 'Tầng 1 · Sản phẩm & Sinh Lô Tem (B1–B2)' },
      { type: 'link', to: '/media', label: 'Thư viện Media & Mẫu tem', icon: 'image', section: 'Tầng 1 · Sản phẩm & Sinh Lô Tem (B1–B2)' },

      { type: 'link', to: '/printer-mng', label: 'B3. Máy in Honeywell & Spooler', icon: 'printer', section: 'Tầng 2 · In Tem & Kho Đại lý (B3–B4)' },
      { type: 'link', to: '/stamp-batches?tab=secrets', label: 'B3. Tem Bí mật & Đóng hộp 3 cấp', icon: 'qr', section: 'Tầng 2 · In Tem & Kho Đại lý (B3–B4)' },
      { type: 'link', to: '/inventory-in', label: 'B4. Phiếu Nhập kho Tem', icon: 'warehouse', section: 'Tầng 2 · In Tem & Kho Đại lý (B3–B4)' },
      { type: 'link', to: '/inventory-out', label: 'B4. Xuất kho & Phân phối ĐL', icon: 'car', section: 'Tầng 2 · In Tem & Kho Đại lý (B3–B4)' },
      { type: 'link', to: '/dealer-distribution', label: 'B4. Đơn đặt hàng & Khuyến mãi', icon: 'order', section: 'Tầng 2 · In Tem & Kho Đại lý (B3–B4)' },

      { type: 'link', to: '/verify', label: 'B5. Tra cứu QR & Bảo hành ĐT', icon: 'shield', section: 'Tầng 3 · Xác thực QR & Chống giả (B5–B6)' },
      { type: 'link', to: '/fraud-bi?tab=alerts', label: 'B6. Cảnh báo Lấn vùng GPS', icon: 'shield', section: 'Tầng 3 · Xác thực QR & Chống giả (B5–B6)' },
      { type: 'link', to: '/job-sync', label: 'Đồng bộ Blockchain & ELTS', icon: 'layers', section: 'Tầng 3 · Xác thực QR & Chống giả (B5–B6)' },
      { type: 'link', to: '/tool-support', label: 'ToolSupport 13 · Sửa lỗi KH', icon: 'wrench', section: 'Tầng 3 · Xác thực QR & Chống giả (B5–B6)' },

      { type: 'link', to: '/reports', label: `B7. Báo cáo Sell-In/Through (${REPORTS_CATALOG.length})`, icon: 'chart', count: REPORTS_CATALOG.length, section: 'Tầng 4 · Báo cáo BI & Hóa đơn (B7)' },
      { type: 'link', to: '/fraud-bi?tab=bi', label: 'B7. Phân tích Gian lận (BI)', icon: 'chart', section: 'Tầng 4 · Báo cáo BI & Hóa đơn (B7)' },
      { type: 'link', to: '/license-templates', label: 'Bản quyền, Mẫu HĐ & Email', icon: 'key', section: 'Tầng 4 · Báo cáo BI & Hóa đơn (B7)' },
      { type: 'link', to: '/screens-catalog', label: 'Danh mục 209 Màn hình 1:1', icon: 'layers', count: 209, section: 'Tầng 4 · Báo cáo BI & Hóa đơn (B7)' },
    ],
  },
  {
    key: 'master',
    label: 'Danh mục Master',
    icon: 'layers',
    items: MASTER_IDS.map(id => ({ type: 'catalog', id, icon: id.startsWith('sys-') ? 'settings' : 'layers' })),
  },
  {
    key: 'issuance',
    label: 'Phát hành tem',
    icon: 'qr',
    items: [
      { type: 'core', to: '/stamp-batches' },
      { type: 'core', to: '/printer-mng' },
      { type: 'core', to: '/inventory-in' },
      { type: 'core', to: '/inventory-out' },
      { type: 'core', to: '/dealer-distribution' },
      { type: 'core', to: '/inbrand-app' },
      { type: 'catalog', id: 'temp-print-temps', icon: 'printer' },
      { type: 'catalog', id: 'inv-balances', icon: 'layers' },
      { type: 'catalog', id: 'inv-balance-lots', icon: 'layers' },
      { type: 'catalog', id: 'inv-balance-serials', icon: 'layers' },
    ],
  },
  {
    key: 'products',
    label: 'Trung tâm Sản phẩm',
    icon: 'wrench',
    items: [
      { type: 'core', to: '/tool-support' },
      { type: 'catalog', id: 'prd-groups', icon: 'layers' },
      { type: 'catalog', id: 'os-brands', icon: 'shield' },
      { type: 'catalog', id: 'os-models', icon: 'wrench' },
      { type: 'catalog', id: 'os-specs', icon: 'wrench' },
      { type: 'catalog', id: 'os-units', icon: 'wrench' },
      { type: 'catalog', id: 'os-vat-rates', icon: 'finance' },
      { type: 'catalog', id: 'prd-boms', icon: 'layers' },
      { type: 'catalog', id: 'inv-in-fg', icon: 'warehouse' },
      { type: 'catalog', id: 'inv-out-fg', icon: 'car' },
    ],
  },
  {
    key: 'verify',
    label: 'Xác thực & Địa bàn',
    icon: 'shield',
    items: [
      { type: 'core', to: '/verify' },
      { type: 'core', to: '/fraud-bi' },
      { type: 'core', to: '/job-sync' },
      { type: 'catalog', id: 'trace-events', icon: 'map' },
      { type: 'catalog', id: 'mst-glns', icon: 'map' },
      { type: 'catalog', id: 'mst-market-areas', icon: 'map' },
      { type: 'catalog', id: 'mst-customer-types', icon: 'users' },
      { type: 'catalog', id: 'mst-customer-groups', icon: 'users' },
      { type: 'catalog', id: 'mst-customer-sources', icon: 'users' },
    ],
  },
  {
    key: 'admin',
    label: 'Báo cáo & Hóa đơn',
    icon: 'chart',
    items: [
      { type: 'core', to: '/reports' },
      { type: 'catalog', id: 'dms-invoices', icon: 'finance' },
      { type: 'catalog', id: 'invoice-invoices', icon: 'finance' },
      { type: 'catalog', id: 'sys-modules', icon: 'settings' },
    ],
  },
]

function buildModules() {
  return MODULE_TABS.map(mod => {
    const resolved = mod.items
      .map(entry => {
        if (entry.type === 'link') {
          return {
            to: entry.to,
            label: entry.label,
            icon: entry.icon || mod.icon,
            end: entry.end,
            count: entry.count,
            section: entry.section,
          }
        }
        if (entry.type === 'core') {
          const meta = CORE_ROUTES_META[entry.to]
          return meta ? { to: entry.to, ...meta, section: entry.section } : null
        }
        const cat = CATALOG_BY_ID.get(entry.id)
        if (!cat) return null
        return {
          to: `/catalog/${cat.id}`,
          label: cat.title.replace(/\s*\([^)]*\)\s*$/, ''),
          sub: cat.code,
          icon: entry.icon || mod.icon,
          section: entry.section,
        }
      })
      .filter(Boolean)
    return { ...mod, items: resolved }
  })
}

function PrivacyConsentModal({ open, onClose, actorEmail, actorName, actorRole }) {
  const [consent, setConsent] = useState({ consentProfileAndLogin: false, consentPreferencesAndAiHistory: false })
  const [statusMsg, setStatusMsg] = useState(null)
  const [busy, setBusy] = useState(false)
  const downOnBackdrop = useRef(false)

  useEffect(() => {
    if (!open) return
    const q = new URLSearchParams({ userId: actorEmail || '', email: actorEmail || '' }).toString()
    fetch(`/api/v1/consent/me?${q}`, { credentials: 'include' })
      .then(r => (r.ok ? r.json() : null))
      .then(data => {
        if (data) {
          setConsent({
            consentProfileAndLogin: Boolean(data.hasAcceptedTier1),
            consentPreferencesAndAiHistory: Boolean(data.hasAcceptedTier2)
          })
        }
      })
      .catch(() => {})
  }, [open, actorEmail])

  if (!open) return null

  const save = async () => {
    setBusy(true); setStatusMsg(null)
    try {
      await submitVinaConsent('', {
        userId: actorEmail || 'stamp-user',
        email: actorEmail || 'admin@lamthao.vn',
        fullName: actorName || 'Quản trị MiniStamp',
        role: actorRole || 'Admin',
        systemCode: 'MiniStamp',
        consentProfileAndLogin: consent.consentProfileAndLogin,
        consentPreferencesAndAiHistory: consent.consentPreferencesAndAiHistory
      })
      setStatusMsg({ ok: true, text: 'Đã lưu xác nhận đồng thuận NĐ 13/2023/NĐ-CP.' })
    } catch (ex) {
      setStatusMsg({ ok: false, text: ex.message })
    } finally {
      setBusy(false)
    }
  }

  const revokeTier2 = async () => {
    setBusy(true); setStatusMsg(null)
    try {
      const res = await fetch('/api/v1/consent/revoke', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'include',
        body: JSON.stringify({ userId: actorEmail || 'stamp-user', email: actorEmail || 'admin@lamthao.vn', revokeTier2Only: true })
      })
      if (!res.ok) throw new Error('Chưa có bản ghi đồng thuận để cập nhật.')
      setConsent(prev => ({ ...prev, consentPreferencesAndAiHistory: false }))
      setStatusMsg({ ok: true, text: 'Đã tắt lưu tùy chọn giao diện & lịch sử Chatbot AI (Mức 2).' })
    } catch (ex) {
      setStatusMsg({ ok: false, text: ex.message })
    } finally {
      setBusy(false)
    }
  }

  return (
    <div
      className="vc-modal-backdrop"
      onMouseDown={e => { downOnBackdrop.current = e.target === e.currentTarget }}
      onClick={e => {
        if (downOnBackdrop.current && e.target === e.currentTarget) onClose?.()
        downOnBackdrop.current = false
      }}
    >
      <div className="vc-modal" role="dialog" aria-modal="true" aria-label="Quyền riêng tư NĐ 13/2023" onMouseDown={e => e.stopPropagation()} onClick={e => e.stopPropagation()}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
          <h3 style={{ margin: 0, fontSize: 16 }}>Quyền riêng tư &amp; Đồng thuận (NĐ 13/2023/NĐ-CP)</h3>
          <button type="button" className="btn ghost sm" onClick={onClose}>Đóng</button>
        </div>
        {statusMsg && <Flash msg={statusMsg} onClose={() => setStatusMsg(null)} />}
        <VinaConsentCheckbox
          consentProfileAndLogin={consent.consentProfileAndLogin}
          consentPreferencesAndAiHistory={consent.consentPreferencesAndAiHistory}
          onChange={setConsent}
          showError={!consent.consentProfileAndLogin}
        />
        <div className="row" style={{ marginTop: 14, justifyContent: 'space-between' }}>
          <div className="row">
            <a className="btn ghost sm" href={`/api/v1/consent/export?email=${encodeURIComponent(actorEmail || '')}&download=1`}>
              Tải dữ liệu cá nhân (JSON)
            </a>
            <button type="button" className="btn gray sm" disabled={busy} onClick={revokeTier2}>
              Rút Mức 2
            </button>
          </div>
          <button type="button" className="btn sm" disabled={busy || !consent.consentProfileAndLogin} onClick={save}>
            {busy ? 'Đang lưu...' : 'Lưu đồng thuận'}
          </button>
        </div>
      </div>
    </div>
  )
}

function LoginFormCard({ onLoggedIn, ssoLoginHref = '/api/auth/sso/login?returnTo=%2F', showPortalLinks = true }) {
  const [userCode, setUserCode] = useState('admin@lamthao.vn')
  const [password, setPassword] = useState('123456')
  const [showPw, setShowPw] = useState(false)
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
    <>
      <div className="card" style={{ background: '#fff1f2', borderColor: '#fecdd3', marginBottom: 14, padding: 14 }}>
        <div style={{ fontWeight: 700, color: '#881337', marginBottom: 6 }}>Đăng nhập tập trung qua MiniSSO (OAuth2 / OIDC)</div>
        <div className="muted" style={{ marginBottom: 10 }}>
          Đăng nhập một lần cho toàn bộ hệ sinh thái VinaCore. Khách hàng / đối tác chưa có tài khoản đăng ký mới kèm xác nhận NĐ 13/2023 trực tiếp tại cổng MiniSSO.
        </div>
        <div className="row">
          <a className="btn sm" href={ssoLoginHref}>
            <Icon name="shield" size={14} />
            <span>Đăng nhập tập trung qua MiniSSO</span>
          </a>
          <a className="btn ghost sm" href="https://minisso.onrender.com/register" target="_blank" rel="noreferrer">
            Đăng ký tài khoản mới
          </a>
        </div>
      </div>

      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
      <form onSubmit={submit}>
        <div style={{ marginBottom: 10 }}>
          <label>Tài khoản nội bộ (UserCode / Email)</label>
          <input required value={userCode} onChange={e => setUserCode(e.target.value)} placeholder="admin@lamthao.vn" />
        </div>
        <div style={{ marginBottom: 12 }}>
          <label>Mật khẩu</label>
          <div style={{ position: 'relative' }}>
            <input type={showPw ? 'text' : 'password'} required value={password} onChange={e => setPassword(e.target.value)} placeholder="••••••" style={{ paddingRight: 40 }} />
            <button type="button" onClick={() => setShowPw(v => !v)} aria-label={showPw ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'}
              style={{ position: 'absolute', right: 6, top: '50%', transform: 'translateY(-50%)', background: 'none', border: 0, cursor: 'pointer', fontSize: 16 }}>
              {showPw ? '🙈' : '👁'}
            </button>
          </div>
        </div>
        <button type="submit" className="btn" style={{ width: '100%' }} disabled={busy}>
          {busy ? 'Đang xác thực...' : 'Đăng nhập cục bộ'}
        </button>
      </form>
      <div className="muted" style={{ marginTop: 12, fontSize: 12, display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 8 }}>
        <span>Demo: <span className="mono">admin@lamthao.vn / 123456</span></span>
        {showPortalLinks && (
          <NavLink to="/public-verify" style={{ color: 'var(--brand)', fontWeight: 600 }}>Tra cứu QR công khai</NavLink>
        )}
      </div>
    </>
  )
}

function LoginScreen({ onLoggedIn }) {
  const nav = useNavigate()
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
        <LoginFormCard
          onLoggedIn={(r) => { onLoggedIn(r); nav('/') }}
          ssoLoginHref="/api/auth/sso/login?returnTo=%2F"
        />
      </div>
    </div>
  )
}

function Shell({ user, ssoSession, onLoggedIn, onLogout }) {
  const modules = useMemo(() => buildModules(), [])
  const [navQuery, setNavQuery] = useState('')
  const [sidebarCollapsed, setSidebarCollapsed] = useState(false)
  const [mobileNavOpen, setMobileNavOpen] = useState(false)
  const [privacyOpen, setPrivacyOpen] = useState(false)
  const [sessionModalOpen, setSessionModalOpen] = useState(false)
  const [openGroups, setOpenGroups] = useState({ overview: true, issuance: false, products: false, verify: false, admin: false })
  const [openSections, setOpenSections] = useState(() => ({ [MODULE_TABS[0].items[0].section]: true }))
  const [masterOpen, setMasterOpen] = useState(false)
  const [cmdOpen, setCmdOpen] = useState(false)
  const [exportBusy, setExportBusy] = useState(false)
  const [exportErr, setExportErr] = useState('')
  const [activeModKey, setActiveModKey] = useState('overview')
  const loc = useLocation()
  const nav = useNavigate()
  const { exportConfig } = useVinaPageExportContext()

  const ssoAuthority = (ssoSession?.authority || 'https://minisso.onrender.com').replace(/\/$/, '')

  // Chỉ các màn hình dạng bảng/báo cáo/phiếu mới được hiện nút xuất; màn hình cấu hình/thiết kế/... tuyệt đối không.
  const exportBlocked = /^\/(login|settings|config|designer|simulator|playground|oidc|privacy|health|telemetry|docs|workflow)/.test(loc.pathname)
  const excelFn = exportBlocked ? null : (exportConfig?.onExportExcel || exportConfig?.onExcel || null)
  const pdfFn = exportBlocked ? null : (exportConfig?.onExportPdf || exportConfig?.onPdf || null)
  const hasPageExport = Boolean(excelFn || pdfFn)

  useEffect(() => {
    setMobileNavOpen(false)
  }, [loc.pathname])

  const matchesItem = (it, itemsList = []) => {
    const [p, qStr] = it.to.split('?')
    if (qStr) return loc.pathname === p && loc.search === `?${qStr}`
    if (p === '/') return loc.pathname === '/'
    return loc.pathname === p && !itemsList.some(x => x.to === `${loc.pathname}${loc.search}`)
  }

  const matched = useMemo(() => {
    const full = `${loc.pathname}${loc.search || ''}`
    for (const m of modules) {
      const hitExact = m.items.find(it => it.to === full)
      if (hitExact) return { mod: m, item: hitExact }
    }
    for (const m of modules) {
      const hit = m.items.find(it => it.to.split('?')[0] === loc.pathname)
      if (hit) return { mod: m, item: hit }
    }
    return null
  }, [modules, loc.pathname, loc.search])

  useEffect(() => {
    if (!matched) return
    setActiveModKey(matched.mod.key)
    if (matched.mod.key === 'master') setMasterOpen(true)
    else setOpenGroups(prev => ({ ...prev, [matched.mod.key]: true }))
    if (matched.item.section) setOpenSections(prev => ({ ...prev, [matched.item.section]: true }))
  }, [matched])

  const activeModule = useMemo(
    () => modules.find(m => m.key === activeModKey) || modules[0],
    [modules, activeModKey]
  )

  const allCommandItems = useMemo(() => {
    const list = []
    for (const m of modules) {
      for (const it of m.items) {
        list.push({ label: it.label, group: m.label, path: it.to })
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
        setMobileNavOpen(false)
      }
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [])

  const q = navQuery.trim().toLowerCase()
  const nonMasterModules = useMemo(() => modules.filter(m => m.key !== 'master'), [modules])

  const visibleMasterItems = useMemo(() => {
    if (!q) return MASTER_ITEMS
    return MASTER_ITEMS.filter(it =>
      it.label.toLowerCase().includes(q) ||
      (it.sub || '').toLowerCase().includes(q) ||
      it.to.toLowerCase().includes(q)
    )
  }, [q])

  const triggerExport = async (kind) => {
    const fn = kind === 'pdf' ? pdfFn : excelFn
    if (!fn) return
    setExportBusy(true)
    setExportErr('')
    try {
      await fn()
    } catch (e) {
      setExportErr(e?.message || 'Lỗi xuất tệp.')
    } finally {
      setExportBusy(false)
    }
  }

  const activeBread = matched
    ? { module: matched.mod.label, page: matched.item.label }
    : { module: activeModule.label, page: 'Bảng điều hành' }

  const activeUserLabel = ssoSession?.authenticated
    ? `${ssoSession.tenant ? `[${ssoSession.tenant}] ` : ''}${ssoSession.name || ssoSession.email || 'MiniSSO'}`
    : (user?.userCode || 'Khách')

  return (
    <div style={{ display: 'flex', width: '100%', minHeight: '100vh' }}>
    <VinaAppRail activeKey="WMS" />
    <div className="ms-shell" style={{ flex: 1, minWidth: 0, width: 'auto' }}>
      <header className="ms-topbar">
        <button
          type="button"
          className="vc-hamburger-btn"
          onClick={() => setMobileNavOpen(v => !v)}
          aria-label="Mở menu điều hướng"
          aria-expanded={mobileNavOpen}
        >
          ☰
        </button>
        <button
          type="button"
          className="ms-top-btn ms-side-toggle"
          onClick={() => setSidebarCollapsed(v => !v)}
          title={sidebarCollapsed ? 'Mở rộng menu trái' : 'Thu gọn menu trái'}
          aria-label="Thu gọn hoặc mở rộng thanh bên"
          aria-pressed={sidebarCollapsed}
        >
          {sidebarCollapsed ? '☰' : '⇄'}
        </button>
        <NavLink to="/" className="ms-brand">
          <div className="ms-brand-mark"><Icon name="shield" size={18} /></div>
          <div>
            <div className="ms-brand-name">MiniStamp</div>
            <div className="ms-brand-sub">InBrand QR Shield</div>
          </div>
        </NavLink>

        <div className="ms-top-context" aria-label="Ngữ cảnh màn hình hiện tại">
          <span className="ms-top-crumb-group">{activeBread.module}</span>
          <span className="ms-top-crumb-page">{activeBread.page}</span>
        </div>

        <div className="ms-top-right">
          <button type="button" className="ms-top-btn" onClick={() => setCmdOpen(true)} title="Tìm nhanh toàn hệ thống (Ctrl+K)">
            <Icon name="search" size={14} />
            <span>Tìm nhanh</span>
            <span className="ms-kbd">Ctrl+K</span>
          </button>
          <a href={PORTAL_URL} target="_blank" rel="noreferrer" className="ms-top-btn">
            <span>Cổng thông tin</span>
            <Icon name="external" size={13} />
          </a>
          {ssoSession?.authenticated ? (
            <>
              <button type="button" className="ms-top-btn" onClick={() => setSessionModalOpen(true)} title="Phiên đăng nhập MiniSSO">
                <Icon name="users" size={14} />
                <span>{activeUserLabel}</span>
              </button>
              <button type="button" className="ms-top-btn" onClick={onLogout} title="Đăng xuất MiniSSO">
                Đăng xuất
              </button>
            </>
          ) : null}
        </div>
      </header>

      <div className="ms-body">
        {mobileNavOpen && (
          <div
            className="vc-mobile-backdrop mobile-nav-backdrop"
            onClick={() => setMobileNavOpen(false)}
            aria-hidden="true"
          />
        )}
        <aside className={`ms-sidebar ${sidebarCollapsed ? 'collapsed' : ''} ${mobileNavOpen ? 'mobile-open' : ''}`} aria-label="Menu chức năng con">
          <div className="ms-sidebar-head">
            <div className="ms-sidebar-title" title={activeModule.label}>{activeModule.label}</div>
            <div style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
              <button
                type="button"
                className="vc-sidebar-close"
                style={{ background: 'var(--brand-soft)', color: 'var(--brand)' }}
                onClick={() => setMobileNavOpen(false)}
                aria-label="Đóng menu"
              >
                ✕
              </button>
            </div>
          </div>

          <div className="ms-sidebar-search">
            <input
              placeholder="Lọc menu & Danh mục Master..."
              value={navQuery}
              onChange={e => setNavQuery(e.target.value)}
            />
          </div>

          <nav className="ms-subnav">
            {nonMasterModules.map(mod => {
              const filteredModItems = !q
                ? mod.items
                : mod.items.filter(it =>
                    it.label.toLowerCase().includes(q) ||
                    (it.sub || '').toLowerCase().includes(q) ||
                    it.to.toLowerCase().includes(q)
                  )
              if (q && filteredModItems.length === 0) return null
              const isOpen = Boolean(q) || Boolean(openGroups[mod.key])
              return (
                <div key={mod.key} style={{ marginBottom: 4 }}>
                  <button
                    type="button"
                    className="ms-sidebar-group-head"
                    style={mod.key === 'overview' ? { marginTop: 2, borderTop: 'none' } : undefined}
                    onClick={() => setOpenGroups(prev => ({ ...prev, [mod.key]: !prev[mod.key] }))}
                    aria-expanded={isOpen}
                  >
                    <span className="ms-gh-label"><Icon name={mod.icon} size={15} />{mod.label}</span>
                    <span className="ms-chevron" aria-hidden="true">{isOpen ? '▾' : '▸'}</span>
                  </button>
                  {isOpen && filteredModItems.map((it, idx) => {
                    const prevSec = idx > 0 ? filteredModItems[idx - 1].section : null
                    const showSection = Boolean(it.section && it.section !== prevSec)
                    const secOpen = !it.section || Boolean(q) || Boolean(openSections[it.section])
                    return (
                      <React.Fragment key={`${mod.key}_${it.to}`}>
                        {showSection && (
                          <button
                            type="button"
                            className="ms-subnav-group ms-group-btn"
                            aria-expanded={secOpen}
                            onClick={() => setOpenSections(prev => ({ ...prev, [it.section]: !prev[it.section] }))}
                          >
                            <span className="ms-gh-label">{it.section}</span>
                            <span className="ms-chevron" aria-hidden="true">{secOpen ? '▾' : '▸'}</span>
                          </button>
                        )}
                        {secOpen && <NavLink
                          to={it.to}
                          end={it.end}
                          title={it.sub ? `${it.label} (${it.sub})` : it.label}
                          className={() => `ms-sublink ${matchesItem(it, filteredModItems) ? 'active' : ''}`}
                        >
                          <Icon name={it.icon || mod.icon} size={15} />
                          <span className="ms-sublink-label">{it.label}</span>
                          {it.count !== undefined && <span className="ms-sublink-badge">{it.count}</span>}
                        </NavLink>}
                      </React.Fragment>
                    )
                  })}
                </div>
              )
            })}

            <button
              type="button"
              className="ms-sidebar-group-head"
              onClick={() => setMasterOpen(v => !v)}
              aria-expanded={masterOpen || Boolean(q)}
            >
              <span className="ms-gh-label"><Icon name="order" size={15} />Danh mục Master ({MASTER_ITEMS.length})</span>
              <span className="ms-chevron" aria-hidden="true">{masterOpen || Boolean(q) ? '▾' : '▸'}</span>
            </button>
            {(masterOpen || Boolean(q)) && visibleMasterItems.map(it => (
              <NavLink
                key={`m_${it.to}`}
                to={it.to}
                title={`${it.label} (${it.sub})`}
                className={({ isActive }) => `ms-sublink ${isActive ? 'active' : ''}`}
              >
                <Icon name={it.icon} size={14} />
                <span className="ms-sublink-label">{it.label}</span>
              </NavLink>
            ))}
          </nav>

          <div className="ms-sidebar-foot">
            <NavLink to="/public-verify">Cổng QR</NavLink>
            <button type="button" className="link-btn" onClick={() => { setPrivacyOpen(true); setMobileNavOpen(false) }}>
              NĐ 13/2023
            </button>
            {(user || ssoSession?.authenticated) ? (
              <button type="button" className="link-btn" onClick={onLogout}>
                Đăng xuất ({activeUserLabel})
              </button>
            ) : (
              <NavLink to="/login" onClick={() => setMobileNavOpen(false)}>Đăng nhập</NavLink>
            )}
          </div>
        </aside>

        <div className="ms-main">
          <div className="ms-subbar">
            <div className="breadcrumb">
              <span>MiniStamp</span>
              <span>/</span>
              <span>{activeBread.module}</span>
              <span>/</span>
              <strong>{exportConfig?.title || activeBread.page}</strong>
            </div>
            <div className="subbar-actions">
              <NavLink to="/stamp-batches" className="btn ghost sm">+ Sinh lô tem</NavLink>
              <NavLink to="/inventory-out" className="btn ghost sm">+ Xuất kho ĐL</NavLink>
              <NavLink to="/verify" className="btn sm">Xác thực &amp; QR</NavLink>
            </div>
          </div>

          <main className="content-body">
            {hasPageExport && (
              <div className="ms-page-export-bar no-print">
                {excelFn && (
                  <button
                    type="button"
                    className="btn ghost sm"
                    disabled={exportBusy}
                    onClick={() => triggerExport('excel')}
                    title={exportConfig?.excelLabel ? `Xuất Excel: ${exportConfig.excelLabel}` : 'Xuất Excel màn hình hiện tại'}
                  >
                    <Icon name="order" size={14} /> {exportBusy ? 'Đang xuất...' : 'Xuất Excel (.xlsx)'}
                  </button>
                )}
                {pdfFn && (
                  <button
                    type="button"
                    className="btn ghost sm"
                    disabled={exportBusy}
                    onClick={() => triggerExport('pdf')}
                    title={exportConfig?.pdfLabel ? `In / Tải PDF: ${exportConfig.pdfLabel}` : 'In / Tải PDF màn hình hiện tại'}
                  >
                    <Icon name="printer" size={14} /> {exportBusy ? 'Đang tải...' : 'In / Tải PDF'}
                  </button>
                )}
              </div>
            )}
            {exportErr && <Flash msg={{ ok: false, text: exportErr }} onClose={() => setExportErr('')} />}
            <Outlet />
          </main>
        </div>
      </div>

      {sessionModalOpen && ssoSession?.authenticated && (
        <Modal
          title="Phiên đăng nhập tập trung MiniSSO"
          onClose={() => setSessionModalOpen(false)}
          footer={
            <>
              <a className="btn ghost sm" href={ssoAuthority} target="_blank" rel="noreferrer">Chuyển sang MiniSSO</a>
              <a className="btn ghost sm" href={`${ssoAuthority}/privacy-consent`} target="_blank" rel="noreferrer">
                Quản trị tài khoản &amp; NĐ 13
              </a>
              <button type="button" className="btn danger sm" onClick={onLogout}>Đăng xuất MiniSSO</button>
            </>
          }
        >
          <div className="sso-card">
            <div className="sso-avatar" aria-hidden="true">{(ssoSession.name || ssoSession.email || 'U').trim().charAt(0).toUpperCase()}</div>
            <div className="sso-name">{ssoSession.name || '—'}</div>
            <div className="sso-email">{ssoSession.email || '—'}</div>
            <div className="sso-roles">
              {((ssoSession.roles || []).length ? ssoSession.roles : ['Người dùng']).map(r => <span key={r} className="pill">{r}</span>)}
            </div>
            <div className="dl" style={{ width: '100%', marginBottom: 0 }}>
              <div className="dl-item"><span className="k">Đơn vị (Tenant)</span><span className="v mono">{ssoSession.tenant || 'mặc định'}</span></div>
              <div className="dl-item"><span className="k">Thời hạn phiên</span><span className="v">{ssoSession.expiresAt ? new Date(ssoSession.expiresAt * (ssoSession.expiresAt < 1e12 ? 1000 : 1)).toLocaleString('vi-VN') : 'Theo phiên MiniSSO'}</span></div>
            </div>
          </div>
        </Modal>
      )}

      <CommandPalette
        open={cmdOpen}
        onClose={() => setCmdOpen(false)}
        items={allCommandItems}
        onNavigate={(path) => nav(path)}
      />
      <PrivacyConsentModal
        open={privacyOpen}
        onClose={() => setPrivacyOpen(false)}
        actorEmail={ssoSession?.email || user?.userCode || 'admin@lamthao.vn'}
        actorName={ssoSession?.name || user?.userName || 'Quản trị MiniStamp'}
        actorRole="Admin"
      />
    </div>
    </div>
  )
}

/**
 * Thành phần gốc điều hướng toàn bộ ứng dụng MiniStamp (InBrand QR Shield).
 */
export default function App() {
  const [user, setUser] = useState(() => getSavedUser())
  const [ssoSession, setSsoSession] = useState({ authenticated: false, checked: false, loading: true, ssoLoginUrl: '/api/auth/sso/login', authority: 'https://minisso.onrender.com' })
  const [ssoError, setSsoError] = useState('')
  const nav = useNavigate()
  const appLoc = useLocation()
  const isPublic = isPublicPath(appLoc.pathname)

  const startSsoLogin = () => {
    window.location.assign(
      `${ssoSession?.ssoLoginUrl || '/api/auth/sso/login'}?returnTo=${encodeURIComponent(window.location.pathname + window.location.search)}`
    )
  }

  useEffect(() => {
    const sp = new URLSearchParams(window.location.search)
    const err = sp.get('sso_error')
    if (err) {
      setSsoError(err)
      sp.delete('sso_error')
      const qs = sp.toString()
      window.history.replaceState({}, '', `${window.location.pathname}${qs ? `?${qs}` : ''}${window.location.hash}`)
    }
  }, [])

  useEffect(() => {
    fetch('/api/auth/session', { credentials: 'include' })
      .then(r => (r.ok ? r.json() : null))
      .then(s => {
        if (!s) {
          setSsoSession(prev => ({ ...prev, checked: true, loading: false }))
          return
        }
        setSsoSession(prev => ({ ...prev, ...s, checked: true, loading: false }))
        if (s.authenticated) {
          setUser(prev => prev || { userCode: s.email || s.sub || 'SSO', userName: s.name || s.email || 'MiniSSO', roles: s.roles || ['Admin'], viaSso: true })
        }
      })
      .catch(() => setSsoSession(prev => ({ ...prev, checked: true, loading: false })))
  }, [])

  useEffect(() => {
    if (!isPublic && ssoSession.checked && !ssoSession.authenticated && !ssoError) {
      startSsoLogin()
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isPublic, ssoSession.checked, ssoSession.authenticated, ssoError])

  const handleLogout = async () => {
    await fetch('/api/v1/auth/logout', { method: 'POST', credentials: 'same-origin' }).catch(() => {})
    const ssoRes = await fetch('/api/auth/logout', { method: 'POST', credentials: 'include' })
      .then(r => (r.ok ? r.json() : null))
      .catch(() => null)
    saveUser(null)
    setUser(null)
    setSsoSession(s => ({ ...s, authenticated: false }))
    if (ssoRes?.ssoLogoutUrl) {
      window.location.assign(ssoRes.ssoLogoutUrl)
    }
  }

  if (!isPublic) {
    if (!ssoSession.checked || (!ssoSession.authenticated && !ssoError)) {
      return (
        <div style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a', color: '#e2e8f0', fontSize: 15, padding: 20, textAlign: 'center' }}>
          <div>Đang đồng bộ phiên đăng nhập tập trung MiniSSO...</div>
        </div>
      )
    }
    if (!ssoSession.authenticated) {
      return (
        <div style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a', padding: 20 }}>
          <div className="card" style={{ maxWidth: 420, width: '100%', textAlign: 'center', marginBottom: 0 }}>
            <h2 style={{ margin: '0 0 8px' }}>MiniStamp</h2>
            <div className="muted" style={{ marginBottom: 14 }}>Đăng nhập MiniSSO không hoàn tất: {ssoError}</div>
            <button type="button" className="btn" style={{ width: '100%', marginBottom: 10 }} onClick={startSsoLogin}>
              Đăng nhập tập trung qua MiniSSO
            </button>
            <a href="https://minisso.onrender.com/register" target="_blank" rel="noreferrer" style={{ color: 'var(--brand)', fontWeight: 600 }}>
              Đăng ký tài khoản mới
            </a>
          </div>
        </div>
      )
    }
  }

  return (
    <VinaPageExportProvider>
      <Routes>
        <Route path="/login" element={<LoginScreen onLoggedIn={u => setUser(u)} />} />
        <Route path="/public-verify" element={<PublicVerifyPortalPage onGoAdmin={() => nav('/')} />} />
        <Route element={<Shell user={user} ssoSession={ssoSession} onLoggedIn={u => setUser(u)} onLogout={handleLogout} />}>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/stamp-batches" element={<StampBatchesPage />} />
          <Route path="/inventory-in" element={<InventoryInPage />} />
          <Route path="/inventory-out" element={<InventoryOutPage />} />
          <Route path="/dealer-distribution" element={<DealerDistributionPage />} />
          <Route path="/verify" element={<VerifyActivationPage />} />
          <Route path="/fraud-bi" element={<FraudAndLifecyclePage />} />
          <Route path="/printer-mng" element={<PrinterMngPage />} />
          <Route path="/job-sync" element={<JobSyncAndIntegrationPage />} />
          <Route path="/inbrand-app" element={<InBrandAppPage />} />
          <Route path="/tool-support" element={<ToolSupportAndDvpPage />} />
          <Route path="/screens-catalog" element={<ScreensCatalogPage />} />
          <Route path="/media" element={<MediaLibraryPage />} />
          <Route path="/license-templates" element={<LicenseTemplatesPage />} />
          <Route path="/reports" element={<ReportsHubPage />} />
          <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
          <Route path="*" element={<DashboardPage />} />
        </Route>
      </Routes>
      <VinaCopilotDrawer
        key={ssoSession?.authenticated ? `sso_${ssoSession.sub || ssoSession.email}` : (user?.userCode || 'stamp')}
        botName="StampCopilot"
        providerLabel="Gemini 3.5 Flash"
        roleLabel={ssoSession?.authenticated ? (ssoSession.name || ssoSession.email) : (user?.userName || 'Vận hành Tem QR')}
        welcomeMessage="Xin chào! Tôi là StampCopilot (Gemini 3.5 Flash AI v1.2.0) — hỗ trợ tra cứu serial tem QR, hàng đợi máy in Honeywell, tiến độ đồng bộ Blockchain/ELTS và lập lệnh in tem nháp."
        suggestedPrompts={[
          'Kiểm tra trạng thái serial tem QR gần nhất',
          'Xem hàng đợi máy in Honeywell Spooler',
          'Kiểm tra hàng đợi đồng bộ Blockchain & ELTS',
          'Tạo lệnh in tem nháp SP001 số lượng 70 cái'
        ]}
      />
    </VinaPageExportProvider>
  )
}
