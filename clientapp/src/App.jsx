/**
 * App.jsx — Khung ứng dụng MiniStamp theo chuẩn 2-Level Enterprise Layout.
 * - Top Navbar (56px, #be123c): Brand MiniStamp + Module Tabs (bao gồm Danh mục Master) + Ctrl+K + Màn hình 1:1 + Portal.
 * - Left Sub-Sidebar: Hiển thị chức năng phân hệ hiện tại + mục "Danh mục Master (25)" luôn hiển thị trực quan.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { api, getSavedUser, saveUser } from './api'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
import { Flash } from './components/UiKit'
import { VinaConsentCheckbox, VinaCopilotDrawer, submitVinaConsent } from './vinacore-ui'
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
      { type: 'link', to: '/fraud-bi?tab=bi', label: 'B7. Fraud Analytics BI', icon: 'chart', section: 'Tầng 4 · Báo cáo BI & Hóa đơn (B7)' },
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
    label: 'Product Center',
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
    <div className="vc-modal-backdrop" onClick={onClose}>
      <div className="vc-modal" role="dialog" aria-modal="true" aria-label="Quyền riêng tư NĐ 13/2023" onClick={e => e.stopPropagation()}>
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

function LoginScreen({ onLoggedIn }) {
  const [mode, setMode] = useState('login')
  const [userCode, setUserCode] = useState('admin@lamthao.vn')
  const [fullName, setFullName] = useState('')
  const [phone, setPhone] = useState('')
  const [password, setPassword] = useState('123456')
  const [consent, setConsent] = useState({ consentProfileAndLogin: false, consentPreferencesAndAiHistory: false })
  const [consentErr, setConsentErr] = useState(false)
  const [err, setErr] = useState('')
  const [info, setInfo] = useState('')
  const [busy, setBusy] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setInfo(''); setBusy(true)
    try {
      if (mode === 'register') {
        if (!consent.consentProfileAndLogin) {
          setConsentErr(true)
          setBusy(false)
          return
        }
        await submitVinaConsent('', {
          userId: userCode.trim(),
          email: userCode.trim(),
          fullName: fullName.trim() || userCode.trim(),
          phone: phone.trim() || null,
          role: 'Production',
          systemCode: 'MiniStamp',
          consentProfileAndLogin: consent.consentProfileAndLogin,
          consentPreferencesAndAiHistory: consent.consentPreferencesAndAiHistory
        })
        setInfo('Đã ghi nhận đồng thuận dữ liệu cá nhân theo NĐ 13/2023/NĐ-CP. Bạn có thể đăng nhập ngay.')
        setMode('login')
        setBusy(false)
        return
      }

      const r = await api.login({ UserCodeLogin: userCode.trim(), PasswordLogin: password, RememberMe: true, RedirectUrl: '/' })
      if (consent.consentProfileAndLogin) {
        await submitVinaConsent('', {
          userId: r.userCode || userCode.trim(),
          email: userCode.trim(),
          fullName: r.userName || userCode.trim(),
          role: 'Admin',
          systemCode: 'MiniStamp',
          consentProfileAndLogin: consent.consentProfileAndLogin,
          consentPreferencesAndAiHistory: consent.consentPreferencesAndAiHistory
        }).catch(() => {})
      }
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
        <div className="tabs" style={{ marginBottom: 12, width: '100%' }}>
          <button type="button" className={`tab-btn ${mode === 'login' ? 'active' : ''}`} style={{ flex: 1 }} onClick={() => { setMode('login'); setErr(''); setConsentErr(false) }}>
            Đăng nhập
          </button>
          <button type="button" className={`tab-btn ${mode === 'register' ? 'active' : ''}`} style={{ flex: 1 }} onClick={() => { setMode('register'); setErr(''); setInfo('') }}>
            Đăng ký &amp; NĐ 13
          </button>
        </div>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        {info && <Flash msg={{ ok: true, text: info }} onClose={() => setInfo('')} />}
        <form onSubmit={submit}>
          <div style={{ marginBottom: 10 }}>
            <label>Tài khoản (UserCode / Email)</label>
            <input required value={userCode} onChange={e => setUserCode(e.target.value)} placeholder="admin@lamthao.vn" />
          </div>
          {mode === 'register' ? (
            <>
              <div style={{ marginBottom: 10 }}>
                <label>Họ và tên</label>
                <input required value={fullName} onChange={e => setFullName(e.target.value)} placeholder="Nguyễn Văn An" />
              </div>
              <div style={{ marginBottom: 10 }}>
                <label>Số điện thoại</label>
                <input value={phone} onChange={e => setPhone(e.target.value)} placeholder="0903123456" />
              </div>
            </>
          ) : (
            <div style={{ marginBottom: 12 }}>
              <label>Mật khẩu</label>
              <input type="password" required value={password} onChange={e => setPassword(e.target.value)} placeholder="••••••" />
            </div>
          )}
          <div style={{ marginBottom: 12 }}>
            <VinaConsentCheckbox
              consentProfileAndLogin={consent.consentProfileAndLogin}
              consentPreferencesAndAiHistory={consent.consentPreferencesAndAiHistory}
              onChange={(next) => { setConsent(next); if (next.consentProfileAndLogin) setConsentErr(false) }}
              showError={consentErr}
            />
          </div>
          <button
            type="submit"
            className="btn"
            style={{ width: '100%' }}
            disabled={busy || (mode === 'register' && !consent.consentProfileAndLogin)}
          >
            {busy ? 'Đang xử lý...' : (mode === 'register' ? 'Xác nhận Đồng thuận NĐ 13' : 'Đăng nhập hệ thống')}
          </button>
        </form>
        <div className="muted" style={{ marginTop: 14, fontSize: 12, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <span>TK mẫu: <span className="mono">admin@lamthao.vn / 123456</span></span>
          <NavLink to="/verify" style={{ color: 'var(--brand)', fontWeight: 600 }}>Tra cứu QR công khai</NavLink>
        </div>
      </div>
    </div>
  )
}

function Shell({ user, onLogout }) {
  const modules = useMemo(() => buildModules(), [])
  const [navQuery, setNavQuery] = useState('')
  const [collapsed, setCollapsed] = useState(false)
  const [mobileNavOpen, setMobileNavOpen] = useState(false)
  const [privacyOpen, setPrivacyOpen] = useState(false)
  const [masterOpen, setMasterOpen] = useState(true)
  const [cmdOpen, setCmdOpen] = useState(false)
  const [activeModKey, setActiveModKey] = useState('overview')
  const loc = useLocation()
  const nav = useNavigate()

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
    const current = modules.find(m => m.key === activeModKey)
    const full = `${loc.pathname}${loc.search || ''}`
    const staysInCurrent = current?.items.some(it => it.to === full || it.to.split('?')[0] === loc.pathname)
    if (!staysInCurrent) {
      setActiveModKey(matched.mod.key)
    }
  }, [matched, modules, loc.pathname, loc.search])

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

  const visibleMasterItems = useMemo(() => {
    if (!q) return MASTER_ITEMS
    return MASTER_ITEMS.filter(it =>
      it.label.toLowerCase().includes(q) ||
      (it.sub || '').toLowerCase().includes(q) ||
      it.to.toLowerCase().includes(q)
    )
  }, [q])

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
    <div className="ms-shell">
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
        <NavLink to="/" className="ms-brand">
          <div className="ms-brand-mark"><Icon name="shield" size={18} /></div>
          <div>
            <div className="ms-brand-name">MiniStamp</div>
            <div className="ms-brand-sub">InBrand QR Shield</div>
          </div>
        </NavLink>

        <nav className="ms-top-tabs" aria-label="Phân hệ chính">
          {modules.map(m => (
            <button
              key={m.key}
              type="button"
              className={`ms-top-tab ${activeModule.key === m.key ? 'active' : ''}`}
              onClick={() => handleSelectTopTab(m)}
            >
              <Icon name={m.icon} size={15} />
              <span>{m.label}</span>
            </button>
          ))}
        </nav>

        <div className="ms-top-right">
          <button type="button" className="ms-top-btn" onClick={() => setCmdOpen(true)} title="Tìm nhanh toàn hệ thống (Ctrl+K)">
            <Icon name="search" size={14} />
            <span>Tìm nhanh</span>
            <span className="ms-kbd">Ctrl+K</span>
          </button>
          <NavLink to="/screens-catalog" className="ms-top-btn" title="Thư mục 209 màn hình 1:1 Pure React">
            <span>209 Màn hình</span>
          </NavLink>
          <a href={PORTAL_URL} target="_blank" rel="noreferrer" className="ms-top-btn">
            <span>Portal</span>
            <Icon name="external" size={13} />
          </a>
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
        <aside className={`ms-sidebar ${collapsed ? 'collapsed' : ''} ${mobileNavOpen ? 'mobile-open' : ''}`} aria-label="Menu chức năng con">
          <div className="ms-sidebar-head">
            <div className="ms-sidebar-title" title={activeModule.label}>{activeModule.label}</div>
            <div style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
              <button
                type="button"
                className="ms-collapse-btn"
                onClick={() => setCollapsed(v => !v)}
                title={collapsed ? 'Mở rộng menu trái' : 'Thu gọn menu trái'}
                aria-label="Thu gọn hoặc mở rộng thanh bên"
              >
                <Icon name="panel" size={15} />
              </button>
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
            {visibleItems.length === 0 && activeModule.key === 'master' && (
              <div className="muted center" style={{ padding: '14px 8px', fontSize: 12 }}>
                Không tìm thấy mục phù hợp.
              </div>
            )}
            {visibleItems.map((it, idx) => {
              const prevSec = idx > 0 ? visibleItems[idx - 1].section : null
              const showSection = Boolean(it.section && it.section !== prevSec)
              return (
                <React.Fragment key={it.to}>
                  {showSection && <div className="ms-subnav-group">{it.section}</div>}
                  <NavLink
                    to={it.to}
                    end={it.end}
                    title={it.sub ? `${it.label} (${it.sub})` : it.label}
                    className={() => `ms-sublink ${matchesItem(it, visibleItems) ? 'active' : ''}`}
                  >
                    <Icon name={it.icon || activeModule.icon} size={15} />
                    <span className="ms-sublink-label">{it.label}</span>
                    {it.count !== undefined && <span className="ms-sublink-badge">{it.count}</span>}
                  </NavLink>
                </React.Fragment>
              )
            })}

            {activeModule.key !== 'master' && (
              <>
                <button
                  type="button"
                  className="ms-sidebar-group-head"
                  onClick={() => setMasterOpen(v => !v)}
                  aria-expanded={masterOpen}
                >
                  <span>Danh mục Master ({MASTER_ITEMS.length})</span>
                  <span>{masterOpen ? '▾' : '▸'}</span>
                </button>
                {masterOpen && visibleMasterItems.map(it => (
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
              </>
            )}
          </nav>

          <div className="ms-sidebar-foot">
            <NavLink to="/public-verify">Cổng QR</NavLink>
            <button type="button" className="link-btn" onClick={() => { setPrivacyOpen(true); setMobileNavOpen(false) }}>
              NĐ 13/2023
            </button>
            <button type="button" className="link-btn" onClick={onLogout}>
              Đăng xuất ({user?.userCode || 'admin'})
            </button>
          </div>
        </aside>

        <div className="ms-main">
          <div className="ms-subbar">
            <div className="breadcrumb">
              <span>MiniStamp</span>
              <span>/</span>
              <span>{activeBread.module}</span>
              <span>/</span>
              <strong>{activeBread.page}</strong>
            </div>
            <div className="subbar-actions">
              <button
                type="button"
                className="btn ghost sm"
                onClick={() => api.exportStampExcel().catch(e => alert(e.message))}
              >
                <Icon name="order" size={14} /> Xuất Excel (.xlsx)
              </button>
              <button
                type="button"
                className="btn ghost sm"
                onClick={() => api.exportStampPdf().catch(e => alert(e.message))}
              >
                <Icon name="printer" size={14} /> In / Tải PDF
              </button>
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
      <PrivacyConsentModal
        open={privacyOpen}
        onClose={() => setPrivacyOpen(false)}
        actorEmail={user?.userCode || 'admin@lamthao.vn'}
        actorName={user?.userName || 'Quản trị MiniStamp'}
        actorRole="Admin"
      />
    </div>
  )
}

/**
 * Thành phần gốc điều hướng toàn bộ ứng dụng MiniStamp (InBrand QR Shield).
 */
