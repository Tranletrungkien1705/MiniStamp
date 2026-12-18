import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { addDaysIso, api, fmtDate, fmtDateTime, fmtMoney, fmtNum, todayIso } from '../api'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'
import QrZoomModal from '../components/QrZoomModal'
import { Flash, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { VinaAuditDiffDrawer, useVinaPageExport } from '../vinacore-ui'

const emptyOutLine = () => ({
  productCode: '',
  productName: '',
  unitCode: 'BAO',
  qty: 5,
  upOut: 265000,
  upOutDesc: 0,
  productLotNo: `LOT-${todayIso().replace(/-/g, '')}`,
  productionDate: todayIso(),
  expiredDate: addDaysIso(365),
  serialNo: '',
  remark: '',
})

export default function InventoryOutDetailPage({ mode = 'detail' }) {
  const { id } = useParams()
  const isCreate = mode === 'create' || id === 'new'
  if (isCreate) return <InventoryOutCreateFullPage />
  return <InventoryOutDetailWorkspace id={Number(id)} />
}

/* ============================================================================
   1. DEDICATED FULL-PAGE CREATE FORM (#/inventory-out/new)
   ============================================================================ */
function InventoryOutCreateFullPage() {
  const nav = useNavigate()
  const [form, setForm] = useState({
    iF_InvOutNo: `PXK-${todayIso().replace(/-/g, '')}-${Date.now().toString().slice(-4)}`,
    invCodeOut: 'KHO.TONG',
    mii_InvName: '',
    invOutType: 'XUATBAN',
    miot_InvOutTypeName: 'Xuất bán phân phối đại lý',
    customerCode: 'KH001',
    mct_CustomerName: '',
    areaCode: 'MB',
    shippingAreaCode: 'MB',
    refNo: '',
    orderNo: '',
    remark: '',
    approveNow: false,
  })
  const [lines, setLines] = useState([emptyOutLine()])
  const [picker, setPicker] = useState(null) // { rowIdx } | { multi: true }
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  useVinaPageExport({ title: 'Tạo Phiếu xuất kho & Phân phối Đại lý' }, [])

  const setLine = (idx, patch) => setLines(prev => prev.map((l, i) => (i === idx ? { ...l, ...patch } : l)))

  const totals = useMemo(() => {
    let qty = 0
    let amount = 0
    let validLines = 0
    for (const l of lines) {
      const q = Number(l.qty) || 0
      const p = Number(l.upOut) || 0
      const d = Number(l.upOutDesc) || 0
      if (l.productCode.trim() && q > 0) validLines++
      qty += q
      amount += q * Math.max(0, p - d)
    }
    return { qty, amount, validLines }
  }, [lines])

  const submit = async (e) => {
    e.preventDefault()
    setErr('')
    if (!form.invCodeOut.trim()) return setErr('Vui lòng chọn Kho xuất.')
    const valid = lines.filter(l => l.productCode.trim() && Number(l.qty) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng hàng hóa có Mã SP và Số lượng > 0.')

    setSaving(true)
    try {
      const payload = {
        Master: {
          IF_InvOutNo: form.iF_InvOutNo.trim(),
          InvCodeOut: form.invCodeOut.trim(),
          mii_InvName: form.mii_InvName.trim() || undefined,
          InvOutType: form.invOutType.trim() || 'XUATBAN',
          miot_InvOutTypeName: form.miot_InvOutTypeName.trim() || undefined,
          CustomerCode: form.customerCode.trim() || undefined,
          mct_CustomerName: form.mct_CustomerName.trim() || undefined,
          AreaCode: form.areaCode.trim() || undefined,
          ShippingAreaCode: form.shippingAreaCode.trim() || form.areaCode.trim() || undefined,
          RefNo: form.refNo.trim() || undefined,
          OrderNo: form.orderNo.trim() || undefined,
          Remark: form.remark.trim() || undefined,
        },
        Details: valid.map(l => ({
          ProductCode: l.productCode.trim(),
          mp_ProductName: l.productName.trim() || undefined,
          InvCodeOutActual: form.invCodeOut.trim(),
          UnitCode: l.unitCode.trim() || 'CAI',
          Qty: Number(l.qty),
          UPOut: Number(l.upOut) || 0,
          UPOutDesc: Number(l.upOutDesc) || 0,
          ProductLotNo: l.productLotNo.trim() || undefined,
          ProductionDate: l.productionDate || undefined,
          ExpiredDate: l.expiredDate || undefined,
          SerialNo: l.serialNo.trim() || undefined,
          Remark: l.remark.trim() || undefined,
        })),
        ApproveNow: form.approveNow,
      }
      const res = await api.inventoryOutFullCreate(payload)
      const createdId = res?.id || res?.master?.id
      const outNo = res?.master?.iF_InvOutNo || form.iF_InvOutNo.trim()
      if (createdId) {
        nav(`/inventory-out/${createdId}`, {
          replace: true,
          state: { flash: `Đã tạo phiếu xuất kho ${outNo} thành công!` },
        })
      } else {
        nav('/inventory-out', { replace: true })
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
          <Link to="/inventory-out">Phiếu xuất kho &amp; Xuất chéo ĐL</Link>
          <span>/</span>
          <strong>Tạo phiếu mới</strong>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-out')}>
            ← Quay lại danh sách
          </button>
          <button type="submit" form="inv-out-create-full-form" className="btn sm" disabled={saving}>
            {saving ? 'Đang lưu phiếu...' : 'Lưu Phiếu xuất kho'}
          </button>
        </div>
      </div>

      <div className="inv-hero-card">
        <div className="inv-hero-top">
          <div>
            <div className="inv-hero-title-row">
              <h1 className="inv-hero-title">Lập Phiếu xuất kho &amp; Phân phối Đại lý mới</h1>
              <span className="badge primary">Toàn màn hình · Đa dòng &amp; Theo dõi Lô/HSD</span>
            </div>
            <div className="inv-hero-meta">
              <span>Thiết lập kho xuất, đại lý nhận hàng, địa bàn giao chống lấn vùng và danh sách mặt hàng xuất kho đa dòng.</span>
            </div>
          </div>
          <div className="inv-action-bar">
            <span className="pill">Dòng hợp lệ: <b>{totals.validLines}</b></span>
            <span className="pill">Tổng SL: <b>{fmtNum(totals.qty)}</b></span>
            <span className="pill">Thành tiền sau CK: <b>{fmtMoney(totals.amount)}</b></span>
          </div>
        </div>
      </div>

      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

      <form id="inv-out-create-full-form" onSubmit={submit}>
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">1. Thông tin chứng từ, Kho xuất &amp; Đại lý / Địa bàn giao</h2>
              <div className="muted">Dữ liệu chung của phiếu xuất kho và định tuyến địa bàn phân phối</div>
            </div>
          </div>

          <div className="form-grid">
            <div>
              <label>Số phiếu xuất *</label>
              <input required className="mono" value={form.iF_InvOutNo} onChange={e => setForm(p => ({ ...p, iF_InvOutNo: e.target.value }))} />
            </div>
            <PickerField
              label="Kho xuất"
              type="inventory"
              required
              value={form.invCodeOut}
              onChange={v => setForm(p => ({ ...p, invCodeOut: v }))}
              onPickRow={r => setForm(p => ({
                ...p,
                invCodeOut: getPropCI(r, 'invCode') || '',
                mii_InvName: getPropCI(r, 'invName') || '',
              }))}
            />
            <PickerField
              label="Loại xuất kho"
              type="invOutType"
              value={form.invOutType}
              onChange={v => setForm(p => ({ ...p, invOutType: v }))}
              onPickRow={r => setForm(p => ({
                ...p,
                invOutType: getPropCI(r, 'invOutType') || '',
                miot_InvOutTypeName: getPropCI(r, 'invOutTypeName') || '',
              }))}
            />
            <PickerField
              label="Đại lý / Khách hàng"
              type="customer"
              required
              value={form.customerCode}
              onChange={v => setForm(p => ({ ...p, customerCode: v }))}
              onPickRow={r => setForm(p => ({
                ...p,
                customerCode: getPropCI(r, 'customerCode') || '',
                mct_CustomerName: getPropCI(r, 'customerName') || '',
                areaCode: getPropCI(r, 'areaCode') || p.areaCode,
              }))}
            />
            <PickerField
              label="Khu vực phân phối (Chống lấn vùng)"
              type="area"
              value={form.areaCode}
              onChange={v => setForm(p => ({ ...p, areaCode: v, shippingAreaCode: v }))}
            />
            <div>
              <label>Số đơn hàng / Tham chiếu (SO/Ref)</label>
              <input value={form.refNo} onChange={e => setForm(p => ({ ...p, refNo: e.target.value }))} placeholder="SO-2026-..." />
            </div>
            <div style={{ gridColumn: '1 / -1' }}>
              <label>Ghi chú chứng từ</label>
              <input value={form.remark} onChange={e => setForm(p => ({ ...p, remark: e.target.value }))} placeholder="Xuất kho phân phối đại lý kèm tem QR chống giả..." />
            </div>
          </div>

          <div className="filter-bar" style={{ marginBottom: 0 }}>
            <label style={{ display: 'inline-flex', alignItems: 'center', gap: 8, marginBottom: 0, cursor: 'pointer' }}>
              <input
                type="checkbox"
                checked={form.approveNow}
                onChange={e => setForm(p => ({ ...p, approveNow: e.target.checked }))}
              />
              <span><b>Duyệt phiếu xuất ngay</b> sau khi lưu (tự động trừ tồn kho thực tế)</span>
            </label>
          </div>
        </div>

        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">2. Chi tiết Dòng hàng hóa xuất kho ({lines.length} dòng)</h2>
              <div className="muted">Hỗ trợ chọn nhiều sản phẩm từ danh mục Master, đơn giá, giảm giá, số lô SX và hạn sử dụng</div>
            </div>
            <div className="row">
              <button type="button" className="btn ghost sm" onClick={() => setPicker({ multi: true })}>
                + Chọn nhiều SP (Popup)
              </button>
              <button type="button" className="btn sm" onClick={() => setLines(prev => [...prev, emptyOutLine()])}>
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
                  <th style={{ minWidth: 175 }}>Tên sản phẩm</th>
                  <th style={{ width: 76 }}>ĐVT</th>
                  <th style={{ width: 82 }}>SL *</th>
                  <th style={{ width: 118 }}>Đơn giá</th>
                  <th style={{ width: 108 }}>Giảm giá/ĐV</th>
                  <th style={{ width: 130 }}>Số lô SX</th>
                  <th style={{ width: 134 }}>Hạn SD (HSD)</th>
                  <th className="right" style={{ minWidth: 115 }}>Thành tiền</th>
                  <th style={{ width: 42 }}></th>
                </tr>
              </thead>
              <tbody>
                {lines.map((l, idx) => {
                  const lineAmount = (Number(l.qty) || 0) * Math.max(0, (Number(l.upOut) || 0) - (Number(l.upOutDesc) || 0))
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
                        <input value={l.unitCode} onChange={e => setLine(idx, { unitCode: e.target.value })} />
                      </td>
                      <td>
                        <input type="number" min="1" value={l.qty} onChange={e => setLine(idx, { qty: e.target.value })} />
                      </td>
                      <td>
                        <input type="number" min="0" value={l.upOut} onChange={e => setLine(idx, { upOut: e.target.value })} />
                      </td>
                      <td>
                        <input type="number" min="0" value={l.upOutDesc} onChange={e => setLine(idx, { upOutDesc: e.target.value })} />
                      </td>
                      <td>
                        <input className="mono" value={l.productLotNo} onChange={e => setLine(idx, { productLotNo: e.target.value })} />
                      </td>
                      <td>
                        <input type="date" aria-label="Hạn sử dụng" value={l.expiredDate} onChange={e => setLine(idx, { expiredDate: e.target.value })} />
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
            <span>Tổng số lượng xuất: <strong>{fmtNum(totals.qty)}</strong></span>
            <span>Tổng thành tiền sau CK: <strong style={{ color: 'var(--brand)' }}>{fmtMoney(totals.amount)}</strong></span>
          </div>

          <div className="row" style={{ marginTop: 16, justifyContent: 'flex-end' }}>
            <button type="button" className="btn gray" onClick={() => nav('/inventory-out')}>Hủy &amp; Quay lại</button>
            <button type="submit" className="btn" disabled={saving}>
              {saving ? 'Đang lưu phiếu xuất...' : 'Lưu Phiếu xuất kho'}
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
                ...emptyOutLine(),
                productCode: getPropCI(r, 'productCode') || getPropCI(r, 'code') || '',
                productName: getPropCI(r, 'productName') || getPropCI(r, 'name') || '',
                unitCode: getPropCI(r, 'unitCode') || 'CAI',
                upOut: Number(getPropCI(r, 'upSell') ?? 200000),
              }))
              setLines(prev => {
                const kept = prev.filter(x => x.productCode.trim() !== '')
                return [...kept, ...pickedLines]
              })
            } else {
              setLine(picker.rowIdx, {
                productCode: getPropCI(sel, 'productCode') || getPropCI(sel, 'code') || '',
                productName: getPropCI(sel, 'productName') || getPropCI(sel, 'name') || '',
                unitCode: getPropCI(sel, 'unitCode') || 'CAI',
                upOut: Number(getPropCI(sel, 'upSell') ?? 200000),
              })
            }
          }}
        />
      )}
    </div>
  )
}

