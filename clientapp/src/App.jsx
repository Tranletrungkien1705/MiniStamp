/**
 * App.jsx — Khung ứng dụng MiniStamp (Single Clean Left Sidebar + Mobile Drawer + Per-Screen Export + MiniSSO OIDC).
 * - Một thanh điều hướng trái duy nhất (6 phân hệ nghiệp vụ + 25 Danh mục Master) + Top Context Breadcrumb.
 * - Xuất Excel (.xlsx) & In / Tải PDF động theo từng màn hình qua VinaPageExportContext.
 * - Tích hợp MiniSSO OAuth2/OIDC; tuyệt đối không hiển thị checkbox Chính sách dữ liệu trên màn hình Đăng nhập.
 */
import React, { useEffect, useMemo, useRef, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { api, getSavedUser, saveUser } from './api'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
import { Flash, Modal } from './components/UiKit'
import {
  VinaConsentCheckbox,
  VinaAppSwitcherButton,
  VinaNotifBell,
  VinaRowDetailHost,
  VinaLanguageSwitcher,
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
import InventoryInDetailPage from './pages/InventoryInDetailPage'
import InventoryOutPage from './pages/InventoryOutPage'
import InventoryOutDetailPage from './pages/InventoryOutDetailPage'
import JobSyncAndIntegrationPage from './pages/JobSyncAndIntegrationPage'
import LicenseTemplatesPage from './pages/LicenseTemplatesPage'
import MediaLibraryPage from './pages/MediaLibraryPage'
import PrinterMngPage from './pages/PrinterMngPage'
import PublicVerifyPortalPage from './pages/PublicVerifyPortalPage'
import ReportsHubPage from './pages/ReportsHubPage'
import ScreensCatalogPage from './pages/ScreensCatalogPage'
import StampBatchesPage from './pages/StampBatchesPage'
import StampBatchDetailPage from './pages/StampBatchDetailPage'
import GenTimesDetailPage from './pages/GenTimesDetailPage'
import ToolSupportAndDvpPage from './pages/ToolSupportAndDvpPage'
import VerifyActivationPage from './pages/VerifyActivationPage'

const isPublicPath = (p) => p.startsWith('/public-verify') || p.startsWith('/scan')

const CORE_ROUTES_META = {
  '/': { label: 'Tổng quan Điều hành', icon: 'dashboard', end: true },
  '/media': { label: 'Thư viện Media & Mẫu tem', icon: 'image' },
  '/license-templates': { label: 'Bản quyền, Mẫu HĐ & Email', icon: 'key' },
  '/stamp-batches': { label: 'Lô tem QR & thiết kế mẫu', icon: 'qr' },
  '/inventory-in': { label: 'Phiếu nhập kho', icon: 'warehouse' },
  '/inventory-out': { label: 'Xuất kho & Xuất chéo ĐL', icon: 'car' },
  '/dealer-distribution': { label: 'Đơn đặt hàng & Khuyến mãi', icon: 'order' },
  '/verify': { label: 'Xác thực QR & bảo hành', icon: 'shield' },
  '/fraud-bi': { label: 'Chống giả & vòng đời mã QR', icon: 'shield' },
  '/printer-mng': { label: 'Máy in tem & hàng đợi in', icon: 'printer' },
  '/job-sync': { label: 'Đồng bộ dữ liệu & chuỗi khối', icon: 'layers' },
  '/inbrand-app': { label: 'Ứng dụng InBrand · Phiếu quà · Đại lý', icon: 'order' },
  '/tool-support': { label: 'Công cụ hỗ trợ · Phân phối · Khóa tem', icon: 'wrench' },
  '/screens-catalog': { label: 'Danh mục 209 màn hình', icon: 'layers', count: 209 },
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
    label: 'Quy trình tem chống giả',
    icon: 'dashboard',
    items: [
      { type: 'link', to: '/', label: 'Tổng quan Chống giả', icon: 'dashboard', end: true, section: 'Bước 1 · Sản phẩm & tạo lô tem' },
      { type: 'link', to: '/catalog/mst-products', label: 'Sản phẩm dán tem', icon: 'layers', section: 'Bước 1 · Sản phẩm & tạo lô tem' },
      { type: 'link', to: '/stamp-batches?tab=gentimes', label: 'Tạo lô số seri & mã PIN', icon: 'qr', section: 'Bước 1 · Sản phẩm & tạo lô tem' },
      { type: 'link', to: '/media', label: 'Thư viện Media & Mẫu tem', icon: 'image', section: 'Bước 1 · Sản phẩm & tạo lô tem' },

      { type: 'link', to: '/printer-mng', label: 'Máy in tem & hàng đợi in', icon: 'printer', section: 'Bước 2 · In tem & kho đại lý' },
      { type: 'link', to: '/stamp-batches?tab=secrets', label: 'Tem bí mật & đóng hộp 3 cấp', icon: 'qr', section: 'Bước 2 · In tem & kho đại lý' },
      { type: 'link', to: '/inventory-in', label: 'Phiếu nhập kho tem', icon: 'warehouse', section: 'Bước 2 · In tem & kho đại lý' },
      { type: 'link', to: '/inventory-out', label: 'Xuất kho & phân phối đại lý', icon: 'car', section: 'Bước 2 · In tem & kho đại lý' },
      { type: 'link', to: '/dealer-distribution', label: 'Đơn đặt hàng & khuyến mãi', icon: 'order', section: 'Bước 2 · In tem & kho đại lý' },

      { type: 'link', to: '/verify', label: 'Tra cứu QR & bảo hành điện tử', icon: 'shield', section: 'Bước 3 · Xác thực & chống hàng giả' },
      { type: 'link', to: '/fraud-bi?tab=alerts', label: 'Cảnh báo bán lấn vùng', icon: 'shield', section: 'Bước 3 · Xác thực & chống hàng giả' },
      { type: 'link', to: '/job-sync', label: 'Đồng bộ dữ liệu & chuỗi khối', icon: 'layers', section: 'Bước 3 · Xác thực & chống hàng giả' },
      { type: 'link', to: '/tool-support', label: 'Công cụ hỗ trợ · Sửa lỗi khách hàng', icon: 'wrench', section: 'Bước 3 · Xác thực & chống hàng giả' },

      { type: 'link', to: '/reports', label: `Báo cáo nhập hàng & bán ra (${REPORTS_CATALOG.length})`, icon: 'chart', count: REPORTS_CATALOG.length, section: 'Bước 4 · Báo cáo & hóa đơn' },
      { type: 'link', to: '/fraud-bi?tab=bi', label: 'Phân tích gian lận', icon: 'chart', section: 'Bước 4 · Báo cáo & hóa đơn' },
      { type: 'link', to: '/license-templates', label: 'Bản quyền, Mẫu HĐ & Email', icon: 'key', section: 'Bước 4 · Báo cáo & hóa đơn' },
      { type: 'link', to: '/screens-catalog', label: 'Danh mục 209 màn hình', icon: 'layers', count: 209, section: 'Bước 4 · Báo cáo & hóa đơn' },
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
    label: 'Xác thực & địa bàn',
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
    label: 'Báo cáo & hóa đơn',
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
      setStatusMsg({ ok: true, text: 'Đã lưu xác nhận đồng thuận Chính sách dữ liệu/NĐ-CP.' })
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
      <div className="vc-modal" role="dialog" aria-modal="true" aria-label="Quyền riêng tư Chính sách dữ liệu" onMouseDown={e => e.stopPropagation()} onClick={e => e.stopPropagation()}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
          <h3 style={{ margin: 0, fontSize: 16 }}>Quyền riêng tư &amp; Đồng thuận (Chính sách dữ liệu/NĐ-CP)</h3>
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

function SsoLoginRedirect({ ssoLoginUrl = '/api/auth/sso/login' }) {
  const href = `${ssoLoginUrl}?returnTo=${encodeURIComponent('/')}`
  useEffect(() => {
    window.location.assign(href)
  }, [href])

  return (
    <div style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a', padding: 20 }}>
      <div className="card" style={{ maxWidth: 420, width: '100%', textAlign: 'center', marginBottom: 0 }}>
        <div className="login-logo" style={{ justifyContent: 'center' }}>
          <div className="brand-mark"><Icon name="shield" size={20} /></div>
          <div style={{ textAlign: 'left' }}>
            <h1 style={{ margin: 0, fontSize: 19 }}>MiniStamp</h1>
            <div className="muted">VinaCore QR Shield · Chống giả &amp; Bảo hành ĐT</div>
          </div>
        </div>
        <div className="muted" style={{ margin: '12px 0 16px' }}>
          Đang chuyển hướng sang cổng đăng nhập tập trung MiniSSO...
        </div>
        <a className="btn" style={{ width: '100%' }} href={href}>
          Đăng nhập lại qua MiniSSO
        </a>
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
  const [openGroups, setOpenGroups] = useState({})
  const [openSections, setOpenSections] = useState({})
  const [masterOpen, setMasterOpen] = useState(false)
  const [cmdOpen, setCmdOpen] = useState(false)
  const [exportBusy, setExportBusy] = useState(false)
  const [exportErr, setExportErr] = useState('')
  const [activeModKey, setActiveModKey] = useState('overview')
  const loc = useLocation()
  const nav = useNavigate()
  const { exportConfig } = useVinaPageExportContext()

  const ssoAuthority = (ssoSession?.authority || 'https://minisso-pw2f.onrender.com').replace(/\/$/, '')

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
    if (qStr) {
      if (it.to === '/stamp-batches?tab=gentimes' && loc.pathname.startsWith('/gen-times/')) return true
      return loc.pathname === p && loc.search === `?${qStr}`
    }
    if (p === '/') return loc.pathname === '/'
    if (p === '/inventory-in' && loc.pathname.startsWith('/inventory-in/')) return true
    if (p === '/inventory-out' && loc.pathname.startsWith('/inventory-out/')) return true
    if (p === '/stamp-batches' && loc.pathname.startsWith('/stamp-batches/')) return true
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
    const prefixMap = [
      ['/inventory-in/', '/inventory-in'],
      ['/inventory-out/', '/inventory-out'],
      ['/stamp-batches/', '/stamp-batches'],
      ['/gen-times/', '/stamp-batches?tab=gentimes'],
    ]
    for (const [prefix, targetTo] of prefixMap) {
      if (loc.pathname.startsWith(prefix)) {
        for (const m of modules) {
          const hit = m.items.find(it => it.to === targetTo)
          if (hit) return { mod: m, item: hit }
        }
      }
    }
    return null
  }, [modules, loc.pathname, loc.search])

  useEffect(() => {
    if (!matched) return
    setActiveModKey(matched.mod.key)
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
    <div className="ms-shell">
      <VinaRowDetailHost />
      <header className="ms-topbar vc-topbar">
        <div className="ms-topbar-left">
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
            className="vc-tb-btn vc-tb-icon ms-side-toggle"
            onClick={() => setSidebarCollapsed(v => !v)}
            title={sidebarCollapsed ? 'Mở rộng menu trái' : 'Thu gọn menu trái'}
            aria-label="Thu gọn hoặc mở rộng thanh bên"
            aria-pressed={sidebarCollapsed}
          >
            {sidebarCollapsed ? '☰' : '⇄'}
          </button>
          <VinaAppSwitcherButton />
          <NavLink to="/" className="ms-brand">
            <div className="ms-brand-mark"><Icon name="shield" size={18} /></div>
            <div>
              <div className="ms-brand-name">MiniStamp</div>
              <div className="ms-brand-sub">VinaCore QR Shield</div>
            </div>
          </NavLink>

          <div className="ms-top-context" aria-label="Ngữ cảnh màn hình hiện tại">
            <span className="ms-top-crumb-group">{activeBread.module}</span>
            <span className="ms-top-crumb-page">{activeBread.page}</span>
          </div>
        </div>

        <div className="ms-top-right">
          <button type="button" className="ms-top-btn ms-cmd-btn" onClick={() => setCmdOpen(true)} title="Tìm nhanh toàn hệ thống (Ctrl+K)">
            <Icon name="search" size={14} />
            <span className="ms-top-btn-label">Tìm nhanh</span>
            <span className="ms-kbd">Ctrl+K</span>
          </button>
          <VinaNotifBell />
          <VinaLanguageSwitcher />
          {ssoSession?.authenticated ? (
            <>
              <button type="button" className="ms-top-btn ms-user-btn" onClick={() => setSessionModalOpen(true)} title="Phiên đăng nhập MiniSSO">
                <Icon name="users" size={14} />
                <span className="ms-user-label">{activeUserLabel}</span>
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
                          title={it.label}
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
                title={it.label}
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
              Chính sách dữ liệu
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
  )
}

/**
 * Thành phần gốc điều hướng toàn bộ ứng dụng MiniStamp (VinaCore QR Shield).
 */
export default function App() {
  const [user, setUser] = useState(() => getSavedUser())
  const [ssoSession, setSsoSession] = useState({ authenticated: false, checked: false, loading: true, ssoLoginUrl: '/api/auth/sso/login', authority: 'https://minisso-pw2f.onrender.com' })
  const [ssoError, setSsoError] = useState('')
  const [ssoRetrying, setSsoRetrying] = useState(false)
  const nav = useNavigate()
  const appLoc = useLocation()
  const isPublic = isPublicPath(appLoc.pathname)

  const startSsoLogin = (resetRetry = false) => {
    if (resetRetry) {
      try { sessionStorage.removeItem('vc_sso_retried') } catch {}
    }
    const fullReturnTo = `${window.location.pathname}${window.location.search}${window.location.hash}`
    window.location.assign(
      `${ssoSession?.ssoLoginUrl || '/api/auth/sso/login'}?returnTo=${encodeURIComponent(fullReturnTo)}`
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
          try { sessionStorage.removeItem('vc_sso_retried') } catch {}
          setUser(prev => prev || { userCode: s.email || s.sub || 'SSO', userName: s.name || s.email || 'MiniSSO', roles: s.roles || ['Admin'], viaSso: true })
        }
      })
      .catch(() => setSsoSession(prev => ({ ...prev, checked: true, loading: false })))
  }, [])

  useEffect(() => {
    if (isPublic || !ssoSession.checked || ssoSession.authenticated) return undefined
    if (!ssoError) {
      startSsoLogin()
      return undefined
    }
    let alreadyRetried = false
    try { alreadyRetried = sessionStorage.getItem('vc_sso_retried') === '1' } catch {}
    if (!alreadyRetried) {
      try { sessionStorage.setItem('vc_sso_retried', '1') } catch {}
      setSsoRetrying(true)
      const timer = window.setTimeout(() => startSsoLogin(), 1200)
      return () => window.clearTimeout(timer)
    }
    setSsoRetrying(false)
    return undefined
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
    if (!ssoSession.checked || (!ssoSession.authenticated && (!ssoError || ssoRetrying))) {
      return (
        <div style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a', color: '#e2e8f0', fontSize: 15, padding: 20, textAlign: 'center' }}>
          <div>{ssoRetrying ? 'Đang tự động kết nối lại cổng MiniSSO...' : 'Đang đồng bộ phiên đăng nhập tập trung MiniSSO...'}</div>
        </div>
      )
    }
    if (!ssoSession.authenticated) {
      return (
        <div style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a', padding: 20 }}>
          <div className="card" style={{ maxWidth: 420, width: '100%', textAlign: 'center', marginBottom: 0 }}>
            <h2 style={{ margin: '0 0 8px' }}>MiniStamp · VinaCore QR Shield</h2>
            <div className="muted" style={{ marginBottom: 16 }}>
              Phiên đăng nhập MiniSSO tạm gián đoạn ({ssoError}). Vui lòng thử kết nối lại.
            </div>
            <button type="button" className="btn" style={{ width: '100%' }} onClick={() => startSsoLogin(true)}>
              Đăng nhập lại qua MiniSSO
            </button>
          </div>
        </div>
      )
    }
  }

  return (
    <VinaPageExportProvider>
      <Routes>
        <Route path="/login" element={<SsoLoginRedirect ssoLoginUrl={ssoSession?.ssoLoginUrl || '/api/auth/sso/login'} />} />
        <Route path="/public-verify" element={<PublicVerifyPortalPage onGoAdmin={() => nav('/')} />} />
        <Route element={<Shell user={user} ssoSession={ssoSession} onLoggedIn={u => setUser(u)} onLogout={handleLogout} />}>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/stamp-batches" element={<StampBatchesPage />} />
          <Route path="/stamp-batches/new" element={<StampBatchDetailPage mode="create" />} />
          <Route path="/stamp-batches/:id" element={<StampBatchDetailPage mode="detail" />} />
          <Route path="/gen-times/new" element={<GenTimesDetailPage mode="create" />} />
          <Route path="/gen-times/:id" element={<GenTimesDetailPage mode="detail" />} />
          <Route path="/inventory-in" element={<InventoryInPage />} />
          <Route path="/inventory-in/new" element={<InventoryInDetailPage mode="create" />} />
          <Route path="/inventory-in/:id" element={<InventoryInDetailPage mode="detail" />} />
          <Route path="/inventory-out" element={<InventoryOutPage />} />
          <Route path="/inventory-out/new" element={<InventoryOutDetailPage mode="create" />} />
          <Route path="/inventory-out/:id" element={<InventoryOutDetailPage mode="detail" />} />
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
