import { openVinaPdfPreview } from './vinacore-ui'

const BASE = '/api/v1'
const SESSION_KEY = 'ministamp_user_v1'

export function getSavedUser() {
  try {
    const raw = localStorage.getItem(SESSION_KEY)
    return raw ? JSON.parse(raw) : null
  } catch { return null }
}

export function saveUser(user) {
  try {
    if (user) localStorage.setItem(SESSION_KEY, JSON.stringify(user))
    else localStorage.removeItem(SESSION_KEY)
  } catch (err) {
    console.warn('[MiniStamp] Không thể lưu phiên người dùng vào localStorage:', err)
  }
}

export function qs(params = {}) {
  const sp = new URLSearchParams()
  for (const [k, v] of Object.entries(params)) {
    if (v !== undefined && v !== null && String(v).trim() !== '') {
      sp.set(k, String(v).trim())
    }
  }
  const s = sp.toString()
  return s ? `?${s}` : ''
}

export async function apiFetch(path, opts = {}) {
  const url = path.startsWith('/api/') ? path : BASE + path
  const res = await fetch(url, {
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json', ...(opts.headers || {}) },
    ...opts,
    body: opts.body !== undefined ? JSON.stringify(opts.body) : undefined
  })
  const text = await res.text()
  let data = null
  try { data = text ? JSON.parse(text) : null } catch { data = text }
  if (!res.ok) {
    const code = data?.errorCode ? `[${data.errorCode}] ` : ''
    const msg = data?.error || data?.title || (typeof data === 'string' && data) || `Lỗi HTTP ${res.status}`
    throw new Error(code + msg)
  }
  return data
}

export function extractList(data) {
  if (!data) return { items: [], total: 0, page: 1, pageSize: 20 }
  if (Array.isArray(data)) return { items: data, total: data.length, page: 1, pageSize: data.length || 20 }
  const items = data.items || data.Items || data.data || data.Data || data.rows || data.Rows || data.results || []
  const total = data.total ?? data.Total ?? data.totalCount ?? data.TotalCount ?? items.length
  const page = data.page ?? data.Page ?? 1
  const pageSize = data.pageSize ?? data.PageSize ?? 20
  return { items: Array.isArray(items) ? items : [], total, page, pageSize, raw: data }
}

export function exportRowsCsv(filename, rows) {
  if (!rows || rows.length === 0) return false
  const cols = Object.keys(rows[0]).filter(k => rows[0][k] === null || typeof rows[0][k] !== 'object')
  const esc = (v) => {
    const s = v === null || v === undefined ? '' : String(v)
    return `"${s.replace(/"/g, '""')}"`
  }
  const lines = [cols.map(esc).join(','), ...rows.map(r => cols.map(c => esc(r[c])).join(','))]
  const blob = new Blob(['\uFEFF' + lines.join('\r\n')], { type: 'text/csv;charset=utf-8;' })
  const a = document.createElement('a')
  a.href = URL.createObjectURL(blob)
  a.download = filename.endsWith('.csv') ? filename : `${filename}.csv`
  document.body.appendChild(a)
  a.click()
  setTimeout(() => { URL.revokeObjectURL(a.href); a.remove() }, 300)
  return true
}

export async function previewPdfFile(url, opts = {}, fallbackName = 'document.pdf', title = 'Xem trước tài liệu PDF A4') {
  const headers = {}
  if (opts.body !== undefined) headers['Content-Type'] = 'application/json'
  const res = await fetch(url, {
    credentials: 'same-origin',
    method: opts.method || 'GET',
    headers,
    body: opts.body !== undefined ? JSON.stringify(opts.body) : undefined
  })
  if (!res.ok) {
    let msg = `Lỗi xuất PDF HTTP ${res.status}`
    try {
      const data = await res.json()
      msg = data?.error || data?.message || msg
    } catch { /* ignore */ }
    throw new Error(msg)
  }
  const blob = await res.blob()
  const cd = res.headers.get('Content-Disposition') || ''
  const match = cd.match(/filename\*=UTF-8''([^;]+)|filename="?([^";]+)"?/i)
  const fileName = decodeURIComponent(match?.[1] || match?.[2] || fallbackName)
  openVinaPdfPreview(blob, title || fileName, fileName)
}

export async function downloadFile(url, opts = {}, fallbackName = 'export.bin') {
  // Only the static catalogue opts in. Other legacy report/download requests keep their existing behaviour.
  const catalogFormat = opts.catalogFormat === 'xlsx' || opts.catalogFormat === 'pdf' ? opts.catalogFormat : null
  if (catalogFormat && url !== BASE + '/export/table.' + catalogFormat) throw new Error('Đường dẫn xuất danh mục không hợp lệ.')
  const headers = {}
  if (opts.body !== undefined) headers['Content-Type'] = 'application/json'
  const res = await fetch(url, {
    credentials: 'same-origin',
    method: opts.method || 'GET',
    headers,
    body: opts.body !== undefined ? JSON.stringify(opts.body) : undefined,
    ...(catalogFormat ? { redirect: 'error', _vcRefreshRetried: true } : {})
  })
  if (!res.ok) {
    let msg = `Lỗi xuất tệp HTTP ${res.status}`
    try {
      const data = await res.json()
      msg = data?.error || data?.message || msg
    } catch { /* ignore */ }
    throw new Error(msg)
  }
  const blob = await res.blob()
  if (catalogFormat) {
    const expectedType = catalogFormat === 'xlsx' ? 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' : 'application/pdf'
    const actualType = (res.headers.get('Content-Type') || '').split(';')[0].trim().toLowerCase()
    const magic = catalogFormat === 'xlsx' ? [0x50, 0x4B, 0x03, 0x04] : [0x25, 0x50, 0x44, 0x46, 0x2D]
    const signature = new Uint8Array(await blob.slice(0, magic.length).arrayBuffer())
    if (actualType !== expectedType || blob.size <= 100 || signature.length !== magic.length || !magic.every((byte, i) => signature[i] === byte)) {
      throw new Error('Tệp xuất danh mục không đúng định dạng. Chưa tải tệp.')
    }
  }
  const cd = res.headers.get('Content-Disposition') || ''
  const match = cd.match(/filename\*=UTF-8''([^;]+)|filename="?([^";]+)"?/i)
  const fileName = decodeURIComponent(match?.[1] || match?.[2] || fallbackName)
  if (catalogFormat && fileName !== fallbackName) throw new Error('Tên tệp xuất danh mục không hợp lệ. Chưa tải tệp.')
  const objUrl = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = objUrl
  a.download = fileName
  document.body.appendChild(a)
  a.click()
  a.remove()
  setTimeout(() => URL.revokeObjectURL(objUrl), 1500)
}

