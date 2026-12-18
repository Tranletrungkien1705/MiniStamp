import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { addDaysIso, api, fmtDate, fmtDateTime, fmtMoney, fmtNum, todayIso } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import QrZoomModal from '../components/QrZoomModal'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { VinaAuditDiffDrawer, useVinaPageExport } from '../vinacore-ui'

const emptyCreateLine = () => ({
  productCode: '',
  productName: '',
  userUnitCode: 'BAO',
  userQty: 20,
  valConvert: 1,
  unitPrice: 0,
  discount: 0,
  lotNo: `LOT-${todayIso().replace(/-/g, '')}`,
  productionDate: todayIso(),
  expiredDate: addDaysIso(365),
  serialNo: '',
  remark: '',
})

function ExpiryBadge({ status, daysUntilExpiry, dateStr }) {
  if (!dateStr) return <span className="badge secondary">Không áp dụng</span>
  const st = String(status || '').toUpperCase()
  if (st === 'EXPIRED') {
    return (
      <span className="badge danger" title={`Hết hạn ngày ${dateStr}`}>
        Hết hạn ({Math.abs(daysUntilExpiry ?? 0)} ngày trước)
      </span>
    )
  }
  if (st === 'EXPIRING_SOON') {
    return (
      <span className="badge warning" title={`Sắp hết hạn ngày ${dateStr}`}>
        Sắp hết hạn · còn {daysUntilExpiry} ngày
      </span>
    )
  }
  if (st === 'OK') {
    return (
      <span className="badge success" title={`Hạn sử dụng đến ${dateStr}`}>
        Còn hạn · {daysUntilExpiry} ngày
      </span>
    )
  }
  return <span className="badge secondary">{dateStr}</span>
}

function QrStatusBadge({ status, label }) {
  const map = {
    ACTIVATED: 'success',
    SOLD: 'primary',
    MAPPED: 'info',
    NG: 'danger',
    GENERATED: 'secondary',
  }
  const tone = map[String(status || '').toUpperCase()] || 'secondary'
  return <span className={`badge ${tone}`}>{label || status || '—'}</span>
}

function calcClientExpiry(expStr) {
  if (!expStr) return { status: 'NONE', days: null }
  const dt = new Date(expStr)
  if (Number.isNaN(dt.getTime())) return { status: 'NONE', days: null }
  const today = new Date()
  today.setHours(0, 0, 0, 0)
  dt.setHours(0, 0, 0, 0)
  const days = Math.round((dt.getTime() - today.getTime()) / 86400000)
  if (days < 0) return { status: 'EXPIRED', days }
  if (days <= 90) return { status: 'EXPIRING_SOON', days }
  return { status: 'OK', days }
}

export default function InventoryInDetailPage({ mode = 'detail' }) {
  const { id } = useParams()
  const isCreate = mode === 'create' || id === 'new'
  if (isCreate) return <InventoryInCreateFullPage />
  return <InventoryInDetailWorkspace id={Number(id)} />
}

/* ============================================================================
   1. DEDICATED FULL-PAGE CREATE FORM (#/inventory-in/new)
   ============================================================================ */
