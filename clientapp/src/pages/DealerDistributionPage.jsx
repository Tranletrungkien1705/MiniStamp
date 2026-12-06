import React, { useEffect, useState } from 'react'
import { api, exportRowsCsv, fmtDate, fmtMoney, fmtNum, addDaysIso } from '../api'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'
import { Flash, Modal, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'

const emptyOrderLine = () => ({
  productCode: '', productName: '', unitCode: 'TEM', qtyOrd: 1000, upOrd: 350, upDc: 0, remark: ''
})

export default function DealerDistributionPage() {
  const [tab, setTab] = useState('ordersr')
  const [msg, setMsg] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Đơn đặt hàng Tem · Phân phối Đại lý &amp; Khuyến mãi</h2>
          <div className="muted">Quản lý đơn đặt hàng tem đa dòng (Ord_OrderSR), đơn tạm (Ord_OrderTemp) và chương trình khuyến mãi đại lý (Prm_Promotion)</div>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'ordersr' ? 'active' : ''}`} onClick={() => setTab('ordersr')}>1. Đơn đặt hàng tem (Ord_OrderSR)</button>
        <button type="button" className={`tab-btn ${tab === 'ordertemp' ? 'active' : ''}`} onClick={() => setTab('ordertemp')}>2. Đơn hàng tạm (Ord_OrderTemp)</button>
        <button type="button" className={`tab-btn ${tab === 'promo' ? 'active' : ''}`} onClick={() => setTab('promo')}>3. Chương trình Khuyến mãi (Prm_Promotion)</button>
      </div>
      {tab === 'ordersr' && <OrderSrTab flash={flash} />}
      {tab === 'ordertemp' && <OrderTempTab flash={flash} />}
      {tab === 'promo' && <PromotionsTab flash={flash} />}
    </div>
  )
}

function OrderSrTab({ flash }) {
  const [rows, setRows] = useState([])
  const [filter, setFilter] = useState({ orderNo: '', orderStatus: '' })
  const [showCreate, setShowCreate] = useState(false)
  const [detailOrderNo, setDetailOrderNo] = useState(null)

  const load = async (f = filter) => {
    try {
      const r = await api.orderSrs({ ...f, page: 0, pageSize: 50 })
      setRows(r.items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item"><label>Số đơn hàng</label><input value={filter.orderNo} onChange={e => setFilter({ ...filter, orderNo: e.target.value })} placeholder="ORD-TEM..." /></div>
        <div className="f-item">
          <label>Trạng thái</label>
          <select value={filter.orderStatus} onChange={e => setFilter({ ...filter, orderStatus: e.target.value })}>
            <option value="">Tất cả</option>
            <option value="PENDING">Chờ duyệt (PENDING)</option>
            <option value="APPROVE">Đã duyệt (APPROVE)</option>
            <option value="CANCEL">Đã hủy (CANCEL)</option>
          </select>
        </div>
        <button type="button" className="btn sm" onClick={() => load(filter)}>Tìm kiếm</button>
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('Ord_OrderSR.csv', rows)}>Xuất CSV</button>
        <div className="sp" />
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo đơn đặt hàng tem (Đa dòng)</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Số đơn hàng</th>
              <th>Đại lý / Khách hàng</th>
              <th>Ngày giao DK</th>
              <th className="right">Tổng tiền</th>
              <th className="right">Đã TT</th>
              <th>Trạng thái</th>
              <th>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Chưa có đơn đặt hàng tem.</td></tr>}
            {rows.map(o => (
              <tr key={o.orderNo || o.id} className="clickable" onClick={() => setDetailOrderNo(o.orderNo)}>
                <td className="mono"><b>{o.orderNo}</b></td>
                <td><b>{o.customerCode || '—'}</b> {o.customerName ? `· ${o.customerName}` : ''}</td>
                <td>{fmtDate(o.estimatedDeliverDate)}</td>
                <td className="right">{fmtMoney(o.totalValOrderAppr)}</td>
                <td className="right">{fmtMoney(o.totalValPmt)}</td>
                <td><StatusBadge value={o.orderStatus} /></td>
                <td><button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setDetailOrderNo(o.orderNo) }}>Chi tiết / Duyệt</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {showCreate && <OrderSrCreateModal onClose={() => setShowCreate(false)} onSaved={(no) => { setShowCreate(false); flash(true, `Đã tạo đơn đặt hàng tem ${no}!`); load(filter) }} />}
      {detailOrderNo && <OrderSrDetailModal orderNo={detailOrderNo} onClose={() => setDetailOrderNo(null)} onChanged={(t) => { if (t) flash(true, t); load(filter) }} />}
    </div>
  )
}

function OrderSrCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    orderNo: `ORD-TEM-${Date.now().toString().slice(-6)}`,
    customerCodeSys: 'CTMSYS.KH001',
    customerCode: 'KH001',
    customerName: 'Công ty TNHH Phân phối Minh Phát',
    customerContactName: '',
    customerContactPhone: '',
    estimatedDeliverDate: addDaysIso(5),
    paymentMethodCode: 'CK',
    totalValPmt: 0,
    remark: '',
  })
  const [lines, setLines] = useState([emptyOrderLine()])
  const [picker, setPicker] = useState(null)
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  const setLine = (idx, patch) => setLines(prev => prev.map((l, i) => i === idx ? { ...l, ...patch } : l))
  const totalAmt = lines.reduce((s, l) => s + (Number(l.qtyOrd) || 0) * Math.max(0, (Number(l.upOrd) || 0) - (Number(l.upDc) || 0)), 0)

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    const valid = lines.filter(l => l.productCode.trim() && Number(l.qtyOrd) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng mẫu tem có SL > 0.')
    setSaving(true)
    try {
      const res = await api.orderSrCreate({
        OrderNo: form.orderNo.trim(),
        CustomerCodeSys: form.customerCodeSys.trim(),
        CustomerCode: form.customerCode.trim(),
        CustomerName: form.customerName.trim(),
        CustomerContactName: form.customerContactName || undefined,
        CustomerContactPhone: form.customerContactPhone || undefined,
        EstimatedDeliverDate: form.estimatedDeliverDate,
        PaymentMethodCode: form.paymentMethodCode,
        TotalValPmt: Number(form.totalValPmt) || 0,
        Remark: form.remark || undefined,
        Details: valid.map(l => ({
          ProductCode: l.productCode.trim(),
          ProductName: l.productName || undefined,
          UnitCode: l.unitCode || 'TEM',
          QtyOrd: Number(l.qtyOrd),
          UPOrd: Number(l.upOrd) || 300,
          UPDc: Number(l.upDc) || 0,
          Remark: l.remark || undefined,
        }))
      })
      onSaved(res?.order?.orderNo || form.orderNo.trim())
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Đơn đặt hàng Tem Đa dòng (Ord_OrderSR)" size="xl" onClose={onClose} footer={
      <>
        <span className="muted" style={{ marginRight: 'auto' }}>Tổng thanh toán dự kiến: <b>{fmtMoney(totalAmt)}</b></span>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="ordsr-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu Đơn hàng tem'}</button>
      </>
    }>
      <form id="ordsr-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Số đơn hàng *</label><input required value={form.orderNo} onChange={e => setForm(p => ({ ...p, orderNo: e.target.value }))} /></div>
          <PickerField
            label="Đại lý / Khách hàng" type="customer" required value={form.customerCode}
            onChange={v => setForm(p => ({ ...p, customerCode: v }))}
            onPickRow={r => setForm(p => ({
              ...p,
              customerCode: getPropCI(r, 'customerCode') || '',
              customerCodeSys: getPropCI(r, 'customerCodeSys') || p.customerCodeSys,
              customerName: getPropCI(r, 'customerName') || '',
              customerContactPhone: getPropCI(r, 'customerPhoneNo') || '',
            }))}
          />
          <div><label>Tên đại lý / KH</label><input value={form.customerName} onChange={e => setForm(p => ({ ...p, customerName: e.target.value }))} /></div>
          <div><label>Ngày giao dự kiến</label><input type="date" value={form.estimatedDeliverDate} onChange={e => setForm(p => ({ ...p, estimatedDeliverDate: e.target.value }))} /></div>
          <div>
            <label>Phương thức TT</label>
            <select value={form.paymentMethodCode} onChange={e => setForm(p => ({ ...p, paymentMethodCode: e.target.value }))}>
              <option value="CK">Chuyển khoản (CK)</option>
              <option value="TM">Tiền mặt (TM)</option>
            </select>
          </div>
          <div><label>Ghi chú</label><input value={form.remark} onChange={e => setForm(p => ({ ...p, remark: e.target.value }))} /></div>
        </div>

        <div className="section-h">
          <span>Chi tiết mẫu tem đặt hàng ({lines.length} dòng)</span>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => setPicker({ multi: true })}>+ Chọn nhiều Mẫu tem (Popup)</button>
            <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyOrderLine()])}>+ Thêm dòng</button>
          </div>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>#</th>
                <th style={{ minWidth: 185 }}>Mã mẫu tem *</th>
                <th style={{ minWidth: 165 }}>Tên mẫu tem</th>
                <th style={{ width: 95 }}>SL tem *</th>
                <th style={{ width: 110 }}>Đơn giá</th>
                <th style={{ width: 100 }}>Chiết khấu</th>
                <th className="right" style={{ width: 130 }}>Thành tiền</th>
                <th style={{ width: 42 }}></th>
              </tr>
            </thead>
            <tbody>
              {lines.map((l, idx) => {
                const sub = (Number(l.qtyOrd) || 0) * Math.max(0, (Number(l.upOrd) || 0) - (Number(l.upDc) || 0))
                return (
                  <tr key={idx}>
                    <td className="center">{idx + 1}</td>
                    <td>
                      <div className="picker-box">
                        <input value={l.productCode} onChange={e => setLine(idx, { productCode: e.target.value })} placeholder="PrintTempCode" />
                        <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx })}>…</button>
                      </div>
                    </td>
                    <td><input value={l.productName} onChange={e => setLine(idx, { productName: e.target.value })} /></td>
                    <td><input type="number" min="1" value={l.qtyOrd} onChange={e => setLine(idx, { qtyOrd: e.target.value })} /></td>
                    <td><input type="number" min="0" value={l.upOrd} onChange={e => setLine(idx, { upOrd: e.target.value })} /></td>
                    <td><input type="number" min="0" value={l.upDc} onChange={e => setLine(idx, { upDc: e.target.value })} /></td>
                    <td className="right mono">{fmtMoney(sub)}</td>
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
          type="printTemp"
          multi={Boolean(picker.multi)}
          onClose={() => setPicker(null)}
          onSelect={(sel) => {
            if (picker.multi) {
              const picked = sel.map(r => ({
                ...emptyOrderLine(),
                productCode: getPropCI(r, 'printTempCode') || '',
                productName: getPropCI(r, 'printTempName') || '',
              }))
              setLines(prev => [...prev.filter(x => x.productCode.trim() !== ''), ...picked])
            } else {
              setLine(picker.rowIdx, {
                productCode: getPropCI(sel, 'printTempCode') || '',
                productName: getPropCI(sel, 'printTempName') || '',
              })
            }
          }}
        />
      )}
    </Modal>
  )
}

function OrderSrDetailModal({ orderNo, onClose, onChanged }) {
  const [data, setData] = useState(null)
  const [err, setErr] = useState('')
  const [busy, setBusy] = useState(false)

  const load = async () => {
    try { setData(await api.orderSrGet(orderNo)) }
    catch (e) { setErr(e.message) }
  }
  useEffect(() => { load() }, [orderNo])

  const o = data?.order
  const dtls = data?.details || []

  const changeStatus = async (st) => {
    setBusy(true); setErr('')
    try {
      await api.orderSrStatus(orderNo, st)
      onChanged(`Đã chuyển trạng thái đơn ${orderNo} -> ${st}!`)
      load()
    } catch (e) { setErr(e.message) }
    finally { setBusy(false) }
  }

  const stepIdx = !o ? 0 : o.orderStatus === 'APPROVE' ? 3 : 1

  return (
    <Modal title={`Chi tiết Đơn hàng tem ${orderNo}`} size="wide" onClose={onClose} footer={
      o && (
        <>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}><Icon name="printer" size={14} /> In đơn hàng</button>
          {o.orderStatus === 'PENDING' && (
            <>
              <button type="button" className="btn success sm" disabled={busy} onClick={() => changeStatus('APPROVE')}>Duyệt đơn (APPROVE)</button>
              <button type="button" className="btn warning sm" disabled={busy} onClick={() => changeStatus('CANCEL')}>Hủy đơn (CANCEL)</button>
            </>
          )}
          <button type="button" className="btn danger sm no-print" disabled={busy} onClick={async () => {
            setBusy(true)
            try { await api.orderSrDelete(orderNo); onChanged(`Đã xóa đơn ${orderNo}!`); onClose() }
            catch (e) { setErr(e.message); setBusy(false) }
          }}>Xóa đơn</button>
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      )
    }>
      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
      {!o ? <p className="muted">Đang tải...</p> : (
        <>
          <WorkflowStepper steps={['Tiếp nhận đơn', 'Xác nhận mẫu tem', 'Duyệt & Xuất kho', 'Hoàn tất']} currentIdx={stepIdx} />
          <div className="dl">
            <div className="dl-item"><span className="k">Số đơn hàng</span><span className="v mono">{o.orderNo}</span></div>
            <div className="dl-item"><span className="k">Khách hàng / ĐL</span><span className="v">{o.customerName} ({o.customerCode})</span></div>
            <div className="dl-item"><span className="k">Tổng giá trị</span><span className="v">{fmtMoney(o.totalValOrderAppr)}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={o.orderStatus} /></span></div>
          </div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>Mã mẫu tem</th><th>Tên mẫu tem</th><th className="right">SL đặt</th><th className="right">Đơn giá</th><th className="right">Thành tiền</th></tr></thead>
              <tbody>
                {dtls.map(d => (
                  <tr key={d.id}>
                    <td className="mono">{d.productCode}</td>
                    <td>{d.productName}</td>
                    <td className="right">{fmtNum(d.qtyOrd)}</td>
                    <td className="right">{fmtMoney(d.upActual)}</td>
                    <td className="right">{fmtMoney(d.tpAppr)}</td>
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

function OrderTempTab({ flash }) {
  const [rows, setRows] = useState([])
  const load = async () => {
    try { const r = await api.orderTemps({}); setRows(r.items) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  return (
    <div className="table-wrap">
      <table>
        <thead><tr><th>OrderNo</th><th>Khách hàng</th><th className="right">Tổng tiền</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
        <tbody>
          {rows.length === 0 && <tr><td colSpan={5} className="center muted" style={{ padding: 18 }}>Chưa có đơn hàng tạm.</td></tr>}
          {rows.map(r => (
            <tr key={r.id}>
              <td className="mono"><b>{r.orderNo}</b></td>
              <td>{r.customerName}</td>
              <td className="right">{fmtMoney(r.totalValOrderAppr)}</td>
              <td><StatusBadge value={r.orderStatus} /></td>
              <td>
                {r.orderStatus === 'PENDING' && (
                  <button type="button" className="btn success xs" onClick={async () => {
                    try { await api.orderTempApprove(r.id, 'Duyệt qua SPA'); flash(true, `Đã duyệt ${r.orderNo}!`); load() }
                    catch (e) { flash(false, e.message) }
                  }}>Duyệt</button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

function PromotionsTab({ flash }) {
  const [rows, setRows] = useState([])
  const load = async () => {
    try { const r = await api.promotions({}); setRows(r.items) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  return (
    <div className="table-wrap">
      <table>
        <thead><tr><th>Mã CT</th><th>Tên chương trình KM</th><th>Loại KM</th><th>Hiệu lực</th><th>Trạng thái</th></tr></thead>
        <tbody>
          {rows.length === 0 && <tr><td colSpan={5} className="center muted" style={{ padding: 18 }}>Chưa có chương trình khuyến mãi.</td></tr>}
          {rows.map(p => (
            <tr key={p.id}>
              <td className="mono"><b>{p.prmCode}</b></td>
              <td>{p.prmName}</td>
              <td>{p.prmMainType}</td>
              <td>{fmtDate(p.effDTimeStart)} → {fmtDate(p.effDTimeEnd)}</td>
              <td><StatusBadge value={p.prmStatus} /></td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
