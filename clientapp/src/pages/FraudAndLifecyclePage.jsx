import React, { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api, fmtDate, fmtDateTime, fmtNum } from '../api'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'
import { Flash, Modal, Pager, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const LIFECYCLE_STEPS = ['Generated', 'Printed', 'AssignedToOutbound', 'ActivatedByCustomer']

export default function FraudAndLifecyclePage() {
  const [searchParams] = useSearchParams()
  const qTab = searchParams.get('tab')
  const [tab, setTab] = useState(() => (['alerts', 'lifecycle', 'warranties', 'bi'].includes(qTab) ? qTab : 'alerts'))
  const [msg, setMsg] = useState(null)

  useEffect(() => {
    if (qTab && ['alerts', 'lifecycle', 'warranties', 'bi'].includes(qTab)) {
      setTab(qTab)
    }
  }, [qTab])
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Chống giả GPS · Vòng đời Lô tem QR · Bảo hành ĐT &amp; Fraud BI</h2>
          <div className="muted">Cảnh báo di chuyển bất khả thi (Impossible Travel), lấn vùng đại lý, quản trị vòng đời tem QR và phân tích BI</div>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'alerts' ? 'active' : ''}`} onClick={() => setTab('alerts')}>1. Cảnh báo Chống giả GPS</button>
        <button type="button" className={`tab-btn ${tab === 'lifecycle' ? 'active' : ''}`} onClick={() => setTab('lifecycle')}>2. Vòng đời Lô tem QR</button>
        <button type="button" className={`tab-btn ${tab === 'warranties' ? 'active' : ''}`} onClick={() => setTab('warranties')}>3. Sổ Bảo hành Điện tử</button>
        <button type="button" className={`tab-btn ${tab === 'bi' ? 'active' : ''}`} onClick={() => setTab('bi')}>4. Fraud Analytics BI</button>
      </div>

      {tab === 'alerts' && <FraudAlertsTab flash={flash} />}
      {tab === 'lifecycle' && <BatchLifecycleTab flash={flash} />}
      {tab === 'warranties' && <WarrantiesTab flash={flash} />}
      {tab === 'bi' && <FraudBiTab flash={flash} />}
    </div>
  )
}

function FraudAlertsTab({ flash }) {
  const [rows, setRows] = useState([])
  const [filter, setFilter] = useState({ status: '', severity: '', q: '' })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)

  const load = async (f = filter) => {
    try {
      const r = await api.fraudAlerts(f)
      setRows(r.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Cảnh báo Chống giả GPS',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Cảnh báo Chống giả GPS',
      subtitle: `${rows.length} cảnh báo`,
      fileName: 'MiniStamp-CanhBaoChongGiaGPS',
      columns: [
        { key: 'alertNo', label: 'Mã CB' },
        { key: 'qrId', label: 'QR ID' },
        { key: 'productName', label: 'Sản phẩm' },
        { key: 'alertType', label: 'Loại gian lận' },
        { key: 'severity', label: 'Mức độ' },
        { key: 'riskScore', label: 'Risk' },
        { key: 'status', label: 'Trạng thái' },
      ],
      rows,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Cảnh báo Chống giả GPS',
      subtitle: `${rows.length} cảnh báo`,
      fileName: 'MiniStamp-CanhBaoChongGiaGPS',
      columns: [
        { key: 'alertNo', label: 'Mã CB' },
        { key: 'qrId', label: 'QR ID' },
        { key: 'productName', label: 'Sản phẩm' },
        { key: 'severity', label: 'Mức độ' },
        { key: 'status', label: 'Trạng thái' },
      ],
      rows,
    }),
  }, [rows])

  const resolve = async (id, status) => {
    const note = status === 'CONFIRMED_FAKE' ? 'Xác nhận tem giả qua đối chiếu GPS & thu hồi mã QR'
      : status === 'INVESTIGATING' ? 'Đang cử đội thị trường kiểm tra đại lý' : 'Bỏ qua cảnh báo trùng lặp'
    try {
      const r = await api.resolveFraudAlert(id, { status, note })
      flash(true, r.msg)
      load(filter)
    } catch (e) { flash(false, e.message) }
  }

  const paged = rows.slice((page - 1) * pageSize, page * pageSize)

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item">
          <label>Trạng thái</label>
          <select value={filter.status} onChange={e => setFilter({ ...filter, status: e.target.value })}>
            <option value="">Tất cả</option>
            <option value="OPEN">Cảnh báo mới (OPEN)</option>
            <option value="INVESTIGATING">Đang điều tra</option>
            <option value="CONFIRMED_FAKE">Xác nhận giả</option>
            <option value="DISMISSED">Đã bỏ qua</option>
          </select>
        </div>
        <div className="f-item">
          <label>Mức độ rủi ro</label>
          <select value={filter.severity} onChange={e => setFilter({ ...filter, severity: e.target.value })}>
            <option value="">Tất cả</option>
            <option value="CRITICAL">CRITICAL</option>
            <option value="HIGH">HIGH</option>
            <option value="MEDIUM">MEDIUM</option>
            <option value="LOW">LOW</option>
          </select>
        </div>
        <div className="f-item" style={{ flex: 1.5 }}>
          <label>Tìm Mã CB / QR ID / Sản phẩm</label>
          <input value={filter.q} onChange={e => setFilter({ ...filter, q: e.target.value })} onKeyDown={e => e.key === 'Enter' && load(filter)} placeholder="FRD / QR..." />
        </div>
        <button type="button" className="btn sm" onClick={() => load(filter)}>Lọc cảnh báo</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Mã CB</th>
              <th>QR ID</th>
              <th>Sản phẩm / Lô</th>
              <th>Loại gian lận</th>
              <th>Mức độ</th>
              <th className="right">Risk</th>
              <th>Vùng gán → Quét</th>
              <th>Khoảng cách / Tốc độ</th>
              <th>Trạng thái</th>
              <th>Xử lý</th>
            </tr>
          </thead>
          <tbody>
            {paged.length === 0 && <tr><td colSpan={10} className="center muted" style={{ padding: 18 }}>Chưa có cảnh báo gian lận.</td></tr>}
            {paged.map(a => (
              <tr key={a.id}>
                <td className="mono"><b>{a.alertNo}</b></td>
                <td className="mono">{a.qrId}</td>
                <td>{a.productName || '—'} <div className="muted mono" style={{ fontSize: 11 }}>{a.batchCode || ''}</div></td>
                <td className="mono">{a.alertType}</td>
                <td><StatusBadge value={a.severity} /></td>
                <td className="right mono"><b>{a.riskScore}</b>/100</td>
                <td><span className="mono">{a.assignedAreaCode || '—'}</span> → <b className="mono">{a.detectedArea || '—'}</b></td>
                <td className="mono">{a.distanceKm != null ? `${a.distanceKm} km · ${a.travelSpeedKmh ?? 0} km/h` : '—'}</td>
                <td><StatusBadge value={a.status} /></td>
                <td>
                  <div className="row">
                    {a.status === 'OPEN' && (
                      <button type="button" className="btn warning xs" onClick={() => resolve(a.id, 'INVESTIGATING')}>Điều tra</button>
                    )}
                    {a.status !== 'CONFIRMED_FAKE' && (
                      <button type="button" className="btn danger xs" onClick={() => resolve(a.id, 'CONFIRMED_FAKE')}>Xác nhận giả</button>
                    )}
                    {a.status !== 'DISMISSED' && (
                      <button type="button" className="btn gray xs" onClick={() => resolve(a.id, 'DISMISSED')}>Bỏ qua</button>
                    )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
    </div>
  )
}

function BatchLifecycleTab({ flash }) {
  const [rows, setRows] = useState([])
  const [filter, setFilter] = useState({ lifecycleStatus: '', q: '' })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [assignModal, setAssignModal] = useState(null)

  const load = async (f = filter) => {
    try {
      const r = await api.proBatches(f)
      setRows(r.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Vòng đời Lô tem QR',
    onExcel: () => api.exportScreenExcel({
      title: 'Vòng đời Lô tem QR Chống giả',
      subtitle: `${rows.length} lô tem`,
      fileName: 'MiniStamp-VongDoiLoTem',
      columns: [
        { key: 'code', label: 'Mã lô' },
        { key: 'productName', label: 'Sản phẩm' },
        { key: 'lotNo', label: 'Lô SX' },
        { key: 'lifecycleStatus', label: 'Vòng đời' },
        { key: 'quantity', label: 'SL Tem' },
        { key: 'activatedCount', label: 'Đã KH' },
        { key: 'assignedDealerCode', label: 'Đại lý' },
      ],
      rows,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Vòng đời Lô tem QR Chống giả',
      subtitle: `${rows.length} lô tem`,
      fileName: 'MiniStamp-VongDoiLoTem',
      columns: [
        { key: 'code', label: 'Mã lô' },
        { key: 'productName', label: 'Sản phẩm' },
        { key: 'lifecycleStatus', label: 'Vòng đời' },
        { key: 'quantity', label: 'SL Tem' },
        { key: 'assignedAreaCode', label: 'Khu vực' },
      ],
      rows,
    }),
  }, [rows])

  const doPrint = async (id) => {
    try { const r = await api.markBatchPrinted(id); flash(true, r.msg); load(filter) }
    catch (e) { flash(false, e.message) }
  }

  const doRecall = async (b) => {
    try {
      const r = await api.recallBatch(b.id, { reason: `Thu hồi lô ${b.code} kiểm tra chất lượng`, revokeAllStamps: true })
      flash(true, r.msg)
      load(filter)
    } catch (e) { flash(false, e.message) }
  }

  const paged = rows.slice((page - 1) * pageSize, page * pageSize)

  return (
    <div>
      <WorkflowStepper steps={['1. Generated', '2. Printed', '3. AssignedToOutbound', '4. ActivatedByCustomer']} currentIdx={2} />
      <div className="filter-bar">
        <div className="f-item">
          <label>Trạng thái vòng đời</label>
          <select value={filter.lifecycleStatus} onChange={e => setFilter({ ...filter, lifecycleStatus: e.target.value })}>
            <option value="">Tất cả</option>
            {LIFECYCLE_STEPS.map(s => <option key={s} value={s}>{s}</option>)}
            <option value="Recalled">Recalled (Thu hồi)</option>
          </select>
        </div>
        <div className="f-item" style={{ flex: 1.5 }}>
          <label>Tìm mã lô / sản phẩm</label>
          <input value={filter.q} onChange={e => setFilter({ ...filter, q: e.target.value })} onKeyDown={e => e.key === 'Enter' && load(filter)} />
        </div>
        <button type="button" className="btn sm" onClick={() => load(filter)}>Tìm kiếm</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Mã lô</th>
              <th>Sản phẩm</th>
              <th>Vòng đời</th>
              <th className="right">SL Tem</th>
              <th className="right">Đã KH / Hủy</th>
              <th>Phiếu xuất / Đại lý</th>
              <th>Vùng phân phối</th>
              <th>Chuyển trạng thái</th>
            </tr>
          </thead>
          <tbody>
            {paged.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Chưa có lô tem.</td></tr>}
            {paged.map(b => (
              <tr key={b.id}>
                <td className="mono"><b>{b.code}</b><div className="muted mono" style={{ fontSize: 11 }}>{b.lotNo}</div></td>
                <td>{b.productName || '—'}</td>
                <td><StatusBadge value={b.lifecycleStatus} /></td>
                <td className="right tnum"><b>{fmtNum(b.quantity)}</b></td>
                <td className="right tnum">{b.activatedCount} / <span style={{ color: 'var(--danger)' }}>{b.voidCount}</span></td>
                <td className="mono">{b.assignedOutNo || '—'} {b.assignedDealerCode ? `· ${b.assignedDealerCode}` : ''}</td>
                <td className="mono">{b.assignedAreaCode || 'Toàn quốc'}</td>
                <td>
                  <div className="row">
                    {b.lifecycleStatus === 'Generated' && (
                      <button type="button" className="btn ghost xs" onClick={() => doPrint(b.id)}>Xác nhận In</button>
                    )}
                    {b.lifecycleStatus !== 'Recalled' && b.lifecycleStatus !== 'Revoked' && (
                      <>
                        <button type="button" className="btn xs" onClick={() => setAssignModal(b)}>Gắn Xuất ĐL</button>
                        <button type="button" className="btn danger xs" onClick={() => doRecall(b)}>Thu hồi</button>
                      </>
                    )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />

      {assignModal && (
        <AssignOutboundModal
          batch={assignModal}
          onClose={() => setAssignModal(null)}
          onSaved={msgText => { setAssignModal(null); flash(true, msgText); load(filter) }}
        />
      )}
    </div>
  )
}

function AssignOutboundModal({ batch, onClose, onSaved }) {
  const [f, setF] = useState({
    invOutNo: batch.assignedOutNo || `PX-QR-${batch.id}`,
    dealerCode: batch.assignedDealerCode || 'KH001',
    areaCode: batch.assignedAreaCode || 'MB',
  })
  const [err, setErr] = useState('')
  const [busy, setBusy] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setBusy(true)
    try {
      const r = await api.assignBatchOutbound(batch.id, f)
      onSaved(r.msg)
    } catch (ex) { setErr(ex.message) }
    finally { setBusy(false) }
  }

  return (
    <Modal title={`Gắn Xuất kho & Địa bàn — Lô ${batch.code}`} onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="assign-out-form" className="btn" disabled={busy}>Lưu phân phối</button>
      </>
    }>
      <form id="assign-out-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Số phiếu xuất kho</label><input required value={f.invOutNo} onChange={e => setF({ ...f, invOutNo: e.target.value })} /></div>
          <div><label>Mã Đại lý phân phối</label><input value={f.dealerCode} onChange={e => setF({ ...f, dealerCode: e.target.value })} /></div>
          <div>
            <label>Khu vực cho phép quét</label>
            <select value={f.areaCode} onChange={e => setF({ ...f, areaCode: e.target.value })}>
              <option value="MB">Miền Bắc (MB)</option>
              <option value="MT">Miền Trung (MT)</option>
              <option value="MN">Miền Nam (MN)</option>
            </select>
          </div>
        </div>
      </form>
    </Modal>
  )
}

function WarrantiesTab({ flash }) {
  const [rows, setRows] = useState([])
  const [q, setQ] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)

  const load = async (kw = q) => {
    try {
      const r = await api.proWarranties({ q: kw })
      setRows(r.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Sổ Kích hoạt Bảo hành Điện tử',
    onExcel: () => api.exportTableExcel({
      title: 'Sổ Kích hoạt Bảo hành Điện tử',
      fileName: 'MiniStamp-BaoHanhDienTu.xlsx',
      headers: ['QR ID', 'Sản phẩm', 'Mã lô', 'SĐT', 'Khách hàng', 'Serial/VIN', 'Ngày KH', 'Hạn BH'],
      rows: rows.map(r => [r.qrId, r.productName, r.batchCode, r.activatedPhone || '', r.warrantyCustomerName || '', r.warrantyVinOrSerial || '', fmtDate(r.activatedAt), fmtDate(r.warrantyEnd)]),
    }),
    onPdf: () => api.exportTablePdf({
      title: 'Sổ Kích hoạt Bảo hành Điện tử',
      fileName: 'MiniStamp-BaoHanhDienTu.pdf',
      headers: ['QR ID', 'Sản phẩm', 'SĐT', 'Khách hàng', 'Ngày KH', 'Hạn BH'],
      rows: rows.slice(0, 200).map(r => [r.qrId, r.productName, r.activatedPhone || '', r.warrantyCustomerName || '', fmtDate(r.activatedAt), fmtDate(r.warrantyEnd)]),
    }),
  }, [rows])

  const paged = rows.slice((page - 1) * pageSize, page * pageSize)

  return (
    <div>
      <div className="toolbar">
        <input style={{ minWidth: 240 }} value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && load()} placeholder="Tìm QR / SĐT / Khách hàng / Serial..." />
        <button type="button" className="btn sm" onClick={() => load()}>Tìm kiếm</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>QR ID</th>
              <th>Sản phẩm</th>
              <th>Mã lô / SX</th>
              <th>Khách hàng</th>
              <th>SĐT kích hoạt</th>
              <th>Serial / VIN</th>
              <th>Ngày kích hoạt</th>
              <th>Hạn bảo hành</th>
              <th className="right">Lượt quét</th>
            </tr>
          </thead>
          <tbody>
            {paged.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 18 }}>Chưa có bản ghi kích hoạt bảo hành.</td></tr>}
            {paged.map(w => (
              <tr key={w.id}>
                <td className="mono"><b>{w.qrId}</b></td>
                <td>{w.productName}</td>
                <td className="mono">{w.batchCode} · {w.lotNo}</td>
                <td>{w.warrantyCustomerName || '—'}</td>
                <td className="mono">{w.activatedPhone || '—'}</td>
                <td className="mono">{w.warrantyVinOrSerial || '—'}</td>
                <td>{fmtDateTime(w.activatedAt)}</td>
                <td><span className="badge success">{fmtDate(w.warrantyEnd)}</span></td>
                <td className="right">{w.scanCount}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
    </div>
  )
}

function FraudBiTab({ flash }) {
  const [bi, setBi] = useState(null)
  const [areaCode, setAreaCode] = useState('')

  const load = async (ac = areaCode) => {
    try { setBi(await api.fraudAnalyticsBi({ areaCode: ac })) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Fraud Analytics BI',
    onExcel: () => api.exportFraudBiExcel(areaCode),
    onPdf: () => api.exportFraudBiPdf(areaCode),
  }, [areaCode])

  if (!bi) return <div className="muted center" style={{ padding: 24 }}>Đang tổng hợp Fraud BI...</div>

  return (
    <div>
      <div className="toolbar">
        <select style={{ width: 220 }} value={areaCode} onChange={e => { setAreaCode(e.target.value); load(e.target.value) }}>
          <option value="">Toàn quốc (Tất cả khu vực)</option>
          <option value="MB">Miền Bắc (MB)</option>
          <option value="MT">Miền Trung (MT)</option>
          <option value="MN">Miền Nam (MN)</option>
        </select>
      </div>

      <div className="kpi-grid">
        <div className="kpi"><span className="kpi-label">Cảnh báo đang mở</span><div className="kpi-val">{fmtNum(bi.openAlertsCount)}</div><div className="kpi-sub"><span>Critical/High: {bi.criticalAlertsCount}</span></div></div>
        <div className="kpi"><span className="kpi-label">Impossible Travel GPS</span><div className="kpi-val">{fmtNum(bi.impossibleTravelCount)}</div><div className="kpi-sub"><span>Lấn vùng: {bi.geoAnomalyCount}</span></div></div>
        <div className="kpi"><span className="kpi-label">Xác nhận Tem giả</span><div className="kpi-val">{fmtNum(bi.confirmedFakeCount)}</div><div className="kpi-sub"><span>Tem thu hồi: {bi.voidOrRecalledCount}</span></div></div>
        <div className="kpi"><span className="kpi-label">Đã kích hoạt BH ĐT</span><div className="kpi-val">{fmtNum(bi.activatedCount)} / {fmtNum(bi.totalStamps)}</div><div className="kpi-sub"><span>Quét 24h: {bi.totalScans24h}</span></div></div>
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 16 }}>
        <div>
          <div className="section-h"><span>Phân bổ Rủi ro theo Khu vực</span></div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>Khu vực</th><th className="right">Tổng CB</th><th className="right">Đang mở</th><th className="right">Giả mạo</th><th className="right">Điểm RR TB</th></tr></thead>
              <tbody>
                {(bi.areaBreakdown || []).length === 0 && <tr><td colSpan={5} className="center muted">Chưa có cảnh báo.</td></tr>}
                {(bi.areaBreakdown || []).map((a, i) => (
                  <tr key={i}>
                    <td className="mono"><b>{a.area}</b></td>
                    <td className="right">{a.totalAlerts}</td>
                    <td className="right">{a.openAlerts}</td>
                    <td className="right">{a.confirmedFake}</td>
                    <td className="right mono">{a.avgRiskScore}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
        <div>
          <div className="section-h"><span>Tem QR bị quét nhiều nhất</span></div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>QR ID</th><th>Sản phẩm</th><th className="right">Lượt quét</th><th>Trạng thái</th></tr></thead>
              <tbody>
                {(bi.topScannedStamps || []).slice(0, 10).map((s, i) => (
                  <tr key={i}>
                    <td className="mono"><b>{s.qrId}</b></td>
                    <td>{s.productName}</td>
                    <td className="right tnum"><b>{s.scanCount}</b></td>
                    <td>{s.status}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  )
}