function InventoryInCreateFullPage() {
  const nav = useNavigate()
  const [form, setForm] = useState({
    iF_InvInNo: `PNK-${todayIso().replace(/-/g, '')}-${Date.now().toString().slice(-4)}`,
    iF_InvInNo_User: '',
    invCodeIn: 'KHO.HN',
    mii_InvName: 'Kho tổng Hà Nội',
    invInType: 'NHAPSX',
    miit_InvInTypeName: 'Nhập kho thành phẩm sản xuất',
    invInDTime: todayIso(),
    customerCode: '',
    mct_CustomerName: '',
    areaCode: 'MB',
    refNo: '',
    invoiceNo: '',
    userDeliver: '',
    contractNo: '',
    containerNo: '',
    plateNo: '',
    remark: '',
    approveNow: false,
    autoGenerateQrs: true,
    qrsPerLine: 6,
  })
  const [lines, setLines] = useState([emptyCreateLine()])
  const [picker, setPicker] = useState(null) // { rowIdx } | { multi: true }
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  useVinaPageExport({ title: 'Tạo Phiếu nhập kho Tem & Hàng hóa' }, [])

  const setLine = (idx, patch) => setLines(prev => prev.map((l, i) => (i === idx ? { ...l, ...patch } : l)))

  const totals = useMemo(() => {
    let qty = 0
    let amount = 0
    let validLines = 0
    for (const l of lines) {
      const q = Number(l.userQty) || 0
      const p = Number(l.unitPrice) || 0
      const d = Number(l.discount) || 0
      if (l.productCode.trim() && q > 0) validLines++
      qty += q
      amount += Math.max(0, q * p - d)
    }
    const estQrs = form.autoGenerateQrs ? validLines * Math.max(1, Math.min(50, Number(form.qrsPerLine) || 6)) : 0
    return { qty, amount, validLines, estQrs }
  }, [lines, form.autoGenerateQrs, form.qrsPerLine])

  const submit = async (e) => {
    e.preventDefault()
    setErr('')
    if (!form.invCodeIn.trim()) return setErr('Vui lòng chọn Kho nhập.')
    const valid = lines.filter(l => l.productCode.trim() && Number(l.userQty) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng hàng hóa có Mã SP và Số lượng > 0.')

    setSaving(true)
    try {
      const res = await api.inventoryInFullCreate({
        IF_InvInNo: form.iF_InvInNo.trim(),
        IF_InvInNo_User: form.iF_InvInNo_User.trim() || undefined,
        InvCodeIn: form.invCodeIn.trim(),
        mii_InvName: form.mii_InvName.trim() || undefined,
        InvInType: form.invInType.trim() || 'NHAPSX',
        miit_InvInTypeName: form.miit_InvInTypeName.trim() || undefined,
        InvInDTime: form.invInDTime || undefined,
        CustomerCode: form.customerCode.trim() || undefined,
        mct_CustomerName: form.mct_CustomerName.trim() || undefined,
        AreaCode: form.areaCode.trim() || 'MB',
        RefNo: form.refNo.trim() || undefined,
        InvoiceNo: form.invoiceNo.trim() || undefined,
        UserDeliver: form.userDeliver.trim() || undefined,
        ContractNo: form.contractNo.trim() || undefined,
        ContainerNo: form.containerNo.trim() || undefined,
        PlateNo: form.plateNo.trim() || undefined,
        Remark: form.remark.trim() || undefined,
        ApproveNow: form.approveNow,
        AutoGenerateQrs: form.autoGenerateQrs,
        QrsPerLine: Number(form.qrsPerLine) || 6,
        Lines: valid.map(l => ({
          ProductCode: l.productCode.trim(),
          ProductName: l.productName.trim() || undefined,
          UserUnitCode: l.userUnitCode.trim() || 'CAI',
          UserQty: Number(l.userQty),
          ValConvert: Number(l.valConvert) || 1,
          UnitPrice: Number(l.unitPrice) || 0,
          Discount: Number(l.discount) || 0,
          LotNo: l.lotNo.trim() || undefined,
          ProductionDate: l.productionDate || undefined,
          ExpiredDate: l.expiredDate || undefined,
          SerialNo: l.serialNo.trim() || undefined,
          Remark: l.remark.trim() || undefined,
        })),
      })
      const createdId = res?.id || res?.item?.id
      if (createdId) {
        nav(`/inventory-in/${createdId}`, {
          replace: true,
          state: { flash: `Đã tạo phiếu nhập kho ${res?.item?.iF_InvInNo || form.iF_InvInNo} thành công!` }
        })
      } else {
        nav('/inventory-in', { replace: true })
      }
    } catch (ex) {
      setErr(ex.message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <div>
      <div className="inv-page-crumb">
        <div className="inv-crumb-trail">
          <Link to="/">MiniStamp</Link>
          <span>/</span>
          <span>Quy trình tem chống giả</span>
          <span>/</span>
          <Link to="/inventory-in">Phiếu nhập kho Tem &amp; Hàng hóa</Link>
          <span>/</span>
          <strong>Tạo phiếu mới</strong>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-in')}>
            ← Quay lại danh sách
          </button>
          <button type="submit" form="inv-in-create-full-form" className="btn sm" disabled={saving}>
            {saving ? 'Đang lưu phiếu...' : 'Lưu phiếu nhập kho'}
          </button>
        </div>
      </div>

      <div className="inv-hero-card">
        <div className="inv-hero-top">
          <div>
            <div className="inv-hero-title-row">
              <h1 className="inv-hero-title">Lập Phiếu nhập kho Tem &amp; Hàng hóa mới</h1>
              <span className="badge primary">Toàn màn hình · Đa dòng &amp; Sinh QR tự động</span>
            </div>
            <div className="inv-hero-meta">
              <span>Nhập đầy đủ thông tin kho, nhà máy/NCC, nhiều dòng sản phẩm có Ngày SX (NSX) &amp; Hạn sử dụng (HSD) và tự động sinh lô tem QR định danh.</span>
            </div>
          </div>
          <div className="inv-action-bar">
            <span className="pill">Dòng hợp lệ: <b>{totals.validLines}</b></span>
            <span className="pill">Tổng SL: <b>{fmtNum(totals.qty)}</b></span>
            <span className="pill">Giá trị tạm tính: <b>{fmtMoney(totals.amount)}</b></span>
            {form.autoGenerateQrs && <span className="badge info">Dự kiến sinh: {fmtNum(totals.estQrs)} mã QR</span>}
          </div>
        </div>
      </div>

      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

      <form id="inv-in-create-full-form" onSubmit={submit}>
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">1. Thông tin chứng từ, Kho nhập &amp; Nhà cung cấp / Nhà máy</h2>
              <div className="muted">Thiết lập thông tin chung của lô hàng nhập kho và tùy chọn sinh tem QR chống giả</div>
            </div>
          </div>

          <div className="form-grid">
            <div>
              <label>Số phiếu nhập *</label>
              <input required className="mono" value={form.iF_InvInNo} onChange={e => setForm(p => ({ ...p, iF_InvInNo: e.target.value }))} />
            </div>
            <div>
              <label>Ngày nhập kho</label>
              <input type="date" value={form.invInDTime} onChange={e => setForm(p => ({ ...p, invInDTime: e.target.value }))} />
            </div>
            <PickerField
              label="Kho nhập"
              type="inventory"
              required
              value={form.invCodeIn}
              onChange={v => setForm(p => ({ ...p, invCodeIn: v }))}
              onPickRow={r => setForm(p => ({
                ...p,
                invCodeIn: getPropCI(r, 'invCode') || '',
                mii_InvName: getPropCI(r, 'invName') || '',
              }))}
            />
            <PickerField
              label="Loại nhập kho"
              type="invInType"
              value={form.invInType}
              onChange={v => setForm(p => ({ ...p, invInType: v }))}
              onPickRow={r => setForm(p => ({
                ...p,
                invInType: getPropCI(r, 'invInType') || '',
                miit_InvInTypeName: getPropCI(r, 'invInTypeName') || '',
              }))}
            />
            <PickerField
              label="NCC / Nhà máy sản xuất"
              type="customer"
              value={form.customerCode}
              onChange={v => setForm(p => ({ ...p, customerCode: v }))}
              onPickRow={r => setForm(p => ({
                ...p,
                customerCode: getPropCI(r, 'customerCode') || '',
                mct_CustomerName: getPropCI(r, 'customerName') || '',
              }))}
            />
            <div>
              <label>Số hóa đơn / PO tham chiếu</label>
              <input value={form.invoiceNo} onChange={e => setForm(p => ({ ...p, invoiceNo: e.target.value }))} placeholder="HD-2026-..." />
            </div>
            <div>
              <label>Người giao hàng</label>
              <input value={form.userDeliver} onChange={e => setForm(p => ({ ...p, userDeliver: e.target.value }))} placeholder="Họ tên tài xế / đại diện giao..." />
            </div>
            <div>
              <label>Biển số xe / Container</label>
              <input value={form.plateNo} onChange={e => setForm(p => ({ ...p, plateNo: e.target.value }))} placeholder="29C-123.45" />
            </div>
            <div style={{ gridColumn: '1 / -1' }}>
              <label>Ghi chú chứng từ</label>
              <input value={form.remark} onChange={e => setForm(p => ({ ...p, remark: e.target.value }))} placeholder="Nhập lô hàng mới kèm tem QR chống giả..." />
            </div>
          </div>

          <div className="filter-bar" style={{ marginBottom: 0 }}>
            <label style={{ display: 'inline-flex', alignItems: 'center', gap: 8, marginBottom: 0, cursor: 'pointer' }}>
              <input
                type="checkbox"
                checked={form.autoGenerateQrs}
                onChange={e => setForm(p => ({ ...p, autoGenerateQrs: e.target.checked }))}
              />
              <span><b>Tự động sinh &amp; gán mã QR định danh</b> ngay khi lưu phiếu</span>
            </label>
            {form.autoGenerateQrs && (
              <div style={{ display: 'inline-flex', alignItems: 'center', gap: 8 }}>
                <label style={{ marginBottom: 0 }}>Số mã QR / dòng SP:</label>
                <input
                  type="number"
                  min={1}
                  max={50}
                  style={{ width: 82 }}
                  value={form.qrsPerLine}
                  onChange={e => setForm(p => ({ ...p, qrsPerLine: e.target.value }))}
                />
              </div>
            )}
            <label style={{ display: 'inline-flex', alignItems: 'center', gap: 8, marginBottom: 0, cursor: 'pointer', marginLeft: 'auto' }}>
              <input
                type="checkbox"
                checked={form.approveNow}
                onChange={e => setForm(p => ({ ...p, approveNow: e.target.checked }))}
              />
              <span><b>Duyệt phiếu ngay</b> sau khi lưu</span>
            </label>
          </div>
        </div>

        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">2. Danh sách Sản phẩm, Số lô SX &amp; Hạn sử dụng (MFG &amp; EXP)</h2>
              <div className="muted">Chọn nhanh nhiều sản phẩm từ danh mục Master, theo dõi cảnh báo HSD tức thì từng dòng</div>
            </div>
            <div className="row">
              <button type="button" className="btn ghost sm" onClick={() => setPicker({ multi: true })}>
                + Chọn nhiều SP (Popup)
              </button>
              <button type="button" className="btn sm" onClick={() => setLines(prev => [...prev, emptyCreateLine()])}>
                + Thêm dòng hàng hóa
              </button>
            </div>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th className="center">#</th>
                  <th style={{ minWidth: 165 }}>Mã sản phẩm (SKU) *</th>
                  <th style={{ minWidth: 185 }}>Tên sản phẩm</th>
                  <th style={{ width: 78 }}>ĐVT</th>
                  <th style={{ width: 84 }}>SL *</th>
                  <th style={{ width: 120 }}>Đơn giá nhập</th>
                  <th style={{ width: 130 }}>Số lô SX</th>
                  <th style={{ width: 136 }}>Ngày SX (NSX)</th>
                  <th style={{ width: 136 }}>Hạn SD (HSD)</th>
                  <th style={{ minWidth: 135 }}>Cảnh báo HSD</th>
                  <th className="right" style={{ minWidth: 115 }}>Thành tiền</th>
                  <th style={{ width: 42 }}></th>
                </tr>
              </thead>
              <tbody>
                {lines.map((l, idx) => {
                  const exp = calcClientExpiry(l.expiredDate)
                  const lineAmount = Math.max(0, (Number(l.userQty) || 0) * (Number(l.unitPrice) || 0) - (Number(l.discount) || 0))
                  return (
                    <tr key={idx}>
                      <td className="center">{idx + 1}</td>
                      <td>
                        <div className="picker-box">
                          <input
                            className="mono"
                            value={l.productCode}
                            onChange={e => setLine(idx, { productCode: e.target.value })}
                            placeholder="PRD.SP001"
                          />
                          <button type="button" className="btn ghost xs" title="Chọn sản phẩm" onClick={() => setPicker({ rowIdx: idx })}>…</button>
                        </div>
                      </td>
                      <td>
                        <input value={l.productName} onChange={e => setLine(idx, { productName: e.target.value })} placeholder="Tên sản phẩm" />
                      </td>
                      <td>
                        <input value={l.userUnitCode} onChange={e => setLine(idx, { userUnitCode: e.target.value })} />
                      </td>
                      <td>
                        <input type="number" min="1" value={l.userQty} onChange={e => setLine(idx, { userQty: e.target.value })} />
                      </td>
                      <td>
                        <input type="number" min="0" value={l.unitPrice} onChange={e => setLine(idx, { unitPrice: e.target.value })} />
                      </td>
                      <td>
                        <input className="mono" value={l.lotNo} onChange={e => setLine(idx, { lotNo: e.target.value })} />
                      </td>
                      <td>
                        <input type="date" aria-label="Ngày sản xuất" value={l.productionDate} onChange={e => setLine(idx, { productionDate: e.target.value })} />
                      </td>
                      <td>
                        <input type="date" aria-label="Hạn sử dụng" value={l.expiredDate} onChange={e => setLine(idx, { expiredDate: e.target.value })} />
                      </td>
                      <td>
                        <ExpiryBadge status={exp.status} daysUntilExpiry={exp.days} dateStr={l.expiredDate} />
                      </td>
                      <td className="right mono"><b>{fmtMoney(lineAmount)}</b></td>
                      <td>
                        <button
                          type="button"
                          className="btn danger xs"
                          disabled={lines.length <= 1}
                          onClick={() => setLines(prev => prev.filter((_, i) => i !== idx))}
                          title="Xóa dòng"
                        >
                          ×
                        </button>
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>

          <div className="inv-totals-strip">
            <span>Tổng dòng hàng: <strong>{totals.validLines}</strong></span>
            <span>Tổng số lượng: <strong>{fmtNum(totals.qty)}</strong></span>
            <span>Tổng thành tiền: <strong style={{ color: 'var(--brand)' }}>{fmtMoney(totals.amount)}</strong></span>
          </div>

          <div className="row" style={{ marginTop: 16, justifyContent: 'flex-end' }}>
            <button type="button" className="btn gray" onClick={() => nav('/inventory-in')}>Hủy &amp; Quay lại</button>
            <button type="submit" className="btn" disabled={saving}>
              {saving ? 'Đang lưu phiếu nhập...' : 'Lưu Phiếu nhập kho'}
            </button>
          </div>
        </div>
      </form>

      {picker && (
        <PopupPickerModal
          type="stockProduct"
          multi={Boolean(picker.multi)}
          onClose={() => setPicker(null)}
          onSelect={(sel) => {
            if (picker.multi) {
              const pickedLines = sel.map(r => ({
                ...emptyCreateLine(),
                productCode: getPropCI(r, 'productCode') || getPropCI(r, 'code') || '',
                productName: getPropCI(r, 'productName') || getPropCI(r, 'name') || '',
                userUnitCode: getPropCI(r, 'unitCode') || 'CAI',
                valConvert: getPropCI(r, 'valConvert') || 1,
                unitPrice: Number(getPropCI(r, 'upBuy') ?? getPropCI(r, 'upSell') ?? 0),
              }))
              setLines(prev => {
                const kept = prev.filter(x => x.productCode.trim() !== '')
                return [...kept, ...pickedLines]
              })
            } else {
              setLine(picker.rowIdx, {
                productCode: getPropCI(sel, 'productCode') || getPropCI(sel, 'code') || '',
                productName: getPropCI(sel, 'productName') || getPropCI(sel, 'name') || '',
                userUnitCode: getPropCI(sel, 'unitCode') || 'CAI',
                valConvert: getPropCI(sel, 'valConvert') || 1,
                unitPrice: Number(getPropCI(sel, 'upBuy') ?? getPropCI(sel, 'upSell') ?? 0),
              })
            }
          }}
        />
      )}
    </div>
  )
}

/* ============================================================================
   2. DEDICATED FULL-PAGE DETAIL WORKSPACE (#/inventory-in/:id)
   ============================================================================ */
function InventoryInDetailWorkspace({ id }) {
  const nav = useNavigate()
  const loc = useLocation()
  const [tab, setTab] = useState('overview') // overview | qrs | audit
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [msg, setMsg] = useState(() => (loc.state?.flash ? { ok: true, text: loc.state.flash } : null))

  // QR filters & pagination
  const [qrSearch, setQrSearch] = useState('')
  const [qrProductCode, setQrProductCode] = useState('')
  const [qrStatus, setQrStatus] = useState('')
  const [qrPage, setQrPage] = useState(1)
  const [qrPageSize, setQrPageSize] = useState(15)
  const [copiedQr, setCopiedQr] = useState('')
  const [zoomQr, setZoomQr] = useState(null)

  // Inline edit (PENDING receipts)
  const [editing, setEditing] = useState(false)
  const [editInv, setEditInv] = useState('')
  const [editRemark, setEditRemark] = useState('')
  const [editDeliver, setEditDeliver] = useState('')

  // Generate QR batch modal
  const [genOpen, setGenOpen] = useState(false)
  const [genProductCode, setGenProductCode] = useState('')
  const [genQty, setGenQty] = useState(10)
  const [diffOpen, setDiffOpen] = useState(false)
  const [serverDiffEntries, setServerDiffEntries] = useState([])

  const openFieldDiff = async () => {
    setDiffOpen(true)
    const invNo = data?.header?.iF_InvInNo
    if (!invNo) return
    try {
      const listRes = await api.auditTrail({ entityType: 'InvFInventoryIn', entityId: invNo, pageSize: 15 })
      const items = listRes?.items || []
      if (items.length === 0) { setServerDiffEntries([]); return }
      const details = await Promise.all(items.slice(0, 8).map(it => api.auditDiff(it.id).catch(() => null)))
      setServerDiffEntries(details.filter(Boolean).map(d => ({
        id: d.entryCode || String(d.id),
        actionLabel: d.action,
        actor: d.actor,
        actorRole: d.actorRole || '',
        timestamp: d.createdAtUtc,
        note: d.reason || '',
        before: d.before || {},
        after: d.after || {},
      })))
    } catch (e) {
      console.warn('[MiniStamp] Audit diff fallback:', e)
    }
  }

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) window.setTimeout(() => setMsg(prev => (prev?.text === text ? null : prev)), 5000)
  }

  const load = useCallback(async (opts = {}) => {
    if (!id || Number.isNaN(id)) return
    setLoading(prev => (data ? prev : true))
    try {
      const res = await api.inventoryInDetail(id, {
        qrSearch: opts.qrSearch ?? qrSearch,
        qrProductCode: opts.qrProductCode ?? qrProductCode,
        qrStatus: opts.qrStatus ?? qrStatus,
        qrPage: opts.qrPage ?? qrPage,
        qrPageSize: opts.qrPageSize ?? qrPageSize,
      })
      setData(res)
      if (res?.header) {
        setEditInv(res.header.invCodeIn || '')
        setEditRemark(res.header.remark || '')
        setEditDeliver(res.header.userDeliver || '')
      }
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }, [id, qrSearch, qrProductCode, qrStatus, qrPage, qrPageSize])

  useEffect(() => { load() }, [load])

  const h = data?.header || null
  const lines = data?.lines || []
  const qrItems = data?.qrItems || []
  const qrTotal = data?.qrTotal ?? 0
  const qrProductOptions = data?.qrProductOptions || []
  const auditLogs = data?.auditLogs || []

  useVinaPageExport({
    title: h ? `Phiếu nhập kho ${h.iF_InvInNo}` : `Chi tiết Phiếu nhập #${id}`,
    onExcel: h ? () => api.inventoryInExcelDownload(id, h.iF_InvInNo) : undefined,
    onPdf: h ? () => api.inventoryInPdfPreview(id, h.iF_InvInNo) : undefined,
  }, [id, h?.iF_InvInNo])

  const expiryStats = useMemo(() => {
    let expired = 0
    let soon = 0
    let ok = 0
    for (const l of lines) {
      if (l.expiryStatus === 'EXPIRED') expired++
      else if (l.expiryStatus === 'EXPIRING_SOON') soon++
      else if (l.expiryStatus === 'OK') ok++
    }
    return { expired, soon, ok }
  }, [lines])

  const runAction = async (fn, okText) => {
    setBusy(true)
    try {
      await fn()
      if (okText) flash(true, okText)
      await load()
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const handleGenerateQrs = async (targetSku = genProductCode, qtyPerLine = genQty) => {
    setBusy(true)
    try {
      const r = await api.inventoryInGenerateQrs(id, {
        ProductCode: targetSku || undefined,
        QtyPerLine: Math.max(1, Math.min(100, Number(qtyPerLine) || 10)),
      })
      setGenOpen(false)
      flash(true, `Đã sinh & gán thành công ${r.generatedCount} mã QR mới (Tổng: ${r.totalQrCount} mã QR)!`)
      setTab('qrs')
      setQrPage(1)
      await load({ qrPage: 1 })
    } catch (e) {
      flash(false, e.message)
    } finally {
      setBusy(false)
    }
  }

  const copyVerifyLink = async (q) => {
    const url = q.verifyUrl?.startsWith('http')
      ? q.verifyUrl
      : `${window.location.origin}${q.verifyUrl || `/#/public-verify?code=${encodeURIComponent(q.qrCode)}`}`
    try {
      if (navigator.clipboard?.writeText) await navigator.clipboard.writeText(url)
      setCopiedQr(q.qrCode)
      window.setTimeout(() => setCopiedQr(prev => (prev === q.qrCode ? '' : prev)), 2000)
    } catch { /* ignore */ }
  }

  const jumpToSkuQrs = (sku) => {
    setQrProductCode(sku)
    setQrPage(1)
    setTab('qrs')
  }

  if (loading && !h) {
    return (
      <div className="card">
        <div className="skel" style={{ width: '40%', height: 22, marginBottom: 12 }} />
        <div className="skel" style={{ width: '80%', height: 14, marginBottom: 10 }} />
        <div className="skel" style={{ width: '100%', height: 140 }} />
      </div>
    )
  }

  if (!h) {
    return (
      <div className="card">
        <Flash msg={msg || { ok: false, text: 'Không tìm thấy phiếu nhập kho.' }} />
        <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-in')}>
          ← Quay lại danh sách Phiếu nhập kho
        </button>
      </div>
    )
  }

  const isPending = String(h.iF_InvInStatus || '').toUpperCase() === 'PENDING'
  const isCancelled = String(h.iF_InvInStatus || '').toUpperCase() === 'CANCEL'

  return (
    <div>
      {/* Breadcrumb & Back Navigation */}
      <div className="inv-page-crumb no-print">
        <div className="inv-crumb-trail">
          <Link to="/">MiniStamp</Link>
          <span>/</span>
          <span>Quy trình tem chống giả</span>
          <span>/</span>
          <Link to="/inventory-in">Phiếu nhập kho Tem &amp; Hàng hóa</Link>
          <span>/</span>
          <strong className="mono">{h.iF_InvInNo}</strong>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-in')}>
            ← Quay lại danh sách
          </button>
          <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-in/new')}>
            + Tạo phiếu mới
          </button>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      {/* Executive Hero Header + Action Bar */}
      <div className="inv-hero-card">
        <div className="inv-hero-top">
          <div>
            <div className="inv-hero-title-row">
              <h1 className="inv-hero-title mono">Phiếu nhập kho {h.iF_InvInNo}</h1>
              <StatusBadge value={h.iF_InvInStatus} />
              <span className="badge info">
                <Icon name="qr" size={13} /> {fmtNum(h.totalQrCount)} tem QR đã gán
              </span>
              {expiryStats.expired > 0 && (
                <span className="badge danger">{expiryStats.expired} dòng hết hạn</span>
              )}
              {expiryStats.soon > 0 && (
                <span className="badge warning">{expiryStats.soon} dòng sắp hết hạn</span>
              )}
            </div>
            <div className="inv-hero-meta">
              <span><b>Kho nhập:</b> <span className="mono">{h.invCodeIn}</span> {h.mii_InvName ? `· ${h.mii_InvName}` : ''}</span>
              <span><b>NCC / Nhà máy:</b> {h.mct_CustomerName || h.customerCode || '—'}</span>
              <span><b>Lô SX:</b> <span className="mono">{h.productionBatch || '—'}</span></span>
              <span><b>Ngày nhập:</b> {fmtDateTime(h.invInDTime || h.createDTimeUTC)}</span>
            </div>
          </div>

          <div className="inv-action-bar no-print">
            {!isCancelled && (
              <button
                type="button"
                className="btn sm"
                disabled={busy}
                onClick={() => { setGenProductCode(''); setGenQty(10); setGenOpen(true) }}
              >
                <Icon name="qr" size={14} /> Sinh &amp; gán mã QR cho lô hàng
              </button>
            )}
            {isPending && (
              <>
                <button
                  type="button"
                  className="btn success sm"
                  disabled={busy}
                  onClick={() => runAction(() => api.inventoryInApprove(id, 'Phê duyệt nhập kho chính thức'), `Đã duyệt phiếu nhập ${h.iF_InvInNo}!`)}
                >
                  ✓ Duyệt phiếu
                </button>
                <button
                  type="button"
                  className="btn ghost sm"
                  disabled={busy}
                  onClick={() => setEditing(v => !v)}
                >
                  {editing ? 'Đóng sửa' : 'Sửa thông tin'}
                </button>
                <button
                  type="button"
                  className="btn warning sm"
                  disabled={busy}
                  onClick={() => runAction(() => api.inventoryInCancel(id, 'Hủy phiếu nhập kho'), `Đã hủy phiếu nhập ${h.iF_InvInNo}!`)}
                >
                  Hủy phiếu
                </button>
              </>
            )}
            <button
              type="button"
              className="btn ghost sm"
              disabled={busy}
              onClick={() => api.inventoryInPdfPreview(id, h.iF_InvInNo).catch(e => flash(false, e.message))}
            >
              <Icon name="printer" size={14} /> In phiếu A4
            </button>
            <button
              type="button"
              className="btn ghost sm"
              disabled={busy}
              onClick={() => api.inventoryInExcelDownload(id, h.iF_InvInNo).catch(e => flash(false, e.message))}
            >
              <Icon name="order" size={14} /> Xuất Excel (.xlsx)
            </button>
          </div>
        </div>
      </div>

      {/* 4 KPI Summary Cards */}
      <div className="kpi-grid">
        <div className="kpi" onClick={() => setTab('overview')}>
          <div className="kpi-top">
            <span className="kpi-label">Tổng sản phẩm nhập kho</span>
            <span className="kpi-icon"><Icon name="warehouse" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(h.totalProductQty)}</div>
          <div className="kpi-sub">
            <span>{lines.length} dòng sản phẩm / lô SX</span>
            <span className="delta-up">Đa dòng</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('qrs')}>
          <div className="kpi-top">
            <span className="kpi-label">Mã QR chống giả đã gán</span>
            <span className="kpi-icon"><Icon name="qr" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(h.totalQrCount)}</div>
          <div className="kpi-sub">
            <span>Bấm để xem &amp; quét từng mã QR</span>
            <span className="delta-up">QR+PIN</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('overview')}>
          <div className="kpi-top">
            <span className="kpi-label">Tổng giá trị chứng từ</span>
            <span className="kpi-icon"><Icon name="finance" size={17} /></span>
          </div>
          <div className="kpi-val" style={{ fontSize: 20 }}>{fmtMoney(h.totalAmount)}</div>
          <div className="kpi-sub">
            <span>Giảm giá: {fmtMoney(h.totalValInDesc)}</span>
            <span className="pill">VNĐ</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('audit')}>
          <div className="kpi-top">
            <span className="kpi-label">Kiểm soát HSD &amp; Phê duyệt</span>
            <span className="kpi-icon"><Icon name="shield" size={17} /></span>
          </div>
          <div className="kpi-val" style={{ fontSize: 20 }}>
            {expiryStats.expired > 0 ? `${expiryStats.expired} hết hạn` : expiryStats.soon > 0 ? `${expiryStats.soon} cận hạn` : 'An toàn HSD'}
          </div>
          <div className="kpi-sub">
            <span>{auditLogs.length} mốc nhật ký thao tác</span>
            <span className={expiryStats.expired > 0 ? 'delta-down' : 'delta-up'}>
              {expiryStats.ok} dòng còn hạn
            </span>
          </div>
        </div>
      </div>

      {/* 3 Structured Workspace Tabs */}
      <div className="inv-tabs-bar no-print" role="tablist" aria-label="Phân khu chi tiết phiếu nhập kho">
        <button
          type="button"
          role="tab"
          aria-selected={tab === 'overview'}
          className={`inv-tab-btn ${tab === 'overview' ? 'active' : ''}`}
          onClick={() => setTab('overview')}
        >
          <Icon name="layers" size={15} />
          <span>1. Tổng quan &amp; Sản phẩm / HSD (MFG &amp; EXP)</span>
          <span className="inv-tab-count">{lines.length}</span>
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={tab === 'qrs'}
          className={`inv-tab-btn ${tab === 'qrs' ? 'active' : ''}`}
          onClick={() => setTab('qrs')}
        >
          <Icon name="qr" size={15} />
          <span>2. Danh sách Mã QR từng sản phẩm</span>
          <span className="inv-tab-count">{h.totalQrCount}</span>
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={tab === 'audit'}
          className={`inv-tab-btn ${tab === 'audit' ? 'active' : ''}`}
          onClick={() => setTab('audit')}
        >
          <Icon name="shield" size={15} />
          <span>3. Lịch sử phê duyệt &amp; Nhật ký</span>
          <span className="inv-tab-count">{auditLogs.length}</span>
        </button>
      </div>

      {/* TAB 1: Overview + Multi-line Products & Expiry */}
      {tab === 'overview' && (
        <>
          <div className="card">
            <div className="card-header">
              <div>
                <h2 className="card-title">Thông tin chung chứng từ nhập kho</h2>
                <div className="muted">Dữ liệu đầy đủ của phiếu nhập, kho tiếp nhận, nhà máy/NCC và thông tin phê duyệt</div>
              </div>
              {isPending && (
                <button
                  type="button"
                  className="btn danger xs no-print"
                  disabled={busy}
                  onClick={() => runAction(async () => {
                    await api.inventoryInDelete(id)
                    nav('/inventory-in', { replace: true })
                  })}
                >
                  Xóa phiếu nháp
                </button>
              )}
            </div>

            {editing && isPending && (
              <div className="filter-bar" style={{ marginBottom: 16 }}>
                <div className="f-item" style={{ minWidth: 185 }}>
                  <PickerField label="Kho nhập" type="inventory" value={editInv} onChange={setEditInv} />
                </div>
                <div className="f-item">
                  <label>Người giao hàng</label>
                  <input value={editDeliver} onChange={e => setEditDeliver(e.target.value)} />
                </div>
                <div className="f-item" style={{ flex: 2 }}>
                  <label>Ghi chú chứng từ</label>
                  <input value={editRemark} onChange={e => setEditRemark(e.target.value)} />
                </div>
                <button
                  type="button"
                  className="btn sm"
                  disabled={busy}
                  onClick={() => runAction(async () => {
                    await api.inventoryInUpdate(id, { InvCodeIn: editInv, UserDeliver: editDeliver, Remark: editRemark })
                    setEditing(false)
                  }, `Đã cập nhật phiếu nhập ${h.iF_InvInNo}!`)}
                >
                  Lưu thay đổi
                </button>
              </div>
            )}

            <div className="dl" style={{ marginBottom: 0 }}>
              <div className="dl-item"><span className="k">Số phiếu nhập</span><span className="v mono">{h.iF_InvInNo}</span></div>
              <div className="dl-item"><span className="k">Mã tham chiếu / PO</span><span className="v mono">{h.refNo || h.iF_InvInNo_User || '—'}</span></div>
              <div className="dl-item"><span className="k">Ngày giờ nhập kho</span><span className="v">{fmtDateTime(h.invInDTime || h.createDTimeUTC)}</span></div>
              <div className="dl-item"><span className="k">Kho tiếp nhận</span><span className="v"><span className="mono">{h.invCodeIn}</span> {h.mii_InvName ? `· ${h.mii_InvName}` : ''}</span></div>
              <div className="dl-item"><span className="k">Loại nhập kho</span><span className="v">{h.miit_InvInTypeName || h.invInType || '—'}</span></div>
              <div className="dl-item"><span className="k">NCC / Nhà máy sản xuất</span><span className="v">{h.customerCode ? `${h.customerCode} · ` : ''}{h.mct_CustomerName || '—'}</span></div>
              <div className="dl-item"><span className="k">Lô sản xuất (Batch/Lot)</span><span className="v mono">{h.productionBatch || '—'}</span></div>
              <div className="dl-item"><span className="k">Hóa đơn / Hợp đồng</span><span className="v mono">{h.invoiceNo || h.contractNo || '—'}</span></div>
              <div className="dl-item"><span className="k">Người giao / Biển số xe</span><span className="v">{h.userDeliver || '—'} {h.plateNo ? `(${h.plateNo})` : ''}</span></div>
              <div className="dl-item"><span className="k">Người lập phiếu</span><span className="v">{h.su_UserName_Create || h.createBy || '—'}</span></div>
              <div className="dl-item"><span className="k">Người phê duyệt</span><span className="v">{h.apprBy || (isPending ? 'Đang chờ duyệt' : '—')}</span></div>
              <div className="dl-item"><span className="k">Thời điểm phê duyệt</span><span className="v">{fmtDateTime(h.apprDTimeUTC || h.apprDTime)}</span></div>
              <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Ghi chú lô nhập</span><span className="v">{h.remark || '—'}</span></div>
            </div>
          </div>

          <div className="card">
            <div className="card-header">
              <div>
                <h2 className="card-title">Chi tiết Sản phẩm, Số lô SX &amp; Hạn sử dụng ({lines.length} dòng)</h2>
                <div className="muted">Kiểm tra đồng thời Ngày sản xuất (NSX), Hạn sử dụng (HSD), đơn giá, thành tiền và số tem QR đã gán cho từng SKU</div>
              </div>
              {!isCancelled && (
                <button
                  type="button"
                  className="btn ghost sm no-print"
                  disabled={busy}
                  onClick={() => { setGenProductCode(''); setGenQty(10); setGenOpen(true) }}
                >
                  <Icon name="qr" size={14} /> + Sinh thêm QR cho các dòng
                </button>
              )}
            </div>

            <div className="table-wrap">
              <table className="inv-compact-table">
                <thead>
                  <tr>
                    <th className="center" style={{ width: 32 }}>#</th>
                    <th>Sản phẩm (SKU &amp; Tên)</th>
                    <th>Số lô SX</th>
                    <th>NSX / HSD</th>
                    <th>Trạng thái HSD</th>
                    <th className="right">SL</th>
                    <th className="right">Đơn giá</th>
                    <th className="right">Thành tiền</th>
                    <th className="center">Tem QR</th>
                  </tr>
                </thead>
                <tbody>
                  {lines.length === 0 && (
                    <tr><td colSpan={9} className="center muted" style={{ padding: 24 }}>Phiếu nhập chưa có dòng hàng hóa chi tiết.</td></tr>
                  )}
                  {lines.map((l, idx) => (
                    <tr key={l.id}>
                      <td className="center">{idx + 1}</td>
                      <td>
                        <div style={{ fontWeight: 700, color: 'var(--text)' }}>{l.productName}</div>
                        <div className="muted mono" style={{ fontSize: 11.5 }}>
                          <span style={{ color: 'var(--brand)', fontWeight: 700 }}>{l.productCode}</span>
                          {l.serialNo ? ` · SN: ${l.serialNo}` : ''}
                        </div>
                      </td>
                      <td className="mono" style={{ whiteSpace: 'nowrap' }}>{l.lotNo || '—'}</td>
                      <td className="mono" style={{ whiteSpace: 'nowrap', fontSize: 12 }}>
                        <div>NSX: {l.manufactureDate ? fmtDate(l.manufactureDate) : '—'}</div>
                        <div style={{ fontWeight: 700 }}>HSD: {l.expiryDate ? fmtDate(l.expiryDate) : '—'}</div>
                      </td>
                      <td>
                        <ExpiryBadge status={l.expiryStatus} daysUntilExpiry={l.daysUntilExpiry} dateStr={l.expiryDate} />
                      </td>
                      <td className="right mono" style={{ whiteSpace: 'nowrap' }}><b>{fmtNum(l.userQty)}</b> <span className="muted" style={{ fontSize: 11 }}>{l.unit}</span></td>
                      <td className="right mono" style={{ whiteSpace: 'nowrap' }}>{fmtMoney(l.unitPrice)}</td>
                      <td className="right mono" style={{ whiteSpace: 'nowrap' }}><b>{fmtMoney(l.amount)}</b></td>
                      <td className="center" style={{ whiteSpace: 'nowrap' }}>
                        <button
                          type="button"
                          className="btn ghost xs"
                          title={`Xem ${l.qrCount} mã QR của ${l.productCode}`}
                          onClick={() => jumpToSkuQrs(l.productCode)}
                        >
                          <Icon name="qr" size={12} /> {fmtNum(l.qrCount)} QR
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>

            <div className="inv-totals-strip">
              <span>Tổng số lượng: <strong>{fmtNum(h.totalProductQty)}</strong></span>
              <span>Tổng tem QR đã gán: <strong>{fmtNum(h.totalQrCount)} mã</strong></span>
              <span>Giảm giá: <strong>{fmtMoney(h.totalValInDesc)}</strong></span>
              <span>Tổng thành tiền: <strong style={{ color: 'var(--brand)' }}>{fmtMoney(h.totalAmount)}</strong></span>
            </div>
          </div>
        </>
      )}

      {/* TAB 2: Per-Item QR Codes List */}
      {tab === 'qrs' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Danh sách Mã QR định danh từng sản phẩm ({fmtNum(qrTotal)} mã)</h2>
              <div className="muted">Bấm trực tiếp vào hình mã QR để phóng to 360×360px chuẩn quét camera điện thoại hoặc sao chép link xác thực chính hãng</div>
            </div>
            {!isCancelled && (
              <button
                type="button"
                className="btn sm no-print"
                disabled={busy}
                onClick={() => { setGenProductCode(qrProductCode || ''); setGenQty(10); setGenOpen(true) }}
              >
                <Icon name="qr" size={14} /> Sinh &amp; gán mã QR cho lô hàng
              </button>
            )}
          </div>

          <div className="filter-bar">
            <div className="f-item" style={{ flex: 2, minWidth: 220 }}>
              <label>Tìm mã QR / PIN / Lô SX / Hộp</label>
              <input
                value={qrSearch}
                onChange={e => { setQrSearch(e.target.value); setQrPage(1) }}
                placeholder="Nhập mã QR, mã PIN, số hộp..."
              />
            </div>
            <div className="f-item" style={{ minWidth: 210 }}>
              <label>Lọc theo sản phẩm (SKU)</label>
              <select value={qrProductCode} onChange={e => { setQrProductCode(e.target.value); setQrPage(1) }}>
                <option value="">Tất cả sản phẩm ({h.totalQrCount} mã)</option>
                {qrProductOptions.map(opt => (
                  <option key={opt.productCode} value={opt.productCode}>
                    {opt.productCode} · {opt.productName} ({opt.count})
                  </option>
                ))}
              </select>
            </div>
            <div className="f-item" style={{ minWidth: 160 }}>
              <label>Trạng thái tem</label>
              <select value={qrStatus} onChange={e => { setQrStatus(e.target.value); setQrPage(1) }}>
                <option value="">Tất cả trạng thái</option>
                <option value="MAPPED">Đã gán sản phẩm</option>
                <option value="SOLD">Đã xuất bán ĐL</option>
                <option value="ACTIVATED">Khách đã kích hoạt</option>
                <option value="GENERATED">Mới sinh mã</option>
                <option value="NG">Tem lỗi (NG)</option>
              </select>
            </div>
            <button
              type="button"
              className="btn gray sm"
              onClick={() => { setQrSearch(''); setQrProductCode(''); setQrStatus(''); setQrPage(1) }}
            >
              Xóa lọc
            </button>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th className="center" style={{ width: 64 }}>QR</th>
                  <th>Mã QR (IDNo)</th>
                  <th>Mã PIN</th>
                  <th>Sản phẩm (SKU)</th>
                  <th>Số lô SX &amp; Hộp</th>
                  <th>Hạn sử dụng</th>
                  <th>Trạng thái</th>
                  <th style={{ minWidth: 210 }}>Thao tác nhanh</th>
                </tr>
              </thead>
              <tbody>
                {qrItems.length === 0 && (
                  <tr>
                    <td colSpan={8} className="center muted" style={{ padding: 26 }}>
                      Chưa có mã QR nào khớp bộ lọc. Nhấn <b>"Sinh &amp; gán mã QR cho lô hàng"</b> để tạo ngay!
                    </td>
                  </tr>
                )}
                {qrItems.map(q => {
                  const openZoom = () => setZoomQr({
                    qrCode: q.qrCode,
                    label: q.qrCode,
                    codeKind: 'Mã tem QR',
                    pin: q.secretPin,
                    product: `${q.productCode} · ${q.productName}`,
                    batchCode: q.lotNo,
                    expiryDate: q.expiryDate ? fmtDate(q.expiryDate) : undefined,
                    status: q.status,
                    statusText: q.statusLabel,
                    verifyUrl: q.verifyUrl?.startsWith('http') ? q.verifyUrl : `${window.location.origin}${q.verifyUrl}`,
                  })
                  return (
                    <tr key={q.id}>
                      <td className="center">
                        <button
                          type="button"
                          className="qr-zoom-trigger"
                          title="Bấm để phóng to mã QR 360×360px để quét"
                          onClick={openZoom}
                        >
                          <img className="qr-thumb" src={q.qrSvgUrl} alt={`QR ${q.qrCode}`} loading="lazy" />
                        </button>
                      </td>
                      <td className="mono">
                        <button type="button" className="qr-box-link-btn mono" onClick={openZoom}>
                          {q.qrCode}
                        </button>
                      </td>
                      <td><span className="pill mono">{q.secretPin}</span></td>
                      <td>
                        <div className="mono" style={{ fontSize: 12, color: 'var(--brand)', fontWeight: 700 }}>{q.productCode}</div>
                        <div style={{ fontWeight: 500 }}>{q.productName}</div>
                      </td>
                      <td className="mono">
                        <div>{q.lotNo || '—'}</div>
                        {q.boxNo && <div className="muted" style={{ fontSize: 11.5 }}>Hộp: {q.boxNo}</div>}
                      </td>
                      <td className="mono">{q.expiryDate ? fmtDate(q.expiryDate) : '—'}</td>
                      <td><QrStatusBadge status={q.status} label={q.statusLabel} /></td>
                      <td>
                        <div className="row" style={{ gap: 6 }}>
                          <button type="button" className="btn ghost xs" onClick={openZoom}>
                            Phóng to
                          </button>
                          <button type="button" className="btn ghost xs" onClick={() => copyVerifyLink(q)}>
                            {copiedQr === q.qrCode ? '✓ Đã chép' : 'Chép link'}
                          </button>
                          <a
                            className="btn ghost xs"
                            href={`/#/public-verify?code=${encodeURIComponent(q.qrCode)}`}
                            target="_blank"
                            rel="noreferrer"
                          >
                            Quét thử
                          </a>
                        </div>
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>

          <Pager
            page={qrPage}
            pageSize={qrPageSize}
            total={qrTotal}
            onPage={p => setQrPage(p)}
            onPageSize={sz => { setQrPageSize(sz); setQrPage(1) }}
          />
        </div>
      )}

      {/* TAB 3: Audit / Approval History */}
      {tab === 'audit' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Lịch sử phê duyệt &amp; Nhật ký thao tác ({auditLogs.length} sự kiện)</h2>
              <div className="muted">Dấu vết kiểm toán đầy đủ các thao tác khởi tạo, chỉnh sửa, sinh lô QR, phê duyệt và hủy phiếu</div>
            </div>
            <div className="row">
              {h?.iF_InvInNo && (
                <Link className="btn ghost sm" to={`/audit-trail?entityType=InvFInventoryIn&entityId=${encodeURIComponent(h.iF_InvInNo)}`}>
                  Mở Audit Inspector
                </Link>
              )}
              <button type="button" className="btn ghost sm" onClick={openFieldDiff} disabled={!h}>
                So sánh Field Diff
              </button>
            </div>
          </div>

          {auditLogs.length === 0 ? (
            <p className="muted">Chưa có nhật ký thao tác nào.</p>
          ) : (
            <div className="inv-timeline">
              {auditLogs.map((ev, idx) => (
                <div key={`${ev.action}_${idx}`} className="inv-tl-item">
                  <span className={`inv-tl-dot ${ev.tone || ''}`} aria-hidden="true" />
                  <div className="inv-tl-head">
                    <div className="row">
                      <span className={`badge ${ev.tone || 'primary'}`}>{ev.action}</span>
                      <span className="inv-tl-title">{ev.title}</span>
                    </div>
                    <div className="inv-tl-meta">
                      <span>Người thực hiện: <b>{ev.actor}</b></span>
                      <span className="mono">{fmtDateTime(ev.timestamp)}</span>
                    </div>
                  </div>
                  <div style={{ fontSize: 13, color: 'var(--text-secondary)' }}>{ev.detail}</div>
                </div>
              ))}
            </div>
          )}
        </div>
      )}

      <VinaAuditDiffDrawer
        open={diffOpen}
        onClose={() => setDiffOpen(false)}
        title={`Lịch sử thay đổi cấp trường · ${h?.iF_InvInNo || `#${id}`}`}
        subtitle={`${(serverDiffEntries.length > 0 ? serverDiffEntries : auditLogs).length} sự kiện · ${lines.length} dòng hàng hóa`}
        entries={serverDiffEntries.length > 0 ? serverDiffEntries : auditLogs.map((ev, idx) => ({
          id: `${ev.action}_${idx}`,
          actionLabel: ev.title || ev.action,
          actor: ev.actor,
          timestamp: ev.timestamp,
          note: ev.detail,
          before: idx === 0 ? {} : {
            iF_InvInNo: h?.iF_InvInNo,
            invCodeIn: h?.invCodeIn,
            status: idx > 1 ? 'PENDING' : 'DRAFT',
            userDeliver: h?.userDeliver || '',
            lineCount: lines.length,
            remark: idx > 1 ? auditLogs[idx - 1]?.detail || '' : '',
          },
          after: {
            iF_InvInNo: h?.iF_InvInNo,
            invCodeIn: h?.invCodeIn,
            status: h?.iF_InvInStatus,
            userDeliver: h?.userDeliver || '',
            lineCount: lines.length,
            remark: h?.remark || ev.detail || '',
          },
        }))}
        fieldLabels={{
          iF_InvInNo: 'Số phiếu nhập',
          invCodeIn: 'Mã kho nhập',
          status: 'Trạng thái phiếu',
          userDeliver: 'Người giao hàng',
          lineCount: 'Số dòng SKU',
          flagQR: 'Cờ sinh QR',
          totalValIn: 'Tổng tiền nhập',
          totalValInAfterDesc: 'Thành tiền sau CK',
          remark: 'Ghi chú / Nội dung thay đổi',
        }}
      />

      {/* Modal: Sinh & gán mã QR cho lô hàng */}
      {genOpen && (
        <Modal
          title={`Sinh & gán mã QR cho phiếu ${h.iF_InvInNo}`}
          onClose={() => setGenOpen(false)}
          footer={
            <>
              <button type="button" className="btn gray sm" onClick={() => setGenOpen(false)}>Hủy</button>
              <button
                type="button"
                className="btn sm"
                disabled={busy}
                onClick={() => handleGenerateQrs(genProductCode, genQty)}
              >
                {busy ? 'Đang sinh mã QR...' : 'Xác nhận sinh & gán mã QR'}
              </button>
            </>
          }
        >
          <div className="form-grid" style={{ gridTemplateColumns: '1fr' }}>
            <div>
              <label>Phạm vi sản phẩm áp dụng</label>
              <select value={genProductCode} onChange={e => setGenProductCode(e.target.value)}>
                <option value="">Toàn bộ {lines.length} dòng sản phẩm trong phiếu</option>
                {lines.map(l => (
                  <option key={l.id} value={l.productCode}>
                    {l.productCode} · {l.productName} (Lô {l.lotNo || '—'} · Đã có {l.qrCount} QR)
                  </option>
                ))}
              </select>
            </div>
            <div>
              <label>Số lượng mã QR cần sinh thêm (mỗi dòng SP)</label>
              <input
                type="number"
                min={1}
                max={100}
                value={genQty}
                onChange={e => setGenQty(e.target.value)}
              />
              <div className="muted" style={{ marginTop: 4 }}>
                Mỗi mã QR được cấp mã PIN 6 số riêng, tự động đóng hộp và đồng bộ sang Cổng xác thực chính hãng công khai.
              </div>
            </div>
          </div>
        </Modal>
      )}

      {/* 360x360 High-Contrast QR Scanner Lightbox */}
      <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
    </div>
  )
}
