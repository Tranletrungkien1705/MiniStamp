import React, { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, exportRowsCsv, fmtDate, fmtMoney, fmtNum, addDaysIso } from '../api'
import { Flash, Modal, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const emptyOrderLine = () => ({
  productCode: '', productName: '', unitCode: 'TEM', qtyOrd: 1000, upOrd: 350, upDc: 0, remark: ''
})

export default function DealerDistributionPage() {
  const [tab, setTab] = useState('ordersr')
  const [msg, setMsg] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  return (
    <div className="card" data-no-row-detail="true">
      <div className="card-header">
        <div>
          <h2 className="card-title">Đơn đặt hàng Tem · Phân phối Đại lý &amp; Khuyến mãi</h2>
          <div className="muted">Quản lý đơn đặt hàng tem đa dòng, đơn hàng tạm và chương trình khuyến mãi đại lý · Bấm dòng bất kỳ để mở hồ sơ phân phối toàn màn hình</div>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'ordersr' ? 'active' : ''}`} onClick={() => setTab('ordersr')}>1. Đơn đặt hàng tem</button>
        <button type="button" className={`tab-btn ${tab === 'ordertemp' ? 'active' : ''}`} onClick={() => setTab('ordertemp')}>2. Đơn hàng tạm</button>
        <button type="button" className={`tab-btn ${tab === 'promo' ? 'active' : ''}`} onClick={() => setTab('promo')}>3. Chương trình Khuyến mãi</button>
      </div>
      {tab === 'ordersr' && <OrderSrTab flash={flash} />}
      {tab === 'ordertemp' && <OrderTempTab flash={flash} />}
      {tab === 'promo' && <PromotionsTab flash={flash} />}
    </div>
  )
}

function OrderSrTab({ flash }) {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [filter, setFilter] = useState({ orderNo: '', orderStatus: '' })
  const [showCreate, setShowCreate] = useState(false)

  const load = async (f = filter) => {
    try {
      const r = await api.orderSrs({ ...f, page: 0, pageSize: 50 })
      setRows(r.items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Đơn đặt hàng Tem Đại lý (SO/SR)',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Đơn đặt hàng Tem Đại lý',
      subtitle: `${rows.length} đơn hàng`,
      fileName: 'MiniStamp-DonDatHangTem',
      columns: [
        { key: 'orderNo', label: 'Số đơn hàng' },
        { key: 'customerCode', label: 'Mã KH/ĐL' },
        { key: 'customerName', label: 'Tên đại lý' },
        { key: 'totalValOrderAppr', label: 'Tổng tiền' },
        { key: 'orderStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Đơn đặt hàng Tem Đại lý',
      subtitle: `${rows.length} đơn hàng`,
      fileName: 'MiniStamp-DonDatHangTem',
      columns: [
        { key: 'orderNo', label: 'Số đơn hàng' },
        { key: 'customerCode', label: 'Mã KH/ĐL' },
        { key: 'customerName', label: 'Tên đại lý' },
        { key: 'orderStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
  }, [rows])

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item"><label>Số đơn hàng</label><input value={filter.orderNo} onChange={e => setFilter({ ...filter, orderNo: e.target.value })} placeholder="ORD-TEM..." /></div>
        <div className="f-item">
          <label>Trạng thái</label>
          <select value={filter.orderStatus} onChange={e => setFilter({ ...filter, orderStatus: e.target.value })}>
            <option value="">Tất cả</option>
            <option value="PENDING">Chờ duyệt</option>
            <option value="APPROVE">Đã duyệt</option>
            <option value="CANCEL">Đã hủy</option>
          </select>
        </div>
        <button type="button" className="btn sm" onClick={() => load(filter)}>Tìm kiếm</button>
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('DonDatHangTem.csv', rows)}>Xuất CSV</button>
        <div className="sp" />
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo đơn đặt hàng tem (Đa dòng)</button>
      </div>

      <div className="table-wrap">
        <table data-no-row-detail="true">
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
            {rows.map(o => {
              const targetUrl = `/dealer-distribution/${encodeURIComponent(o.orderNo)}?type=ordersr`
              return (
                <tr key={o.orderNo || o.id} className="clickable" data-no-row-detail="true" onClick={() => nav(targetUrl)}>
                  <td className="mono">
                    <Link to={targetUrl} onClick={e => e.stopPropagation()} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                      {o.orderNo}
                    </Link>
                  </td>
                  <td><b>{o.customerCode || '—'}</b> {o.customerName ? `· ${o.customerName}` : ''}</td>
                  <td>{fmtDate(o.estimatedDeliverDate)}</td>
                  <td className="right">{fmtMoney(o.totalValOrderAppr)}</td>
                  <td className="right">{fmtMoney(o.totalValPmt)}</td>
                  <td><StatusBadge value={o.orderStatus} /></td>
                  <td><button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); nav(targetUrl) }}>Chi tiết</button></td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>

      {showCreate && <OrderSrCreateModal onClose={() => setShowCreate(false)} onSaved={(no) => { setShowCreate(false); flash(true, `Đã tạo đơn đặt hàng tem ${no}!`); load(filter) }} />}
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
    <Modal title="Tạo Đơn đặt hàng Tem Đa dòng" size="xl" onClose={onClose} footer={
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

function OrderTempTab({ flash }) {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [filter, setFilter] = useState({ q: '', orderStatus: '' })
  const [showCreate, setShowCreate] = useState(false)

  const load = async (f = filter) => {
    try { const r = await api.orderTemps(f); setRows(r.items) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Đơn đặt hàng Tạm Đại lý',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Đơn đặt hàng Tạm Đại lý',
      subtitle: `${rows.length} đơn tạm`,
      fileName: 'MiniStamp-DonHangTam',
      columns: [
        { key: 'orderNo', label: 'Số đơn' },
        { key: 'customerName', label: 'Khách hàng / ĐL' },
        { key: 'totalValOrderAppr', label: 'Tổng giá trị' },
        { key: 'orderStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Đơn đặt hàng Tạm Đại lý',
      subtitle: `${rows.length} đơn tạm`,
      fileName: 'MiniStamp-DonHangTam',
      columns: [
        { key: 'orderNo', label: 'Số đơn' },
        { key: 'customerName', label: 'Khách hàng / ĐL' },
        { key: 'orderStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
  }, [rows])

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item">
          <label>Tìm kiếm (Số đơn / Khách hàng)</label>
          <input value={filter.q} onChange={e => setFilter({ ...filter, q: e.target.value })} onKeyDown={e => e.key === 'Enter' && load(filter)} placeholder="Nhập số đơn hoặc tên KH..." />
        </div>
        <div className="f-item">
          <label>Trạng thái</label>
          <select value={filter.orderStatus} onChange={e => setFilter({ ...filter, orderStatus: e.target.value })}>
            <option value="">Tất cả</option>
            <option value="PENDING">Chờ duyệt</option>
            <option value="APPROVE">Đã duyệt</option>
            <option value="CANCEL">Đã hủy</option>
          </select>
        </div>
        <button type="button" className="btn sm" onClick={() => load(filter)}>Tìm kiếm</button>
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('DonHangTam.csv', rows)}>Xuất CSV</button>
        <div className="sp" />
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo đơn hàng tạm</button>
      </div>

      <div className="table-wrap">
        <table data-no-row-detail="true">
          <thead><tr><th>Số đơn hàng</th><th>Khách hàng</th><th>Ngày giao DK</th><th className="right">Tổng tiền</th><th className="right">Đã TT</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Chưa có đơn hàng tạm.</td></tr>}
            {rows.map(r => {
              const targetUrl = `/dealer-distribution/${r.id}?type=ordertemp`
              return (
                <tr key={r.id} className="clickable" data-no-row-detail="true" onClick={() => nav(targetUrl)}>
                  <td className="mono">
                    <Link to={targetUrl} onClick={e => e.stopPropagation()} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                      {r.orderNo}
                    </Link>
                  </td>
                  <td>{r.customerName || r.customerCode || '—'}</td>
                  <td>{fmtDate(r.estimatedDeliverDate)}</td>
                  <td className="right">{fmtMoney(r.totalValOrderAppr ?? r.totalValOrderApprAfterDiffer)}</td>
                  <td className="right">{fmtMoney(r.totalValPmt)}</td>
                  <td><StatusBadge value={r.orderStatus} /></td>
                  <td>
                    <div className="row" onClick={e => e.stopPropagation()}>
                      <button type="button" className="btn ghost xs" onClick={() => nav(targetUrl)}>Chi tiết</button>
                      {r.orderStatus === 'PENDING' && (
                        <button type="button" className="btn success xs" onClick={async () => {
                          try { await api.orderTempApprove(r.id, 'Duyệt đơn tạm'); flash(true, `Đã duyệt ${r.orderNo}!`); load(filter) }
                          catch (e) { flash(false, e.message) }
                        }}>Duyệt</button>
                      )}
                    </div>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>

      {showCreate && (
        <OrderTempCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={(ord) => { setShowCreate(false); flash(true, `Đã tạo đơn hàng tạm ${ord.orderNo}!`); load(filter) }}
        />
      )}
    </div>
  )
}

function OrderTempCreateModal({ onClose, onSaved }) {
  const [f, setF] = useState({
    orderNo: `DHT-${Date.now().toString().slice(-6)}`,
    customerCodeSys: 'CTMSYS.KH001',
    customerCode: 'KH001',
    customerName: 'Công ty TNHH Phân phối Minh Phát',
    customerContactName: '',
    customerContactPhone: '',
    estimatedDeliverDate: addDaysIso(3),
    paymentMethodCode: 'CK',
    totalValOrderApprAfterDiffer: 1500000,
    totalValOrderDc: 0,
    totalValPmt: 0,
    remark: '',
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      const created = await api.orderTempCreate({
        OrderNo: f.orderNo.trim(),
        CustomerCodeSys: f.customerCodeSys.trim(),
        CustomerCode: f.customerCode.trim(),
        CustomerName: f.customerName.trim(),
        CustomerContactName: f.customerContactName || undefined,
        CustomerContactPhone: f.customerContactPhone || undefined,
        EstimatedDeliverDate: f.estimatedDeliverDate,
        PaymentMethodCode: f.paymentMethodCode,
        TotalValOrderAppr: Number(f.totalValOrderApprAfterDiffer) || 0,
        TotalValOrderApprAfterDiffer: Number(f.totalValOrderApprAfterDiffer) || 0,
        TotalValOrderDc: Number(f.totalValOrderDc) || 0,
        TotalValPmt: Number(f.totalValPmt) || 0,
        Remark: f.remark || undefined,
      })
      onSaved(created)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Đơn hàng tạm mới" size="wide" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="ot-create-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu Đơn tạm'}</button>
      </>
    }>
      <form id="ot-create-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Số đơn hàng *</label><input required value={f.orderNo} onChange={e => setF(p => ({ ...p, orderNo: e.target.value }))} /></div>
          <PickerField
            label="Khách hàng / Đại lý" type="customer" required value={f.customerCode}
            onChange={v => setF(p => ({ ...p, customerCode: v }))}
            onPickRow={r => setF(p => ({
              ...p,
              customerCode: getPropCI(r, 'customerCode') || '',
              customerCodeSys: getPropCI(r, 'customerCodeSys') || p.customerCodeSys,
              customerName: getPropCI(r, 'customerName') || '',
              customerContactPhone: getPropCI(r, 'customerPhoneNo') || '',
            }))}
          />
          <div><label>Tên khách hàng</label><input value={f.customerName} onChange={e => setF(p => ({ ...p, customerName: e.target.value }))} /></div>
          <div><label>Người liên hệ</label><input value={f.customerContactName} onChange={e => setF(p => ({ ...p, customerContactName: e.target.value }))} /></div>
          <div><label>SĐT liên hệ</label><input value={f.customerContactPhone} onChange={e => setF(p => ({ ...p, customerContactPhone: e.target.value }))} /></div>
          <div><label>Ngày giao dự kiến</label><input type="date" value={f.estimatedDeliverDate} onChange={e => setF(p => ({ ...p, estimatedDeliverDate: e.target.value }))} /></div>
          <div><label>Giá trị đơn hàng (VNĐ) *</label><input type="number" min="0" required value={f.totalValOrderApprAfterDiffer} onChange={e => setF(p => ({ ...p, totalValOrderApprAfterDiffer: e.target.value }))} /></div>
          <div><label>Chiết khấu (VNĐ)</label><input type="number" min="0" value={f.totalValOrderDc} onChange={e => setF(p => ({ ...p, totalValOrderDc: e.target.value }))} /></div>
          <div><label>Đã thanh toán (VNĐ)</label><input type="number" min="0" value={f.totalValPmt} onChange={e => setF(p => ({ ...p, totalValPmt: e.target.value }))} /></div>
          <div><label>Ghi chú</label><input value={f.remark} onChange={e => setF(p => ({ ...p, remark: e.target.value }))} /></div>
        </div>
      </form>
    </Modal>
  )
}

function PromotionsTab({ flash }) {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [filter, setFilter] = useState({ q: '', prmStatus: '' })
  const [showCreate, setShowCreate] = useState(false)
  const [editItem, setEditItem] = useState(null)

  const load = async (f = filter) => {
    try { const r = await api.promotions(f); setRows(r.items) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Chương trình Khuyến mãi Đại lý',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Chương trình Khuyến mãi Đại lý',
      subtitle: `${rows.length} chương trình`,
      fileName: 'MiniStamp-ChuongTrinhKhuyenMai',
      columns: [
        { key: 'prmCode', label: 'Mã CT' },
        { key: 'prmName', label: 'Tên chương trình' },
        { key: 'prmMainType', label: 'Loại KM' },
        { key: 'budgetVal', label: 'Ngân sách' },
        { key: 'prmStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Chương trình Khuyến mãi Đại lý',
      subtitle: `${rows.length} chương trình`,
      fileName: 'MiniStamp-ChuongTrinhKhuyenMai',
      columns: [
        { key: 'prmCode', label: 'Mã CT' },
        { key: 'prmName', label: 'Tên chương trình' },
        { key: 'prmMainType', label: 'Loại KM' },
        { key: 'prmStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
  }, [rows])

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item">
          <label>Tìm kiếm (Mã / Tên chương trình)</label>
          <input value={filter.q} onChange={e => setFilter({ ...filter, q: e.target.value })} onKeyDown={e => e.key === 'Enter' && load(filter)} placeholder="Nhập mã hoặc tên KM..." />
        </div>
        <div className="f-item">
          <label>Trạng thái</label>
          <select value={filter.prmStatus} onChange={e => setFilter({ ...filter, prmStatus: e.target.value })}>
            <option value="">Tất cả</option>
            <option value="ACTIVE">Hiệu lực</option>
            <option value="INACTIVE">Ngưng</option>
          </select>
        </div>
        <button type="button" className="btn sm" onClick={() => load(filter)}>Tìm kiếm</button>
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('ChuongTrinhKhuyenMai.csv', rows)}>Xuất CSV</button>
        <div className="sp" />
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo chương trình KM</button>
      </div>

      <div className="table-wrap">
        <table data-no-row-detail="true">
          <thead><tr><th>Mã CT</th><th>Tên chương trình KM</th><th>Loại KM</th><th className="right">Ngân sách</th><th>Hiệu lực</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Chưa có chương trình khuyến mãi.</td></tr>}
            {rows.map(p => {
              const targetUrl = `/dealer-distribution/${p.id}?type=promo`
              return (
                <tr key={p.id} className="clickable" data-no-row-detail="true" onClick={() => nav(targetUrl)}>
                  <td className="mono">
                    <Link to={targetUrl} onClick={e => e.stopPropagation()} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                      {p.prmCode}
                    </Link>
                  </td>
                  <td>{p.prmName}</td>
                  <td><span className="pill">{p.prmMainType}</span></td>
                  <td className="right">{fmtMoney(p.budgetVal)}</td>
                  <td>{fmtDate(p.effDTimeStart)} → {fmtDate(p.effDTimeEnd)}</td>
                  <td><StatusBadge value={p.prmStatus} /></td>
                  <td>
                    <div className="row" onClick={e => e.stopPropagation()}>
                      <button type="button" className="btn ghost xs" onClick={() => nav(targetUrl)}>Chi tiết</button>
                      <button type="button" className="btn ghost xs" onClick={() => setEditItem(p)}>Sửa</button>
                    </div>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>

      {showCreate && (
        <PromotionModal
          onClose={() => setShowCreate(false)}
          onSaved={() => { setShowCreate(false); flash(true, 'Đã tạo chương trình khuyến mãi mới!'); load(filter) }}
        />
      )}
      {editItem && (
        <PromotionModal
          item={editItem}
          onClose={() => setEditItem(null)}
          onSaved={() => { setEditItem(null); flash(true, 'Đã cập nhật chương trình khuyến mãi!'); load(filter) }}
        />
      )}
    </div>
  )
}

function PromotionModal({ item, onClose, onSaved }) {
  const isEdit = Boolean(item)
  const [f, setF] = useState({
    prmCode: item?.prmCode || `KM-${Date.now().toString().slice(-5)}`,
    prmName: item?.prmName || '',
    prmMainType: item?.prmMainType || 'PRODUCT',
    prmPrdType: item?.prmPrdType || 'PRODUCTUPDCBYQTY',
    budgetVal: item?.budgetVal ?? 5000000,
    effDTimeStart: (item?.effDTimeStart || '').slice(0, 10) || addDaysIso(0),
    effDTimeEnd: (item?.effDTimeEnd || '').slice(0, 10) || addDaysIso(30),
    prmStatus: item?.prmStatus || 'ACTIVE',
    flagMulti: item?.flagMulti || '1',
    remark: item?.remark || '',
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      const payload = {
        PRMCode: f.prmCode.trim(),
        PRMName: f.prmName.trim(),
        PRMMainType: f.prmMainType,
        PRMPrdType: f.prmPrdType,
        BudgetVal: Number(f.budgetVal) || 0,
        EffDTimeStart: f.effDTimeStart,
        EffDTimeEnd: f.effDTimeEnd,
        PRMStatus: f.prmStatus,
        FlagMulti: f.flagMulti,
        Remark: f.remark || undefined,
      }
      if (isEdit) await api.promotionUpdate(item.id, payload)
      else await api.promotionCreate(payload)
      onSaved()
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title={isEdit ? `Cập nhật Chương trình KM ${f.prmCode}` : 'Tạo Chương trình Khuyến mãi mới'} size="wide" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="prm-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu chương trình'}</button>
      </>
    }>
      <form id="prm-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Mã chương trình *</label><input required value={f.prmCode} onChange={e => setF(p => ({ ...p, prmCode: e.target.value }))} /></div>
          <div><label>Tên chương trình *</label><input required value={f.prmName} onChange={e => setF(p => ({ ...p, prmName: e.target.value }))} placeholder="Ưu đãi đại lý quý..." /></div>
          <div>
            <label>Loại khuyến mãi</label>
            <select value={f.prmMainType} onChange={e => setF(p => ({ ...p, prmMainType: e.target.value }))}>
              <option value="PRODUCT">Theo sản phẩm (PRODUCT)</option>
              <option value="ORDER">Theo giá trị đơn (ORDER)</option>
            </select>
          </div>
          <div>
            <label>Hình thức áp dụng</label>
            <select value={f.prmPrdType} onChange={e => setF(p => ({ ...p, prmPrdType: e.target.value }))}>
              <option value="PRODUCTUPDCBYQTY">Chiết khấu theo số lượng</option>
              <option value="PRODUCTDISCOUNT">Giảm giá trực tiếp</option>
              <option value="GIFT">Tặng hàng / Tặng tem</option>
            </select>
          </div>
          <div><label>Ngân sách (VNĐ)</label><input type="number" min="0" value={f.budgetVal} onChange={e => setF(p => ({ ...p, budgetVal: e.target.value }))} /></div>
          <div>
            <label>Trạng thái</label>
            <select value={f.prmStatus} onChange={e => setF(p => ({ ...p, prmStatus: e.target.value }))}>
              <option value="ACTIVE">Hiệu lực</option>
              <option value="INACTIVE">Ngưng</option>
            </select>
          </div>
          <div><label>Hiệu lực từ ngày</label><input type="date" value={f.effDTimeStart} onChange={e => setF(p => ({ ...p, effDTimeStart: e.target.value }))} /></div>
          <div><label>Đến ngày</label><input type="date" value={f.effDTimeEnd} onChange={e => setF(p => ({ ...p, effDTimeEnd: e.target.value }))} /></div>
          <div style={{ gridColumn: '1 / -1' }}><label>Ghi chú / Điều kiện áp dụng</label><input value={f.remark} onChange={e => setF(p => ({ ...p, remark: e.target.value }))} /></div>
        </div>
      </form>
    </Modal>
  )
}
