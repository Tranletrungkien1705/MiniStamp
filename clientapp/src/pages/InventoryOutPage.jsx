import React, { useEffect, useState } from 'react'
import { api, exportRowsCsv, fmtDateTime, fmtMoney, fmtNum } from '../api'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const emptyLine = () => ({
  productCode: '', productName: '', unitCode: 'BAO', qty: 5, upOut: 265000, upOutDesc: 0, remark: ''
})

/**
 * Trang quản lý Phiếu xuất kho đa dòng, gán tem QR và Xuất chéo kho đại lý.
 */
export default function InventoryOutPage() {
  const [tab, setTab] = useState('out')
  const [rows, setRows] = useState([])
  const [crossRows, setCrossRows] = useState([])
  const [filter, setFilter] = useState({ ifInvOutNo: '', invCodeOut: '', customerCode: '', status: '' })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [detailId, setDetailId] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  const load = async (f = filter) => {
    setLoading(true)
    try {
      const r = await api.inventoryOuts(f)
      setRows(r.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
    finally { setLoading(false) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: tab === 'cross' ? 'Xuất chéo đa kho Đại lý' : 'Phiếu xuất kho & Phân phối ĐL',
    onExcel: () => tab === 'cross'
      ? api.exportScreenExcel({
          title: 'Bảng Kê Phân bổ Xuất chéo Kho Đại lý',
          subtitle: `${crossRows.length} dòng xuất chéo`,
          fileName: 'MiniStamp-XuatCheoKho',
          columns: [
            { key: 'iF_InvOutNo', label: 'Số phiếu xuất' },
            { key: 'productCodeRoot', label: 'Mã hàng gốc' },
            { key: 'mp_root_ProductName', label: 'Tên hàng' },
            { key: 'invCodeOutActual', label: 'Kho xuất thực tế' },
            { key: 'qtyOut', label: 'SL xuất' },
            { key: 'valOutAfterDesc', label: 'Thành tiền' },
          ],
          rows: crossRows,
        })
      : api.exportScreenExcel({
          title: 'Danh sách Phiếu xuất kho Tem & Hàng hóa',
          subtitle: `${rows.length} phiếu xuất`,
          fileName: 'MiniStamp-PhieuXuatKho',
          columns: [
            { key: 'iF_InvOutNo', label: 'Số phiếu xuất' },
            { key: 'invCodeOut', label: 'Kho xuất' },
            { key: 'invOutType', label: 'Loại xuất' },
            { key: 'customerCode', label: 'Đại lý / KH' },
            { key: 'totalValOutAfterDesc', label: 'Tổng tiền' },
            { key: 'iF_InvOutStatus', label: 'Trạng thái' },
          ],
          rows,
        }),
    onPdf: () => tab === 'cross'
      ? api.exportScreenPdf({
          title: 'Bảng Kê Phân bổ Xuất chéo Kho Đại lý',
          subtitle: `${crossRows.length} dòng xuất chéo`,
          fileName: 'MiniStamp-XuatCheoKho',
          columns: [
            { key: 'iF_InvOutNo', label: 'Số phiếu xuất' },
            { key: 'productCodeRoot', label: 'Mã hàng' },
            { key: 'invCodeOutActual', label: 'Kho xuất' },
            { key: 'qtyOut', label: 'SL xuất' },
            { key: 'iF_InvOutStatusDtl', label: 'Trạng thái' },
          ],
          rows: crossRows,
        })
      : api.exportScreenPdf({
          title: 'Danh sách Phiếu xuất kho Tem & Hàng hóa',
          subtitle: `${rows.length} phiếu xuất`,
          fileName: 'MiniStamp-PhieuXuatKho',
          columns: [
            { key: 'iF_InvOutNo', label: 'Số phiếu xuất' },
            { key: 'invCodeOut', label: 'Kho xuất' },
            { key: 'invOutType', label: 'Loại xuất' },
            { key: 'customerCode', label: 'Đại lý / KH' },
            { key: 'iF_InvOutStatus', label: 'Trạng thái' },
          ],
          rows,
        }),
  }, [tab, rows, crossRows])

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Phiếu xuất kho · Xuất chéo &amp; Phân phối Đại lý</h2>
            <div className="muted">Chứng từ xuất kho đa dòng, gán mã QR xuất kho, phê duyệt xuất kho và phân bổ xuất chéo đa kho</div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('PhieuXuatKho.csv', rows)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo phiếu xuất kho</button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="tabs">
          <button type="button" className={`tab-btn ${tab === 'out' ? 'active' : ''}`} onClick={() => setTab('out')}>1. Danh sách Phiếu xuất kho</button>
          <button type="button" className={`tab-btn ${tab === 'cross' ? 'active' : ''}`} onClick={() => setTab('cross')}>2. Xuất chéo đa kho</button>
        </div>

        {tab === 'cross' ? <ExportCrossTab flash={flash} onRowsChange={setCrossRows} /> : (
          <>

        <div className="filter-bar">
          <div className="f-item">
            <label>Số phiếu xuất</label>
            <input value={filter.ifInvOutNo} onChange={e => setFilter({ ...filter, ifInvOutNo: e.target.value })} placeholder="PXK..." />
          </div>
          <div className="f-item" style={{ minWidth: 185 }}>
            <PickerField label="Kho xuất" type="inventory" value={filter.invCodeOut} onChange={v => setFilter({ ...filter, invCodeOut: v })} />
          </div>
          <div className="f-item" style={{ minWidth: 185 }}>
            <PickerField label="Đại lý / KH" type="customer" value={filter.customerCode} onChange={v => setFilter({ ...filter, customerCode: v })} />
          </div>
          <div className="f-item">
            <label>Trạng thái</label>
            <select value={filter.status} onChange={e => setFilter({ ...filter, status: e.target.value })}>
              <option value="">Tất cả</option>
              <option value="PENDING">Chờ duyệt</option>
              <option value="APPROVE">Đã duyệt</option>
              <option value="CANCEL">Đã hủy</option>
            </select>
          </div>
          <button type="button" className="btn sm" onClick={() => load(filter)}>Tìm kiếm</button>
          <button type="button" className="btn gray sm" onClick={() => { const nf = { ifInvOutNo: '', invCodeOut: '', customerCode: '', status: '' }; setFilter(nf); load(nf) }}>Làm mới</button>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Số phiếu xuất</th>
                <th>Kho xuất</th>
                <th>Loại xuất</th>
                <th>Đại lý / Khách hàng</th>
                <th>Ngày tạo</th>
                <th className="right">Tổng tiền</th>
                <th>Trạng thái</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {loading && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
              {!loading && rows.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Chưa có phiếu xuất kho.</td></tr>}
              {!loading && rows.slice((page - 1) * pageSize, page * pageSize).map(r => (
                <tr key={r.id} className="clickable" onClick={() => setDetailId(r.id)}>
                  <td className="mono"><b>{r.iF_InvOutNo}</b></td>
                  <td className="mono">{r.invCodeOut} {r.mii_InvName ? `· ${r.mii_InvName}` : ''}</td>
                  <td>{r.invOutType || '—'}</td>
                  <td><b>{r.customerCode || '—'}</b> {r.mct_CustomerName ? `· ${r.mct_CustomerName}` : ''}</td>
                  <td>{fmtDateTime(r.createDTimeUTC)}</td>
                  <td className="right">{fmtMoney(r.totalValOutAfterDesc ?? r.totalValOut)}</td>
                  <td><StatusBadge value={r.iF_InvOutStatus} /></td>
                  <td><button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setDetailId(r.id) }}>Chi tiết / Duyệt</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
        </>
        )}
      </div>

      {showCreate && (
        <InventoryOutCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={(no) => { setShowCreate(false); flash(true, `Đã tạo phiếu xuất kho ${no} thành công!`); load(filter) }}
        />
      )}

      {detailId && (
        <InventoryOutDetailModal
          id={detailId}
          onClose={() => setDetailId(null)}
          onChanged={(text) => { if (text) flash(true, text); load(filter) }}
        />
      )}
    </div>
  )
}

function InventoryOutCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    iF_InvOutNo: `PXK-${Date.now().toString().slice(-6)}`,
    invCodeOut: 'KHO.TONG',
    mii_InvName: '',
    invOutType: 'XUATBAN',
    customerCode: 'KH001',
    mct_CustomerName: '',
    areaCode: 'MB',
    remark: '',
    approveNow: false,
  })
  const [lines, setLines] = useState([emptyLine()])
  const [picker, setPicker] = useState(null)
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  const setLine = (idx, patch) => setLines(prev => prev.map((l, i) => i === idx ? { ...l, ...patch } : l))
  const totalQty = lines.reduce((s, l) => s + (Number(l.qty) || 0), 0)
  const totalVal = lines.reduce((s, l) => s + (Number(l.qty) || 0) * Math.max(0, (Number(l.upOut) || 0) - (Number(l.upOutDesc) || 0)), 0)

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!form.invCodeOut.trim()) return setErr('Vui lòng chọn Kho xuất.')
    const valid = lines.filter(l => l.productCode.trim() && Number(l.qty) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng sản phẩm xuất kho có SL > 0.')
    setSaving(true)
    try {
      const payload = {
        Master: {
          IF_InvOutNo: form.iF_InvOutNo.trim(),
          InvCodeOut: form.invCodeOut.trim(),
          mii_InvName: form.mii_InvName || undefined,
          InvOutType: form.invOutType.trim(),
          CustomerCode: form.customerCode.trim() || undefined,
          mct_CustomerName: form.mct_CustomerName || undefined,
          AreaCode: form.areaCode || undefined,
          Remark: form.remark || undefined,
        },
        Details: valid.map(l => ({
          ProductCode: l.productCode.trim(),
          InvCodeOutActual: form.invCodeOut.trim(),
          UnitCode: l.unitCode || 'CAI',
          Qty: Number(l.qty),
          UPOut: Number(l.upOut) || 0,
          UPOutDesc: Number(l.upOutDesc) || 0,
          Remark: l.remark || undefined,
        })),
        ApproveNow: form.approveNow,
      }
      const res = await api.inventoryOutFullCreate(payload)
      onSaved(res?.master?.iF_InvOutNo || form.iF_InvOutNo.trim())
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Phiếu xuất kho Đa dòng" size="xl" onClose={onClose} footer={
      <>
        <label style={{ display: 'inline-flex', alignItems: 'center', gap: 6, marginRight: 'auto', marginBottom: 0 }}>
          <input type="checkbox" checked={form.approveNow} onChange={e => setForm(p => ({ ...p, approveNow: e.target.checked }))} />
          Duyệt phiếu xuất ngay (Tổng SL: <b>{totalQty}</b> · Giá trị: <b>{fmtMoney(totalVal)}</b>)
        </label>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="invout-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu Phiếu xuất'}</button>
      </>
    }>
      <form id="invout-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Số phiếu xuất *</label><input required value={form.iF_InvOutNo} onChange={e => setForm(p => ({ ...p, iF_InvOutNo: e.target.value }))} /></div>
          <PickerField
            label="Kho xuất" type="inventory" required value={form.invCodeOut}
            onChange={v => setForm(p => ({ ...p, invCodeOut: v }))}
            onPickRow={r => setForm(p => ({ ...p, invCodeOut: getPropCI(r, 'invCode') || '', mii_InvName: getPropCI(r, 'invName') || '' }))}
          />
          <PickerField label="Loại xuất kho" type="invOutType" value={form.invOutType} onChange={v => setForm(p => ({ ...p, invOutType: v }))} />
          <PickerField
            label="Đại lý / Khách hàng" type="customer" required value={form.customerCode}
            onChange={v => setForm(p => ({ ...p, customerCode: v }))}
            onPickRow={r => setForm(p => ({ ...p, customerCode: getPropCI(r, 'customerCode') || '', mct_CustomerName: getPropCI(r, 'customerName') || '', areaCode: getPropCI(r, 'areaCode') || p.areaCode }))}
          />
          <PickerField label="Khu vực giao" type="area" value={form.areaCode} onChange={v => setForm(p => ({ ...p, areaCode: v }))} />
          <div><label>Ghi chú</label><input value={form.remark} onChange={e => setForm(p => ({ ...p, remark: e.target.value }))} placeholder="Xuất phân phối đại lý..." /></div>
        </div>

        <div className="section-h">
          <span>Chi tiết dòng hàng hóa xuất kho ({lines.length} dòng)</span>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => setPicker({ multi: true })}>+ Chọn nhiều SP (Popup)</button>
            <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyLine()])}>+ Thêm dòng</button>
          </div>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>#</th>
                <th style={{ minWidth: 180 }}>Mã sản phẩm *</th>
                <th style={{ minWidth: 160 }}>Tên sản phẩm</th>
                <th style={{ width: 80 }}>ĐVT</th>
                <th style={{ width: 85 }}>SL *</th>
                <th style={{ width: 120 }}>Đơn giá</th>
                <th style={{ width: 110 }}>Giảm giá/ĐV</th>
                <th className="right" style={{ width: 125 }}>Thành tiền</th>
                <th style={{ width: 42 }}></th>
              </tr>
            </thead>
            <tbody>
              {lines.map((l, idx) => {
                const lineTot = (Number(l.qty) || 0) * Math.max(0, (Number(l.upOut) || 0) - (Number(l.upOutDesc) || 0))
                return (
                  <tr key={idx}>
                    <td className="center">{idx + 1}</td>
                    <td>
                      <div className="picker-box">
                        <input value={l.productCode} onChange={e => setLine(idx, { productCode: e.target.value })} placeholder="PRD..." />
                        <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx })}>…</button>
                      </div>
                    </td>
                    <td><input value={l.productName} onChange={e => setLine(idx, { productName: e.target.value })} /></td>
                    <td><input value={l.unitCode} onChange={e => setLine(idx, { unitCode: e.target.value })} /></td>
                    <td><input type="number" min="1" value={l.qty} onChange={e => setLine(idx, { qty: e.target.value })} /></td>
                    <td><input type="number" min="0" value={l.upOut} onChange={e => setLine(idx, { upOut: e.target.value })} /></td>
                    <td><input type="number" min="0" value={l.upOutDesc} onChange={e => setLine(idx, { upOutDesc: e.target.value })} /></td>
                    <td className="right mono">{fmtMoney(lineTot)}</td>
                    <td><button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, i) => i !== idx))}>×</button></td>
                  </tr>
                )
              })}
            </tbody>
          </table>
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
                ...emptyLine(),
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
    </Modal>
  )
}