export function fmtMoney(n) {
  if (n === null || n === undefined || n === '') return '—'
  const v = Number(n)
  return Number.isNaN(v) ? String(n) : v.toLocaleString('vi-VN') + ' đ'
}

export function fmtNum(n) {
  if (n === null || n === undefined || n === '') return '—'
  const v = Number(n)
  return Number.isNaN(v) ? String(n) : v.toLocaleString('vi-VN')
}

export function fmtDate(s) {
  if (!s) return '—'
  const d = new Date(s)
  return Number.isNaN(d.getTime()) ? String(s) : d.toLocaleDateString('vi-VN')
}

export function fmtDateTime(s) {
  if (!s) return '—'
  const d = new Date(s)
  return Number.isNaN(d.getTime()) ? String(s) : d.toLocaleString('vi-VN')
}

export function todayIso() {
  return new Date().toISOString().slice(0, 10)
}

export function addDaysIso(days) {
  const d = new Date()
  d.setDate(d.getDate() + days)
  return d.toISOString().slice(0, 10)
}

// Lookups dùng chung cho toàn bộ Popup Picker của MiniStamp
export const lookups = {
  products: (q = '') => apiFetch('/products' + qs({ q })).then(extractList),
  stockProducts: (q = '') => apiFetch('/products' + qs({ q, productType: 'PRODUCT', flagActive: '1' })).then(extractList),
  customers: (q = '') => apiFetch('/customers' + qs({ q })).then(extractList),
  inventories: (q = '') => apiFetch('/inventories' + qs({ q })).then(extractList),
  invInTypes: (q = '') => apiFetch('/turbo-b/inv-in-types' + qs({ q })).then(extractList),
  invOutTypes: (q = '') => apiFetch('/inv-out-types' + qs({ keyword: q })).then(extractList),
  printTemps: (q = '') => apiFetch('/print-temps' + qs({ q })).then(extractList),
  batches: () => apiFetch('/batches').then(extractList),
  genTimes: (q = '') => apiFetch('/trademark-protection/gen-times' + qs({ q })).then(extractList),
  stamps: (q = '') => apiFetch('/stamps' + qs({ q })).then(extractList),
  verifiedIds: (q = '') => apiFetch('/inventory-verified-id' + qs({ idNo: q })).then(extractList),
  boxes: (q = '') => apiFetch('/inventory-box' + qs({ qrBoxNo: q, qty: 100 })).then(extractList),
  secrets: (q = '') => apiFetch('/inv-secrets' + qs({ q, recordcount: 100 })).then(extractList),
  provinces: (q = '') => apiFetch('/provinces' + qs({ q })).then(extractList),
  districts: (q = '') => apiFetch('/districts' + qs({ q })).then(extractList),
  wards: (q = '') => apiFetch('/wards' + qs({ q })).then(extractList),
  marketAreas: (q = '') => apiFetch('/market-areas' + qs({ q })).then(extractList),
  areas: (q = '') => apiFetch('/areas' + qs({ q })).then(extractList),
  customerTypes: (q = '') => apiFetch('/customer-types' + qs({ q })).then(extractList),
  customerGroups: (q = '') => apiFetch('/customer-groups' + qs({ q })).then(extractList),
  customerSources: (q = '') => apiFetch('/customer-sources' + qs({ q })).then(extractList),
  productGroups: (q = '') => apiFetch('/turbo-b/w3/product-groups' + qs({ q })).then(extractList),
  brands: (q = '') => apiFetch('/turbo-b/w9/brands' + qs({ keyword: q, page: 0, pageSize: 100 })).then(extractList),
  models: (q = '') => apiFetch('/turbo-b/w9/models' + qs({ keyword: q, page: 0, pageSize: 100 })).then(extractList),
  specs: (q = '') => apiFetch('/mst-spec' + qs({ specName: q })).then(extractList),
  units: (q = '') => apiFetch('/turbo-b/w10/units' + qs({ keyword: q, page: 0, pageSize: 100 })).then(extractList),
  vatRates: (q = '') => apiFetch('/turbo-b/w10/vat-rates' + qs({ keyword: q, page: 0, pageSize: 100 })).then(extractList),
  promotions: (q = '') => apiFetch('/promotions' + qs({ q })).then(extractList),
  loyaltyPrograms: (q = '') => apiFetch('/loyalty-programs' + qs({ q })).then(extractList),
  ctes: (q = '') => apiFetch('/ctes' + qs({ q })).then(extractList),
  kdes: (q = '') => apiFetch('/kdes' + qs({ q })).then(extractList),
  glns: () => apiFetch('/glns').then(extractList),
  nnts: (q = '') => apiFetch('/mst-nnt' + qs({ q })).then(extractList),
  sysUsers: (q = '') => apiFetch('/turbo-b/w11/sys-users' + qs({ keyword: q, page: 0, pageSize: 100 })).then(extractList),
  sysGroups: (q = '') => apiFetch('/turbo-b/w11/sys-groups' + qs({ keyword: q, page: 0, pageSize: 100 })).then(extractList),
  inventoryIns: (q = '') => apiFetch('/inventory-in' + qs({ ifInvInNo: q })).then(extractList),
  inventoryOuts: (q = '') => apiFetch('/inventory-out' + qs({ ifInvOutNo: q })).then(extractList),
}

