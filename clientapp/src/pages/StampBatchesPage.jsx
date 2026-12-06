import React, { useEffect, useState } from 'react'
import { api, exportRowsCsv, fmtDate, fmtNum, todayIso } from '../api'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'
import { Flash, Modal, PickerField, StatusBadge, getPropCI } from '../components/UiKit'

/**
 * Trang quản lý Lô tem QR, Đợt sinh tem, Kho bí mật & Thùng hộp và Mẫu tem in.
 */
export default function StampBatchesPage() {
  const [tab, setTab] = useState('batches')
  const [msg, setMsg] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Lô tem QR · Đợt sinh tem · Kho bí mật &amp; Mẫu tem</h2>
            <div className="muted">Quản trị phát hành mã QR/PIN chống giả, đợt sinh tem, tem bí mật, thùng hộp và mẫu tem in</div>
          </div>
        </div>
        <Flash msg={msg} onClose={() => setMsg(null)} />
        <div className="tabs">
          <button type="button" className={`tab-btn ${tab === 'batches' ? 'active' : ''}`} onClick={() => setTab('batches')}>1. Lô tem QR</button>
          <button type="button" className={`tab-btn ${tab === 'gentimes' ? 'active' : ''}`} onClick={() => setTab('gentimes')}>2. Đợt sinh tem InBrand</button>
          <button type="button" className={`tab-btn ${tab === 'secrets' ? 'active' : ''}`} onClick={() => setTab('secrets')}>3. Tem bí mật &amp; Thùng hộp</button>
          <button type="button" className={`tab-btn ${tab === 'printbk' ? 'active' : ''}`} onClick={() => setTab('printbk')}>4. Mẫu tem in (PrintTemp BK)</button>
        </div>
        {tab === 'batches' && <BatchesTab flash={flash} />}
        {tab === 'gentimes' && <GenTimesTab flash={flash} />}
        {tab === 'secrets' && <SecretsBoxesTab flash={flash} />}
        {tab === 'printbk' && <PrintTempBkTab flash={flash} />}
      </div>
    </div>
  )
}