/* ============================================================================
   2. DEDICATED FULL-PAGE DETAIL WORKSPACE (#/inventory-out/:id)
   ============================================================================ */
function InventoryOutDetailWorkspace({ id }) {
  const nav = useNavigate()
  const loc = useLocation()
  const [tab, setTab] = useState('overview') // overview | qrs | lots | cross
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [msg, setMsg] = useState(() => (loc.state?.flash ? { ok: true, text: loc.state.flash } : null))

  // Edit mode (PENDING)
  const [editing, setEditing] = useState(false)
  const [editHeader, setEditHeader] = useState({ invCodeOut: '', customerCode: '', areaCode: '', refNo: '', remark: '' })
  const [editLines, setEditLines] = useState([])
  const [linePicker, setLinePicker] = useState(null)

  // QR scan/assign tab state
  const [targetProductCode, setTargetProductCode] = useState('')
  const [qrType, setQrType] = useState('TEM')
  const [boxNo, setBoxNo] = useState('')
  const [newQr, setNewQr] = useState('')
  const [qrSearch, setQrSearch] = useState('')
  const [qrFilterSku, setQrFilterSku] = useState('')
  const [qrPage, setQrPage] = useState(1)
  const [qrPageSize, setQrPageSize] = useState(15)
  const [zoomQr, setZoomQr] = useState(null)

  // Tab 3: Add Lot & AttachFile state
  const [newLot, setNewLot] = useState({ productCode: '', productLotNo: `LOT-${todayIso().replace(/-/g, '')}`, qty: 5, productionDate: todayIso(), expiredDate: addDaysIso(365) })
  const [newFile, setNewFile] = useState({ attachFileName: '', attachFilePath: '', attachFileDesc: '' })

  // Tab 4: Add ExportCross line state
  const [newCross, setNewCross] = useState({ productCodeRoot: '', invCodeOutActual: 'KHO.TONG', unitCode: 'BAO', qty: 10, qtyOut: 5, upOut: 265000, upOutDesc: 0, remark: '' })
  const [diffOpen, setDiffOpen] = useState(false)
  const [serverDiffEntries, setServerDiffEntries] = useState([])

  const openFieldDiff = async () => {
    setDiffOpen(true)
    const outNo = data?.master?.iF_InvOutNo
    if (!outNo) return
    try {
      const listRes = await api.auditTrail({ entityType: 'InvFInventoryOut', entityId: outNo, pageSize: 15 })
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

  const load = useCallback(async () => {
    if (!id || Number.isNaN(id)) return
    setLoading(prev => (data ? prev : true))
    try {
      const res = await api.inventoryOutDetail(id)
      setData(res)
      const dtls = res?.details || []
      setTargetProductCode(prev => (prev && dtls.some(d => d.productCode === prev) ? prev : (dtls[0]?.productCode || '')))
      if (res?.master) {
        setEditHeader({
          invCodeOut: res.master.invCodeOut || '',
          customerCode: res.master.customerCode || '',
          areaCode: res.master.areaCode || '',
          refNo: res.master.refNo || '',
          remark: res.master.remark || '',
        })
        setEditLines(dtls.map(d => ({
          productCode: d.productCode || '',
          productName: d.mp_ProductName || '',
          unitCode: d.unitCode || 'CAI',
          qty: d.qty ?? 1,
          upOut: d.upOut ?? 0,
          upOutDesc: d.upOutDesc ?? 0,
          productLotNo: d.productLotNo || '',
          productionDate: d.productionDate || '',
          expiredDate: d.expiredDate || '',
          serialNo: d.serialNo || '',
          remark: d.remark || '',
        })))
        if (dtls[0]?.productCode) {
          setNewLot(prev => (prev.productCode ? prev : { ...prev, productCode: dtls[0].productCode }))
          setNewCross(prev => (prev.productCodeRoot ? prev : {
            ...prev,
            productCodeRoot: dtls[0].productCode,
            invCodeOutActual: res.master.invCodeOut || 'KHO.TONG',
            upOut: dtls[0].upOut || 265000,
          }))
        }
      }
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }, [id])

  useEffect(() => { load() }, [load])

  const m = data?.master || null
  const details = data?.details || []
  const qrs = data?.qrs || []
  const lots = data?.lots || []
  const serials = data?.serials || []
  const covers = data?.covers || []
  const attachFiles = data?.attachFiles || []
  const auditLogs = data?.auditLogs || []

  useVinaPageExport({
    title: m ? `Phiếu xuất kho ${m.iF_InvOutNo}` : `Chi tiết Phiếu xuất #${id}`,
    onExcel: m ? () => api.inventoryOutExcelDownload(id, m.iF_InvOutNo) : undefined,
    onPdf: m ? () => api.inventoryOutPdfPreview(id, m.iF_InvOutNo) : undefined,
  }, [id, m?.iF_InvOutNo])

  const totalQty = useMemo(() => details.reduce((s, d) => s + (Number(d.qty) || 0), 0), [details])
  const totalAmount = useMemo(() => {
    if (m && (m.totalValOutAfterDesc ?? 0) > 0) return m.totalValOutAfterDesc
    return details.reduce((s, d) => s + (Number(d.valOutAfterDesc ?? d.valOut) || 0), 0)
  }, [m, details])

  const filteredQrs = useMemo(() => {
    const kw = qrSearch.trim().toLowerCase()
    return qrs.filter(q => {
      if (qrFilterSku && q.productCode !== qrFilterSku) return false
      if (!kw) return true
      return (q.qrCode || q.qRCode || '').toLowerCase().includes(kw)
        || (q.productCode || '').toLowerCase().includes(kw)
        || (q.mp_ProductName || '').toLowerCase().includes(kw)
        || (q.boxNo || '').toLowerCase().includes(kw)
    })
  }, [qrs, qrSearch, qrFilterSku])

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

  const handleSaveEdit = async () => {
    const valid = editLines.filter(l => l.productCode.trim() && Number(l.qty) > 0)
    if (valid.length === 0) return flash(false, 'Cần ít nhất 1 dòng hàng hóa có Mã SP và SL > 0.')
    await runAction(async () => {
      await api.inventoryOutFullUpdate(id, {
        Master: {
          IF_InvOutNo: m.iF_InvOutNo,
          InvCodeOut: editHeader.invCodeOut.trim() || m.invCodeOut,
          CustomerCode: editHeader.customerCode.trim() || undefined,
          AreaCode: editHeader.areaCode.trim() || undefined,
          RefNo: editHeader.refNo.trim() || undefined,
          Remark: editHeader.remark.trim() || undefined,
        },
        Details: valid.map(l => ({
          ProductCode: l.productCode.trim(),
          mp_ProductName: l.productName.trim() || undefined,
          InvCodeOutActual: editHeader.invCodeOut.trim() || m.invCodeOut,
          UnitCode: l.unitCode.trim() || 'CAI',
          Qty: Number(l.qty),
          UPOut: Number(l.upOut) || 0,
          UPOutDesc: Number(l.upOutDesc) || 0,
          ProductLotNo: l.productLotNo.trim() || undefined,
          ProductionDate: l.productionDate || undefined,
          ExpiredDate: l.expiredDate || undefined,
          SerialNo: l.serialNo.trim() || undefined,
          Remark: l.remark.trim() || undefined,
        })),
        ApproveNow: false,
      })
      setEditing(false)
    }, `Đã cập nhật phiếu xuất kho ${m.iF_InvOutNo}!`)
  }

  const handleAddQr = async () => {
    const prodCode = targetProductCode || details[0]?.productCode
    const codes = newQr.split(/[\s,;]+/).map(s => s.trim()).filter(Boolean)
    if (codes.length === 0 || !prodCode) {
      return flash(false, 'Vui lòng chọn sản phẩm và nhập ít nhất 1 mã QR / Serial.')
    }
    await runAction(() => api.invOutQrsSave({
      IF_InvOutNo: m.iF_InvOutNo,
      ScopeProductCode: '',
      Scoped: true,
      Items: codes.map(code => ({
        ProductCode: prodCode,
        QRCode: code,
        QRType: qrType,
        BoxNo: boxNo.trim() || undefined,
      })),
    }), `Đã gán ${codes.length} mã QR (${qrType}) cho sản phẩm ${prodCode}!`)
    setNewQr('')
  }

  const handleAddLot = async (e) => {
    e.preventDefault()
    if (!newLot.productCode.trim() || !newLot.productLotNo.trim()) {
      return flash(false, 'Vui lòng chọn sản phẩm và nhập Số lô SX.')
    }
    await runAction(() => api.invOutLotsSave({
      IF_InvOutNo: m.iF_InvOutNo,
      Items: [
        ...lots.map(l => ({
          InvCodeOutActual: l.invCodeOutActual || m.invCodeOut,
          ProductCode: l.productCode,
          ProductCodeRoot: l.productCodeRoot || l.productCode,
          ProductLotNo: l.productLotNo,
          Qty: Number(l.qty) || 1,
          ProductionDate: l.productionDate || undefined,
          ExpiredDate: l.expiredDate || undefined,
        })),
        {
          InvCodeOutActual: m.invCodeOut,
          ProductCode: newLot.productCode.trim(),
          ProductCodeRoot: newLot.productCode.trim(),
          ProductLotNo: newLot.productLotNo.trim(),
          Qty: Number(newLot.qty) || 1,
          ProductionDate: newLot.productionDate || undefined,
          ExpiredDate: newLot.expiredDate || undefined,
        },
      ],
    }), `Đã lưu phân bổ lô SX ${newLot.productLotNo}!`)
  }

  const handleAddAttach = async (e) => {
    e.preventDefault()
    if (!newFile.attachFileName.trim()) return flash(false, 'Vui lòng nhập Tên tệp đính kèm.')
    await runAction(async () => {
      await api.invOutProfilesSave({
        IF_InvOutNo: m.iF_InvOutNo,
        ProfileStatus: m.profileStatus || 'OPEN',
        Remark: m.remark || '',
        Files: [
          ...attachFiles.map(f => ({
            AttachFileName: f.attachFileName,
            AttachFilePath: f.attachFilePath || '',
            AttachFileDesc: f.attachFileDesc || '',
            FlagIsFilePath: f.flagIsFilePath || '1',
          })),
          {
            AttachFileName: newFile.attachFileName.trim(),
            AttachFilePath: newFile.attachFilePath.trim() || `/files/${newFile.attachFileName.trim()}`,
            AttachFileDesc: newFile.attachFileDesc.trim(),
            FlagIsFilePath: '1',
          },
        ],
      })
      setNewFile({ attachFileName: '', attachFilePath: '', attachFileDesc: '' })
    }, `Đã thêm tệp hồ sơ "${newFile.attachFileName}"!`)
  }

  const handleAddCross = async (e) => {
    e.preventDefault()
    if (!newCross.productCodeRoot.trim()) return flash(false, 'Vui lòng chọn Mã sản phẩm xuất chéo.')
    await runAction(() => api.exportCrossSave({
      IF_InvOutNo: m.iF_InvOutNo,
      ReplaceAll: false,
      Lines: [{
        ProductCodeRoot: newCross.productCodeRoot.trim(),
        InvCodeOutActual: newCross.invCodeOutActual.trim() || m.invCodeOut || 'KHO.TONG',
        UnitCode: newCross.unitCode || 'BAO',
        Qty: Number(newCross.qty) || 1,
        QtyOut: Number(newCross.qtyOut) || 1,
        UPOut: Number(newCross.upOut) || 0,
        UPOutDesc: Number(newCross.upOutDesc) || 0,
        Remark: newCross.remark || undefined,
      }],
    }), `Đã lưu phân bổ xuất chéo cho ${newCross.productCodeRoot}!`)
  }

  if (loading && !m) {
    return (
      <div className="card">
        <div className="skel" style={{ width: '40%', height: 22, marginBottom: 12 }} />
        <div className="skel" style={{ width: '80%', height: 14, marginBottom: 10 }} />
        <div className="skel" style={{ width: '100%', height: 140 }} />
      </div>
    )
  }

  if (!m) {
    return (
      <div className="card">
        <Flash msg={msg || { ok: false, text: 'Không tìm thấy phiếu xuất kho.' }} />
        <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-out')}>
          ← Quay lại danh sách Phiếu xuất kho
        </button>
      </div>
    )
  }

  const statusUpper = String(m.iF_InvOutStatus || '').toUpperCase()
  const isPending = statusUpper === 'PENDING'
  const stepIdx = statusUpper === 'APPROVE' ? 3 : (qrs.length > 0 ? 2 : 1)

  return (
    <div>
      {/* Breadcrumb & Back Navigation */}
      <div className="inv-page-crumb no-print">
        <div className="inv-crumb-trail">
          <Link to="/">MiniStamp</Link>
          <span>/</span>
          <span>Quy trình tem chống giả</span>
          <span>/</span>
          <Link to="/inventory-out">Phiếu xuất kho &amp; Xuất chéo ĐL</Link>
          <span>/</span>
          <strong className="mono">{m.iF_InvOutNo}</strong>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-out')}>
            ← Quay lại danh sách
          </button>
          <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-out/new')}>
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
              <h1 className="inv-hero-title mono">Phiếu xuất kho {m.iF_InvOutNo}</h1>
              <StatusBadge value={m.iF_InvOutStatus} />
              <span className="badge info">
                <Icon name="qr" size={13} /> {fmtNum(qrs.length)} mã QR đã gán
              </span>
              {covers.length > 0 && (
                <span className="badge primary">{covers.length} dòng xuất chéo</span>
              )}
            </div>
            <div className="inv-hero-meta">
              <span><b>Kho xuất:</b> <span className="mono">{m.invCodeOut}</span> {m.mii_InvName ? `· ${m.mii_InvName}` : ''}</span>
              <span><b>Đại lý / KH:</b> {m.customerCode || '—'} {m.mct_CustomerName ? `· ${m.mct_CustomerName}` : ''}</span>
              <span><b>Khu vực:</b> <span className="mono">{m.areaCode || m.shippingAreaCode || '—'}</span></span>
              <span><b>Ngày lập:</b> {fmtDateTime(m.createDTimeUTC)}</span>
            </div>
          </div>

          <div className="inv-action-bar no-print">
            {isPending && (
              <>
                <button
                  type="button"
                  className="btn success sm"
                  disabled={busy}
                  onClick={() => runAction(() => api.inventoryOutApprove(id, 'Phê duyệt xuất kho chính thức'), `Đã duyệt phiếu xuất ${m.iF_InvOutNo}!`)}
                >
                  ✓ Duyệt phiếu
                </button>
                <button
                  type="button"
                  className="btn ghost sm"
                  disabled={busy}
                  onClick={() => { setTab('overview'); setEditing(v => !v) }}
                >
                  {editing ? 'Đóng sửa' : 'Sửa phiếu'}
                </button>
                <button
                  type="button"
                  className="btn warning sm"
                  disabled={busy}
                  onClick={() => runAction(() => api.inventoryOutCancel(id, 'Hủy phiếu xuất kho'), `Đã hủy phiếu xuất ${m.iF_InvOutNo}!`)}
                >
                  Hủy phiếu
                </button>
              </>
            )}
            <button
              type="button"
              className="btn ghost sm"
              disabled={busy}
              onClick={() => api.inventoryOutPdfPreview(id, m.iF_InvOutNo).catch(e => flash(false, e.message))}
            >
              <Icon name="printer" size={14} /> In phiếu A4
            </button>
            <button
              type="button"
              className="btn ghost sm"
              disabled={busy}
              onClick={() => api.inventoryOutExcelDownload(id, m.iF_InvOutNo).catch(e => flash(false, e.message))}
            >
              <Icon name="order" size={14} /> Xuất Excel (.xlsx)
            </button>
          </div>
        </div>
        <div style={{ marginTop: 12 }}>
          <WorkflowStepper steps={['Tạo phiếu xuất', 'Gán tem QR / Lô', 'Duyệt xuất kho', 'Hoàn tất phân phối']} currentIdx={stepIdx} />
        </div>
      </div>

      {/* 4 KPI Summary Cards */}
      <div className="kpi-grid">
        <div className="kpi" onClick={() => setTab('overview')}>
          <div className="kpi-top">
            <span className="kpi-label">Tổng SL hàng hóa xuất</span>
            <span className="kpi-icon"><Icon name="car" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(totalQty)}</div>
          <div className="kpi-sub">
            <span>{details.length} dòng sản phẩm xuất kho</span>
            <span className="delta-up">Đa dòng</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('qrs')}>
          <div className="kpi-top">
            <span className="kpi-label">Mã QR &amp; Thùng đã gán</span>
            <span className="kpi-icon"><Icon name="qr" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(qrs.length)}</div>
          <div className="kpi-sub">
            <span>Bấm để quét, gán &amp; phóng to QR</span>
            <span className="delta-up">QR 360px</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('overview')}>
          <div className="kpi-top">
            <span className="kpi-label">Tổng giá trị sau chiết khấu</span>
            <span className="kpi-icon"><Icon name="finance" size={17} /></span>
          </div>
          <div className="kpi-val" style={{ fontSize: 20 }}>{fmtMoney(totalAmount)}</div>
          <div className="kpi-sub">
            <span>Giảm giá: {fmtMoney(m.totalValOutDesc ?? 0)}</span>
            <span className="pill">VNĐ</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('lots')}>
          <div className="kpi-top">
            <span className="kpi-label">Lô SX · Serial · Xuất chéo</span>
            <span className="kpi-icon"><Icon name="layers" size={17} /></span>
          </div>
          <div className="kpi-val" style={{ fontSize: 20 }}>
            {lots.length} lô · {serials.length} SN
          </div>
          <div className="kpi-sub">
            <span>{covers.length} xuất chéo · {attachFiles.length} đính kèm</span>
            <span className="delta-up">{auditLogs.length} mốc LS</span>
          </div>
        </div>
      </div>

      {/* 4 Structured Full-Width Tabs */}
      <div className="inv-tabs-bar no-print" role="tablist" aria-label="Phân khu chi tiết phiếu xuất kho">
        <button type="button" role="tab" aria-selected={tab === 'overview'} className={`inv-tab-btn ${tab === 'overview' ? 'active' : ''}`} onClick={() => setTab('overview')}>
          <Icon name="layers" size={15} />
          <span>1. Thông tin &amp; Dòng hàng hóa</span>
          <span className="inv-tab-count">{details.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'qrs'} className={`inv-tab-btn ${tab === 'qrs' ? 'active' : ''}`} onClick={() => setTab('qrs')}>
          <Icon name="qr" size={15} />
          <span>2. Quét / Gán mã QR &amp; Serial</span>
          <span className="inv-tab-count">{qrs.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'lots'} className={`inv-tab-btn ${tab === 'lots' ? 'active' : ''}`} onClick={() => setTab('lots')}>
          <Icon name="warehouse" size={15} />
          <span>3. Lô SX, Thùng/Vỏ &amp; Đính kèm</span>
          <span className="inv-tab-count">{lots.length + serials.length + covers.length + attachFiles.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'cross'} className={`inv-tab-btn ${tab === 'cross' ? 'active' : ''}`} onClick={() => setTab('cross')}>
          <Icon name="shield" size={15} />
          <span>4. Xuất chéo &amp; Lịch sử duyệt</span>
          <span className="inv-tab-count">{covers.length + auditLogs.length}</span>
        </button>
      </div>

      {/* TAB 1: Header Info + Multi-Line Product Table */}
      {tab === 'overview' && (
        <>
          <div className="card">
            <div className="card-header">
              <div>
                <h2 className="card-title">Thông tin chung chứng từ xuất kho</h2>
                <div className="muted">Dữ liệu đầy đủ phiếu xuất kho, kho thực tế, đại lý nhận hàng, địa bàn giao và phê duyệt</div>
              </div>
              {isPending && (
                <div className="row no-print">
                  <button
                    type="button"
                    className="btn danger xs"
                    disabled={busy}
                    onClick={() => runAction(async () => {
                      await api.inventoryOutDelete(id)
                      nav('/inventory-out', { replace: true })
                    })}
                  >
                    Xóa phiếu nháp
                  </button>
                </div>
              )}
            </div>

            {editing && isPending ? (
              <div>
                <div className="form-grid" style={{ marginBottom: 14 }}>
                  <PickerField label="Kho xuất" type="inventory" value={editHeader.invCodeOut} onChange={v => setEditHeader(p => ({ ...p, invCodeOut: v }))} />
                  <PickerField label="Đại lý / KH" type="customer" value={editHeader.customerCode} onChange={v => setEditHeader(p => ({ ...p, customerCode: v }))} />
                  <PickerField label="Khu vực giao" type="area" value={editHeader.areaCode} onChange={v => setEditHeader(p => ({ ...p, areaCode: v }))} />
                  <div>
                    <label>Số tham chiếu / SO</label>
                    <input value={editHeader.refNo} onChange={e => setEditHeader(p => ({ ...p, refNo: e.target.value }))} />
                  </div>
                  <div style={{ gridColumn: '1 / -1' }}>
                    <label>Ghi chú chứng từ</label>
                    <input value={editHeader.remark} onChange={e => setEditHeader(p => ({ ...p, remark: e.target.value }))} />
                  </div>
                </div>
                <div className="row" style={{ justifyContent: 'flex-end', marginBottom: 12 }}>
                  <button type="button" className="btn gray sm" onClick={() => setEditing(false)}>Hủy sửa</button>
                  <button type="button" className="btn sm" disabled={busy} onClick={handleSaveEdit}>
                    {busy ? 'Đang lưu...' : 'Lưu thay đổi phiếu & dòng hàng'}
                  </button>
                </div>
              </div>
            ) : (
              <div className="dl" style={{ marginBottom: 0 }}>
                <div className="dl-item"><span className="k">Số phiếu xuất</span><span className="v mono">{m.iF_InvOutNo}</span></div>
                <div className="dl-item"><span className="k">Kho xuất</span><span className="v"><span className="mono">{m.invCodeOut}</span> {m.mii_InvName ? `· ${m.mii_InvName}` : ''}</span></div>
                <div className="dl-item"><span className="k">Loại xuất kho</span><span className="v">{m.miot_InvOutTypeName || m.invOutType || '—'}</span></div>
                <div className="dl-item"><span className="k">Đại lý / Khách hàng</span><span className="v">{m.customerCode || '—'} {m.mct_CustomerName ? `· ${m.mct_CustomerName}` : ''}</span></div>
                <div className="dl-item"><span className="k">Khu vực / Địa bàn giao</span><span className="v mono">{m.areaCode || m.shippingAreaCode || '—'}</span></div>
                <div className="dl-item"><span className="k">Đơn hàng / Số tham chiếu</span><span className="v mono">{m.orderNo || m.refNo || '—'}</span></div>
                <div className="dl-item"><span className="k">Phiếu xuất gốc / Trạng thái HS</span><span className="v mono">{m.iF_InvOutNo_Root || '—'} · {m.profileStatus || 'OPEN'}</span></div>
                <div className="dl-item"><span className="k">Người lập / Ngày lập</span><span className="v">{m.createBy || '—'} · {fmtDateTime(m.createDTimeUTC)}</span></div>
                <div className="dl-item"><span className="k">Người phê duyệt</span><span className="v">{m.apprBy || (isPending ? 'Đang chờ duyệt' : '—')}</span></div>
                <div className="dl-item"><span className="k">Thời điểm phê duyệt</span><span className="v">{fmtDateTime(m.apprDTimeUTC)}</span></div>
                <div className="dl-item"><span className="k">Tổng trước CK / Chiết khấu</span><span className="v mono">{fmtMoney(m.totalValOut)} / {fmtMoney(m.totalValOutDesc)}</span></div>
                <div className="dl-item"><span className="k">Tổng thành tiền sau CK</span><span className="v mono"><b>{fmtMoney(totalAmount)}</b></span></div>
                <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Ghi chú chứng từ</span><span className="v">{m.remark || '—'}</span></div>
              </div>
            )}
          </div>

          <div className="card">
            <div className="card-header">
              <div>
                <h2 className="card-title">Danh sách Dòng hàng hóa xuất kho ({editing ? editLines.length : details.length} dòng)</h2>
                <div className="muted">Hiển thị đầy đủ SKU, SL, đơn giá, giảm giá, thành tiền, số lô SX, HSD và số mã QR đã gán</div>
              </div>
              {editing && isPending ? (
                <div className="row no-print">
                  <button type="button" className="btn ghost sm" onClick={() => setLinePicker({ multi: true })}>+ Chọn nhiều SP</button>
                  <button type="button" className="btn sm" onClick={() => setEditLines(prev => [...prev, emptyOutLine()])}>+ Thêm dòng</button>
                </div>
              ) : (
                <button type="button" className="btn ghost sm no-print" onClick={() => setTab('qrs')}>
                  <Icon name="qr" size={14} /> Quét &amp; gán mã QR ({qrs.length})
                </button>
              )}
            </div>

            {editing && isPending ? (
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th className="center">#</th>
                      <th style={{ minWidth: 160 }}>Mã SP *</th>
                      <th style={{ minWidth: 165 }}>Tên SP</th>
                      <th style={{ width: 74 }}>ĐVT</th>
                      <th style={{ width: 80 }}>SL *</th>
                      <th style={{ width: 112 }}>Đơn giá</th>
                      <th style={{ width: 100 }}>Giảm giá</th>
                      <th style={{ width: 120 }}>Số lô SX</th>
                      <th style={{ width: 132 }}>HSD</th>
                      <th className="right">Thành tiền</th>
                      <th style={{ width: 40 }}></th>
                    </tr>
                  </thead>
                  <tbody>
                    {editLines.map((l, idx) => {
                      const amt = (Number(l.qty) || 0) * Math.max(0, (Number(l.upOut) || 0) - (Number(l.upOutDesc) || 0))
                      const upd = (patch) => setEditLines(prev => prev.map((x, i) => (i === idx ? { ...x, ...patch } : x)))
                      return (
                        <tr key={idx}>
                          <td className="center">{idx + 1}</td>
                          <td>
                            <div className="picker-box">
                              <input className="mono" value={l.productCode} onChange={e => upd({ productCode: e.target.value })} />
                              <button type="button" className="btn ghost xs" onClick={() => setLinePicker({ rowIdx: idx })}>…</button>
                            </div>
                          </td>
                          <td><input value={l.productName} onChange={e => upd({ productName: e.target.value })} /></td>
                          <td><input value={l.unitCode} onChange={e => upd({ unitCode: e.target.value })} /></td>
                          <td><input type="number" min="1" value={l.qty} onChange={e => upd({ qty: e.target.value })} /></td>
                          <td><input type="number" min="0" value={l.upOut} onChange={e => upd({ upOut: e.target.value })} /></td>
                          <td><input type="number" min="0" value={l.upOutDesc} onChange={e => upd({ upOutDesc: e.target.value })} /></td>
                          <td><input className="mono" value={l.productLotNo} onChange={e => upd({ productLotNo: e.target.value })} /></td>
                          <td><input type="date" value={l.expiredDate} onChange={e => upd({ expiredDate: e.target.value })} /></td>
                          <td className="right mono"><b>{fmtMoney(amt)}</b></td>
                          <td>
                            <button type="button" className="btn danger xs" disabled={editLines.length <= 1} onClick={() => setEditLines(prev => prev.filter((_, i) => i !== idx))}>×</button>
                          </td>
                        </tr>
                      )
                    })}
                  </tbody>
                </table>
              </div>
            ) : (
              <div className="table-wrap">
                <table className="inv-compact-table">
                  <thead>
                    <tr>
                      <th className="center" style={{ width: 34 }}>#</th>
                      <th>Sản phẩm (SKU &amp; Tên)</th>
                      <th>Kho TT</th>
                      <th>Số lô / HSD</th>
                      <th className="right">SL</th>
                      <th className="right">Đơn giá</th>
                      <th className="right">Giảm giá</th>
                      <th className="right">Thành tiền</th>
                      <th className="center">QR đã gán</th>
                      <th>Trạng thái</th>
                    </tr>
                  </thead>
                  <tbody>
                    {details.length === 0 && (
                      <tr><td colSpan={10} className="center muted" style={{ padding: 24 }}>Phiếu xuất chưa có dòng hàng hóa.</td></tr>
                    )}
                    {details.map((d, idx) => {
                      const assignedCnt = qrs.filter(q => q.productCode === d.productCode).length
                      return (
                        <tr key={d.id}>
                          <td className="center">{idx + 1}</td>
                          <td>
                            <div style={{ fontWeight: 700 }}>{d.mp_ProductName || d.productCode}</div>
                            <div className="muted mono" style={{ fontSize: 11.5 }}>
                              <span style={{ color: 'var(--brand)', fontWeight: 700 }}>{d.productCode}</span>
                              {d.serialNo ? ` · SN: ${d.serialNo}` : ''}
                            </div>
                          </td>
                          <td className="mono">{d.invCodeOutActual || m.invCodeOut || '—'}</td>
                          <td className="mono" style={{ fontSize: 12 }}>
                            <div>{d.productLotNo || '—'}</div>
                            {d.expiredDate && <div className="muted">HSD: {fmtDate(d.expiredDate)}</div>}
                          </td>
                          <td className="right mono"><b>{fmtNum(d.qty)}</b> <span className="muted" style={{ fontSize: 11 }}>{d.unitCode}</span></td>
                          <td className="right mono">{fmtMoney(d.upOut)}</td>
                          <td className="right mono">{fmtMoney(d.upOutDesc)}</td>
                          <td className="right mono"><b>{fmtMoney(d.valOutAfterDesc ?? d.valOut)}</b></td>
                          <td className="center">
                            <button
                              type="button"
                              className="btn ghost xs"
                              onClick={() => { setQrFilterSku(d.productCode); setTargetProductCode(d.productCode); setQrPage(1); setTab('qrs') }}
                            >
                              <Icon name="qr" size={12} /> {assignedCnt} QR
                            </button>
                          </td>
                          <td><StatusBadge value={d.iF_InvOutStatusDtl || m.iF_InvOutStatus} /></td>
                        </tr>
                      )
                    })}
                  </tbody>
                </table>
              </div>
            )}

            <div className="inv-totals-strip">
              <span>Tổng SL xuất: <strong>{fmtNum(totalQty)}</strong></span>
              <span>Mã QR đã gán: <strong>{fmtNum(qrs.length)} mã</strong></span>
              <span>Chiết khấu: <strong>{fmtMoney(m.totalValOutDesc ?? 0)}</strong></span>
              <span>Tổng thành tiền: <strong style={{ color: 'var(--brand)' }}>{fmtMoney(totalAmount)}</strong></span>
            </div>
          </div>
        </>
      )}

      {/* TAB 2: Scan / Assign QR & Box */}
      {tab === 'qrs' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Quét &amp; Gán mã QR / Thùng xuất kho ({fmtNum(filteredQrs.length)} / {fmtNum(qrs.length)} mã)</h2>
              <div className="muted">Bấm vào bất kỳ hình mã QR hoặc mã QR ID nào để phóng to 360×360px chuẩn quét camera</div>
            </div>
          </div>

          {isPending && details.length > 0 && (
            <div className="filter-bar" style={{ background: '#f0fdf4', borderColor: 'var(--brand-border)' }}>
              <div className="f-item" style={{ minWidth: 210 }}>
                <label>Sản phẩm gán QR</label>
                <select value={targetProductCode} onChange={e => setTargetProductCode(e.target.value)}>
                  {details.map(d => (
                    <option key={d.id} value={d.productCode}>
                      {d.productCode} {d.mp_ProductName ? `— ${d.mp_ProductName}` : ''} (SL {d.qty})
                    </option>
                  ))}
                </select>
              </div>
              <div className="f-item" style={{ width: 115 }}>
                <label>Loại QR</label>
                <select value={qrType} onChange={e => setQrType(e.target.value)}>
                  <option value="TEM">TEM lẻ</option>
                  <option value="BOX">BOX hộp</option>
                  <option value="CARTON">CARTON thùng</option>
                </select>
              </div>
              <div className="f-item" style={{ width: 155 }}>
                <label>Mã thùng (tùy chọn)</label>
                <input className="mono" placeholder="BOX-01..." value={boxNo} onChange={e => setBoxNo(e.target.value)} />
              </div>
              <div className="f-item" style={{ flex: 2, minWidth: 230 }}>
                <label>Quét / Nhập mã QR (phân cách dấu phẩy hoặc khoảng trắng)</label>
                <input
                  className="mono"
                  placeholder="QR-2026-001, QR-2026-002..."
                  value={newQr}
                  onChange={e => setNewQr(e.target.value)}
                  onKeyDown={e => { if (e.key === 'Enter') { e.preventDefault(); handleAddQr() } }}
                />
              </div>
              <button type="button" className="btn sm" disabled={busy} onClick={handleAddQr}>
                + Gán QR vào phiếu
              </button>
            </div>
          )}

          <div className="filter-bar">
            <div className="f-item" style={{ flex: 2, minWidth: 220 }}>
              <label>Tìm mã QR / Sản phẩm / Mã thùng</label>
              <input value={qrSearch} onChange={e => { setQrSearch(e.target.value); setQrPage(1) }} placeholder="Nhập mã QR, mã SP, mã thùng..." />
            </div>
            <div className="f-item" style={{ minWidth: 200 }}>
              <label>Lọc theo SKU</label>
              <select value={qrFilterSku} onChange={e => { setQrFilterSku(e.target.value); setQrPage(1) }}>
                <option value="">Tất cả sản phẩm ({qrs.length})</option>
                {details.map(d => (
                  <option key={d.id} value={d.productCode}>{d.productCode} · {d.mp_ProductName || ''}</option>
                ))}
              </select>
            </div>
            <button type="button" className="btn gray sm" onClick={() => { setQrSearch(''); setQrFilterSku(''); setQrPage(1) }}>Xóa lọc</button>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th className="center" style={{ width: 64 }}>QR</th>
                  <th>Mã QR</th>
                  <th>Sản phẩm (SKU)</th>
                  <th>Loại QR</th>
                  <th>Mã thùng / Hộp</th>
                  <th>Cập nhật</th>
                  <th style={{ minWidth: 165 }}>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {filteredQrs.length === 0 && (
                  <tr>
                    <td colSpan={7} className="center muted" style={{ padding: 26 }}>
                      Chưa có mã QR nào được gán cho phiếu xuất này.
                    </td>
                  </tr>
                )}
                {filteredQrs.slice((qrPage - 1) * qrPageSize, qrPage * qrPageSize).map(q => {
                  const code = q.qrCode || q.qRCode || ''
                  const openZoom = () => setZoomQr({
                    qrCode: code,
                    label: code,
                    codeKind: q.qrType || q.qRType || 'QR',
                    product: `${q.productCode || ''} ${q.mp_ProductName ? `· ${q.mp_ProductName}` : ''}`.trim(),
                    batchCode: m.iF_InvOutNo,
                    statusText: m.iF_InvOutStatus === 'APPROVE' ? 'Đã xuất kho ĐL' : 'Đã gán phiếu xuất',
                    statusTone: m.iF_InvOutStatus === 'APPROVE' ? 'success' : 'info',
                  })
                  return (
                    <tr key={q.id}>
                      <td className="center">
                        <button type="button" className="qr-zoom-trigger" title="Bấm để phóng to mã QR 360×360px" onClick={openZoom}>
                          <img className="qr-thumb" src={api.stampQrSvgUrl(code, 3)} alt={`QR ${code}`} loading="lazy" />
                        </button>
                      </td>
                      <td className="mono">
                        <button type="button" className="qr-box-link-btn mono" onClick={openZoom}>
                          <b>{code}</b>
                        </button>
                      </td>
                      <td>
                        <div className="mono" style={{ color: 'var(--brand)', fontWeight: 700, fontSize: 12 }}>{q.productCode}</div>
                        <div>{q.mp_ProductName || '—'}</div>
                      </td>
                      <td><span className="pill">{q.qrType || q.qRType || 'TEM'}</span></td>
                      <td className="mono">{q.boxNo || q.canNo || '—'}</td>
                      <td style={{ fontSize: 12 }}>{fmtDateTime(q.logLUDTimeUTC)} · {q.logLUBy || '—'}</td>
                      <td>
                        <div className="row" style={{ gap: 6 }}>
                          <button type="button" className="btn ghost xs" onClick={openZoom}>Phóng to</button>
                          {isPending && (
                            <button
                              type="button"
                              className="btn danger xs"
                              disabled={busy}
                              onClick={() => runAction(() => api.invOutQrDelete(q.id), `Đã gỡ mã QR ${code}!`)}
                            >
                              Gỡ
                            </button>
                          )}
                        </div>
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
          <Pager page={qrPage} pageSize={qrPageSize} total={filteredQrs.length} onPage={setQrPage} onPageSize={sz => { setQrPageSize(sz); setQrPage(1) }} />
        </div>
      )}

      {/* TAB 3: InstLot, InstSerial, Cover & AttachFile */}
      {tab === 'lots' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          {/* 3A: InstLot */}
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">1. Phân bổ Lô sản xuất (InstLot · {lots.length})</h2>
                <div className="muted">Quản lý chi tiết lô sản xuất, NSX và HSD xuất kho theo từng SKU</div>
              </div>
            </div>
            {isPending && (
              <form className="filter-bar" onSubmit={handleAddLot}>
                <div className="f-item" style={{ minWidth: 165 }}>
                  <label>Sản phẩm</label>
                  <select value={newLot.productCode} onChange={e => setNewLot(p => ({ ...p, productCode: e.target.value }))}>
                    <option value="">— Chọn SP —</option>
                    {details.map(d => <option key={d.id} value={d.productCode}>{d.productCode}</option>)}
                  </select>
                </div>
                <div className="f-item">
                  <label>Số lô SX *</label>
                  <input className="mono" value={newLot.productLotNo} onChange={e => setNewLot(p => ({ ...p, productLotNo: e.target.value }))} />
                </div>
                <div className="f-item" style={{ width: 90 }}>
                  <label>SL</label>
                  <input type="number" min="1" value={newLot.qty} onChange={e => setNewLot(p => ({ ...p, qty: e.target.value }))} />
                </div>
                <div className="f-item" style={{ width: 140 }}>
                  <label>NSX</label>
                  <input type="date" value={newLot.productionDate} onChange={e => setNewLot(p => ({ ...p, productionDate: e.target.value }))} />
                </div>
                <div className="f-item" style={{ width: 140 }}>
                  <label>HSD</label>
                  <input type="date" value={newLot.expiredDate} onChange={e => setNewLot(p => ({ ...p, expiredDate: e.target.value }))} />
                </div>
                <button type="submit" className="btn sm" disabled={busy}>+ Thêm Lô SX</button>
              </form>
            )}
            <div className="table-wrap">
              <table>
                <thead><tr><th>Mã SP</th><th>Kho xuất</th><th>Số lô SX</th><th className="right">SL xuất</th><th>NSX</th><th>HSD</th><th>Trạng thái</th>{isPending && <th>Thao tác</th>}</tr></thead>
                <tbody>
                  {lots.length === 0 && <tr><td colSpan={isPending ? 8 : 7} className="center muted" style={{ padding: 16 }}>Chưa có bản ghi InstLot cho phiếu xuất này.</td></tr>}
                  {lots.map(l => (
                    <tr key={l.id}>
                      <td className="mono"><b>{l.productCode}</b></td>
                      <td className="mono">{l.invCodeOutActual || m.invCodeOut}</td>
                      <td className="mono">{l.productLotNo}</td>
                      <td className="right mono"><b>{fmtNum(l.qty)}</b></td>
                      <td>{fmtDate(l.productionDate)}</td>
                      <td>{fmtDate(l.expiredDate)}</td>
                      <td><StatusBadge value={l.iF_InvOutILStatus || m.iF_InvOutStatus} /></td>
                      {isPending && (
                        <td>
                          <button type="button" className="btn danger xs" disabled={busy} onClick={() => runAction(() => api.invOutLotDelete(l.id), 'Đã xóa dòng Lô SX!')}>Xóa</button>
                        </td>
                      )}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          {/* 3B: InstSerial */}
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">2. Danh sách Serial thiết bị / đơn vị (InstSerial · {serials.length})</h2>
                <div className="muted">Số serial định danh từng sản phẩm gắn trên phiếu xuất kho</div>
              </div>
            </div>
            <div className="table-wrap">
              <table>
                <thead><tr><th>Mã SP</th><th>SerialNo</th><th>Số lô SX</th><th>Kho thực tế</th><th>Trạng thái</th><th>Cập nhật</th></tr></thead>
                <tbody>
                  {serials.length === 0 && <tr><td colSpan={6} className="center muted" style={{ padding: 16 }}>Chưa có bản ghi InstSerial cho phiếu xuất này.</td></tr>}
                  {serials.map(s => (
                    <tr key={s.id}>
                      <td className="mono"><b>{s.productCode}</b></td>
                      <td className="mono">{s.serialNo}</td>
                      <td className="mono">{s.productLotNo || '—'}</td>
                      <td className="mono">{s.invCodeOutActual || m.invCodeOut}</td>
                      <td><StatusBadge value={s.iF_InvOutISStatus || m.iF_InvOutStatus} /></td>
                      <td>{fmtDateTime(s.logLUDTimeUTC)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          {/* 3C: Cover (Thùng/Vỏ & Đóng gói) */}
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">3. Dòng Vỏ / Thùng &amp; Phân bổ Kho (Cover · {covers.length})</h2>
                <div className="muted">Tổng hợp dòng hàng gốc, quy đổi vỏ/thùng và kho xuất thực tế</div>
              </div>
            </div>
            <div className="table-wrap">
              <table>
                <thead><tr><th>Mã hàng gốc</th><th>Tên hàng</th><th>Kho xuất TT</th><th className="right">SL đặt</th><th className="right">SL xuất</th><th className="right">Thành tiền sau CK</th><th>Trạng thái</th></tr></thead>
                <tbody>
                  {covers.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 16 }}>Chưa có dữ liệu Cover cho phiếu xuất này.</td></tr>}
                  {covers.map(c => (
                    <tr key={c.id}>
                      <td className="mono"><b>{c.productCodeRoot}</b></td>
                      <td>{c.mp_root_ProductName || '—'}</td>
                      <td className="mono">{c.invCodeOutActual || c.listInvCodeOutActual || '—'}</td>
                      <td className="right mono">{fmtNum(c.qty)}</td>
                      <td className="right mono"><b>{fmtNum(c.qtyOut ?? c.qty)}</b></td>
                      <td className="right mono">{fmtMoney(c.valOutAfterDesc)}</td>
                      <td><StatusBadge value={c.iF_InvOutStatusDtl} /></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          {/* 3D: AttachFile */}
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">4. Hồ sơ &amp; Tệp đính kèm (AttachFile · {attachFiles.length})</h2>
                <div className="muted">Biên bản bàn giao, phiếu xuất kho ký nhận, ảnh niêm phong thùng hàng</div>
              </div>
            </div>
            <form className="filter-bar" onSubmit={handleAddAttach}>
              <div className="f-item">
                <label>Tên tệp *</label>
                <input placeholder="BienBanBanGiao.pdf" value={newFile.attachFileName} onChange={e => setNewFile(p => ({ ...p, attachFileName: e.target.value }))} />
              </div>
              <div className="f-item" style={{ flex: 1.5 }}>
                <label>Đường dẫn / URL tệp</label>
                <input placeholder="/files/bien-ban-ban-giao.pdf" value={newFile.attachFilePath} onChange={e => setNewFile(p => ({ ...p, attachFilePath: e.target.value }))} />
              </div>
              <div className="f-item" style={{ flex: 1.5 }}>
                <label>Mô tả tài liệu</label>
                <input placeholder="Biên bản giao nhận đại lý..." value={newFile.attachFileDesc} onChange={e => setNewFile(p => ({ ...p, attachFileDesc: e.target.value }))} />
              </div>
              <button type="submit" className="btn sm" disabled={busy}>+ Thêm tệp đính kèm</button>
            </form>
            <div className="table-wrap">
              <table>
                <thead><tr><th>#</th><th>Tên tệp</th><th>Đường dẫn</th><th>Mô tả</th><th>Cập nhật</th><th>Thao tác</th></tr></thead>
                <tbody>
                  {attachFiles.length === 0 && <tr><td colSpan={6} className="center muted" style={{ padding: 16 }}>Chưa có tệp đính kèm.</td></tr>}
                  {attachFiles.map((f, idx) => (
                    <tr key={f.id}>
                      <td>{f.idx || idx + 1}</td>
                      <td><b>{f.attachFileName}</b></td>
                      <td className="mono" style={{ fontSize: 12 }}>{f.attachFilePath || '—'}</td>
                      <td>{f.attachFileDesc || '—'}</td>
                      <td>{fmtDateTime(f.logLUDTimeUTC)}</td>
                      <td>
                        <button type="button" className="btn danger xs" disabled={busy} onClick={() => runAction(() => api.invOutAttachFileDelete(f.id), 'Đã xóa tệp đính kèm!')}>Xóa</button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      )}

      {/* TAB 4: ExportCross & Approval History */}
      {tab === 'cross' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Phân bổ Xuất chéo đa kho ({covers.length} dòng)</h2>
                <div className="muted">Điều phối xuất hàng từ nhiều kho chi nhánh khác nhau cho cùng 1 phiếu xuất đại lý</div>
              </div>
            </div>
            {isPending && (
              <form className="filter-bar" onSubmit={handleAddCross}>
                <div className="f-item" style={{ minWidth: 165 }}>
                  <label>Mã hàng gốc *</label>
                  <select value={newCross.productCodeRoot} onChange={e => setNewCross(p => ({ ...p, productCodeRoot: e.target.value }))}>
                    <option value="">— Chọn SP —</option>
                    {details.map(d => <option key={d.id} value={d.productCode}>{d.productCode}</option>)}
                  </select>
                </div>
                <div className="f-item" style={{ minWidth: 160 }}>
                  <PickerField label="Kho xuất thực tế" type="inventory" value={newCross.invCodeOutActual} onChange={v => setNewCross(p => ({ ...p, invCodeOutActual: v }))} />
                </div>
                <div className="f-item" style={{ width: 85 }}>
                  <label>SL đặt</label>
                  <input type="number" min="1" value={newCross.qty} onChange={e => setNewCross(p => ({ ...p, qty: e.target.value }))} />
                </div>
                <div className="f-item" style={{ width: 85 }}>
                  <label>SL xuất</label>
                  <input type="number" min="1" value={newCross.qtyOut} onChange={e => setNewCross(p => ({ ...p, qtyOut: e.target.value }))} />
                </div>
                <div className="f-item" style={{ width: 120 }}>
                  <label>Đơn giá</label>
                  <input type="number" min="0" value={newCross.upOut} onChange={e => setNewCross(p => ({ ...p, upOut: e.target.value }))} />
                </div>
                <button type="submit" className="btn sm" disabled={busy}>+ Thêm xuất chéo</button>
              </form>
            )}
            <div className="table-wrap">
              <table>
                <thead><tr><th>Mã hàng gốc</th><th>Tên hàng</th><th>Kho xuất TT</th><th className="right">SL đặt</th><th className="right">SL xuất</th><th className="right">Còn lại</th><th className="right">Thành tiền sau CK</th><th>Trạng thái</th></tr></thead>
                <tbody>
                  {covers.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Chưa có phân bổ xuất chéo đa kho trên phiếu này.</td></tr>}
                  {covers.map(c => (
                    <tr key={c.id}>
                      <td className="mono"><b>{c.productCodeRoot}</b></td>
                      <td>{c.mp_root_ProductName || '—'}</td>
                      <td className="mono">{c.invCodeOutActual || c.listInvCodeOutActual || '—'}</td>
                      <td className="right mono">{fmtNum(c.qty)}</td>
                      <td className="right mono"><b>{fmtNum(c.qtyOut ?? c.qty)}</b></td>
                      <td className="right mono">{fmtNum(c.qtyRemain ?? 0)}</td>
                      <td className="right mono">{fmtMoney(c.valOutAfterDesc)}</td>
                      <td><StatusBadge value={c.iF_InvOutStatusDtl} /></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Lịch sử phê duyệt &amp; Nhật ký thao tác ({auditLogs.length} sự kiện)</h2>
                <div className="muted">Dấu vết kiểm toán khởi tạo, gán mã QR, xuất chéo và phê duyệt/hủy phiếu xuất kho</div>
              </div>
              <div className="row">
                {m?.iF_InvOutNo && (
                  <Link className="btn ghost sm" to={`/audit-trail?entityType=InvFInventoryOut&entityId=${encodeURIComponent(m.iF_InvOutNo)}`}>
                    Mở Audit Inspector
                  </Link>
                )}
                <button type="button" className="btn ghost sm" onClick={openFieldDiff} disabled={!m}>
                  So sánh Field Diff
                </button>
              </div>
            </div>
            {auditLogs.length === 0 ? (
              <p className="muted">Chưa có nhật ký thao tác.</p>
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
        </div>
      )}

      <VinaAuditDiffDrawer
        open={diffOpen}
        onClose={() => setDiffOpen(false)}
        title={`Lịch sử thay đổi cấp trường · ${m?.iF_InvOutNo || `#${id}`}`}
        subtitle={`${(serverDiffEntries.length > 0 ? serverDiffEntries : auditLogs).length} sự kiện · ${details.length} dòng hàng hóa`}
        entries={serverDiffEntries.length > 0 ? serverDiffEntries : auditLogs.map((ev, idx) => ({
          id: `${ev.action}_${idx}`,
          actionLabel: ev.title || ev.action,
          actor: ev.actor,
          timestamp: ev.timestamp,
          note: ev.detail,
          before: idx === 0 ? {} : {
            iF_InvOutNo: m?.iF_InvOutNo,
            invCodeOut: m?.invCodeOut,
            customerCode: m?.customerCode || '',
            status: idx > 1 ? 'PENDING' : 'DRAFT',
            lineCount: details.length,
            remark: idx > 1 ? auditLogs[idx - 1]?.detail || '' : '',
          },
          after: {
            iF_InvOutNo: m?.iF_InvOutNo,
            invCodeOut: m?.invCodeOut,
            customerCode: m?.customerCode || '',
            status: m?.iF_InvOutStatus,
            lineCount: details.length,
            remark: m?.remark || ev.detail || '',
          },
        }))}
        fieldLabels={{
          iF_InvOutNo: 'Số phiếu xuất',
          invCodeOut: 'Mã kho xuất',
          customerCode: 'Mã khách hàng / Đại lý',
          status: 'Trạng thái phiếu',
          lineCount: 'Số dòng SKU',
          iF_InvOutStatus: 'Trạng thái phiếu xuất',
          totalValOut: 'Tổng tiền xuất',
          totalValOutAfterDesc: 'Thành tiền sau CK',
          remark: 'Ghi chú / Nội dung thay đổi',
        }}
      />

      {linePicker && (
        <PopupPickerModal
          type="stockProduct"
          multi={Boolean(linePicker.multi)}
          onClose={() => setLinePicker(null)}
          onSelect={(sel) => {
            if (linePicker.multi) {
              const picked = sel.map(r => ({
                ...emptyOutLine(),
                productCode: getPropCI(r, 'productCode') || getPropCI(r, 'code') || '',
                productName: getPropCI(r, 'productName') || getPropCI(r, 'name') || '',
                unitCode: getPropCI(r, 'unitCode') || 'CAI',
                upOut: Number(getPropCI(r, 'upSell') ?? 200000),
              }))
              setEditLines(prev => [...prev.filter(x => x.productCode.trim() !== ''), ...picked])
            } else {
              setEditLines(prev => prev.map((x, i) => (i === linePicker.rowIdx ? {
                ...x,
                productCode: getPropCI(sel, 'productCode') || getPropCI(sel, 'code') || '',
                productName: getPropCI(sel, 'productName') || getPropCI(sel, 'name') || '',
                unitCode: getPropCI(sel, 'unitCode') || 'CAI',
                upOut: Number(getPropCI(sel, 'upSell') ?? 200000),
              } : x)))
            }
          }}
        />
      )}

      <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
    </div>
  )
}