export default function App() {
  const [user, setUser] = useState(() => getSavedUser())
  const loc = useLocation()
  const nav = useNavigate()

  if (!user && loc.pathname.toLowerCase() === '/verify') {
    return <PublicVerifyPortalPage onGoAdmin={() => nav('/')} />
  }

  if (!user) {
    return <LoginScreen onLoggedIn={u => setUser(u)} />
  }

  const handleLogout = () => {
    fetch('/api/v1/auth/logout', { method: 'POST', credentials: 'same-origin' }).catch(() => {})
    saveUser(null)
    setUser(null)
  }

  return (
    <>
      <Routes>
        <Route element={<Shell user={user} onLogout={handleLogout} />}>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/stamp-batches" element={<StampBatchesPage />} />
          <Route path="/inventory-in" element={<InventoryInPage />} />
          <Route path="/inventory-out" element={<InventoryOutPage />} />
          <Route path="/dealer-distribution" element={<DealerDistributionPage />} />
          <Route path="/verify" element={<VerifyActivationPage />} />
          <Route path="/public-verify" element={<PublicVerifyPortalPage />} />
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
        key={user?.userCode || 'stamp'}
        botName="StampCopilot"
        providerLabel="Gemini 3.5 Flash"
        roleLabel={user?.userName || 'Vận hành Tem QR'}
        welcomeMessage="Xin chào! Tôi là StampCopilot (Gemini 3.5 Flash AI v1.2.0) — hỗ trợ tra cứu serial tem QR, hàng đợi máy in Honeywell, tiến độ đồng bộ Blockchain/ELTS và lập lệnh in tem nháp."
        suggestedPrompts={[
          'Kiểm tra trạng thái serial tem QR gần nhất',
          'Xem hàng đợi máy in Honeywell Spooler',
          'Kiểm tra hàng đợi đồng bộ Blockchain & ELTS',
          'Tạo lệnh in tem nháp SP001 số lượng 70 cái'
        ]}
      />
    </>
  )
}