function BatchesTab({ flash }) {
  const [batches, setBatches] = useState([])
  const [stamps, setStamps] = useState([])
  const [q, setQ] = useState('')
  const [openBatchId, setOpenBatchId] = useState(null)
  const [showGen, setShowGen] = useState(false)

  const load = async () => {
    try {
      const [b, s] = await Promise.all([api.batches(), api.stamps({ q })])
      setBatches(b.items); setStamps(s.items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  return (
    <div>
      <div className="toolbar">
        <button type="button" className="btn sm" onClick={() => setShowGen(true)}>+ Sinh lô tem QR mới</button>
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('StampBatches.csv', batches)}>Xuất CSV Lô tem</button>
        <div className="sp" />
        <input style={{ minWidth: 220 }} placeholder="Tìm QR ID / PIN..." value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && load()} />
        <button type="button" className="btn gray sm" onClick={load}>Tìm tem</button>
      </div>

      <div className="section-h"><span>Danh sách Lô tem QR ({batches.length})</span></div>
      <div className="table-wrap" style={{ marginBottom: 16 }}>
        <table>
          <thead><tr><th>Mã lô</th><th>Sản phẩm</th><th>Số lô SX</th><th>NSX</th><th className="right">SL tem</th><th>Ngày tạo</th><th>Thao tác</th></tr></thead>
          <tbody>
            {batches.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Chưa có lô tem QR.</td></tr>}
            {batches.map(b => (
              <tr key={b.id} className="clickable" onClick={() => setOpenBatchId(b.id)}>
                <td className="mono"><b>{b.code}</b></td>
                <td>{b.product || '—'}</td>
                <td className="mono">{b.lotNo || '—'}</td>
                <td>{fmtDate(b.mfgDate)}</td>
                <td className="right"><b>{fmtNum(b.quantity)}</b></td>
                <td>{fmtDate(b.createdAt)}</td>
                <td><button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setOpenBatchId(b.id) }}>Xem QR / PIN</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="section-h"><span>Danh sách Tem QR gần nhất ({stamps.length})</span></div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>QR ID</th><th>PIN</th><th>Sản phẩm</th><th>Mã lô</th><th className="right">Lượt quét</th><th>SĐT kích hoạt</th><th>Trạng thái</th></tr></thead>
          <tbody>
            {stamps.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Không có tem.</td></tr>}
            {stamps.slice(0, 50).map(s => (
              <tr key={s.id}>
                <td className="mono"><b>{s.qrId}</b></td>
                <td className="mono">{s.pin}</td>
                <td>{s.product}</td>
                <td className="mono">{s.batch}</td>
                <td className="right">{s.scanCount}</td>
                <td>{s.activatedPhone || '—'}</td>
                <td><span className={`badge ${s.status === 1 ? 'success' : s.status === 2 ? 'danger' : 'secondary'}`}>{s.statusText}</span></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {openBatchId && <BatchDetailModal id={openBatchId} onClose={() => setOpenBatchId(null)} />}
      {showGen && <BatchGenerateModal onClose={() => setShowGen(false)} onSaved={() => { setShowGen(false); flash(true, 'Đã sinh lô tem QR mới thành công!'); load() }} />}
    </div>
  )
}

function BatchDetailModal({ id, onClose }) {
  const [b, setB] = useState(null)
  useEffect(() => { api.batchGet(id).then(setB) }, [id])
  const stepIdx = !b ? 0 : (b.activated > 0 ? 3 : 2)
  return (
    <Modal title={b ? `Chi tiết Lô tem ${b.code}` : 'Đang tải...'} size="wide" onClose={onClose} footer={
      b && (
        <>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}><Icon name="printer" size={14} /> In danh sách tem QR</button>
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      )
    }>
      {!b ? <p className="muted">Đang tải dữ liệu...</p> : (
        <>
          <WorkflowStepper steps={['Khởi tạo lô', 'Sinh mã QR/PIN', 'Phát hành kho', 'Kích hoạt BH']} currentIdx={stepIdx} />
          <div className="dl">
            <div className="dl-item"><span className="k">Sản phẩm</span><span className="v">{b.product}</span></div>
            <div className="dl-item"><span className="k">Số lô SX</span><span className="v mono">{b.lotNo || '—'}</span></div>
            <div className="dl-item"><span className="k">NSX</span><span className="v">{fmtDate(b.mfgDate)}</span></div>
            <div className="dl-item"><span className="k">SL tem / Kích hoạt</span><span className="v">{b.quantity} / {b.activated}</span></div>
          </div>
          <div className="table-wrap" style={{ maxHeight: 340, overflowY: 'auto' }}>
            <table>
              <thead><tr><th>QR ID</th><th>PIN</th><th className="right">Quét</th><th>Trạng thái</th></tr></thead>
              <tbody>
                {(b.stamps || []).map(s => (
                  <tr key={s.id}>
                    <td className="mono">{s.qrId}</td>
                    <td className="mono">{s.pin}</td>
                    <td className="right">{s.scanCount}</td>
                    <td><span className={`badge ${s.status === 1 ? 'success' : s.status === 2 ? 'danger' : 'secondary'}`}>{s.statusText}</span></td>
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

function BatchGenerateModal({ onClose, onSaved }) {
  const [f, setF] = useState({ productId: '', productName: '', lotNo: `LOT-${todayIso().replace(/-/g, '')}`, mfgDate: todayIso(), quantity: 20 })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!f.productId) return setErr('Vui lòng chọn Sản phẩm qua Popup.')
    setSaving(true)
    try {
      await api.batchGenerate({ productId: Number(f.productId), lotNo: f.lotNo, mfgDate: f.mfgDate, quantity: Number(f.quantity) })
      onSaved()
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Sinh lô tem QR mới (StampBatch)" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="gen-batch-form" className="btn" disabled={saving}>{saving ? 'Đang sinh...' : 'Sinh lô tem'}</button>
      </>
    }>
      <form id="gen-batch-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <PickerField
            label="Sản phẩm (Popup chọn ID)"
            type="productId"
            required
            value={f.productId}
            onChange={v => setF(p => ({ ...p, productId: v }))}
            onPickRow={row => setF(p => ({ ...p, productId: String(getPropCI(row, 'id') || ''), productName: getPropCI(row, 'name') || '' }))}
          />
          <div><label>Tên sản phẩm</label><input value={f.productName} readOnly placeholder="Tự điền khi chọn SP" /></div>
          <div><label>Số lô sản xuất</label><input value={f.lotNo} onChange={e => setF(p => ({ ...p, lotNo: e.target.value }))} /></div>
          <div><label>Ngày sản xuất</label><input type="date" value={f.mfgDate} onChange={e => setF(p => ({ ...p, mfgDate: e.target.value }))} /></div>
          <div><label>Số lượng tem QR *</label><input type="number" min="1" max="5000" required value={f.quantity} onChange={e => setF(p => ({ ...p, quantity: e.target.value }))} /></div>
        </div>
      </form>
    </Modal>
  )
}

function GenTimesTab({ flash }) {
  const [rows, setRows] = useState([])
  const [summary, setSummary] = useState(null)
  const [q, setQ] = useState('')
  const [showCreate, setShowCreate] = useState(false)

  const load = async () => {
    try {
      const [g, s] = await Promise.all([api.genTimes({ q }), api.trademarkSummary()])
      setRows(g.items); setSummary(s)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  const del = async (id) => {
    try { await api.genTimesDelete(id); flash(true, 'Đã xóa đợt sinh tem.'); load() }
    catch (e) { flash(false, e.message) }
  }

  return (
    <div>
      {summary && (
        <div className="filter-bar" style={{ justifyContent: 'space-between' }}>
          <span>Tổng gói cấp phép: <b>{fmtNum(summary.totalLicenseQty ?? summary.qtyLicense ?? 0)}</b></span>
          <span>Đã sinh: <b>{fmtNum(summary.totalGenerated ?? 0)}</b></span>
          <span>Còn lại: <b>{fmtNum(summary.totalRemaining ?? 0)}</b></span>
        </div>
      )}
      <div className="toolbar">
        <input style={{ minWidth: 220 }} placeholder="Tìm số đợt / mã SP..." value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && load()} />
        <button type="button" className="btn gray sm" onClick={load}>Tìm kiếm</button>
        <div className="sp" />
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo đợt sinh tem InBrand</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Số đợt sinh</th><th>Mã SP</th><th>Tên sản phẩm</th><th>Mẫu tem</th><th>Loại QR</th><th className="right">SL</th><th>Lô SX</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Chưa có đợt sinh tem.</td></tr>}
            {rows.map(g => (
              <tr key={g.id}>
                <td className="mono"><b>{g.genTimesNo}</b></td>
                <td className="mono">{g.productCode}</td>
                <td>{g.productName}</td>
                <td className="mono">{g.printTempCode || '—'}</td>
                <td><span className="pill">{g.qrType}</span></td>
                <td className="right">{fmtNum(g.qty)}</td>
                <td className="mono">{g.productionLotNo || '—'}</td>
                <td><button type="button" className="btn danger xs" onClick={() => del(g.id)}>Xóa</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {showCreate && <GenTimesModal onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); flash(true, 'Đã tạo đợt sinh tem InBrand!'); load() }} />}
    </div>
  )
}

function GenTimesModal({ onClose, onSaved }) {
  const [f, setF] = useState({
    genTimesNo: `GT-${Date.now().toString().slice(-6)}`,
    productCode: '', productName: '', printTempCode: '', qrType: 'QR', flagPIN: '1',
    qty: 50, productionLotNo: `LSX-${todayIso().replace(/-/g, '')}`, productionDate: todayIso(), remark: ''
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!f.productCode) return setErr('Vui lòng chọn Sản phẩm.')
    setSaving(true)
    try {
      await api.genTimesCreate({ ...f, qty: Number(f.qty) })
      onSaved()
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Đợt sinh tem InBrand (Inv_GenTimes)" size="wide" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="gt-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Tạo đợt sinh tem'}</button>
      </>
    }>
      <form id="gt-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Số đợt sinh *</label><input required value={f.genTimesNo} onChange={e => setF(p => ({ ...p, genTimesNo: e.target.value }))} /></div>
          <PickerField
            label="Sản phẩm"
            type="product"
            required
            value={f.productCode}
            onChange={v => setF(p => ({ ...p, productCode: v }))}
            onPickRow={r => setF(p => ({ ...p, productCode: getPropCI(r, 'productCode') || '', productName: getPropCI(r, 'productName') || getPropCI(r, 'name') || '' }))}
          />
          <div><label>Tên sản phẩm</label><input value={f.productName} onChange={e => setF(p => ({ ...p, productName: e.target.value }))} /></div>
          <PickerField label="Mẫu tem in" type="printTemp" value={f.printTempCode} onChange={v => setF(p => ({ ...p, printTempCode: v }))} />
          <div>
            <label>Loại mã QR</label>
            <select value={f.qrType} onChange={e => setF(p => ({ ...p, qrType: e.target.value }))}>
              <option value="QR">QR Code</option>
              <option value="BOX">QR Thùng/Hộp</option>
              <option value="SERIAL">Serial</option>
            </select>
          </div>
          <div><label>Số lượng tem *</label><input type="number" min="1" required value={f.qty} onChange={e => setF(p => ({ ...p, qty: e.target.value }))} /></div>
          <div><label>Số lô SX</label><input value={f.productionLotNo} onChange={e => setF(p => ({ ...p, productionLotNo: e.target.value }))} /></div>
          <div><label>Ngày SX</label><input type="date" value={f.productionDate} onChange={e => setF(p => ({ ...p, productionDate: e.target.value }))} /></div>
          <div><label>Ghi chú</label><input value={f.remark} onChange={e => setF(p => ({ ...p, remark: e.target.value }))} /></div>
        </div>
      </form>
    </Modal>
  )
}

function SecretsBoxesTab({ flash }) {
  const [secrets, setSecrets] = useState([])
  const [boxes, setBoxes] = useState([])
  const [boxQty, setBoxQty] = useState(5)

  const load = async () => {
    try {
      const [s, b] = await Promise.all([api.invSecrets({ recordcount: 50 }), api.invBoxes({ qty: 50 })])
      setSecrets(s.items); setBoxes(b.items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  const genBoxes = async () => {
    try {
      await api.invBoxGenerate({ qty: Number(boxQty) || 5, remark: 'Sinh từ SPA' })
      flash(true, `Đã sinh ${boxQty} mã thùng/hộp mới!`)
      load()
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 16 }}>
      <div>
        <div className="section-h"><span>Tem bí mật (Inv_InventorySecret · {secrets.length})</span></div>
        <div className="table-wrap" style={{ maxHeight: 380, overflowY: 'auto' }}>
          <table>
            <thead><tr><th>SerialNo</th><th>SecretNo</th><th>Đợt sinh</th><th>Đã dùng</th></tr></thead>
            <tbody>
              {secrets.map(s => (
                <tr key={s.id}>
                  <td className="mono">{s.serialNo}</td>
                  <td className="mono">{s.secretNo}</td>
                  <td className="mono">{s.genTimesNo || '—'}</td>
                  <td><StatusBadge value={s.flagUsed} /></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
      <div>
        <div className="section-h">
          <span>Thùng / Hộp (Inv_InventoryBox · {boxes.length})</span>
          <div className="row">
            <input type="number" style={{ width: 68 }} min="1" max="100" value={boxQty} onChange={e => setBoxQty(e.target.value)} />
            <button type="button" className="btn sm" onClick={genBoxes}>+ Sinh hộp</button>
          </div>
        </div>
        <div className="table-wrap" style={{ maxHeight: 380, overflowY: 'auto' }}>
          <table>
            <thead><tr><th>BoxNo</th><th>QR_BoxNo</th><th>Ghép</th><th>Đã dùng</th></tr></thead>
            <tbody>
              {boxes.map(b => (
                <tr key={b.id}>
                  <td className="mono">{b.boxNo}</td>
                  <td className="mono">{b.qR_BoxNo}</td>
                  <td><StatusBadge value={b.flagMap} /></td>
                  <td><StatusBadge value={b.flagUsed} /></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  )
}

function PrintTempBkTab({ flash }) {
  const [rows, setRows] = useState([])
  const [q, setQ] = useState('')
  const [showCreate, setShowCreate] = useState(false)
  const [editItem, setEditItem] = useState(null)

  const load = async (kw = q) => {
    try {
      const r = await api.printTempsBkList({ q: kw, page: 0, pageSize: 50 })
      setRows(r.items || [])
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  return (
    <div>
      <div className="toolbar">
        <input style={{ minWidth: 240 }} placeholder="Tìm mã mẫu / tên mẫu tem..." value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && load()} />
        <button type="button" className="btn gray sm" onClick={() => load()}>Tìm kiếm</button>
        <div className="sp" />
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo mẫu tem mới</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã mẫu tem</th><th>Tên mẫu tem</th><th>Loại tem</th><th>Chất liệu</th><th>PIN phủ cào</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Chưa có mẫu tem in.</td></tr>}
            {rows.map(r => (
              <tr key={r.id}>
                <td className="mono"><b>{r.printTempCode}</b></td>
                <td>{r.printTempName || r.printTempDesc}</td>
                <td className="mono">{r.tempType || '—'}</td>
                <td>{r.stampMaterial || '—'}</td>
                <td><StatusBadge value={r.flagPIN} /></td>
                <td><StatusBadge value={r.printTempStatus} /></td>
                <td><button type="button" className="btn ghost xs" onClick={() => setEditItem(r)}>Chi tiết / Sửa</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {showCreate && (
        <PrintTempBkModal onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); flash(true, 'Đã tạo mẫu tem in mới!'); load() }} />
      )}
      {editItem && (
        <PrintTempBkModal item={editItem} onClose={() => setEditItem(null)} onSaved={() => { setEditItem(null); flash(true, 'Đã cập nhật mẫu tem in!'); load() }} />
      )}
    </div>
  )
}

function PrintTempBkModal({ item, onClose, onSaved }) {
  const isEdit = Boolean(item)
  const [f, setF] = useState({
    printTempCode: item?.printTempCode || `TMP-${Date.now().toString().slice(-6)}`,
    printTempName: item?.printTempName || '',
    tempType: item?.tempType || 'TEM40X30',
    stampMaterial: item?.stampMaterial || 'Decal vỡ chống bóc',
    flagPIN: item?.flagPIN || '1',
    remark: item?.remark || '',
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      if (isEdit) await api.printTempBkUpdate(item.id, f)
      else await api.printTempBkCreate(f)
      onSaved()
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title={isEdit ? `Cập nhật mẫu tem ${f.printTempCode}` : 'Tạo mới mẫu tem in'} onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="pt-bk-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu mẫu tem'}</button>
      </>
    }>
      <form id="pt-bk-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Mã mẫu tem *</label><input required readOnly={isEdit} value={f.printTempCode} onChange={e => setF(p => ({ ...p, printTempCode: e.target.value }))} /></div>
          <div><label>Tên mẫu tem *</label><input required value={f.printTempName} onChange={e => setF(p => ({ ...p, printTempName: e.target.value }))} /></div>
          <div>
            <label>Loại kích thước tem</label>
            <select value={f.tempType} onChange={e => setF(p => ({ ...p, tempType: e.target.value }))}>
              <option value="TEM40X30">TEM40X30 (40x30mm)</option>
              <option value="TEM25X25">TEM25X25 (25x25mm)</option>
              <option value="TEM50X30">TEM50X30 (50x30mm)</option>
            </select>
          </div>
          <div><label>Chất liệu tem</label><input value={f.stampMaterial} onChange={e => setF(p => ({ ...p, stampMaterial: e.target.value }))} /></div>
          <div>
            <label>Có PIN phủ cào</label>
            <select value={f.flagPIN} onChange={e => setF(p => ({ ...p, flagPIN: e.target.value }))}>
              <option value="1">Có mã PIN (1)</option>
              <option value="0">Không có PIN (0)</option>
            </select>
          </div>
          <div><label>Ghi chú</label><input value={f.remark} onChange={e => setF(p => ({ ...p, remark: e.target.value }))} /></div>
        </div>
      </form>
    </Modal>
  )
}