function InventoryOutDetailModal({ id, onClose, onChanged }) {
  const [data, setData] = useState(null)
  const [qrs, setQrs] = useState([])
  const [targetProductCode, setTargetProductCode] = useState('')
  const [qrType, setQrType] = useState('TEM')
  const [newQr, setNewQr] = useState('')
  const [err, setErr] = useState('')
  const [busy, setBusy] = useState(false)

  const load = async () => {
    try {
      const r = await api.inventoryOutFullGet(id)
      setData(r)
      const details = r?.details || []
      setTargetProductCode(prev => (prev && details.some(d => d.productCode === prev)) ? prev : (details[0]?.productCode || ''))
      if (r?.master?.iF_InvOutNo) {
        const qRes = await api.invOutQrs({ ifInvOutNo: r.master.iF_InvOutNo })
        setQrs(qRes.items)
      }
    } catch (e) { setErr(e.message) }
  }
  useEffect(() => { load() }, [id])

  const m = data?.master
  const dtls = data?.details || []

  const act = async (fn, okText) => {
    setBusy(true); setErr('')
    try { await fn(); onChanged(okText); load() }
    catch (e) { setErr(e.message) }
    finally { setBusy(false) }
  }

  const addQr = async () => {
    const prodCode = targetProductCode || dtls[0]?.productCode
    const codes = newQr.split(/[\s,;]+/).map(s => s.trim()).filter(Boolean)
    if (codes.length === 0 || !prodCode) {
      setErr('Vui lòng chọn sản phẩm và nhập ít nhất 1 mã QR.')
      return
    }
    await act(() => api.invOutQrsSave({
      IF_InvOutNo: m.iF_InvOutNo,
      ScopeProductCode: '',
      Scoped: true,
      Items: codes.map(code => ({ ProductCode: prodCode, QRCode: code, QRType: qrType }))
    }), `Đã gán ${codes.length} mã QR cho sản phẩm ${prodCode} trên phiếu ${m.iF_InvOutNo}!`)
    setNewQr('')
  }

  const removeQr = async (qrId) => {
    await act(() => api.invOutQrDelete(qrId), 'Đã gỡ mã QR khỏi phiếu xuất!')
  }

  const stepIdx = !m ? 0 : m.iF_InvOutStatus === 'APPROVE' ? 3 : (qrs.length > 0 ? 2 : 1)

  return (
    <Modal title={m ? `Phiếu xuất kho ${m.iF_InvOutNo}` : 'Chi tiết Phiếu xuất'} size="wide" onClose={onClose} footer={
      m && (
        <>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}><Icon name="printer" size={14} /> In phiếu xuất</button>
          {m.iF_InvOutStatus === 'PENDING' && (
            <>
              <button type="button" className="btn success sm" disabled={busy} onClick={() => act(() => api.inventoryOutApprove(id, 'Duyệt phiếu'), `Đã duyệt phiếu xuất ${m.iF_InvOutNo}!`)}>Duyệt phiếu</button>
              <button type="button" className="btn warning sm" disabled={busy} onClick={() => act(() => api.inventoryOutCancel(id, 'Hủy phiếu'), `Đã hủy phiếu xuất ${m.iF_InvOutNo}!`)}>Hủy phiếu</button>
              <button type="button" className="btn danger sm" disabled={busy} onClick={() => act(async () => { await api.inventoryOutDelete(id); onClose() }, `Đã xóa phiếu xuất ${m.iF_InvOutNo}!`)}>Xóa</button>
            </>
          )}
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      )
    }>
      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
      {!m ? <p className="muted">Đang tải...</p> : (
        <>
          <WorkflowStepper steps={['Tạo phiếu xuất', 'Gán tem QR', 'Duyệt xuất kho', 'Hoàn tất']} currentIdx={stepIdx} />
          <div className="dl">
            <div className="dl-item"><span className="k">Số phiếu xuất</span><span className="v mono">{m.iF_InvOutNo}</span></div>
            <div className="dl-item"><span className="k">Kho xuất</span><span className="v">{m.invCodeOut} {m.mii_InvName ? `· ${m.mii_InvName}` : ''}</span></div>
            <div className="dl-item"><span className="k">Đại lý / Khách hàng</span><span className="v">{m.customerCode || '—'} {m.mct_CustomerName ? `· ${m.mct_CustomerName}` : ''}</span></div>
            <div className="dl-item"><span className="k">Tổng giá trị</span><span className="v">{fmtMoney(m.totalValOutAfterDesc ?? m.totalValOut)}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={m.iF_InvOutStatus} /></span></div>
          </div>

          <div className="section-h"><span>Dòng hàng hóa xuất kho ({dtls.length})</span></div>
          <div className="table-wrap" style={{ marginBottom: 14 }}>
            <table>
              <thead><tr><th>Mã sản phẩm</th><th>ĐVT</th><th className="right">SL</th><th className="right">Đã gán QR</th><th className="right">Đơn giá</th><th className="right">Thành tiền</th><th>Trạng thái</th>{m.iF_InvOutStatus === 'PENDING' && <th>Gán QR</th>}</tr></thead>
              <tbody>
                {dtls.map(d => {
                  const assignedCnt = qrs.filter(q => q.productCode === d.productCode).length
                  const isSel = targetProductCode === d.productCode
                  return (
                    <tr key={d.id} style={isSel ? { background: 'var(--brand-soft)' } : undefined}>
                      <td className="mono"><b>{d.productCode}</b>{d.mp_ProductName ? <div className="muted" style={{ fontFamily: 'inherit', fontSize: 11.5 }}>{d.mp_ProductName}</div> : null}</td>
                      <td>{d.unitCode}</td>
                      <td className="right"><b>{fmtNum(d.qty)}</b></td>
                      <td className="right"><span className={`badge ${assignedCnt > 0 ? 'info' : 'secondary'}`}>{assignedCnt}</span></td>
                      <td className="right">{fmtMoney(d.upOut)}</td>
                      <td className="right">{fmtMoney(d.valOutAfterDesc ?? d.valOut)}</td>
                      <td><StatusBadge value={d.iF_InvOutStatusDtl} /></td>
                      {m.iF_InvOutStatus === 'PENDING' && (
                        <td>
                          <button type="button" className={`btn xs ${isSel ? '' : 'ghost'}`} onClick={() => setTargetProductCode(d.productCode)}>
                            {isSel ? 'Đang chọn' : 'Chọn gán QR'}
                          </button>
                        </td>
                      )}
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>

          <div className="section-h" style={{ flexWrap: 'wrap' }}>
            <span>Tem QR đã gán theo phiếu xuất ({qrs.length})</span>
            {dtls.length > 0 && m.iF_InvOutStatus === 'PENDING' && (
              <div className="row" style={{ flexWrap: 'wrap' }}>
                <select aria-label="Chọn sản phẩm gán QR" style={{ width: 'auto', minWidth: 165 }} value={targetProductCode} onChange={e => setTargetProductCode(e.target.value)}>
                  {dtls.map(d => (
                    <option key={d.id} value={d.productCode}>{d.productCode}{d.mp_ProductName ? ` — ${d.mp_ProductName}` : ''}</option>
                  ))}
                </select>
                <select aria-label="Loại mã QR" style={{ width: 98 }} value={qrType} onChange={e => setQrType(e.target.value)}>
                  <option value="TEM">TEM</option>
                  <option value="BOX">BOX</option>
                  <option value="CARTON">CARTON</option>
                </select>
                <input style={{ width: 220 }} placeholder="Nhập 1 hoặc nhiều QR (phân cách ,)..." value={newQr} onChange={e => setNewQr(e.target.value)} onKeyDown={e => { if (e.key === 'Enter') { e.preventDefault(); addQr() } }} />
                <button type="button" className="btn sm" disabled={busy} onClick={addQr}>+ Gán QR</button>
              </div>
            )}
          </div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>Mã QR</th><th>Mã sản phẩm</th><th>Loại QR</th><th>Mã thùng</th>{m.iF_InvOutStatus === 'PENDING' && <th>Thao tác</th>}</tr></thead>
              <tbody>
                {qrs.length === 0 && <tr><td colSpan={m.iF_InvOutStatus === 'PENDING' ? 5 : 4} className="center muted">Chưa gán tem QR cụ thể.</td></tr>}
                {qrs.map(q => (
                  <tr key={q.id}>
                    <td className="mono">{q.qrCode || q.qRCode}</td>
                    <td className="mono">{q.productCode}</td>
                    <td><span className="pill">{q.qrType || q.qRType}</span></td>
                    <td className="mono">{q.boxNo || q.canNo || '—'}</td>
                    {m.iF_InvOutStatus === 'PENDING' && (
                      <td><button type="button" className="btn danger xs" disabled={busy} onClick={() => removeQr(q.id)}>Gỡ</button></td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </Modal>
  )
}

function ExportCrossTab({ flash, onRowsChange }) {
  const [rows, setRows] = useState([])
  const [q, setQ] = useState('')
  const [detailRow, setDetailRow] = useState(null)
  const [showCreate, setShowCreate] = useState(false)

  const load = async (kw = q) => {
    try {
      const r = await api.exportCrossCovers({ q: kw })
      const items = r.items || []
      setRows(items)
      onRowsChange?.(items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  return (
    <div>
      <div className="toolbar">
        <input style={{ minWidth: 240 }} placeholder="Tìm theo mã hàng / tên hàng xuất chéo..." value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && load()} />
        <button type="button" className="btn gray sm" onClick={() => load()}>Tìm kiếm</button>
        <div className="sp" />
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('XuatCheoKho.csv', rows)}>Xuất CSV</button>
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo dòng xuất chéo</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Số phiếu xuất</th>
              <th>Mã hàng gốc</th>
              <th>Tên hàng hóa</th>
              <th>Kho xuất thực tế</th>
              <th className="right">SL đặt</th>
              <th className="right">SL xuất</th>
              <th className="right">Thành tiền sau CK</th>
              <th>Trạng thái</th>
              <th>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 18 }}>Chưa có dòng xuất chéo kho.</td></tr>}
            {rows.map(c => (
              <tr key={c.id} className="clickable" onClick={() => setDetailRow(c)}>
                <td className="mono"><b>{c.iF_InvOutNo}</b></td>
                <td className="mono">{c.productCodeRoot}</td>
                <td>{c.mp_root_ProductName || '—'}</td>
                <td className="mono">{c.invCodeOutActual || c.listInvCodeOutActual || '—'}</td>
                <td className="right">{fmtNum(c.qty)}</td>
                <td className="right"><b>{fmtNum(c.qtyOut)}</b></td>
                <td className="right">{fmtMoney(c.valOutAfterDesc)}</td>
                <td><StatusBadge value={c.iF_InvOutStatusDtl} /></td>
                <td><button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setDetailRow(c) }}>Chi tiết</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {detailRow && (
        <ExportCrossDetailModal item={detailRow} onClose={() => setDetailRow(null)} />
      )}
      {showCreate && (
        <ExportCrossCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={(no) => { setShowCreate(false); flash(true, `Đã lưu phân bổ xuất chéo cho phiếu ${no}!`); load() }}
        />
      )}
    </div>
  )
}

function ExportCrossDetailModal({ item, onClose }) {
  return (
    <Modal title={`Chi tiết Xuất chéo — ${item.iF_InvOutNo}`} size="wide" onClose={onClose} footer={
      <button type="button" className="btn gray sm" onClick={onClose}>Đóng</button>
    }>
      <div className="dl">
        <div className="dl-item"><span className="k">Số phiếu xuất</span><span className="v mono">{item.iF_InvOutNo}</span></div>
        <div className="dl-item"><span className="k">Mã hàng gốc</span><span className="v mono">{item.productCodeRoot}</span></div>
        <div className="dl-item"><span className="k">Tên hàng hóa</span><span className="v">{item.mp_root_ProductName || '—'}</span></div>
        <div className="dl-item"><span className="k">Kho xuất thực tế</span><span className="v mono">{item.invCodeOutActual || item.listInvCodeOutActual || '—'}</span></div>
        <div className="dl-item"><span className="k">Đơn vị tính</span><span className="v">{item.unitCode || '—'}</span></div>
        <div className="dl-item"><span className="k">SL đặt / SL xuất / Còn lại</span><span className="v tnum">{fmtNum(item.qty)} / <b>{fmtNum(item.qtyOut)}</b> / {fmtNum(item.qtyRemain)}</span></div>
        <div className="dl-item"><span className="k">Đơn giá / Giảm giá</span><span className="v tnum">{fmtMoney(item.upOut)} / {fmtMoney(item.upOutDesc)}</span></div>
        <div className="dl-item"><span className="k">Thành tiền sau CK</span><span className="v tnum"><b>{fmtMoney(item.valOutAfterDesc)}</b></span></div>
        <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={item.iF_InvOutStatusDtl} /></span></div>
        <div className="dl-item"><span className="k">Cập nhật lần cuối</span><span className="v">{fmtDateTime(item.logLUDTimeUTC)} · {item.logLUBy || '—'}</span></div>
        <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Ghi chú</span><span className="v">{item.remark || '—'}</span></div>
      </div>
    </Modal>
  )
}

function ExportCrossCreateModal({ onClose, onSaved }) {
  const [invOutNo, setInvOutNo] = useState('')
  const [lines, setLines] = useState([{ productCodeRoot: '', invCodeOutActual: 'KHO.TONG', unitCode: 'BAO', qty: 10, qtyOut: 5, upOut: 265000, upOutDesc: 0, remark: '' }])
  const [picker, setPicker] = useState(null)
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  const setLine = (idx, patch) => setLines(prev => prev.map((l, i) => i === idx ? { ...l, ...patch } : l))

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!invOutNo.trim()) return setErr('Vui lòng chọn Phiếu xuất kho (trạng thái Chờ duyệt).')
    const valid = lines.filter(l => l.productCodeRoot.trim() && Number(l.qty) > 0 && Number(l.qtyOut) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng hàng hóa xuất chéo hợp lệ.')
    setSaving(true)
    try {
      await api.exportCrossSave({
        IF_InvOutNo: invOutNo.trim(),
        ReplaceAll: false,
        Lines: valid.map(l => ({
          ProductCodeRoot: l.productCodeRoot.trim(),
          InvCodeOutActual: l.invCodeOutActual.trim() || 'KHO.TONG',
          UnitCode: l.unitCode || 'CAI',
          Qty: Number(l.qty),
          QtyOut: Number(l.qtyOut),
          UPOut: Number(l.upOut) || 0,
          UPOutDesc: Number(l.upOutDesc) || 0,
          Remark: l.remark || undefined,
        }))
      })
      onSaved(invOutNo.trim())
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo / Cập nhật Phân bổ Xuất chéo Kho" size="xl" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="exp-cross-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu Xuất chéo'}</button>
      </>
    }>
      <form id="exp-cross-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <PickerField
            label="Số phiếu xuất kho (Chờ duyệt)"
            type="inventoryOut"
            required
            value={invOutNo}
            onChange={setInvOutNo}
            placeholder="Chọn phiếu xuất PENDING..."
          />
        </div>
        <div className="section-h">
          <span>Danh sách hàng xuất chéo ({lines.length} dòng)</span>
          <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, { productCodeRoot: '', invCodeOutActual: 'KHO.TONG', unitCode: 'BAO', qty: 10, qtyOut: 5, upOut: 265000, upOutDesc: 0, remark: '' }])}>+ Thêm dòng</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>#</th>
                <th style={{ minWidth: 170 }}>Mã hàng gốc *</th>
                <th style={{ width: 130 }}>Kho xuất thực tế</th>
                <th style={{ width: 80 }}>SL đặt</th>
                <th style={{ width: 80 }}>SL xuất</th>
                <th style={{ width: 115 }}>Đơn giá</th>
                <th style={{ width: 100 }}>Giảm giá</th>
                <th style={{ width: 42 }}></th>
              </tr>
            </thead>
            <tbody>
              {lines.map((l, idx) => (
                <tr key={idx}>
                  <td className="center">{idx + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input value={l.productCodeRoot} onChange={e => setLine(idx, { productCodeRoot: e.target.value })} placeholder="Mã SP..." />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker(idx)}>…</button>
                    </div>
                  </td>
                  <td><input value={l.invCodeOutActual} onChange={e => setLine(idx, { invCodeOutActual: e.target.value })} /></td>
                  <td><input type="number" min="1" value={l.qty} onChange={e => setLine(idx, { qty: e.target.value })} /></td>
                  <td><input type="number" min="1" value={l.qtyOut} onChange={e => setLine(idx, { qtyOut: e.target.value })} /></td>
                  <td><input type="number" min="0" value={l.upOut} onChange={e => setLine(idx, { upOut: e.target.value })} /></td>
                  <td><input type="number" min="0" value={l.upOutDesc} onChange={e => setLine(idx, { upOutDesc: e.target.value })} /></td>
                  <td><button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, i) => i !== idx))}>×</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
      {picker !== null && (
        <PopupPickerModal
          type="stockProduct"
          onClose={() => setPicker(null)}
          onSelect={(sel) => setLine(picker, {
            productCodeRoot: getPropCI(sel, 'productCode') || getPropCI(sel, 'code') || '',
            unitCode: getPropCI(sel, 'unitCode') || 'CAI',
            upOut: Number(getPropCI(sel, 'upSell') ?? 200000),
          })}
        />
      )}
    </Modal>
  )
}
