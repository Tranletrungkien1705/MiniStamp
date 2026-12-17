/**
 * ToolSupportAndDvpPage.jsx — Bộ 13 Công cụ Kỹ thuật eTem (ToolSupportEtem), Sản xuất DVP & Đóng Block (PackBlockSamePrd).
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api, fmtDateTime, fmtNum } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Pager, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function ToolSupportAndDvpPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const qTab = searchParams.get('tab')
  const [tab, setTabState] = useState(() => (['tools', 'dvp', 'mfg', 'blocks'].includes(qTab) ? qTab : 'tools'))
  const setTab = (t) => {
    setTabState(t)
    setSearchParams(t === 'tools' ? {} : { tab: t }, { replace: true })
  }
  useEffect(() => {
    if (qTab && ['tools', 'dvp', 'mfg', 'blocks'].includes(qTab)) setTabState(qTab)
  }, [qTab])
  const [msg, setMsg] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 5000) }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <Icon name="wrench" size={18} />
            Công cụ Kỹ thuật eTem (13 Tools) · Sản xuất DVP &amp; Đóng Block
          </h2>
          <div className="muted">Vận hành 13 công cụ ToolSupportEtem (CRC, HashPIN, Sync ELTS, Neutral, AutoCreatePXK, Firebase), tồn kho DVP, theo dõi Line/Ca &amp; Đóng Block</div>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'tools' ? 'active' : ''}`} onClick={() => setTab('tools')}>1. 13 Công cụ ToolSupportEtem &amp; Sửa lỗi</button>
        <button type="button" className={`tab-btn ${tab === 'dvp' ? 'active' : ''}`} onClick={() => setTab('dvp')}>2. Kho DVP &amp; Tồn Tem General</button>
        <button type="button" className={`tab-btn ${tab === 'mfg' ? 'active' : ''}`} onClick={() => setTab('mfg')}>3. Sản xuất Tem theo Line/Ca</button>
        <button type="button" className={`tab-btn ${tab === 'blocks' ? 'active' : ''}`} onClick={() => setTab('blocks')}>4. Đóng Block cùng SP &amp; hỗn hợp</button>
      </div>

      {tab === 'tools' && <ToolSupportTab flash={flash} />}
      {tab === 'dvp' && <DvpInventoryTab flash={flash} />}
      {tab === 'mfg' && <ManufacturedIdTab flash={flash} />}
      {tab === 'blocks' && <PackBlockTab flash={flash} />}
    </div>
  )
}

function ToolSupportTab({ flash }) {
  const [catalog, setCatalog] = useState([])
  const [logs, setLogs] = useState([])
  const [serialRes, setSerialRes] = useState([])
  const [rangeQ, setRangeQ] = useState({ batchCode: '', from: '', to: '' })
  const [repair, setRepair] = useState({ qrId: '', action: 'RESET_PIN_LOCK', newPhone: '' })
  const [busyTool, setBusyTool] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)

  const load = async () => {
    try {
      const [c, l] = await Promise.all([api.toolSupportCatalog(), api.toolSupportLogs()])
      setCatalog(c.items); setLogs(l.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: '13 Công cụ ToolSupportEtem',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh mục 13 Công cụ Kỹ thuật eTem & Nhật ký Thực thi',
      subtitle: `${catalog.length} công cụ · ${logs.length} nhật ký`,
      fileName: 'MiniStamp-ToolSupport13',
      columns: [
        { key: 'toolCode', label: 'Mã công cụ' },
        { key: 'toolName', label: 'Tên công cụ' },
        { key: 'category', label: 'Phân loại' },
        { key: 'description', label: 'Mô tả' },
      ],
      rows: catalog,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh mục 13 Công cụ Kỹ thuật eTem',
      subtitle: `${catalog.length} công cụ`,
      fileName: 'MiniStamp-ToolSupport13',
      columns: [
        { key: 'toolCode', label: 'Mã công cụ' },
        { key: 'toolName', label: 'Tên công cụ' },
        { key: 'category', label: 'Phân loại' },
      ],
      rows: catalog,
    }),
  }, [catalog, logs])

  const runTool = async (toolCode) => {
    setBusyTool(toolCode)
    try {
      const r = await api.toolSupportExecute({ toolCode, targetScope: 'ALL' })
      flash(true, `${r.toolCode}: ${r.resultSummary}`)
      load()
    } catch (e) { flash(false, e.message) }
    finally { setBusyTool('') }
  }

  const lookupRange = async (e) => {
    e.preventDefault()
    try {
      const r = await api.toolSupportLookupSerialRange(rangeQ)
      setSerialRes(r.items)
      if (r.items?.[0] && !repair.qrId) setRepair(p => ({ ...p, qrId: r.items[0].qrId }))
      flash(true, `Tìm thấy ${r.items.length} tem kèm mã kiểm CRC32.`)
    } catch (err) { flash(false, err.message) }
  }

  const doRepair = async (e) => {
    e.preventDefault()
    try {
      const r = await api.toolSupportRepairActivation(repair)
      flash(true, r.detail)
      load()
    } catch (err) { flash(false, err.message) }
  }

  const pagedLogs = useMemo(() => logs.slice((page - 1) * pageSize, page * pageSize), [logs, page, pageSize])

  return (
    <div>
      <div className="kpi-grid" style={{ marginBottom: 16 }}>
        {catalog.map(t => (
          <div key={t.toolCode} className="card" style={{ marginBottom: 0 }}>
            <div className="row" style={{ justifyContent: 'space-between', marginBottom: 6 }}>
              <span className="pill">{t.category}</span>
              <span className="mono muted" style={{ fontSize: 11 }}>{t.toolCode}</span>
            </div>
            <h4 style={{ margin: '4px 0', fontSize: 14 }}>{t.toolName}</h4>
            <p className="muted" style={{ fontSize: 12, margin: '4px 0 10px', minHeight: 34 }}>{t.description}</p>
            <button type="button" className="btn xs" disabled={busyTool === t.toolCode} onClick={() => runTool(t.toolCode)}>
              {busyTool === t.toolCode ? 'Đang chạy...' : 'Thực thi Tool'}
            </button>
          </div>
        ))}
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: '1.15fr 1fr', gap: 16, marginBottom: 16 }}>
        <div className="card" style={{ marginBottom: 0, background: '#f8fafc' }}>
          <div className="section-h" style={{ marginTop: 0 }}><span>Tra cứu Dải Serial &amp; Mã CRC32</span></div>
          <form onSubmit={lookupRange} className="filter-bar">
            <div className="f-item"><label>Mã lô</label><input value={rangeQ.batchCode} onChange={e => setRangeQ(p => ({ ...p, batchCode: e.target.value }))} placeholder="VD: BATCH-001" /></div>
            <div className="f-item"><label>Từ QrId</label><input value={rangeQ.from} onChange={e => setRangeQ(p => ({ ...p, from: e.target.value }))} /></div>
            <div className="f-item"><label>Đến QrId</label><input value={rangeQ.to} onChange={e => setRangeQ(p => ({ ...p, to: e.target.value }))} /></div>
            <button type="submit" className="btn sm">Tra cứu CRC</button>
          </form>
          {serialRes.length > 0 && (
            <div className="table-wrap" style={{ maxHeight: 220, overflowY: 'auto' }}>
              <table>
                <thead><tr><th>QrId</th><th>PIN</th><th>CRC32</th><th>Trạng thái</th><th>Quét</th></tr></thead>
                <tbody>
                  {serialRes.slice(0, 20).map(s => (
                    <tr key={s.id} className="clickable" onClick={() => setRepair(p => ({ ...p, qrId: s.qrId }))}>
                      <td className="mono"><b>{s.qrId}</b></td>
                      <td className="mono">{s.pin}</td>
                      <td className="mono">{s.crc32}</td>
                      <td><StatusBadge value={s.status} /></td>
                      <td className="mono right">{s.scanCount}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>

        <div className="card" style={{ marginBottom: 0, background: '#f8fafc' }}>
          <div className="section-h" style={{ marginTop: 0 }}><span>Sửa lỗi Kích hoạt &amp; Mở khóa PIN Tem</span></div>
          <form onSubmit={doRepair} className="form-grid">
            <div><label>Mã QR cần sửa *</label><input required value={repair.qrId} onChange={e => setRepair(p => ({ ...p, qrId: e.target.value }))} placeholder="Chọn ở bảng bên hoặc nhập QrId" /></div>
            <div>
              <label>Thao tác sửa lỗi</label>
              <select value={repair.action} onChange={e => setRepair(p => ({ ...p, action: e.target.value }))}>
                <option value="RESET_PIN_LOCK">RESET_PIN_LOCK (Mở khóa nhập sai PIN)</option>
                <option value="UPDATE_PHONE">UPDATE_PHONE (Đổi SĐT bảo hành)</option>
                <option value="RESET_TO_GENERATED">RESET_TO_GENERATED (Đặt lại chưa kích hoạt)</option>
              </select>
            </div>
            <div><label>SĐT mới (nếu đổi SĐT)</label><input value={repair.newPhone} onChange={e => setRepair(p => ({ ...p, newPhone: e.target.value }))} /></div>
            <div style={{ display: 'flex', alignItems: 'flex-end' }}>
              <button type="submit" className="btn sm">Thực hiện Sửa tem</button>
            </div>
          </form>
        </div>
      </div>

      <div className="section-h"><span>Nhật ký thực thi ToolSupportEtem ({logs.length})</span></div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã Tool</th><th>Tên công cụ</th><th>Phạm vi</th><th className="right">Số bản ghi</th><th>Trạng thái</th><th>Kết quả</th><th>Thời gian</th></tr></thead>
          <tbody>
            {pagedLogs.map(l => (
              <tr key={l.id}>
                <td className="mono"><b>{l.toolCode}</b></td>
                <td>{l.toolName}</td>
                <td className="mono">{l.targetScope}</td>
                <td className="right mono">{fmtNum(l.affectedCount)}</td>
                <td><StatusBadge value={l.status} /></td>
                <td>{l.resultSummary}</td>
                <td className="muted">{fmtDateTime(l.executedDTimeUTC)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={logs.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
    </div>
  )
}

function DvpInventoryTab({ flash }) {
  const [overview, setOverview] = useState(null)
  const [outForm, setOutForm] = useState({ productCode: 'PRD.SP001', invCode: 'KHO.HN.A01', qtyOut: 100, customerCode: 'KH001', remark: 'Xuất DVP điều chuyển' })

  const load = async () => {
    try { setOverview(await api.dvpBalance({})) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Kho DVP & Tồn Tem General',
    onExcel: () => api.exportScreenExcel({
      title: 'Bảng Kê Tồn Tem DVP & General',
      subtitle: `Tổng tồn: ${overview?.totalQtyID || 0}`,
      fileName: 'MiniStamp-KhoDVP',
      columns: [
        { key: 'invCode', label: 'Mã kho' },
        { key: 'invLocalCode', label: 'Vị trí' },
        { key: 'productCode', label: 'Mã sản phẩm' },
        { key: 'lotNo', label: 'Số lô' },
        { key: 'qtyID', label: 'SL Tem tồn' },
      ],
      rows: overview?.generalBalances || [],
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Bảng Kê Tồn Tem DVP & General',
      subtitle: `Tổng tồn: ${overview?.totalQtyID || 0}`,
      fileName: 'MiniStamp-KhoDVP',
      columns: [
        { key: 'invCode', label: 'Mã kho' },
        { key: 'productCode', label: 'Mã sản phẩm' },
        { key: 'lotNo', label: 'Số lô' },
        { key: 'qtyID', label: 'SL Tem tồn' },
      ],
      rows: overview?.generalBalances || [],
    }),
  }, [overview])

  const submitOut = async (e) => {
    e.preventDefault()
    try {
      const r = await api.dvpOutSave({ ...outForm, qtyOut: Number(outForm.qtyOut) || 100 })
      flash(true, `Đã lập phiếu xuất DVP ${r.doc?.iF_InvOutNo || r.doc?.IF_InvOutNo}, tồn mới: ${fmtNum(r.updatedBalance)}.`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  return (
    <div>
      {overview && (
        <div className="kpi-grid" style={{ marginBottom: 14 }}>
          <div className="kpi"><div className="k">Tổng tồn tem DVP</div><div className="v">{fmtNum(overview.totalQtyID)}</div></div>
          <div className="kpi"><div className="k">Phiếu nhập gần đây</div><div className="v">{fmtNum((overview.recentIns || []).length)}</div></div>
          <div className="kpi"><div className="k">Phiếu xuất gần đây</div><div className="v">{fmtNum((overview.recentOuts || []).length)}</div></div>
        </div>
      )}

      <form onSubmit={submitOut} className="filter-bar" style={{ background: '#f8fafc' }}>
        <div className="f-item"><label>Mã SP *</label><input required value={outForm.productCode} onChange={e => setOutForm(p => ({ ...p, productCode: e.target.value }))} /></div>
        <div className="f-item"><label>Mã Kho *</label><input required value={outForm.invCode} onChange={e => setOutForm(p => ({ ...p, invCode: e.target.value }))} /></div>
        <div className="f-item"><label>SL xuất</label><input type="number" min="1" value={outForm.qtyOut} onChange={e => setOutForm(p => ({ ...p, qtyOut: e.target.value }))} /></div>
        <div className="f-item"><label>Đại lý nhận</label><input value={outForm.customerCode} onChange={e => setOutForm(p => ({ ...p, customerCode: e.target.value }))} /></div>
        <button type="submit" className="btn sm">Xuất kho DVP &amp; Cập nhật tồn</button>
      </form>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã kho</th><th>Vị trí</th><th>Mã sản phẩm</th><th>Số lô</th><th className="right">SL Tem tồn</th><th>Cập nhật</th></tr></thead>
          <tbody>
            {(overview?.generalBalances || []).map(b => (
              <tr key={b.id}>
                <td className="mono"><b>{b.invCode}</b></td>
                <td className="mono">{b.invLocalCode || '—'}</td>
                <td className="mono"><b>{b.productCode}</b></td>
                <td className="mono">{b.lotNo || '—'}</td>
                <td className="right mono"><b>{fmtNum(b.qtyID)}</b></td>
                <td className="muted">{fmtDateTime(b.logLUDTime)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}

function ManufacturedIdTab({ flash }) {
  const [items, setItems] = useState([])
  const [form, setForm] = useState({ idNo: '', boxNo: 'BOX-2026-01', lineCode: 'LINE-01', shiftCode: 'CA-1', productCode: 'SP001', invCode: 'KHO.TONG' })

  const load = async () => {
    try { setItems((await api.mfgIds({})).items) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Sản xuất Tem theo Line/Ca',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách ID Tem Sản xuất theo Dây chuyền / Ca',
      subtitle: `${items.length} bản ghi`,
      fileName: 'MiniStamp-SanXuatLineCa',
      columns: [
        { key: 'idNo', label: 'ID Tem' },
        { key: 'boxNo', label: 'Số thùng' },
        { key: 'lineCode', label: 'Dây chuyền' },
        { key: 'shiftCode', label: 'Ca SX' },
        { key: 'productCode', label: 'Sản phẩm' },
        { key: 'flagCompleted', label: 'Hoàn tất' },
      ],
      rows: items,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách ID Tem Sản xuất theo Dây chuyền / Ca',
      subtitle: `${items.length} bản ghi`,
      fileName: 'MiniStamp-SanXuatLineCa',
      columns: [
        { key: 'idNo', label: 'ID Tem' },
        { key: 'boxNo', label: 'Số thùng' },
        { key: 'lineCode', label: 'Dây chuyền' },
        { key: 'productCode', label: 'Sản phẩm' },
      ],
      rows: items,
    }),
  }, [items])

  const add = async (e) => {
    e.preventDefault()
    try {
      const r = await api.mfgIdAdd(form)
      flash(true, `Đã nạp ${r.idNo} vào line ${r.lineCode}.`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  return (
    <div>
      <form onSubmit={add} className="filter-bar" style={{ background: '#f8fafc' }}>
        <div className="f-item"><label>Mã ID tem (để trống tự sinh)</label><input value={form.idNo} onChange={e => setForm(p => ({ ...p, idNo: e.target.value }))} /></div>
        <div className="f-item"><label>Số thùng</label><input value={form.boxNo} onChange={e => setForm(p => ({ ...p, boxNo: e.target.value }))} /></div>
        <div className="f-item"><label>Dây chuyền (Line)</label><input value={form.lineCode} onChange={e => setForm(p => ({ ...p, lineCode: e.target.value }))} /></div>
        <div className="f-item"><label>Ca sản xuất</label><input value={form.shiftCode} onChange={e => setForm(p => ({ ...p, shiftCode: e.target.value }))} /></div>
        <button type="submit" className="btn sm">+ Nạp ID sản xuất</button>
      </form>

      <div className="table-wrap">
        <table>
          <thead><tr><th>ID Tem</th><th>Số thùng</th><th>Line / Ca</th><th>Sản phẩm</th><th>Hoàn tất</th><th>Hỏng</th><th>Thời gian</th><th>Thao tác</th></tr></thead>
          <tbody>
            {items.map(m => (
              <tr key={m.id}>
                <td className="mono"><b>{m.idNo}</b></td>
                <td className="mono">{m.boxNo}</td>
                <td className="mono">{m.lineCode} · {m.shiftCode}</td>
                <td className="mono">{m.productCode}</td>
                <td><StatusBadge value={m.flagCompleted === '1' ? 'DONE' : 'IN_PROGRESS'} /></td>
                <td><StatusBadge value={m.flagBroken === '1' ? 'BROKEN' : 'OK'} /></td>
                <td className="muted">{fmtDateTime(m.createdDTimeUTC)}</td>
                <td>
                  <div className="row" style={{ gap: 4 }}>
                    {m.flagCompleted !== '1' && <button type="button" className="btn xs" onClick={() => api.mfgIdComplete(m.idNo).then(() => { flash(true, `Hoàn tất ${m.idNo}`); load() }).catch(e => flash(false, e.message))}>Hoàn tất</button>}
                    {m.flagBroken !== '1' && <button type="button" className="btn gray xs" onClick={() => api.mfgIdBroken({ idNo: m.idNo, brokenReason: 'Lỗi quét camera line SX' }).then(() => { flash(true, `Báo hỏng ${m.idNo}`); load() }).catch(e => flash(false, e.message))}>Báo hỏng</button>}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}

function PackBlockTab({ flash }) {
  const [blocks, setBlocks] = useState([])
  const [form, setForm] = useState({ blockType: 'SAME_PRD', productCode: 'SP001', qty: 24, qtySerial: 24, invCode: 'KHO.TONG', boxNo: 'BOX-2026-01', remark: 'Đóng block chuẩn thùng' })

  const load = async () => {
    try { setBlocks((await api.packBlocks({})).items) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Đóng Block thùng tem',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Đóng Block Thùng Tem',
      subtitle: `${blocks.length} block`,
      fileName: 'MiniStamp-DongBlock',
      columns: [
        { key: 'blockNo', label: 'Mã Block' },
        { key: 'blockType', label: 'Loại' },
        { key: 'productCode', label: 'Sản phẩm' },
        { key: 'boxNo', label: 'Số thùng' },
        { key: 'invCode', label: 'Kho' },
        { key: 'qtySerial', label: 'SL Serial' },
      ],
      rows: blocks,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Đóng Block Thùng Tem',
      subtitle: `${blocks.length} block`,
      fileName: 'MiniStamp-DongBlock',
      columns: [
        { key: 'blockNo', label: 'Mã Block' },
        { key: 'blockType', label: 'Loại' },
        { key: 'productCode', label: 'Sản phẩm' },
        { key: 'qtySerial', label: 'SL Serial' },
      ],
      rows: blocks,
    }),
  }, [blocks])

  const create = async (e) => {
    e.preventDefault()
    try {
      const r = await api.packBlockCreate({ ...form, qty: Number(form.qty) || 1, qtySerial: Number(form.qtySerial) || 1 })
      flash(true, `Đã đóng Block ${r.blockNo} (${r.blockType}).`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  return (
    <div>
      <form onSubmit={create} className="filter-bar" style={{ background: '#f8fafc' }}>
        <div className="f-item">
          <label>Loại Block</label>
          <select value={form.blockType} onChange={e => setForm(p => ({ ...p, blockType: e.target.value }))}>
            <option value="SAME_PRD">SAME_PRD (Cùng sản phẩm)</option>
            <option value="MIX_PRD">MIX_PRD (Hỗn hợp)</option>
          </select>
        </div>
        <div className="f-item"><label>Sản phẩm</label><input value={form.productCode} onChange={e => setForm(p => ({ ...p, productCode: e.target.value }))} /></div>
        <div className="f-item"><label>Số thùng</label><input value={form.boxNo} onChange={e => setForm(p => ({ ...p, boxNo: e.target.value }))} /></div>
        <div className="f-item" style={{ maxWidth: 110 }}><label>SL tem</label><input type="number" value={form.qtySerial} onChange={e => setForm(p => ({ ...p, qtySerial: e.target.value, qty: e.target.value }))} /></div>
        <button type="submit" className="btn sm">+ Đóng Block mới</button>
      </form>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã Block</th><th>Loại</th><th>Sản phẩm</th><th>Số thùng</th><th>Kho</th><th className="right">SL Serial</th><th>Ghi chú</th><th>Cập nhật</th><th>Thao tác</th></tr></thead>
          <tbody>
            {blocks.map(b => (
              <tr key={b.id}>
                <td className="mono"><b>{b.blockNo}</b></td>
                <td><span className="pill">{b.blockType}</span></td>
                <td className="mono">{b.productCode}</td>
                <td className="mono">{b.boxNo || '—'}</td>
                <td className="mono">{b.invCode || '—'}</td>
                <td className="right mono">{fmtNum(b.qtySerial)}</td>
                <td>{b.remark || '—'}</td>
                <td className="muted">{fmtDateTime(b.logLUDTime || b.createDTime)}</td>
                <td>
                  <button type="button" className="btn gray xs" onClick={() => api.packBlockDelete(b.id).then(() => { flash(true, `Đã xóa block ${b.blockNo}`); load() }).catch(e => flash(false, e.message))}>Xóa</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