export const api = {
  // Auth
  login: (b) => apiFetch('/turbo-b/w8/account/login', { method: 'POST', body: b }),
  loginLogs: (userCode) => apiFetch('/turbo-b/w8/account/login-logs' + qs({ userCode, take: 20 })),

  // Dashboard
  dashboard: () => apiFetch('/dashboard'),
  trademarkSummary: () => apiFetch('/trademark-protection/summary'),

  // Products & Customers
  products: (f) => apiFetch('/products' + qs(f)).then(extractList),
  productCreate: (b) => apiFetch('/products', { method: 'POST', body: b }),
  productImportPim: () => apiFetch('/products/import-pim', { method: 'POST' }),
  customers: (f) => apiFetch('/customers' + qs(f)).then(extractList),
  customerCreate: (b) => apiFetch('/customers', { method: 'POST', body: b }),

  // Batches / Stamps / GenTimes / Secret / Box
  batches: () => apiFetch('/batches').then(extractList),
  batchGet: (id) => apiFetch(`/batches/${id}`),
  batchDetail: (id) => apiFetch(`/batches/${id}/detail`),
  batchGenerate: async (b) => {
    const res = await fetch(BASE + '/batches', { method: 'POST', body: JSON.stringify(b), credentials: 'same-origin',
      headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
      redirect: 'error', _vcRefreshRetried: true, cache: 'no-store' })
    const type = (res.headers.get('Content-Type') || '').split(';')[0].trim().toLowerCase()
    if (res.status !== 200 || type !== 'application/json') throw new Error('Chưa xác định kết quả phát hành.')
    const raw = await res.text()
    if (raw.length > 64 || !/^\s*\{\s*"id"\s*:\s*[1-9][0-9]{0,9}\s*\}\s*$/.test(raw)) throw new Error('Phản hồi tạo lô chưa hợp lệ.')
    return JSON.parse(raw)
  },
  batchCreateMetadata: () => apiFetch('/batches', { cache: 'no-store', redirect: 'error', _vcRefreshRetried: true }),
  batchRevoke: (id) => apiFetch(`/batches/${id}/revoke`, { method: 'POST' }),
  stampQrSvgUrl: (code, px = 4) => `/api/v1/stamps/qr-svg?code=${encodeURIComponent(code)}&px=${px}`,
  stamps: (f) => apiFetch('/stamps' + qs(f)).then(extractList),
  rewards: () => apiFetch('/rewards').then(extractList),

  genTimes: (f) => apiFetch('/trademark-protection/gen-times' + qs(f)).then(extractList),
  genTimesDetail: (id) => apiFetch(`/trademark-protection/gen-times/${id}/detail`),
  genTimesCreate: (b) => apiFetch('/trademark-protection/gen-times', { method: 'POST', body: b }),
  genTimesDelete: (id) => apiFetch(`/trademark-protection/gen-times/${id}`, { method: 'DELETE' }),

  invSecrets: (f) => apiFetch('/inv-secrets' + qs(f)).then(extractList),
  invSecretCreate: (b) => apiFetch('/inv-secrets', { method: 'POST', body: b }),
  invSecretFlagUsed: (b) => apiFetch('/inv-secrets/flag-used', { method: 'POST', body: b }),
  invSecretDelete: (id) => apiFetch(`/inv-secrets/${id}`, { method: 'DELETE' }),

  invBoxes: (f) => apiFetch('/inventory-box' + qs(f)).then(extractList),
  invBoxGenerate: (b) => apiFetch('/inventory-box', { method: 'POST', body: b }),
  invBoxDelete: (id) => apiFetch(`/inventory-box/${id}`, { method: 'DELETE' }),

  // Inventory In (Master + Full Detail + Multi-line + QR Batch + Approve/Cancel + A4 PDF / Excel)
  inventoryIns: (f) => apiFetch('/inventory-in' + qs(f)).then(extractList),
  inventoryInGet: (id) => apiFetch(`/inventory-in/${id}`),
  inventoryInDetail: (id, f = {}) => apiFetch(`/inventory-in/${id}/detail` + qs(f)),
  inventoryInCreate: (b) => apiFetch('/inventory-in', { method: 'POST', body: b }),
  inventoryInFullCreate: (b) => apiFetch('/inventory-in/full', { method: 'POST', body: b }),
  inventoryInUpdate: (id, b) => apiFetch(`/inventory-in/${id}`, { method: 'PUT', body: b }),
  inventoryInApprove: (id, remark) => apiFetch(`/inventory-in/${id}/approve`, { method: 'POST', body: { remark } }),
  inventoryInCancel: (id, remark) => apiFetch(`/inventory-in/${id}/cancel`, { method: 'POST', body: { remark } }),
  inventoryInDelete: (id) => apiFetch(`/inventory-in/${id}`, { method: 'DELETE' }),
  inventoryInGenerateQrs: (id, b = {}) => apiFetch(`/inventory-in/${id}/generate-qrs`, { method: 'POST', body: b }),
  inventoryInPdfPreview: (id, invNo = '') => previewPdfFile(`${BASE}/inventory-in/${id}/pdf`, {}, `PhieuNhapKho-${invNo || id}.pdf`, `Phiếu nhập kho Tem & Hàng hóa ${invNo || '#' + id}`),
  inventoryInExcelDownload: (id, invNo = '') => downloadFile(`${BASE}/inventory-in/${id}/excel`, {}, `PhieuNhapKho-${invNo || id}.xlsx`),
  inventoryInDtls: (f) => apiFetch('/inventory-in-dtl' + qs(f)).then(extractList),
  inventoryInTemplateBatch: (b) => apiFetch('/inv-in-template-batch', { method: 'POST', body: b }),
  inventoryInLots: (f) => apiFetch('/inv-in-inst-lots' + qs(f)).then(extractList),

  // Inventory Out (Full Multi-line + QR + Lots/Serials/Covers/Attach + Approve/Cancel + A4 PDF / Excel)
  inventoryOuts: (f) => apiFetch('/inventory-out' + qs(f)).then(extractList),
  inventoryOutDetail: (id) => apiFetch(`/inventory-out/${id}/detail`),
  inventoryOutFullGet: (id) => apiFetch(`/inventory-out/${id}/full`),
  inventoryOutFullCreate: (b) => apiFetch('/inventory-out/full', { method: 'POST', body: b }),
  inventoryOutFullUpdate: (id, b) => apiFetch(`/inventory-out/${id}/full`, { method: 'PUT', body: b }),
  inventoryOutApprove: (id, remark) => apiFetch(`/inventory-out/${id}/approve`, { method: 'POST', body: { remark } }),
  inventoryOutCancel: (id, remark) => apiFetch(`/inventory-out/${id}/cancel`, { method: 'POST', body: { remark } }),
  inventoryOutDelete: (id) => apiFetch(`/inventory-out/${id}`, { method: 'DELETE' }),
  inventoryOutPdfPreview: (id, outNo = '') => previewPdfFile(`${BASE}/inventory-out/${id}/pdf`, {}, `PhieuXuatKho-${outNo || id}.pdf`, `Phiếu xuất kho Tem & Hàng hóa ${outNo || '#' + id}`),
  inventoryOutExcelDownload: (id, outNo = '') => downloadFile(`${BASE}/inventory-out/${id}/excel`, {}, `PhieuXuatKho-${outNo || id}.xlsx`),
  invOutQrs: (f) => apiFetch('/inv-out-qrs' + qs(f)).then(extractList),
  invOutQrsSave: (b) => apiFetch('/inv-out-qrs/save', { method: 'POST', body: b }),
  invOutQrDelete: (id) => apiFetch(`/inv-out-qrs/${id}`, { method: 'DELETE' }),
  invOutLots: (f) => apiFetch('/inv-out-lots' + qs(f)).then(extractList),
  invOutLotsSave: (b) => apiFetch('/inv-out-lots/save', { method: 'POST', body: b }),
  invOutLotDelete: (id) => apiFetch(`/inv-out-lots/${id}`, { method: 'DELETE' }),
  invOutProfiles: (f) => apiFetch('/inv-out-profiles' + qs(f)),
  invOutProfilesSave: (b) => apiFetch('/inv-out-profiles/save', { method: 'POST', body: b }),
  invOutAttachFileDelete: (id) => apiFetch(`/inv-out-attach-files/${id}`, { method: 'DELETE' }),

  // Verify / Activation / Warranty / Area / GPS
  verify: (code) => apiFetch(`/verify/${encodeURIComponent(code)}`),
  activateStamp: (code, phone) => apiFetch(`/verify/${encodeURIComponent(code)}/activate`, { method: 'POST', body: { phone } }),
  spinStamp: (code) => apiFetch(`/verify/${encodeURIComponent(code)}/spin`, { method: 'POST' }),
  verifiedIds: (f) => apiFetch('/inventory-verified-id' + qs(f)).then(extractList),
  verifiedIdGet: (id) => apiFetch(`/inventory-verified-id/${id}`),
  verifiedIdCreate: (b) => apiFetch('/inventory-verified-id', { method: 'POST', body: b }),
  verifiedIdUpdate: (id, b) => apiFetch(`/inventory-verified-id/${id}`, { method: 'PUT', body: b }),
  verifiedIdActivate: (id, b) => apiFetch(`/inventory-verified-id/${id}/activate-warranty`, { method: 'POST', body: b }),
  verifiedIdCheckArea: (f) => apiFetch('/inventory-verified-id/check-area' + qs(f)),
  verifiedIdCheckAreaByProduct: (productId) => apiFetch('/verified-ids/check-area' + qs({ productId })),
  verifiedIdDelete: (id) => apiFetch(`/inventory-verified-id/${id}`, { method: 'DELETE' }),
  gpsSearches: (f) => apiFetch('/gps-searches' + qs(f)).then(extractList),

  // Dealer Orders & Promotions
  orderSrs: (f) => apiFetch('/turbo-b/w10/order-srs' + qs(f)).then(extractList),
  orderSrGet: (orderNo) => apiFetch(`/turbo-b/w10/order-srs/${encodeURIComponent(orderNo)}`),
  orderSrCreate: (b) => apiFetch('/turbo-b/w10/order-srs', { method: 'POST', body: b }),
  orderSrStatus: (orderNo, targetStatus) => apiFetch(`/turbo-b/w10/order-srs/${encodeURIComponent(orderNo)}/status` + qs({ targetStatus }), { method: 'POST' }),
  orderSrDelete: (orderNo) => apiFetch(`/turbo-b/w10/order-srs/${encodeURIComponent(orderNo)}`, { method: 'DELETE' }),

  orderTemps: (f) => apiFetch('/order-temps' + qs(f)).then(extractList),
  orderTempGet: (id) => apiFetch(`/order-temps/${id}`),
  orderTempCreate: (b) => apiFetch('/order-temps', { method: 'POST', body: b }),
  orderTempUpdate: (id, b) => apiFetch(`/order-temps/${id}`, { method: 'PUT', body: b }),
  orderTempApprove: (id, remark) => apiFetch(`/order-temps/${id}/approve`, { method: 'POST', body: { remark } }),
  orderTempBatchDelete: (ids) => apiFetch('/order-temps/batch-delete', { method: 'POST', body: { ids } }),

  promotions: (f) => apiFetch('/promotions' + qs(f)).then(extractList),
  promotionGet: (id) => apiFetch(`/promotions/${id}`),
  promotionCreate: (b) => apiFetch('/promotions', { method: 'POST', body: b }),
  promotionUpdate: (id, b) => apiFetch(`/promotions/${id}`, { method: 'PUT', body: b }),
  promotionDelete: (id) => apiFetch(`/promotions/${id}`, { method: 'DELETE' }),
  promotionProducts: (f) => apiFetch('/promotion-products' + qs(f)).then(extractList),

  // Generic & Reports
  list: (path, f) => apiFetch(path + qs(f)).then(extractList),
  get: (path, key) => apiFetch(`${path}/${encodeURIComponent(key)}`),
  create: (path, b) => apiFetch(path, { method: 'POST', body: b }),
  update: (path, key, b) => apiFetch(`${path}/${encodeURIComponent(key)}`, { method: 'PUT', body: b }),
  remove: (path, key) => apiFetch(`${path}/${encodeURIComponent(key)}`, { method: 'DELETE' }),
  action: (path, key, act, b) => apiFetch(`${path}/${encodeURIComponent(key)}/${act}`, { method: 'POST', body: b }),
  report: (path, f) => {
    const q = qs(f)
    if (!q) return apiFetch(path)
    return apiFetch(path.includes('?') ? `${path}&${q.slice(1)}` : `${path}${q}`)
  },
  masterSummary: () => apiFetch('/master/catalog-summary'),

  // Wave 13 — Media Library, License Store, User-Inventory, Cascading Lookups, PrintTemp BK, Invoice & Email Templates
  /** Lấy danh sách tệp phương tiện trong thư viện */
  mediaList: (f) => apiFetch('/w13/media' + qs(f)).then(extractList),
  /** Thực thi thao tác thư viện media */
  mediaConnector: (b) => apiFetch('/w13/media/connector', { method: 'POST', body: b }),
  /** Tải lên tệp phương tiện mới */
  mediaUpload: (b) => apiFetch('/w13/media', { method: 'POST', body: b }),
  /** Xóa tệp phương tiện */
  mediaDelete: (id) => apiFetch(`/w13/media/${id}`, { method: 'DELETE' }),

  /** Lấy danh sách gói bản quyền OS_Inos_Package */
  licensePackages: (orgId = 'ORG001') => apiFetch('/w13/license/packages' + qs({ orgId })).then(extractList),
  /** Tính tạm tính và chiết khấu giỏ gói License */
  licenseCalculate: (b) => apiFetch('/w13/license/calculate', { method: 'POST', body: b }),
  /** Mua và kích hoạt gói bản quyền */
  licensePurchase: (b) => apiFetch('/w13/license/purchase', { method: 'POST', body: b }),

  /** Lấy danh sách kho có phân trang */
  inventoriesBindData: (f) => apiFetch('/w13/inventories/bind-data' + qs(f)),
  /** Lấy danh sách người dùng gán vào kho */
  userMapInventoryGet: (invCode) => apiFetch('/w13/user-map-inventory' + qs({ invCode })),
  /** Lưu phân quyền người dùng vào kho */
  userMapInventorySave: (b) => apiFetch('/w13/user-map-inventory', { method: 'POST', body: b }),

  /** Cascading lookup Tỉnh/TP */
  lookupProvinces: (q = '') => apiFetch('/w13/lookups/provinces' + qs({ q })).then(extractList),
  /** Cascading lookup Quận/Huyện theo Tỉnh/TP */
  lookupDistricts: (provinceCode = '', q = '') => apiFetch('/w13/lookups/districts' + qs({ provinceCode, q })).then(extractList),
  /** Lookup Doanh nghiệp / Người nộp thuế */
  lookupNnts: (mst = '', q = '') => apiFetch('/w13/lookups/nnts' + qs({ mst, q })).then(extractList),

  /** Mẫu tem in BK */
  printTempsBkList: (f) => apiFetch('/w13/print-temps-bk' + qs(f)),
  printTempBkCreate: (b) => apiFetch('/w13/print-temps-bk', { method: 'POST', body: b }),
  printTempBkUpdate: (id, b) => apiFetch(`/w13/print-temps-bk/${id}`, { method: 'PUT', body: b }),

  /** Mẫu hóa đơn chuẩn (1VAT, NVAT, Mau1VAT, MauBasic, MauKHX20, MauNVAT) */
  invoiceTemplatePresets: () => apiFetch('/w13/invoice-templates').then(extractList),
  invoiceTemplatePreview: (presetCode, mst = '') => apiFetch(`/w13/invoice-templates/${encodeURIComponent(presetCode)}/preview` + qs({ mst })),
  invoiceTemplateApply: (presetCode, b) => apiFetch(`/w13/invoice-templates/${encodeURIComponent(presetCode)}/apply`, { method: 'POST', body: b }),

  /** Mẫu email thông báo & nhật ký gửi */
  emailTemplates: () => apiFetch('/w13/email-templates').then(extractList),
  emailPreview: (b) => apiFetch('/w13/email-templates/preview', { method: 'POST', body: b }),
  emailSend: (b) => apiFetch('/w13/email-templates/send', { method: 'POST', body: b }),
  emailLogs: (f) => apiFetch('/w13/email-templates/logs' + qs(f)).then(extractList),

  /** Xuất chéo kho ExportCross */
  exportCrossCovers: (f) => apiFetch('/export-cross-covers' + qs(f)).then(extractList),
  exportCrossSave: (b) => apiFetch('/w13/export-cross', { method: 'POST', body: b }),

  /** Xuất Excel (.xlsx) & PDF chuẩn */
  exportStampExcel: () => downloadFile(`${BASE}/export/stamp.xlsx`, {}, 'MiniStamp-Report.xlsx'),
  exportStampPdf: () => downloadFile(`${BASE}/export/stamp.pdf`, {}, 'MiniStamp-Report.pdf'),
  exportFraudBiExcel: (areaCode = '') => downloadFile(`${BASE}/export/fraud-bi.xlsx` + qs({ areaCode }), {}, 'MiniStamp-FraudBI.xlsx'),
  exportFraudBiPdf: (areaCode = '') => downloadFile(`${BASE}/export/fraud-bi.pdf` + qs({ areaCode }), {}, 'MiniStamp-FraudBI.pdf'),
  exportTableExcel: (payload, opts = {}) => downloadFile(`${BASE}/export/table.xlsx`, { method: 'POST', body: payload, ...(opts?.staticCatalog === true ? { catalogFormat: 'xlsx' } : {}) }, payload?.fileName || 'ministamp-table.xlsx'),
  exportTablePdf: (payload, opts = {}) => downloadFile(`${BASE}/export/table.pdf`, { method: 'POST', body: payload, ...(opts?.staticCatalog === true ? { catalogFormat: 'pdf' } : {}) }, payload?.fileName || 'ministamp-table.pdf'),
  exportScreenExcel: ({ title, subtitle, fileName, columns = [], rows = [] }) => {
    const hdrs = columns.map(c => (typeof c === 'string' ? c : c.label))
    const keys = columns.map(c => (typeof c === 'string' ? c : c.key))
    const matrix = (rows || []).map(r => keys.map(k => (r?.[k] ?? '')))
    const fname = (fileName || 'ministamp').replace(/\.xlsx$/i, '') + '.xlsx'
    return downloadFile(`${BASE}/export/table.xlsx`, { method: 'POST', body: { title, subtitle, fileName: fname, headers: hdrs, rows: matrix } }, fname)
  },
  exportScreenPdf: ({ title, subtitle, fileName, columns = [], rows = [] }) => {
    const hdrs = columns.slice(0, 10).map(c => (typeof c === 'string' ? c : c.label))
    const keys = columns.slice(0, 10).map(c => (typeof c === 'string' ? c : c.key))
    const matrix = (rows || []).slice(0, 200).map(r => keys.map(k => (r?.[k] ?? '')))
    const fname = (fileName || 'ministamp').replace(/\.pdf$/i, '') + '.pdf'
    return downloadFile(`${BASE}/export/table.pdf`, { method: 'POST', body: { title, subtitle, fileName: fname, headers: hdrs, rows: matrix } }, fname)
  },

  /** Public QR Verify Portal (AllowAnonymous) & Enterprise Anti-Fraud / Batch Lifecycle */
  publicSampleStamps: (count = 4) => apiFetch('/public/sample-stamps' + qs({ count })).then(extractList),
  publicVerify: (b) => apiFetch('/public/verify', { method: 'POST', body: b }),
  publicActivateWarranty: (b) => apiFetch('/public/activate-warranty', { method: 'POST', body: b }),
  publicSpin: (code) => apiFetch(`/public/spin/${encodeURIComponent(code)}`, { method: 'POST' }),

  fraudAlerts: (f) => apiFetch('/stamp-pro/fraud-alerts' + qs(f)).then(extractList),
  resolveFraudAlert: (id, b) => apiFetch(`/stamp-pro/fraud-alerts/${id}/resolve`, { method: 'POST', body: b }),
  proBatches: (f) => apiFetch('/stamp-pro/batches' + qs(f)).then(extractList),
  markBatchPrinted: (id) => apiFetch(`/stamp-pro/batches/${id}/mark-printed`, { method: 'POST' }),
  assignBatchOutbound: (id, b) => apiFetch(`/stamp-pro/batches/${id}/assign-outbound`, { method: 'POST', body: b }),
  recallBatch: (id, b) => apiFetch(`/stamp-pro/batches/${id}/recall`, { method: 'POST', body: b }),
  proWarranties: (f) => apiFetch('/stamp-pro/warranties' + qs(f)).then(extractList),
  fraudAnalyticsBi: (f) => apiFetch('/stamp-pro/bi/fraud-analytics' + qs(f)),

  /** Văn bản Pháp lý HĐĐT (QDSuDungHDDT PDF A4 Preview qua VinaPdfWriter + OOXML .docx) */
  legalDocQdHddtJson: (mst = '') => apiFetch('/legal-docs/qd-su-dung-hddt' + qs({ mst })),
  legalDocQdHddtPdf: (mst = '') => previewPdfFile(`${BASE}/templates/qd-su-dung-hddt/pdf` + qs({ mst }), {}, `QDSuDungHDDT-${mst || 'MiniStamp'}.pdf`, `Quyết định áp dụng Hóa đơn điện tử (${mst || 'MiniStamp'})`),
  legalDocQdHddtDocx: (mst = '') => downloadFile(`${BASE}/legal-docs/qd-su-dung-hddt.docx` + qs({ mst }), {}, `QDSuDungHDDT-${mst || 'MiniStamp'}.docx`),

  /** P0 — PrinterMng: Quản lý Máy in Tem Nhiệt (Honeywell/ZPL/TSPL & WebSerial) */
  printerOrders: (f) => apiFetch('/printer-mng/jobs' + qs(f)).then(extractList),
  printerOrderCreate: (b) => apiFetch('/printer-mng/jobs', { method: 'POST', body: b }),
  printerOrderPrintBatch: (id, batchQty = 14) => apiFetch(`/printer-mng/orders/${id}/print-batch`, { method: 'POST', body: { batchQty } }),
  printerJobReprint: (id, batchQty = 12) => apiFetch(`/printer-mng/jobs/${id}/reprint`, { method: 'POST', body: { batchQty } }),
  printerJobError: (id, b) => apiFetch(`/printer-mng/jobs/${id}/error`, { method: 'POST', body: b }),
  printerJobZplTspl: (id, count = 12) => apiFetch(`/printer-mng/zpl/${id}` + qs({ count })),
  printerJobDownloadZpl: (id, count = 12) => downloadFile(`${BASE}/printer-mng/zpl/${id}` + qs({ count, format: 'zpl' }), {}, `Honeywell-Job-${id}.zpl`),
  printerJobDownloadTspl: (id, count = 12) => downloadFile(`${BASE}/printer-mng/zpl/${id}` + qs({ count, format: 'tspl' }), {}, `Honeywell-Job-${id}.tspl`),
  printerOrderZpl: (id, count = 12) => fetch(`${BASE}/printer-mng/orders/${id}/zpl` + qs({ count }), { credentials: 'same-origin' }).then(async r => { if (!r.ok) throw new Error(`HTTP ${r.status}`); return r.text() }),
  printerOrderLabelsPdf: (id, count = 12) => previewPdfFile(`${BASE}/printer-mng/orders/${id}/labels.pdf` + qs({ count }), {}, `Honeywell-Labels-${id}.pdf`, `Bảng tem nhiệt QR+PIN #${id}`),
  printerOrdersExcel: () => downloadFile(`${BASE}/printer-mng/export.xlsx`, {}, 'MiniStamp-PrinterMng.xlsx'),
  printerErrors: (printOrdNo = '') => apiFetch('/printer-mng/errors' + qs({ printOrdNo })).then(extractList),
  printerErrorAdd: (b) => apiFetch('/printer-mng/errors', { method: 'POST', body: b }),
  printerErrorResolve: (id) => apiFetch(`/printer-mng/errors/${id}/resolve`, { method: 'POST' }),
  printerScannerQc: (printOrdNo = '') => apiFetch('/printer-mng/scanner-qc' + qs({ printOrdNo })).then(extractList),
  printerScannerQcVerify: (b) => apiFetch('/printer-mng/scanner-qc/verify', { method: 'POST', body: b }),

  /** P0 — JobSync: Worker đồng bộ Blockchain, Elasticsearch & Xuất kho */
  jobSyncWorkers: () => apiFetch('/job-sync/workers').then(extractList),
  jobSyncRunWorker: (code) => apiFetch(`/job-sync/workers/${encodeURIComponent(code)}/run`, { method: 'POST' }),
  jobSyncToggleWorker: (code, enabled) => apiFetch(`/job-sync/workers/${encodeURIComponent(code)}/toggle` + qs({ enabled }), { method: 'POST' }),
  jobSyncLogs: (workerCode = '') => apiFetch('/job-sync/logs' + qs({ workerCode })).then(extractList),
  jobSyncExcel: () => downloadFile(`${BASE}/job-sync/export.xlsx`, {}, 'MiniStamp-JobSync.xlsx'),
  jobSyncPdf: () => downloadFile(`${BASE}/job-sync/export.pdf`, {}, 'MiniStamp-JobSync.pdf'),

  /** P0 — InBrandApp Mobile APIs (Mst_Param, Voucher, Order.DL/SO/SR) */
  inbrandParams: (f) => apiFetch('/inbrand-app/params' + qs(f)).then(extractList),
  inbrandParamSave: (b) => apiFetch('/inbrand-app/params', { method: 'POST', body: b }),
  inbrandParamDelete: (id) => apiFetch(`/inbrand-app/params/${id}`, { method: 'DELETE' }),
  inbrandVouchers: (f) => apiFetch('/inbrand-app/vouchers' + qs(f)).then(extractList),
  inbrandVoucherCreate: (b) => apiFetch('/inbrand-app/vouchers', { method: 'POST', body: b }),
  inbrandVoucherAction: (id, act) => apiFetch(`/inbrand-app/vouchers/${id}/${act}`, { method: 'POST' }),
  inbrandVoucherRedeem: (b) => apiFetch('/inbrand-app/vouchers/redeem', { method: 'POST', body: b }),
  inbrandVoucherRedemptions: (issueCodeSys = '') => apiFetch('/inbrand-app/vouchers/redemptions' + qs({ issueCodeSys })).then(extractList),
  inbrandOrderDLs: (f) => apiFetch('/inbrand-app/orders/dl' + qs(f)).then(extractList),
  inbrandOrderDLCreate: (b) => apiFetch('/inbrand-app/orders/dl', { method: 'POST', body: b }),
  inbrandOrderDLAction: (id, act) => apiFetch(`/inbrand-app/orders/dl/${id}/${act}`, { method: 'POST' }),
  inbrandOrderSOs: (f) => apiFetch('/inbrand-app/orders/so' + qs(f)).then(extractList),
  inbrandOrderSOCreate: (b) => apiFetch('/inbrand-app/orders/so', { method: 'POST', body: b }),
  inbrandOrderSOApprove: (id) => apiFetch(`/inbrand-app/orders/so/${id}/approve`, { method: 'POST' }),
  inbrandOrderSRs: (f) => apiFetch('/inbrand-app/orders/sr' + qs(f)).then(extractList),
  inbrandMobileSync: () => apiFetch('/inbrand-app/mobile-sync', { method: 'POST' }),

  /** P0 — ToolSupportEtem: 13 Công cụ Kỹ thuật & Sửa lỗi kích hoạt */
  toolSupportCatalog: () => apiFetch('/tool-support/catalog').then(extractList),
  toolSupportLogs: (toolCode = '') => apiFetch('/tool-support/logs' + qs({ toolCode })).then(extractList),
  toolSupportExecute: (b) => apiFetch('/tool-support/execute', { method: 'POST', body: b }),
  toolSupportLookupSerialRange: (f) => apiFetch('/tool-support/lookup-serial-range' + qs(f)).then(extractList),
  toolSupportRepairActivation: (b) => apiFetch('/tool-support/repair-activation', { method: 'POST', body: b }),

  /** P3 — ELTSSyncManual, QueSync, InvInventoryDVP, InvInventoryManufacturedID, PackBlockSamePrd */
  eltsSyncJobs: (f) => apiFetch('/elts-sync/jobs' + qs(f)).then(extractList),
  eltsSyncTrigger: (b) => apiFetch('/elts-sync/trigger', { method: 'POST', body: b }),
  eltsSyncRetry: (id) => apiFetch(`/elts-sync/jobs/${id}/retry`, { method: 'POST' }),
  eltsWarnings: (flagResolved = '') => apiFetch('/elts-sync/warnings' + qs({ flagResolved })).then(extractList),
  eltsWarningResolve: (id) => apiFetch(`/elts-sync/warnings/${id}/resolve`, { method: 'POST' }),
  queSyncList: (f) => apiFetch('/que-sync' + qs(f)).then(extractList),
  queSyncCreate: (b) => apiFetch('/que-sync', { method: 'POST', body: b }),
  queSyncDispatch: (id) => apiFetch(`/que-sync/${id}/dispatch`, { method: 'POST' }),
  queSyncLogs: (f) => apiFetch('/que-sync/logs' + qs(f)).then(extractList),
  dvpBalance: (f) => apiFetch('/dvp-inventory/balance' + qs(f)),
  dvpOutSave: (b) => apiFetch('/dvp-inventory/out', { method: 'POST', body: b }),
  dvpStampCalc: (b) => apiFetch('/dvp-inventory/stamp-general/calc', { method: 'POST', body: b }),
  dvpStampDispatch: (b) => apiFetch('/dvp-inventory/stamp-general/dispatch', { method: 'POST', body: b }),
  mfgIds: (f) => apiFetch('/manufactured-ids' + qs(f)).then(extractList),
  mfgIdAdd: (b) => apiFetch('/manufactured-ids/add-multi', { method: 'POST', body: b }),
  mfgIdComplete: (idNo) => apiFetch('/manufactured-ids/complete' + qs({ idNo }), { method: 'POST' }),
  mfgIdBroken: (b) => apiFetch('/manufactured-ids/broken', { method: 'POST', body: b }),
  packBlocks: (f) => apiFetch('/pack-blocks' + qs(f)).then(extractList),
  packBlockCreate: (b) => apiFetch('/pack-blocks', { method: 'POST', body: b }),
  packBlockDelete: (id) => apiFetch(`/pack-blocks/${id}`, { method: 'DELETE' }),

  /** ERP Depth — Lot Genealogy BFS, Mock Recall Quarantine & Field-Diff Audit Trail */
  genealogyOverview: () => apiFetch('/trace/genealogy'),
  traceGenealogy: (lotOrSerial, direction = 'both', depth = 6) =>
    apiFetch(`/trace/genealogy/${encodeURIComponent(lotOrSerial)}` + qs({ direction, depth })),
  recalls: () => apiFetch('/recalls').then(extractList),
  recallGet: (id) => apiFetch(`/recalls/${id}`),
  simulateRecall: (b) => apiFetch('/recalls/simulate', { method: 'POST', body: b }),
  quarantineRecall: (id, b = {}) => apiFetch(`/recalls/${id}/quarantine`, { method: 'POST', body: b }),
  recallNoticePdfPreview: (id, code = '') =>
    previewPdfFile(
      `${BASE}/recalls/${id}/notice.pdf`,
      {},
      `ThongBaoThuHoi-${code || id}.pdf`,
      `Thông báo Thu hồi & Cách ly Lô hàng ${code || '#' + id}`
    ),
  auditTrail: (f = {}) => apiFetch('/audit-trail' + qs(f)),
  auditDiff: (entryId) => apiFetch(`/audit-trail/${entryId}/diff`),
  auditRestorePreview: (entryId, target = 'before') =>
    apiFetch(`/audit-trail/${entryId}/restore-preview`, { method: 'POST', body: { target } }),
}
