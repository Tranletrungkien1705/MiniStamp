/**
 * JobSyncAndIntegrationPage.jsx — Giám sát Đồng bộ Blockchain, ELTS/Elasticsearch, Hàng đợi QueSync & Sự kiện Xuất kho.
 * Bao phủ P0 JobSync (3 workers) + P3 ELTSSyncManual + P3 QueSync.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { api, fmtDateTime, fmtNum } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Pager, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function JobSyncAndIntegrationPage() {
  const [tab, setTab] = useState('jobsync')
  const [msg, setMsg] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 5000) }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <Icon name="layers" size={18} />
            Giám sát Đồng bộ Blockchain · ELTS &amp; Hàng đợi QueSync
          </h2>
          <div className="muted">Điều hành Background Workers đồng bộ Blockchain/Elasticsearch, tự động sinh Sự kiện Xuất kho, ELTSSyncManual và QueSync</div>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'jobsync' ? 'active' : ''}`} onClick={() => setTab('jobsync')}>1. Workers JobSync (Blockchain · ES · Xuất kho)</button>
        <button type="button" className={`tab-btn ${tab === 'elts' ? 'active' : ''}`} onClick={() => setTab('elts')}>2. ELTSSyncManual &amp; Cảnh báo ES</button>
        <button type="button" className={`tab-btn ${tab === 'quesync' ? 'active' : ''}`} onClick={() => setTab('quesync')}>3. Hàng đợi QueSync &amp; Nhật ký</button>
      </div>

      {tab === 'jobsync' && <JobSyncWorkersTab flash={flash} />}
      {tab === 'elts' && <EltsSyncManualTab flash={flash} />}
      {tab === 'quesync' && <QueSyncTab flash={flash} />}
    </div>
  )
}

function JobSyncWorkersTab({ flash }) {
  const [workers, setWorkers] = useState([])
  const [logs, setLogs] = useState([])
  const [filterWorker, setFilterWorker] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [busyCode, setBusyCode] = useState('')

  const load = async (wc = filterWorker) => {
    try {
      const [w, l] = await Promise.all([api.jobSyncWorkers(), api.jobSyncLogs(wc)])
      setWorkers(w.items)
      setLogs(l.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
  }

  useEffect(() => { load('') }, [])

  useVinaPageExport({
    title: 'Workers JobSync (Blockchain · ES)',
    onExcel: () => api.jobSyncExcel(),
    onPdf: () => api.jobSyncPdf(),
  }, [])

  const runNow = async (code) => {
    setBusyCode(code)
    try {
      const r = await api.jobSyncRunWorker(code)
      flash(true, `${code} [${r.runNo}]: ${r.summary}`)
      load(filterWorker)
    } catch (e) { flash(false, e.message) }
    finally { setBusyCode('') }
  }

  const toggle = async (w) => {
    try {
      const nextEnabled = !w.isEnabled
      await api.jobSyncToggleWorker(w.workerCode, nextEnabled)
      flash(true, `Đã ${nextEnabled ? 'BẬT' : 'TẠM DỪNG'} lịch tự động cho ${w.workerCode}.`)
      load(filterWorker)
    } catch (e) { flash(false, e.message) }
  }

  const pagedLogs = useMemo(() => logs.slice((page - 1) * pageSize, page * pageSize), [logs, page, pageSize])

  return (
    <div>
      <div className="kpi-grid" style={{ marginBottom: 16 }}>
        {workers.map(w => (
          <div key={w.workerCode} className="card" style={{ marginBottom: 0 }}>
            <div className="row" style={{ justifyContent: 'space-between', marginBottom: 6 }}>
              <span className="pill mono">{w.workerCode}</span>
              <StatusBadge value={w.isEnabled ? 'ACTIVE' : 'PAUSED'} />
            </div>
            <h3 style={{ margin: '4px 0', fontSize: 15 }}>{w.workerName}</h3>
            <div className="muted" style={{ fontSize: 12, marginBottom: 8 }}>
              Chu kỳ: <b>{w.intervalSeconds}s</b> · Lượt chạy: <b>{fmtNum(w.totalRuns)}</b> · Tổng bản ghi: <b>{fmtNum(w.totalRecordsSynced)}</b>
            </div>
            <div className="muted" style={{ fontSize: 12, marginBottom: 10 }}>
              Lần cuối: {fmtDateTime(w.lastRunDTimeUTC)} · {w.lastMessage || '—'}
            </div>
            <div className="row" style={{ gap: 6 }}>
              <button type="button" className="btn xs" disabled={busyCode === w.workerCode} onClick={() => runNow(w.workerCode)}>
                {busyCode === w.workerCode ? 'Đang chạy...' : 'Chạy đồng bộ ngay'}
              </button>
              <button type="button" className="btn ghost xs" onClick={() => toggle(w)}>
                {w.isEnabled ? 'Tạm dừng' : 'Kích hoạt'}
              </button>
            </div>
          </div>
        ))}
      </div>

      <div className="filter-bar">
        <div className="f-item">
          <label>Lọc nhật ký theo Worker</label>
          <select value={filterWorker} onChange={e => { setFilterWorker(e.target.value); load(e.target.value) }}>
            <option value="">Tất cả Workers</option>
            {workers.map(w => <option key={w.workerCode} value={w.workerCode}>{w.workerCode}</option>)}
          </select>
        </div>
        <button type="button" className="btn ghost sm" onClick={() => load(filterWorker)}>Làm mới</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Worker</th><th>Phiên chạy</th><th>Số lô</th><th>Thành công</th><th>Lỗi</th><th>Blockchain TxHash / Elastic Index</th><th>Trạng thái</th><th>Tóm tắt</th><th>Kết thúc</th></tr></thead>
          <tbody>
            {pagedLogs.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 18 }}>Chưa có lượt chạy nào.</td></tr>}
            {pagedLogs.map(l => (
              <tr key={l.id}>
                <td className="mono"><b>{l.workerCode}</b></td>
                <td className="mono">{l.runNo}</td>
                <td className="right mono">{l.batchCount}</td>
                <td className="right mono">{l.successCount}</td>
                <td className="right mono">{l.errorCount}</td>
                <td className="mono" style={{ fontSize: 11.5 }}>{l.blockChainTxHash || l.elasticIndex || '—'}</td>
                <td><StatusBadge value={l.status} /></td>
                <td>{l.summary}</td>
                <td className="muted">{fmtDateTime(l.finishedDTimeUTC)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={logs.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
    </div>
  )
}

function EltsSyncManualTab({ flash }) {
  const [jobs, setJobs] = useState([])
  const [warnings, setWarnings] = useState([])
  const [scope, setScope] = useState('Inv_InventoryGenID')
  const [actionType, setActionType] = useState('SyncToELTS')
  const [refNoSys, setRefNoSys] = useState('')
  const [targetIndex, setTargetIndex] = useState('inbrand-stamps-v2')

  const load = async () => {
    try {
      const [j, w] = await Promise.all([api.eltsSyncJobs({}), api.eltsWarnings('')])
      setJobs(j.items); setWarnings(w.items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'ELTSSyncManual & Cảnh báo ES',
    onExcel: () => api.exportScreenExcel({
      title: 'Lịch sử Đồng bộ ELTSSyncManual',
      subtitle: `${jobs.length} job sync · ${warnings.length} cảnh báo ES`,
      fileName: 'MiniStamp-ELTSSync',
      columns: [
        { key: 'jobNo', label: 'Mã Job' },
        { key: 'syncScope', label: 'Phạm vi' },
        { key: 'actionType', label: 'Tác vụ' },
        { key: 'recordsProcessed', label: 'Số bản ghi' },
        { key: 'status', label: 'Trạng thái' },
      ],
      rows: jobs,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Lịch sử Đồng bộ ELTSSyncManual',
      subtitle: `${jobs.length} job sync · ${warnings.length} cảnh báo ES`,
      fileName: 'MiniStamp-ELTSSync',
      columns: [
        { key: 'jobNo', label: 'Mã Job' },
        { key: 'syncScope', label: 'Phạm vi' },
        { key: 'actionType', label: 'Tác vụ' },
        { key: 'status', label: 'Trạng thái' },
      ],
      rows: jobs,
    }),
  }, [jobs, warnings])

  const trigger = async (e) => {
    e.preventDefault()
    try {
      const r = await api.eltsSyncTrigger({ syncScope: scope, actionType, refNoSys, targetIndex })
      flash(true, `Đã kích hoạt đồng bộ thủ công ${r.jobNo} (${r.syncScope} · ${r.recordsProcessed} bản ghi).`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  const retry = async (id) => {
    try {
      const r = await api.eltsSyncRetry(id)
      flash(true, `Đã chạy lại job ${r.jobNo} → ${r.status}.`)
      load()
    } catch (e) { flash(false, e.message) }
  }

  const resolveWarn = async (id) => {
    try {
      await api.eltsWarningResolve(id)
      flash(true, 'Đã xử lý cảnh báo đồng bộ ES/ELTS.')
      load()
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div>
      <form onSubmit={trigger} className="filter-bar" style={{ background: '#f8fafc' }}>
        <div className="f-item">
          <label>Phạm vi (SyncScope)</label>
          <select value={scope} onChange={e => setScope(e.target.value)}>
            <option value="Inv_InventoryGenID">Inv_InventoryGenID (Tem QR)</option>
            <option value="Inv_InventoryGenBox">Inv_InventoryGenBox (Thùng/Box)</option>
            <option value="Event_Event">Event_Event (Sự kiện CTE/Xuất kho)</option>
            <option value="Rpt_Inv_InventoryVerifiedIDForSearch">Rpt_Inv_InventoryVerifiedIDForSearch</option>
            <option value="Mst_NNT">Mst_NNT (Doanh nghiệp)</option>
            <option value="Mst_CTE">Mst_CTE (Danh mục CTE)</option>
            <option value="Mst_KDE">Mst_KDE (Danh mục KDE)</option>
            <option value="MstSv_Mst_Network">MstSv_Mst_Network</option>
          </select>
        </div>
        <div className="f-item">
          <label>Loại tác vụ</label>
          <select value={actionType} onChange={e => setActionType(e.target.value)}>
            <option value="SyncToELTS">SyncToELTS (Gửi ELTS)</option>
            <option value="PushToES">PushToES (Đẩy ES Index)</option>
            <option value="Snapshot">Snapshot</option>
          </select>
        </div>
        <div className="f-item"><label>Số chứng từ / Mã tham chiếu</label><input value={refNoSys} onChange={e => setRefNoSys(e.target.value)} placeholder="Để trống nếu đồng bộ theo lô" /></div>
        <div className="f-item"><label>Chỉ mục Elasticsearch</label><input value={targetIndex} onChange={e => setTargetIndex(e.target.value)} /></div>
        <button type="submit" className="btn sm">Kích hoạt Sync thủ công</button>
      </form>

      <div className="section-h" style={{ marginTop: 10 }}><span>Lịch sử Job ELTSSyncManual ({jobs.length})</span></div>
      <div className="table-wrap" style={{ marginBottom: 16 }}>
        <table>
          <thead><tr><th>Mã Job</th><th>Phạm vi</th><th>Tác vụ</th><th>RefNo</th><th>Index ES</th><th className="right">Số bản ghi</th><th>Trạng thái</th><th>Cập nhật</th><th>Thao tác</th></tr></thead>
          <tbody>
            {jobs.map(j => (
              <tr key={j.id}>
                <td className="mono"><b>{j.jobNo}</b></td>
                <td><span className="pill">{j.syncScope}</span></td>
                <td className="mono">{j.actionType}</td>
                <td className="mono">{j.refNoSys || '—'}</td>
                <td className="mono">{j.targetIndex}</td>
                <td className="right mono">{fmtNum(j.recordsProcessed)}</td>
                <td><StatusBadge value={j.status} /></td>
                <td className="muted">{fmtDateTime(j.executedDTimeUTC)}</td>
                <td>
                  <button type="button" className="btn ghost xs" onClick={() => retry(j.id)}>Chạy lại</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="section-h"><span>Cảnh báo đồng bộ Wrn_WarningSyncES ({warnings.length})</span></div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã cảnh báo</th><th>Bảng</th><th>RefNo</th><th>Nội dung cảnh báo</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {warnings.map(w => (
              <tr key={w.id}>
                <td className="mono"><b>{w.warningNo}</b></td>
                <td className="mono">{w.tableCode}</td>
                <td className="mono">{w.refNoSys || '—'}</td>
                <td>{w.message}</td>
                <td><StatusBadge value={w.flagResolved === '1' ? 'RESOLVED' : 'WARNING'} /></td>
                <td>
                  {w.flagResolved !== '1'
                    ? <button type="button" className="btn success xs" onClick={() => resolveWarn(w.id)}>Đánh dấu đã xử lý</button>
                    : <span className="muted">Đã xử lý</span>}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}

function QueSyncTab({ flash }) {
  const [queues, setQueues] = useState([])
  const [logs, setLogs] = useState([])
  const [tableCode, setTableCode] = useState('InvF_InventoryOut')
  const [refNo, setRefNo] = useState('PXK-2026-NEW')
  const [payloadSummary, setPayloadSummary] = useState('Đẩy hàng đợi xuất kho sang ELTS & Blockchain')

  const load = async () => {
    try {
      const [q, l] = await Promise.all([api.queSyncList({}), api.queSyncLogs({})])
      setQueues(q.items); setLogs(l.items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Hàng đợi QueSync & Nhật ký',
    onExcel: () => api.exportScreenExcel({
      title: 'Hàng đợi Đồng bộ QueSync',
      subtitle: `${queues.length} hàng đợi · ${logs.length} nhật ký`,
      fileName: 'MiniStamp-QueSync',
      columns: [
        { key: 'queSyncNo', label: 'Mã Queue' },
        { key: 'tableCode', label: 'Bảng nguồn' },
        { key: 'refNo', label: 'Số chứng từ' },
        { key: 'flagSync', label: 'Sync ES' },
        { key: 'flagSyncBL', label: 'Sync BL' },
        { key: 'payloadSummary', label: 'Tóm tắt Payload' },
      ],
      rows: queues,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Hàng đợi Đồng bộ QueSync',
      subtitle: `${queues.length} hàng đợi · ${logs.length} nhật ký`,
      fileName: 'MiniStamp-QueSync',
      columns: [
        { key: 'queSyncNo', label: 'Mã Queue' },
        { key: 'tableCode', label: 'Bảng nguồn' },
        { key: 'refNo', label: 'Số chứng từ' },
        { key: 'flagSync', label: 'Sync ES' },
      ],
      rows: queues,
    }),
  }, [queues, logs])

  const addQueue = async (e) => {
    e.preventDefault()
    try {
      await api.queSyncCreate({ tableCode, refNo, payloadSummary })
      flash(true, `Đã đưa bản ghi ${tableCode} vào hàng đợi QueSync.`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  const dispatch = async (id) => {
    try {
      const r = await api.queSyncDispatch(id)
      flash(true, `Đã phát tán QueSync ${r.queSyncNo} (ES=${r.flagSync}, BL=${r.flagSyncBL}).`)
      load()
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div>
      <form onSubmit={addQueue} className="filter-bar" style={{ background: '#f8fafc' }}>
        <div className="f-item">
          <label>Bảng nguồn (TableCode)</label>
          <select value={tableCode} onChange={e => setTableCode(e.target.value)}>
            <option value="InvF_InventoryOut">InvF_InventoryOut</option>
            <option value="InvF_InventoryIn">InvF_InventoryIn</option>
            <option value="Inv_InventorySecret">Inv_InventorySecret</option>
            <option value="Event_VerifiedIDInOut">Event_VerifiedIDInOut</option>
            <option value="Mst_Customer">Mst_Customer</option>
            <option value="Mst_Product">Mst_Product</option>
          </select>
        </div>
        <div className="f-item"><label>Số chứng từ (RefNo)</label><input value={refNo} onChange={e => setRefNo(e.target.value)} /></div>
        <div className="f-item" style={{ flex: 2 }}><label>Tóm tắt Payload</label><input value={payloadSummary} onChange={e => setPayloadSummary(e.target.value)} /></div>
        <button type="submit" className="btn sm">+ Đưa vào QueSync</button>
      </form>

      <div className="table-wrap" style={{ marginBottom: 16 }}>
        <table>
          <thead><tr><th>Mã Queue</th><th>Bảng</th><th>RefNo</th><th>Sync ES</th><th>Sync Blockchain</th><th>Payload</th><th>Thời gian</th><th>Thao tác</th></tr></thead>
          <tbody>
            {queues.map(q => (
              <tr key={q.id}>
                <td className="mono"><b>{q.queSyncNo}</b></td>
                <td className="mono">{q.tableCode}</td>
                <td className="mono">{q.refNo}</td>
                <td><StatusBadge value={q.flagSync === '1' ? 'SYNCED' : 'PENDING'} /></td>
                <td><StatusBadge value={q.flagSyncBL === '1' ? 'SYNCED' : 'PENDING'} /></td>
                <td>{q.payloadSummary}</td>
                <td className="muted">{fmtDateTime(q.logLUDTimeUTC)}</td>
                <td>
                  <button type="button" className="btn xs" onClick={() => dispatch(q.id)}>Phát tán ngay</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="section-h"><span>Nhật ký MstSv_QueSync_Log ({logs.length})</span></div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã Queue</th><th>Bảng</th><th className="right">SL sửa lỗi</th><th>Kết quả</th><th>Chi tiết</th><th>Thời gian</th></tr></thead>
          <tbody>
            {logs.map(l => (
              <tr key={l.id}>
                <td className="mono"><b>{l.queSyncNo}</b></td>
                <td className="mono">{l.tableCode}</td>
                <td className="right mono">{l.qtyFix}</td>
                <td><StatusBadge value={l.flagFixSuccess === '1' ? 'SUCCESS' : 'PENDING'} /></td>
                <td className="mono" style={{ fontSize: 11.5 }}>{l.fixErrorDetail || l.errorDetail || 'Đồng bộ thành công'}</td>
                <td className="muted">{fmtDateTime(l.fixSyncDTimeUTC || l.logLUDTimeUTC)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
