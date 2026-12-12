import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { api, exportRowsCsv, fmtDate, fmtDateTime, fmtNum, todayIso } from '../api'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'
import QrZoomModal from '../components/QrZoomModal'
import { Flash, Pager, PickerField, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const QR_ZOOM_TOOLTIP = 'Bấm để phóng to mã QR 360×360px để quét'

export default function StampBatchDetailPage({ mode = 'detail' }) {
  const { id } = useParams()
  const isCreate = mode === 'create' || id === 'new'
  if (isCreate) return <StampBatchCreateFullPage />
  return <StampBatchDetailWorkspace id={Number(id)} />
}

/* ============================================================================
   1. DEDICATED FULL-PAGE CREATE FORM (#/stamp-batches/new)
   ============================================================================ */
function StampBatchCreateFullPage() {
  const nav = useNavigate()
  const [f, setF] = useState({
    productId: '',
    productCode: '',
    productName: '',
    lotNo: `LOT-${todayIso().replace(/-/g, '')}`,
    mfgDate: todayIso(),
    quantity: 30,
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useVinaPageExport({ title: 'Sinh Lô tem QR mới' }, [])

  const submit = async (e) => {
    e.preventDefault()
    setErr('')
    if (!f.productId) return setErr('Vui lòng chọn Sản phẩm qua Popup.')
    const qty = Number(f.quantity) || 0
    if (qty < 1 || qty > 5000) return setErr('Số lượng tem QR phải nằm trong khoảng 1 – 5.000 tem.')
    setSaving(true)
    try {
      const res = await api.batchGenerate({
        productId: Number(f.productId),
        lotNo: f.lotNo.trim(),
        mfgDate: f.mfgDate,
        quantity: qty,
      })
      const createdId = res?.id
      if (createdId) {
        nav(`/stamp-batches/${createdId}`, {
          replace: true,
          state: { flash: `Đã sinh lô tem QR mới (${fmtNum(qty)} tem QR + PIN) thành công!` },
        })
      } else {
        nav('/stamp-batches', { replace: true })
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
          <Link to="/stamp-batches">Lô tem QR &amp; thiết kế mẫu</Link>
          <span>/</span>
          <strong>Sinh lô tem QR mới</strong>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => nav('/stamp-batches')}>
            ← Quay lại danh sách
          </button>
          <button type="submit" form="batch-create-full-form" className="btn sm" disabled={saving}>
            {saving ? 'Đang sinh lô tem...' : 'Sinh lô tem QR'}
          </button>
        </div>
      </div>

      <div className="inv-hero-card">
        <div className="inv-hero-top">
          <div>
            <div className="inv-hero-title-row">
              <h1 className="inv-hero-title">Sinh Lô tem QR &amp; PIN chống giả mới</h1>
              <span className="badge primary">Toàn màn hình · Tự động cấp QR ID duy nhất &amp; PIN 6 số</span>
            </div>
            <div className="inv-hero-meta">
              <span>Mỗi con tem được gán mã QR định danh toàn cục và mã PIN phủ cào riêng, sẵn sàng in nhãn nhiệt hoặc xuất kho phân phối đại lý.</span>
            </div>
          </div>
          <div className="inv-action-bar">
            <span className="pill">Dự kiến sinh: <b>{fmtNum(Number(f.quantity) || 0)}</b> tem QR</span>
          </div>
        </div>
      </div>

      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

      <form id="batch-create-full-form" onSubmit={submit}>
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Thông tin Lô tem QR phát hành</h2>
              <div className="muted">Chọn sản phẩm gắn tem, nhập số lô sản xuất, ngày sản xuất và số lượng tem cần khởi tạo</div>
            </div>
          </div>

          <div className="form-grid">
            <PickerField
              label="Sản phẩm (Popup chọn ID)"
              type="productId"
              required
              value={f.productId}
              onChange={v => setF(p => ({ ...p, productId: v }))}
              onPickRow={row => setF(p => ({
                ...p,
                productId: String(getPropCI(row, 'id') || ''),
                productCode: getPropCI(row, 'code') || getPropCI(row, 'productCode') || '',
                productName: getPropCI(row, 'name') || getPropCI(row, 'productName') || '',
              }))}
            />
            <div>
              <label>Tên sản phẩm</label>
              <input value={f.productName} readOnly placeholder="Tự động điền khi chọn SP" />
            </div>
            <div>
              <label>Số lô sản xuất (LotNo)</label>
              <input className="mono" value={f.lotNo} onChange={e => setF(p => ({ ...p, lotNo: e.target.value }))} />
            </div>
            <div>
              <label>Ngày sản xuất (NSX)</label>
              <input type="date" value={f.mfgDate} onChange={e => setF(p => ({ ...p, mfgDate: e.target.value }))} />
            </div>
            <div>
              <label>Số lượng tem QR *</label>
              <input type="number" min="1" max="5000" required value={f.quantity} onChange={e => setF(p => ({ ...p, quantity: e.target.value }))} />
            </div>
          </div>

          <div className="row" style={{ marginTop: 16, justifyContent: 'flex-end' }}>
            <button type="button" className="btn gray" onClick={() => nav('/stamp-batches')}>Hủy &amp; Quay lại</button>
            <button type="submit" className="btn" disabled={saving}>
              {saving ? 'Đang sinh lô tem...' : 'Sinh lô tem QR ngay'}
            </button>
          </div>
        </div>
      </form>
    </div>
  )
}

/* ============================================================================
   2. DEDICATED FULL-PAGE DETAIL WORKSPACE (#/stamp-batches/:id)
   ============================================================================ */
function StampBatchDetailWorkspace({ id }) {
  const nav = useNavigate()
  const loc = useLocation()
  const [tab, setTab] = useState('stamps') // stamps | matrix | logs | lifecycle
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [msg, setMsg] = useState(() => (loc.state?.flash ? { ok: true, text: loc.state.flash } : null))

  // Tab 1 & 2 search/filter/pagination
  const [q, setQ] = useState('')
  const [statusFilter, setStatusFilter] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [matrixPage, setMatrixPage] = useState(1)
  const [matrixPageSize, setMatrixPageSize] = useState(24)
  const [copiedQr, setCopiedQr] = useState('')
  const [zoomQr, setZoomQr] = useState(null)

  // Tab 4: Outbound assignment & Recall forms
  const [assignForm, setAssignForm] = useState({ invOutNo: '', dealerCode: '', areaCode: 'MB' })
  const [recallReason, setRecallReason] = useState('')
  const [confirmRevoke, setConfirmRevoke] = useState(false)

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) window.setTimeout(() => setMsg(prev => (prev?.text === text ? null : prev)), 5000)
  }

  const load = useCallback(async () => {
    if (!id || Number.isNaN(id)) return
    setLoading(prev => (data ? prev : true))
    try {
      const res = await api.batchDetail(id)
      setData(res)
      if (res?.batch) {
        setAssignForm(prev => ({
          invOutNo: prev.invOutNo || res.batch.assignedOutNo || '',
          dealerCode: prev.dealerCode || res.batch.assignedDealerCode || '',
          areaCode: prev.areaCode || res.batch.assignedAreaCode || 'MB',
        }))
      }
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }, [id])

  useEffect(() => { load() }, [load])

  const b = data?.batch || null
  const stamps = data?.stamps || []
  const scanLogs = data?.scanLogs || []
  const fraudAlerts = data?.fraudAlerts || []

  const filteredStamps = useMemo(() => {
    const kw = q.trim().toLowerCase()
    return stamps.filter(s => {
      if (statusFilter !== '' && String(s.status) !== statusFilter) return false
      if (!kw) return true
      return (s.qrId || '').toLowerCase().includes(kw)
        || (s.pin || '').toLowerCase().includes(kw)
        || (s.activatedPhone || '').toLowerCase().includes(kw)
        || (s.statusText || '').toLowerCase().includes(kw)
    })
  }, [stamps, q, statusFilter])

  const exportQrPinCsv = () => {
    if (!b || !stamps.length) return
    const origin = window.location.origin
    exportRowsCsv(`LoTem_${b.code}_QR_PIN.csv`, stamps.map(s => ({
      BatchCode: b.code,
      Product: b.product || '',
      LotNo: b.lotNo || '',
      QR_ID: s.qrId,
      PIN: s.pin,
      Verify_URL: `${origin}/#/public-verify?code=${encodeURIComponent(s.qrId)}`,
      ScanCount: s.scanCount,
      ActivatedPhone: s.activatedPhone || '',
      Status: s.statusText,
    })))
  }

  const exportExcel = () => {
    if (!b) return Promise.resolve()
    return api.exportTableExcel({
      title: `LoTem_${b.code}`,
      fileName: `LoTem_${b.code}_QR_PIN.xlsx`,
      headers: ['Mã lô', 'Sản phẩm', 'Số lô SX', 'QR ID', 'PIN', 'Lượt quét', 'SĐT kích hoạt', 'Trạng thái'],
      rows: stamps.map(s => [b.code, b.product || '', b.lotNo || '', s.qrId, s.pin, s.scanCount ?? 0, s.activatedPhone || '', s.statusText]),
    })
  }

  const exportPdf = () => {
    if (!b) return Promise.resolve()
    return api.exportTablePdf({
      title: `DANH SÁCH TEM QR & PIN — LÔ ${b.code}`,
      subtitle: `Sản phẩm: ${b.product || '—'} | Số lô SX: ${b.lotNo || '—'} | SL: ${b.quantity} | Vòng đời: ${b.lifecycleStatus}`,
      fileName: `LoTem_${b.code}_QR_PIN.pdf`,
      headers: ['QR ID', 'PIN', 'Lượt quét', 'SĐT kích hoạt', 'Trạng thái'],
      rows: stamps.slice(0, 200).map(s => [s.qrId, s.pin, s.scanCount ?? 0, s.activatedPhone || '—', s.statusText]),
    })
  }

  useVinaPageExport({
    title: b ? `Lô tem QR ${b.code}` : `Chi tiết Lô tem #${id}`,
    onExcel: b ? () => exportExcel() : undefined,
    onPdf: b ? () => exportPdf() : undefined,
  }, [b?.code, stamps.length])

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

  const copyVerifyLink = async (qrId) => {
    const url = `${window.location.origin}/#/public-verify?code=${encodeURIComponent(qrId)}`
    try {
      if (navigator.clipboard?.writeText) await navigator.clipboard.writeText(url)
      setCopiedQr(qrId)
      window.setTimeout(() => setCopiedQr(prev => (prev === qrId ? '' : prev)), 2000)
    } catch { /* ignore */ }
  }

  const openStampZoom = (s) => setZoomQr({
    qrCode: s.qrId,
    label: s.qrId,
    codeKind: 'QR ID',
    pin: s.pin,
    product: b?.product,
    batchCode: b?.code,
    status: s.status,
    statusText: s.statusText,
  })

  if (loading && !b) {
    return (
      <div className="card">
        <div className="skel" style={{ width: '40%', height: 22, marginBottom: 12 }} />
        <div className="skel" style={{ width: '80%', height: 14, marginBottom: 10 }} />
        <div className="skel" style={{ width: '100%', height: 140 }} />
      </div>
    )
  }

  if (!b) {
    return (
      <div className="card">
        <Flash msg={msg || { ok: false, text: 'Không tìm thấy lô tem QR.' }} />
        <button type="button" className="btn ghost sm" onClick={() => nav('/stamp-batches')}>
          ← Quay lại danh sách Lô tem QR
        </button>
      </div>
    )
  }

  const allVoid = b.quantity > 0 && (b.voided >= b.quantity || b.lifecycleStatus === 'Recalled' || b.lifecycleStatus === 'Revoked')
  const isPrinted = Boolean(b.printedAt) || ['Printed', 'AssignedToOutbound', 'ActivatedByCustomer'].includes(b.lifecycleStatus)
  const stepIdx = allVoid ? 0 : (b.activated > 0 ? 3 : b.assignedOutNo ? 2 : isPrinted ? 1 : 0)
  const openAlerts = fraudAlerts.filter(a => a.status === 'OPEN' || a.status === 'INVESTIGATING').length

  return (
    <div>
      {/* Breadcrumb & Back Navigation */}
      <div className="inv-page-crumb no-print">
        <div className="inv-crumb-trail">
          <Link to="/">MiniStamp</Link>
          <span>/</span>
          <span>Quy trình tem chống giả</span>
          <span>/</span>
          <Link to="/stamp-batches">Lô tem QR &amp; thiết kế mẫu</Link>
          <span>/</span>
          <strong className="mono">{b.code}</strong>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => nav('/stamp-batches')}>
            ← Quay lại danh sách
          </button>
          <button type="button" className="btn ghost sm" onClick={() => nav('/stamp-batches/new')}>
            + Sinh lô tem mới
          </button>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      {/* Executive Hero Header */}
      <div className="inv-hero-card">
        <div className="inv-hero-top">
          <div>
            <div className="inv-hero-title-row">
              <h1 className="inv-hero-title mono">Lô tem QR {b.code}</h1>
              <span className={`badge ${allVoid ? 'danger' : 'success'}`}>
                {allVoid ? 'Đã thu hồi / Vô hiệu' : (b.lifecycleStatus || 'Hiệu lực')}
              </span>
              {openAlerts > 0 && (
                <span className="badge danger">{openAlerts} cảnh báo gian lận</span>
              )}
              {b.assignedAreaCode && (
                <span className="badge info">Vùng gán: {b.assignedAreaCode}</span>
              )}
            </div>
            <div className="inv-hero-meta">
              <span><b>Sản phẩm:</b> {b.product || '—'} {b.productCode ? `(${b.productCode})` : ''}</span>
              <span><b>Số lô SX:</b> <span className="mono">{b.lotNo || '—'}</span></span>
              <span><b>NSX:</b> {fmtDate(b.mfgDate)}</span>
              <span><b>Ngày tạo:</b> {fmtDateTime(b.createdAt)} · {b.createdBy || '—'}</span>
            </div>
          </div>

          <div className="inv-action-bar no-print">
            {!allVoid && !isPrinted && (
              <button
                type="button"
                className="btn sm"
                disabled={busy}
                onClick={() => runAction(() => api.markBatchPrinted(id), `Đã xác nhận in nhãn cho lô ${b.code}!`)}
              >
                ✓ Xác nhận đã in
              </button>
            )}
            <button type="button" className="btn ghost sm" onClick={() => { setTab('matrix'); setTimeout(() => window.print(), 200) }}>
              <Icon name="printer" size={14} /> In nhãn QR
            </button>
            <button type="button" className="btn ghost sm" onClick={() => exportPdf().catch(e => flash(false, e.message))}>
              <Icon name="printer" size={14} /> Tải PDF
            </button>
            <button type="button" className="btn ghost sm" onClick={() => exportExcel().catch(e => flash(false, e.message))}>
              <Icon name="order" size={14} /> Xuất Excel
            </button>
            <button type="button" className="btn ghost sm" onClick={exportQrPinCsv}>
              CSV QR+PIN
            </button>
            {!allVoid && (
              <button type="button" className="btn danger sm" disabled={busy} onClick={() => { setTab('lifecycle'); setConfirmRevoke(true) }}>
                Thu hồi lô tem
              </button>
            )}
          </div>
        </div>
        <div style={{ marginTop: 12 }}>
          <WorkflowStepper steps={['Sinh mã QR/PIN', 'In nhãn tem', 'Xuất kho phân phối', 'Kích hoạt BH ĐT']} currentIdx={stepIdx} />
        </div>
      </div>

      {/* 4 KPI Summary Cards */}
      <div className="kpi-grid">
        <div className="kpi" onClick={() => setTab('stamps')}>
          <div className="kpi-top">
            <span className="kpi-label">Tổng tem QR trong lô</span>
            <span className="kpi-icon"><Icon name="qr" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(b.totalStamps || b.quantity)}</div>
          <div className="kpi-sub">
            <span>Hiển thị {fmtNum(stamps.length)} mã chi tiết</span>
            <span className="delta-up">QR + PIN</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('stamps')}>
          <div className="kpi-top">
            <span className="kpi-label">Đã kích hoạt bảo hành</span>
            <span className="kpi-icon"><Icon name="shield" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(b.activated)}</div>
          <div className="kpi-sub">
            <span>Tỷ lệ: {b.quantity > 0 ? Math.round((b.activated / b.quantity) * 100) : 0}%</span>
            <span className="delta-up">Chính hãng</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('logs')}>
          <div className="kpi-top">
            <span className="kpi-label">Lượt quét &amp; Cảnh báo</span>
            <span className="kpi-icon"><Icon name="search" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(b.totalScans)}</div>
          <div className="kpi-sub">
            <span>{scanLogs.length} nhật ký · {fraudAlerts.length} cảnh báo</span>
            <span className={openAlerts > 0 ? 'delta-down' : 'delta-up'}>{openAlerts > 0 ? `${openAlerts} đang mở` : 'An toàn'}</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('lifecycle')}>
          <div className="kpi-top">
            <span className="kpi-label">Thu hồi &amp; Xuất kho</span>
            <span className="kpi-icon"><Icon name="car" size={17} /></span>
          </div>
          <div className="kpi-val" style={{ fontSize: 20, color: b.voided > 0 ? 'var(--danger)' : undefined }}>
            {fmtNum(b.voided)} vô hiệu
          </div>
          <div className="kpi-sub">
            <span>Phiếu xuất: {b.assignedOutNo || 'Chưa gán'}</span>
            <span className="pill">{b.assignedDealerCode || 'Kho tổng'}</span>
          </div>
        </div>
      </div>

      {/* 4 Full-Width Tabs */}
      <div className="inv-tabs-bar no-print" role="tablist" aria-label="Phân khu chi tiết lô tem QR">
        <button type="button" role="tab" aria-selected={tab === 'stamps'} className={`inv-tab-btn ${tab === 'stamps' ? 'active' : ''}`} onClick={() => setTab('stamps')}>
          <Icon name="qr" size={15} />
          <span>1. Danh sách Tem QR &amp; PIN</span>
          <span className="inv-tab-count">{stamps.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'matrix'} className={`inv-tab-btn ${tab === 'matrix' ? 'active' : ''}`} onClick={() => setTab('matrix')}>
          <Icon name="printer" size={15} />
          <span>2. Lưới in nhãn QR (Print Matrix)</span>
          <span className="inv-tab-count">{filteredStamps.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'logs'} className={`inv-tab-btn ${tab === 'logs' ? 'active' : ''}`} onClick={() => setTab('logs')}>
          <Icon name="shield" size={15} />
          <span>3. Nhật ký quét &amp; Cảnh báo gian lận</span>
          <span className="inv-tab-count">{scanLogs.length + fraudAlerts.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'lifecycle'} className={`inv-tab-btn ${tab === 'lifecycle' ? 'active' : ''}`} onClick={() => setTab('lifecycle')}>
          <Icon name="car" size={15} />
          <span>4. Thu hồi &amp; Xuất kho</span>
        </button>
      </div>

      {/* TAB 1: Searchable, Paginated QR & PIN List */}
      {tab === 'stamps' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Danh sách Tem QR &amp; Mã PIN ({fmtNum(filteredStamps.length)} / {fmtNum(stamps.length)} tem)</h2>
              <div className="muted">Bấm vào bất kỳ hình QR hoặc mã QR ID nào để mở hộp thoại phóng to 360×360px quét trực tiếp bằng camera điện thoại</div>
            </div>
          </div>

          <div className="filter-bar">
            <div className="f-item" style={{ flex: 2, minWidth: 220 }}>
              <label>Tìm QR ID / PIN / SĐT kích hoạt</label>
              <input value={q} onChange={e => { setQ(e.target.value); setPage(1) }} placeholder="Nhập mã QR ID, PIN 6 số, số điện thoại..." />
            </div>
            <div className="f-item" style={{ minWidth: 170 }}>
              <label>Trạng thái tem</label>
              <select value={statusFilter} onChange={e => { setStatusFilter(e.target.value); setPage(1) }}>
                <option value="">Tất cả trạng thái</option>
                <option value="0">Mới sinh / Chưa kích hoạt</option>
                <option value="1">Đã kích hoạt BH</option>
                <option value="2">Vô hiệu / Thu hồi</option>
              </select>
            </div>
            <button type="button" className="btn gray sm" onClick={() => { setQ(''); setStatusFilter(''); setPage(1) }}>Xóa lọc</button>
          </div>

          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th className="center" style={{ width: 64 }}>QR</th>
                  <th>QR ID</th>
                  <th>Mã PIN</th>
                  <th className="right">Lượt quét</th>
                  <th>SĐT kích hoạt</th>
                  <th>Hạn BH</th>
                  <th>Trạng thái</th>
                  <th style={{ minWidth: 205 }}>Thao tác nhanh</th>
                </tr>
              </thead>
              <tbody>
                {filteredStamps.length === 0 && (
                  <tr><td colSpan={8} className="center muted" style={{ padding: 24 }}>Không tìm thấy tem QR phù hợp.</td></tr>
                )}
                {filteredStamps.slice((page - 1) * pageSize, page * pageSize).map(s => (
                  <tr key={s.id}>
                    <td className="center">
                      <button type="button" className="qr-zoom-trigger" title={QR_ZOOM_TOOLTIP} aria-label={`Phóng to QR ${s.qrId}`} onClick={() => openStampZoom(s)}>
                        <img className="qr-thumb" src={api.stampQrSvgUrl(s.qrId, 3)} alt={`QR ${s.qrId}`} loading="lazy" />
                      </button>
                    </td>
                    <td className="mono">
                      <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={() => openStampZoom(s)}>
                        <b>{s.qrId}</b>
                      </button>
                    </td>
                    <td><span className="pill mono">{s.pin}</span></td>
                    <td className="right mono"><b>{fmtNum(s.scanCount)}</b></td>
                    <td className="mono">{s.activatedPhone || '—'}</td>
                    <td>{fmtDate(s.warrantyEnd)}</td>
                    <td>
                      <span className={`badge ${s.status === 1 ? 'success' : s.status === 2 ? 'danger' : 'secondary'}`}>
                        {s.statusText}
                      </span>
                    </td>
                    <td>
                      <div className="row" style={{ gap: 6 }}>
                        <button type="button" className="btn ghost xs" onClick={() => openStampZoom(s)}>Phóng to</button>
                        <button type="button" className="btn ghost xs" onClick={() => copyVerifyLink(s.qrId)}>
                          {copiedQr === s.qrId ? '✓ Đã chép' : 'Chép link'}
                        </button>
                        <a className="btn ghost xs" href={`/#/public-verify?code=${encodeURIComponent(s.qrId)}`} target="_blank" rel="noreferrer">
                          Quét thử
                        </a>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <Pager page={page} pageSize={pageSize} total={filteredStamps.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
        </div>
      )}

      {/* TAB 2: Full-Width Print Matrix */}
      {tab === 'matrix' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Lưới in nhãn tem QR — Lô {b.code} ({fmtNum(filteredStamps.length)} tem)</h2>
              <div className="muted">Bấm vào từng nhãn QR để phóng to 360×360px kiểm tra hoặc nhấn In nhãn QR để in hàng loạt</div>
            </div>
            <div className="row no-print">
              <input
                style={{ width: 210 }}
                placeholder="Lọc QR / PIN..."
                value={q}
                onChange={e => { setQ(e.target.value); setMatrixPage(1) }}
              />
              <button type="button" className="btn sm" onClick={() => window.print()}>
                <Icon name="printer" size={14} /> In bảng nhãn QR
              </button>
            </div>
          </div>

          <div className="qr-matrix">
            {filteredStamps.slice((matrixPage - 1) * matrixPageSize, matrixPage * matrixPageSize).map(s => (
              <div key={s.id} className="qr-card">
                <button type="button" className="qr-zoom-trigger" title={QR_ZOOM_TOOLTIP} aria-label={`Phóng to QR ${s.qrId}`} onClick={() => openStampZoom(s)}>
                  <div className="qr-svg-box">
                    <img src={api.stampQrSvgUrl(s.qrId, 4)} alt={`QR ${s.qrId}`} loading="lazy" />
                  </div>
                </button>
                <button type="button" className="qr-box-link-btn mono" style={{ fontWeight: 700, fontSize: 12 }} title={QR_ZOOM_TOOLTIP} onClick={() => openStampZoom(s)}>
                  {s.qrId}
                </button>
                <div className="muted mono" style={{ fontSize: 11 }}>PIN: {s.pin}</div>
                <span className={`badge ${s.status === 1 ? 'success' : s.status === 2 ? 'danger' : 'secondary'}`}>{s.statusText}</span>
              </div>
            ))}
          </div>
          {filteredStamps.length === 0 && (
            <div className="center muted" style={{ padding: 24 }}>Không có nhãn QR nào khớp bộ lọc.</div>
          )}
          <div style={{ marginTop: 14 }}>
            <Pager page={matrixPage} pageSize={matrixPageSize} total={filteredStamps.length} onPage={setMatrixPage} onPageSize={sz => { setMatrixPageSize(sz); setMatrixPage(1) }} />
          </div>
        </div>
      )}

      {/* TAB 3: Scan Logs & Fraud Alerts */}
      {tab === 'logs' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Cảnh báo gian lận &amp; Lấn vùng địa bàn ({fraudAlerts.length})</h2>
                <div className="muted">Phát hiện tự động Impossible Travel, quét ngoài vùng phân phối, quét vượt ngưỡng và tem chưa xuất kho</div>
              </div>
            </div>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Mã CB</th>
                    <th>QR ID</th>
                    <th>Loại cảnh báo</th>
                    <th>Mức độ</th>
                    <th className="right">Điểm RR</th>
                    <th>Vùng gán → Vùng quét</th>
                    <th>Thời gian</th>
                    <th>Trạng thái</th>
                    <th>Xử lý</th>
                  </tr>
                </thead>
                <tbody>
                  {fraudAlerts.length === 0 && (
                    <tr><td colSpan={9} className="center muted" style={{ padding: 18 }}>Chưa ghi nhận cảnh báo gian lận nào cho lô tem này.</td></tr>
                  )}
                  {fraudAlerts.map(a => (
                    <tr key={a.id}>
                      <td className="mono"><b>{a.alertNo}</b></td>
                      <td className="mono">
                        <button type="button" className="qr-box-link-btn mono" onClick={() => setZoomQr({ qrCode: a.qrId, label: a.qrId, codeKind: 'QR ID', batchCode: b.code, product: b.product, statusText: a.severity, statusTone: 'danger' })}>
                          {a.qrId}
                        </button>
                      </td>
                      <td><span className="pill">{a.alertType}</span></td>
                      <td><span className={`badge ${a.severity === 'CRITICAL' || a.severity === 'HIGH' ? 'danger' : 'warning'}`}>{a.severity}</span></td>
                      <td className="right mono"><b>{a.riskScore}</b></td>
                      <td className="mono">{a.assignedAreaCode || '—'} → {a.detectedArea || '—'}</td>
                      <td>{fmtDateTime(a.detectedAtUtc)}</td>
                      <td><StatusBadge value={a.status} /></td>
                      <td>
                        {a.status === 'OPEN' || a.status === 'INVESTIGATING' ? (
                          <div className="row" style={{ gap: 4 }}>
                            <button type="button" className="btn danger xs" disabled={busy} onClick={() => runAction(() => api.resolveFraudAlert(a.id, { status: 'CONFIRMED_FAKE', note: 'Xác nhận từ màn chi tiết lô tem' }), `Đã đánh dấu ${a.alertNo} là Tem giả!`)}>
                              Tem giả
                            </button>
                            <button type="button" className="btn gray xs" disabled={busy} onClick={() => runAction(() => api.resolveFraudAlert(a.id, { status: 'DISMISSED', note: 'Bỏ qua từ màn chi tiết lô tem' }), `Đã bỏ qua cảnh báo ${a.alertNo}.`)}>
                              Bỏ qua
                            </button>
                          </div>
                        ) : <span className="muted">{a.resolvedBy || 'Đã xử lý'}</span>}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Nhật ký quét mã QR ({scanLogs.length} lượt gần nhất)</h2>
                <div className="muted">Theo dõi vị trí GPS, địa chỉ IP, vùng phát hiện và điểm rủi ro từng lần quét xác thực</div>
              </div>
            </div>
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Thời gian quét</th>
                    <th>QR ID</th>
                    <th>Kết quả</th>
                    <th>Vùng phát hiện</th>
                    <th>Tọa độ GPS</th>
                    <th>Địa chỉ IP</th>
                    <th className="right">Điểm rủi ro</th>
                  </tr>
                </thead>
                <tbody>
                  {scanLogs.length === 0 && (
                    <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Chưa có lượt quét nào cho các tem trong lô này.</td></tr>
                  )}
                  {scanLogs.map(l => (
                    <tr key={l.id}>
                      <td>{fmtDateTime(l.scannedAt)}</td>
                      <td className="mono">
                        <button type="button" className="qr-box-link-btn mono" onClick={() => setZoomQr({ qrCode: l.qrId, label: l.qrId, codeKind: 'QR ID', batchCode: b.code, product: b.product })}>
                          {l.qrId}
                        </button>
                      </td>
                      <td><span className={`badge ${String(l.result).toLowerCase().includes('genuine') ? 'success' : 'warning'}`}>{l.result}</span></td>
                      <td className="mono">{l.detectedArea || '—'}</td>
                      <td className="mono">{l.latitude != null && l.longitude != null ? `${Number(l.latitude).toFixed(4)}, ${Number(l.longitude).toFixed(4)}` : '—'}</td>
                      <td className="mono">{l.ip || '—'}</td>
                      <td className="right mono"><b>{l.riskScore ?? 0}</b></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      )}

      {/* TAB 4: Recall & Outbound Assignment */}
      {tab === 'lifecycle' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">1. Thông tin Vòng đời &amp; Gán xuất kho phân phối Đại lý</h2>
                <div className="muted">Gán lô tem QR cho phiếu xuất kho, đại lý và địa bàn phân phối để kích hoạt cảnh báo chống bán lấn vùng</div>
              </div>
              {!allVoid && !isPrinted && (
                <button type="button" className="btn ghost sm" disabled={busy} onClick={() => runAction(() => api.markBatchPrinted(id), `Đã xác nhận in lô ${b.code}!`)}>
                  ✓ Đánh dấu đã in
                </button>
              )}
            </div>

            <div className="dl">
              <div className="dl-item"><span className="k">Trạng thái vòng đời</span><span className="v"><span className={`badge ${allVoid ? 'danger' : 'info'}`}>{b.lifecycleStatus || 'Generated'}</span></span></div>
              <div className="dl-item"><span className="k">Xác nhận in tem</span><span className="v">{b.printedAt ? `${fmtDateTime(b.printedAt)} (${b.printedBy || '—'})` : 'Chưa xác nhận in'}</span></div>
              <div className="dl-item"><span className="k">Phiếu xuất kho gán</span><span className="v mono">{b.assignedOutNo || 'Chưa gán'}</span></div>
              <div className="dl-item"><span className="k">Đại lý nhận</span><span className="v mono">{b.assignedDealerCode || '—'}</span></div>
              <div className="dl-item"><span className="k">Địa bàn phân phối</span><span className="v mono">{b.assignedAreaCode || '—'}</span></div>
              <div className="dl-item"><span className="k">Thời điểm gán xuất</span><span className="v">{fmtDateTime(b.assignedAt)} {b.assignedBy ? `(${b.assignedBy})` : ''}</span></div>
            </div>

            {!allVoid && (
              <form
                onSubmit={(e) => {
                  e.preventDefault()
                  runAction(() => api.assignBatchOutbound(id, {
                    invOutNo: assignForm.invOutNo.trim() || undefined,
                    dealerCode: assignForm.dealerCode.trim() || undefined,
                    areaCode: assignForm.areaCode.trim() || undefined,
                  }), `Đã gán lô ${b.code} sang phiếu xuất ${assignForm.invOutNo || '—'} (${assignForm.areaCode})!`)
                }}
              >
                <div className="form-grid">
                  <PickerField label="Số phiếu xuất kho" type="inventoryOut" value={assignForm.invOutNo} onChange={v => setAssignForm(p => ({ ...p, invOutNo: v }))} />
                  <PickerField label="Mã Đại lý nhận hàng" type="customer" value={assignForm.dealerCode} onChange={v => setAssignForm(p => ({ ...p, dealerCode: v }))} />
                  <PickerField label="Địa bàn phân phối" type="area" value={assignForm.areaCode} onChange={v => setAssignForm(p => ({ ...p, areaCode: v }))} />
                </div>
                <div className="row" style={{ marginTop: 12, justifyContent: 'flex-end' }}>
                  <button type="submit" className="btn sm" disabled={busy}>
                    {busy ? 'Đang cập nhật...' : 'Lưu gán Xuất kho & Địa bàn'}
                  </button>
                </div>
              </form>
            )}
          </div>

          <div className="card" style={{ marginBottom: 0, borderColor: allVoid ? 'var(--danger)' : undefined }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">2. Thu hồi &amp; Vô hiệu hóa toàn bộ Lô tem</h2>
                <div className="muted">Khi thu hồi, toàn bộ tem QR trong lô sẽ chuyển sang trạng thái Vô hiệu và hiển thị cảnh báo đỏ cho người tiêu dùng</div>
              </div>
            </div>

            {allVoid ? (
              <div className="flash err" style={{ marginBottom: 0 }}>
                <span>
                  Lô tem <b>{b.code}</b> đã được thu hồi / vô hiệu ({fmtNum(b.voided)} tem).
                  {b.recalledAt ? ` Thời điểm: ${fmtDateTime(b.recalledAt)}.` : ''}
                  {b.recallReason ? ` Lý do: ${b.recallReason}` : ''}
                </span>
              </div>
            ) : (
              <div>
                <div className="form-grid" style={{ gridTemplateColumns: '1fr' }}>
                  <div>
                    <label>Lý do thu hồi lô tem</label>
                    <input
                      placeholder="VD: Thu hồi lô hàng lỗi bao bì / phát hiện rò rỉ cuộn tem tại xưởng in..."
                      value={recallReason}
                      onChange={e => setRecallReason(e.target.value)}
                    />
                  </div>
                </div>
                {confirmRevoke ? (
                  <div className="flash err" style={{ marginTop: 12, marginBottom: 0 }}>
                    <span>Xác nhận thu hồi toàn bộ <b>{fmtNum(b.quantity)}</b> tem trong lô <b>{b.code}</b>? Thao tác này không thể hoàn tác.</span>
                    <div className="row">
                      <button
                        type="button"
                        className="btn danger sm"
                        disabled={busy}
                        onClick={() => runAction(async () => {
                          await api.recallBatch(id, { reason: recallReason.trim() || 'Thu hồi theo quyết định quản trị', revokeAllStamps: true })
                          setConfirmRevoke(false)
                        }, `Đã thu hồi toàn bộ lô tem ${b.code}!`)}
                      >
                        {busy ? 'Đang thu hồi...' : 'Xác nhận thu hồi ngay'}
                      </button>
                      <button type="button" className="btn gray sm" onClick={() => setConfirmRevoke(false)}>Hủy</button>
                    </div>
                  </div>
                ) : (
                  <div className="row" style={{ marginTop: 12, justifyContent: 'flex-end' }}>
                    <button type="button" className="btn danger sm" disabled={busy} onClick={() => setConfirmRevoke(true)}>
                      Thu hồi &amp; Vô hiệu lô tem {b.code}
                    </button>
                  </div>
                )}
              </div>
            )}
          </div>
        </div>
      )}

      <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
    </div>
  )
}
