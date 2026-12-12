import React, { useEffect, useRef, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api, exportRowsCsv, fmtDate, fmtNum, todayIso } from '../api'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'
import { Flash, Modal, Pager, PickerField, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const QR_ZOOM_TOOLTIP = 'Bấm để phóng to mã QR để quét'

/**
 * Hộp thoại phóng to mã QR độ tương phản cao (360×360px + vùng đệm trắng quiet-zone)
 * giúp camera điện thoại quét trực tiếp trên màn hình cực nhanh.
 */
function QrZoomModal({ item, onClose }) {
  const [copied, setCopied] = useState(false)
  const [downloading, setDownloading] = useState(false)
  const downOnBackdrop = useRef(false)

  useEffect(() => {
    if (!item) return undefined
    const onKey = (e) => {
      if (e.key === 'Escape') {
        e.preventDefault()
        e.stopPropagation()
        onClose?.()
      }
    }
    window.addEventListener('keydown', onKey, true)
    return () => window.removeEventListener('keydown', onKey, true)
  }, [item, onClose])

  if (!item) return null

  const rawCode = String(item.qrCode || item.label || '').trim()
  const isAbsoluteUrl = /^https?:\/\//i.test(rawCode)
  const verifyUrl = item.verifyUrl || (isAbsoluteUrl
    ? rawCode
    : `${window.location.origin}/#/public-verify?code=${encodeURIComponent(rawCode)}`)
  const scanTestHref = `/#/public-verify?code=${encodeURIComponent(item.codeForVerify || rawCode)}`
  const qrSvgUrl = api.stampQrSvgUrl(rawCode, 10)
  const safeFileBase = String(item.label || rawCode).replace(/[^a-zA-Z0-9_-]+/g, '_').slice(0, 48) || 'qr'

  const copyLink = async () => {
    try {
      if (navigator.clipboard?.writeText) {
        await navigator.clipboard.writeText(verifyUrl)
      } else {
        const ta = document.createElement('textarea')
        ta.value = verifyUrl
        ta.style.position = 'fixed'
        ta.style.opacity = '0'
        document.body.appendChild(ta)
        ta.select()
        document.execCommand('copy')
        ta.remove()
      }
      setCopied(true)
      window.setTimeout(() => setCopied(false), 2200)
    } catch { /* ignore */ }
  }

  const downloadSvg = async () => {
    setDownloading(true)
    try {
      const res = await fetch(qrSvgUrl, { credentials: 'same-origin' })
      if (!res.ok) throw new Error(`HTTP ${res.status}`)
      const blob = await res.blob()
      const url = URL.createObjectURL(blob)
      const a = document.createElement('a')
      a.href = url
      a.download = `QR_${safeFileBase}.svg`
      document.body.appendChild(a)
      a.click()
      a.remove()
      window.setTimeout(() => URL.revokeObjectURL(url), 1000)
    } catch { /* ignore */ }
    finally { setDownloading(false) }
  }

  const statusTone = item.statusTone || (item.status === 1 ? 'success' : item.status === 2 ? 'danger' : 'secondary')

  return (
    <div
      className="qr-lightbox-bg no-print"
      role="dialog"
      aria-modal="true"
      aria-label={`Phóng to mã QR ${item.label || rawCode}`}
      onMouseDown={e => { downOnBackdrop.current = e.target === e.currentTarget }}
      onClick={e => {
        if (downOnBackdrop.current && e.target === e.currentTarget) onClose?.()
        downOnBackdrop.current = false
      }}
    >
      <div className="qr-lightbox-card" onMouseDown={e => e.stopPropagation()} onClick={e => e.stopPropagation()}>
        <div className="qr-lightbox-head">
          <div>
            <h2>Phóng to mã QR xác thực</h2>
            <div className="muted">Đưa camera điện thoại cách màn hình 15–25cm để quét trực tiếp</div>
          </div>
          <button type="button" className="btn gray sm" onClick={onClose}>Đóng (ESC)</button>
        </div>

        <div className="qr-lightbox-body">
          <div className="qr-quiet-zone">
            <img
              src={qrSvgUrl}
              alt={`Mã QR ${item.label || rawCode}`}
              width={360}
              height={360}
            />
          </div>

          <div className="qr-meta-pills">
            <span className="qr-meta-pill">
              <span>{item.codeKind || 'Mã tem'}:</span>
              <strong className="mono">{item.label || rawCode}</strong>
            </span>
            {item.pin && (
              <span className="qr-meta-pill">
                <span>PIN:</span>
                <strong className="mono">{item.pin}</strong>
              </span>
            )}
            {item.product && (
              <span className="qr-meta-pill">
                <span>Sản phẩm:</span>
                <strong>{item.product}</strong>
              </span>
            )}
            {item.batchCode && (
              <span className="qr-meta-pill">
                <span>Lô:</span>
                <strong className="mono">{item.batchCode}</strong>
              </span>
            )}
            {item.statusText && (
              <span className={`badge ${statusTone}`}>{item.statusText}</span>
            )}
          </div>

          <div className="qr-verify-url-box">
            <div style={{ fontSize: 11, fontWeight: 700, textTransform: 'uppercase', letterSpacing: '0.04em', marginBottom: 3 }}>
              Link xác thực
            </div>
            <div className="mono">{verifyUrl}</div>
          </div>
        </div>

        <div className="qr-lightbox-actions">
          <button type="button" className="btn sm" onClick={copyLink}>
            {copied ? '✓ Đã sao chép link!' : 'Sao chép link xác thực'}
          </button>
          <button type="button" className="btn ghost sm" disabled={downloading} onClick={downloadSvg}>
            {downloading ? 'Đang tải...' : 'Tải QR (.svg)'}
          </button>
          <a className="btn ghost sm" href={scanTestHref} target="_blank" rel="noreferrer">
            Mở trang quét thử
          </a>
          <button type="button" className="btn gray sm" onClick={onClose}>
            Đóng (ESC)
          </button>
        </div>
      </div>
    </div>
  )
}

/**
 * Trang quản lý Lô tem QR, Đợt sinh tem, Kho bí mật & Thùng hộp và Mẫu tem in.
 */
export default function StampBatchesPage() {
  const [searchParams] = useSearchParams()
  const qTab = searchParams.get('tab')
  const [tab, setTab] = useState(() => (['batches', 'gentimes', 'secrets', 'printbk'].includes(qTab) ? qTab : 'batches'))
  const [msg, setMsg] = useState(null)

  useEffect(() => {
    setTab(qTab && ['batches', 'gentimes', 'secrets', 'printbk'].includes(qTab) ? qTab : 'batches')
  }, [qTab])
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
          <button type="button" className={`tab-btn ${tab === 'gentimes' ? 'active' : ''}`} onClick={() => setTab('gentimes')}>2. Đợt sinh tem</button>
          <button type="button" className={`tab-btn ${tab === 'secrets' ? 'active' : ''}`} onClick={() => setTab('secrets')}>3. Tem bí mật &amp; Thùng hộp</button>
          <button type="button" className={`tab-btn ${tab === 'printbk' ? 'active' : ''}`} onClick={() => setTab('printbk')}>4. Mẫu tem in</button>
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
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [openBatchId, setOpenBatchId] = useState(null)
  const [showGen, setShowGen] = useState(false)
  const [zoomQr, setZoomQr] = useState(null)

  const load = async () => {
    try {
      const [b, s] = await Promise.all([api.batches(), api.stamps({ q })])
      setBatches(b.items); setStamps(s.items); setPage(1)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Lô tem QR & Mã xác thực',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Lô tem QR & Tem Xác thực',
      subtitle: `${batches.length} lô tem · ${stamps.length} tem QR`,
      fileName: 'MiniStamp-LoTemQR',
      columns: [
        { key: 'code', label: 'Mã lô' },
        { key: 'product', label: 'Sản phẩm' },
        { key: 'lotNo', label: 'Số lô SX' },
        { key: 'quantity', label: 'SL tem' },
        { key: 'activated', label: 'Đã KH' },
        { key: 'voided', label: 'Vô hiệu' },
      ],
      rows: batches,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Lô tem QR & Tem Xác thực',
      subtitle: `${batches.length} lô tem · ${stamps.length} tem QR`,
      fileName: 'MiniStamp-LoTemQR',
      columns: [
        { key: 'code', label: 'Mã lô' },
        { key: 'product', label: 'Sản phẩm' },
        { key: 'lotNo', label: 'Số lô SX' },
        { key: 'quantity', label: 'SL tem' },
      ],
      rows: batches,
    }),
  }, [batches, stamps])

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
          <thead><tr><th>Mã lô</th><th>Sản phẩm</th><th>Số lô SX</th><th>NSX</th><th className="right">SL tem</th><th>Trạng thái</th><th>Ngày tạo</th><th>Thao tác</th></tr></thead>
          <tbody>
            {batches.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Chưa có lô tem QR.</td></tr>}
            {batches.map(b => {
              const allVoid = b.quantity > 0 && b.voided >= b.quantity
              return (
                <tr key={b.id} className="clickable" onClick={() => setOpenBatchId(b.id)}>
                  <td className="mono"><b>{b.code}</b></td>
                  <td>{b.product || '—'}</td>
                  <td className="mono">{b.lotNo || '—'}</td>
                  <td>{fmtDate(b.mfgDate)}</td>
                  <td className="right"><b>{fmtNum(b.quantity)}</b></td>
                  <td><span className={`badge ${allVoid ? 'danger' : 'success'}`}>{allVoid ? 'Đã thu hồi' : 'Hiệu lực'}</span></td>
                  <td>{fmtDate(b.createdAt)}</td>
                  <td><button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setOpenBatchId(b.id) }}>Xem QR / PIN</button></td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>

      <div className="section-h"><span>Danh sách Tem QR ({stamps.length})</span></div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>QR</th><th>QR ID</th><th>PIN</th><th>Sản phẩm</th><th>Mã lô</th><th className="right">Lượt quét</th><th>SĐT kích hoạt</th><th>Trạng thái</th></tr></thead>
          <tbody>
            {stamps.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Không có tem.</td></tr>}
            {stamps.slice((page - 1) * pageSize, page * pageSize).map(s => {
              const openZoom = () => setZoomQr({
                qrCode: s.qrId,
                label: s.qrId,
                codeKind: 'QR ID',
                pin: s.pin,
                product: s.product,
                batchCode: s.batch,
                status: s.status,
                statusText: s.statusText,
              })
              return (
                <tr key={s.id}>
                  <td>
                    <button
                      type="button"
                      className="qr-zoom-trigger"
                      title={QR_ZOOM_TOOLTIP}
                      aria-label={`Phóng to QR ${s.qrId}`}
                      onClick={e => { e.stopPropagation(); openZoom() }}
                    >
                      <img className="qr-thumb" src={api.stampQrSvgUrl(s.qrId, 3)} alt={`QR ${s.qrId}`} loading="lazy" />
                    </button>
                  </td>
                  <td className="mono">
                    <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={e => { e.stopPropagation(); openZoom() }}>
                      <b>{s.qrId}</b>
                    </button>
                  </td>
                  <td className="mono">{s.pin}</td>
                  <td>{s.product}</td>
                  <td className="mono">{s.batch}</td>
                  <td className="right">{s.scanCount}</td>
                  <td>{s.activatedPhone || '—'}</td>
                  <td><span className={`badge ${s.status === 1 ? 'success' : s.status === 2 ? 'danger' : 'secondary'}`}>{s.statusText}</span></td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={stamps.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />

      {openBatchId && (
        <BatchDetailModal
          id={openBatchId}
          onClose={() => setOpenBatchId(null)}
          onRevoked={(msgText) => { flash(true, msgText); load() }}
        />
      )}
      {showGen && <BatchGenerateModal onClose={() => setShowGen(false)} onSaved={() => { setShowGen(false); flash(true, 'Đã sinh lô tem QR mới thành công!'); load() }} />}
      <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
    </div>
  )
}

function BatchDetailModal({ id, onClose, onRevoked }) {
  const [b, setB] = useState(null)
  const [viewMode, setViewMode] = useState('table')
  const [confirmRevoke, setConfirmRevoke] = useState(false)
  const [busy, setBusy] = useState(false)
  const [err, setErr] = useState('')
  const [zoomQr, setZoomQr] = useState(null)

  const loadBatch = async () => {
    try { setB(await api.batchGet(id)) }
    catch (e) { setErr(e.message) }
  }
  useEffect(() => { setConfirmRevoke(false); loadBatch() }, [id])

  const exportQrPinCsv = () => {
    if (!b || !b.stamps?.length) return
    const origin = window.location.origin
    const exportList = b.stamps.map(s => ({
      BatchCode: b.code,
      Product: b.product || '',
      LotNo: b.lotNo || '',
      QR_ID: s.qrId,
      PIN: s.pin,
      Verify_URL: `${origin}/verify?code=${encodeURIComponent(s.qrId)}`,
      ScanCount: s.scanCount,
      Status: s.statusText,
    }))
    exportRowsCsv(`LoTem_${b.code}_QR_PIN.csv`, exportList)
  }

  const handleRevoke = async () => {
    setBusy(true); setErr('')
    try {
      const r = await api.batchRevoke(id)
      setConfirmRevoke(false)
      await loadBatch()
      onRevoked?.(`Đã thu hồi lô tem ${b?.code} (${r.revokedCount} tem chuyển sang Vô hiệu)!`)
    } catch (e) { setErr(e.message) }
    finally { setBusy(false) }
  }

  const allVoid = b && b.quantity > 0 && (b.voided >= b.quantity || (b.stamps?.length > 0 && b.stamps.every(s => s.status === 2)))
  const stepIdx = !b ? 0 : (b.activated > 0 ? 3 : 2)

  return (
    <Modal title={b ? `Chi tiết Lô tem ${b.code}` : 'Đang tải...'} size="wide" onClose={onClose} footer={
      b && (
        <>
          <button type="button" className="btn ghost sm no-print" onClick={() => api.exportTableExcel({
            title: `Lo tem ${b.code}`,
            fileName: `LoTem_${b.code}_QR_PIN.xlsx`,
            headers: ['Mã lô', 'Sản phẩm', 'Số lô SX', 'QR ID', 'PIN', 'Lượt quét', 'Trạng thái'],
            rows: (b.stamps || []).map(s => [b.code, b.product || '', b.lotNo || '', s.qrId, s.pin, s.scanCount ?? 0, s.statusText])
          }).catch(e => setErr(e.message))}>Xuất Excel (.xlsx)</button>
          <button type="button" className="btn ghost sm no-print" onClick={exportQrPinCsv}>Xuất CSV QR + PIN</button>
          <button type="button" className="btn ghost sm no-print" onClick={() => api.exportTablePdf({
            title: `DANH SÁCH TEM QR & PIN — LÔ ${b.code}`,
            subtitle: `Sản phẩm: ${b.product || '—'} | Số lô SX: ${b.lotNo || '—'} | SL: ${b.quantity}`,
            fileName: `LoTem_${b.code}_QR_PIN.pdf`,
            headers: ['QR ID', 'PIN', 'Lượt quét', 'SĐT kích hoạt', 'Trạng thái'],
            rows: (b.stamps || []).map(s => [s.qrId, s.pin, s.scanCount ?? 0, s.activatedPhone || '—', s.statusText])
          }).catch(e => setErr(e.message))}><Icon name="printer" size={14} /> In / Tải PDF</button>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}><Icon name="printer" size={14} /> In nhãn QR</button>
          {!allVoid && !confirmRevoke && (
            <button type="button" className="btn danger sm no-print" disabled={busy} onClick={() => setConfirmRevoke(true)}>Thu hồi lô tem</button>
          )}
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      )
    }>
      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
      {!b ? <p className="muted">Đang tải dữ liệu...</p> : (
        <>
          <WorkflowStepper steps={['Khởi tạo lô', 'Sinh mã QR/PIN', 'Phát hành kho', 'Kích hoạt BH']} currentIdx={stepIdx} />
          {confirmRevoke && (
            <div className="flash err no-print" style={{ marginBottom: 12 }}>
              <span>Xác nhận thu hồi toàn bộ tem trong lô <b>{b.code}</b>? Người tiêu dùng quét mã thuộc lô này sẽ nhận cảnh báo tem đã vô hiệu.</span>
              <div className="row">
                <button type="button" className="btn danger xs" disabled={busy} onClick={handleRevoke}>{busy ? 'Đang thu hồi...' : 'Xác nhận thu hồi'}</button>
                <button type="button" className="btn gray xs" disabled={busy} onClick={() => setConfirmRevoke(false)}>Hủy</button>
              </div>
            </div>
          )}
          <div className="dl">
            <div className="dl-item"><span className="k">Sản phẩm</span><span className="v">{b.product}</span></div>
            <div className="dl-item"><span className="k">Số lô SX</span><span className="v mono">{b.lotNo || '—'}</span></div>
            <div className="dl-item"><span className="k">NSX</span><span className="v">{fmtDate(b.mfgDate)}</span></div>
            <div className="dl-item"><span className="k">SL tem / Kích hoạt / Thu hồi</span><span className="v tnum">{b.quantity} / {b.activated} / <b style={{ color: b.voided > 0 ? 'var(--danger)' : 'inherit' }}>{b.voided ?? 0}</b></span></div>
          </div>

          <div className="row no-print" style={{ justifyContent: 'space-between', marginBottom: 10 }}>
            <div className="tabs" style={{ marginBottom: 0 }}>
              <button type="button" className={`tab-btn ${viewMode === 'table' ? 'active' : ''}`} onClick={() => setViewMode('table')}>Bảng chi tiết ({b.stamps?.length || 0})</button>
              <button type="button" className={`tab-btn ${viewMode === 'matrix' ? 'active' : ''}`} onClick={() => setViewMode('matrix')}>Lưới tem QR (In nhãn)</button>
            </div>
            <span className={`badge ${allVoid ? 'danger' : 'success'}`}>{allVoid ? 'Lô đã thu hồi' : 'Đang hiệu lực'}</span>
          </div>

          {viewMode === 'matrix' ? (
            <div className="qr-matrix" style={{ maxHeight: 380, overflowY: 'auto' }}>
              {(b.stamps || []).map(s => {
                const openZoom = () => setZoomQr({
                  qrCode: s.qrId,
                  label: s.qrId,
                  codeKind: 'QR ID',
                  pin: s.pin,
                  product: b.product,
                  batchCode: b.code,
                  status: s.status,
                  statusText: s.statusText,
                })
                return (
                  <div key={s.id} className="qr-card">
                    <button
                      type="button"
                      className="qr-zoom-trigger"
                      title={QR_ZOOM_TOOLTIP}
                      aria-label={`Phóng to QR ${s.qrId}`}
                      onClick={openZoom}
                    >
                      <div className="qr-svg-box">
                        <img src={api.stampQrSvgUrl(s.qrId, 4)} alt={`QR ${s.qrId}`} loading="lazy" />
                      </div>
                    </button>
                    <button type="button" className="qr-box-link-btn mono" style={{ fontWeight: 700, fontSize: 12 }} title={QR_ZOOM_TOOLTIP} onClick={openZoom}>
                      {s.qrId}
                    </button>
                    <div className="muted mono" style={{ fontSize: 11 }}>PIN: {s.pin}</div>
                    <span className={`badge ${s.status === 1 ? 'success' : s.status === 2 ? 'danger' : 'secondary'}`}>{s.statusText}</span>
                  </div>
                )
              })}
            </div>
          ) : (
            <div className="table-wrap" style={{ maxHeight: 340, overflowY: 'auto' }}>
              <table>
                <thead><tr><th>QR SVG</th><th>QR ID</th><th>PIN</th><th className="right">Quét</th><th>Trạng thái</th></tr></thead>
                <tbody>
                  {(b.stamps || []).map(s => {
                    const openZoom = () => setZoomQr({
                      qrCode: s.qrId,
                      label: s.qrId,
                      codeKind: 'QR ID',
                      pin: s.pin,
                      product: b.product,
                      batchCode: b.code,
                      status: s.status,
                      statusText: s.statusText,
                    })
                    return (
                      <tr key={s.id}>
                        <td>
                          <button
                            type="button"
                            className="qr-zoom-trigger"
                            title={QR_ZOOM_TOOLTIP}
                            aria-label={`Phóng to QR ${s.qrId}`}
                            onClick={e => { e.stopPropagation(); openZoom() }}
                          >
                            <img className="qr-thumb" src={api.stampQrSvgUrl(s.qrId, 3)} alt={`QR ${s.qrId}`} loading="lazy" />
                          </button>
                        </td>
                        <td className="mono">
                          <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={e => { e.stopPropagation(); openZoom() }}>
                            <b>{s.qrId}</b>
                          </button>
                        </td>
                        <td className="mono">{s.pin}</td>
                        <td className="right">{s.scanCount}</td>
                        <td><span className={`badge ${s.status === 1 ? 'success' : s.status === 2 ? 'danger' : 'secondary'}`}>{s.statusText}</span></td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>
          )}
          <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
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
    <Modal title="Sinh lô tem QR mới" onClose={onClose} footer={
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
  const [detailId, setDetailId] = useState(null)

  const load = async () => {
    try {
      const [g, s] = await Promise.all([api.genTimes({ q }), api.trademarkSummary()])
      setRows(g.items); setSummary(s)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Đợt sinh tem Serial & PIN',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Đợt Sinh Tem Serial & PIN',
      subtitle: `${rows.length} đợt sinh tem`,
      fileName: 'MiniStamp-DotSinhTem',
      columns: [
        { key: 'genTimesNo', label: 'Số đợt sinh' },
        { key: 'productCode', label: 'Mã SP' },
        { key: 'productName', label: 'Tên sản phẩm' },
        { key: 'printTempCode', label: 'Mẫu tem' },
        { key: 'qrType', label: 'Loại QR' },
        { key: 'qty', label: 'SL' },
        { key: 'productionLotNo', label: 'Lô SX' },
      ],
      rows,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Đợt Sinh Tem Serial & PIN',
      subtitle: `${rows.length} đợt sinh tem`,
      fileName: 'MiniStamp-DotSinhTem',
      columns: [
        { key: 'genTimesNo', label: 'Số đợt sinh' },
        { key: 'productCode', label: 'Mã SP' },
        { key: 'productName', label: 'Tên sản phẩm' },
        { key: 'qty', label: 'SL' },
      ],
      rows,
    }),
  }, [rows])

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
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('DotSinhTem.csv', rows)}>Xuất CSV</button>
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo đợt sinh tem</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Số đợt sinh</th><th>Mã SP</th><th>Tên sản phẩm</th><th>Mẫu tem</th><th>Loại QR</th><th className="right">SL</th><th>Lô SX</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Chưa có đợt sinh tem.</td></tr>}
            {rows.map(g => (
              <tr key={g.id} className="clickable" onClick={() => setDetailId(g.id)}>
                <td className="mono"><b>{g.genTimesNo}</b></td>
                <td className="mono">{g.productCode}</td>
                <td>{g.productName}</td>
                <td className="mono">{g.printTempCode || '—'}</td>
                <td><span className="pill">{g.qrType}</span></td>
                <td className="right">{fmtNum(g.qty)}</td>
                <td className="mono">{g.productionLotNo || '—'}</td>
                <td>
                  <div className="row" onClick={e => e.stopPropagation()}>
                    <button type="button" className="btn ghost xs" onClick={() => setDetailId(g.id)}>Chi tiết</button>
                    <button type="button" className="btn danger xs" onClick={() => del(g.id)}>Xóa</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {detailId && <GenTimesDetailModal id={detailId} onClose={() => setDetailId(null)} />}
      {showCreate && <GenTimesModal onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); flash(true, 'Đã tạo đợt sinh tem thành công!'); load() }} />}
    </div>
  )
}

function GenTimesDetailModal({ id, onClose }) {
  const [data, setData] = useState(null)
  const [err, setErr] = useState('')
  const [subTab, setSubTab] = useState('ids')
  const [zoomQr, setZoomQr] = useState(null)

  useEffect(() => {
    api.genTimesDetail(id).then(setData).catch(e => setErr(e.message))
  }, [id])

  const g = data?.item
  const verifiedIds = data?.verifiedIds || []
  const secrets = data?.secrets || []
  const boxes = data?.boxes || []

  const exportIds = () => {
    if (!g) return
    const origin = window.location.origin
    const list = verifiedIds.map(v => ({
      GenTimesNo: g.genTimesNo,
      ProductCode: v.productCode || g.productCode || '',
      ProductName: v.mp_ProductName || g.productName || '',
      LotNo: v.productionLotNo || g.productionLotNo || '',
      IDNo: v.iDNo || v.idNo,
      PIN: v.pIN || v.pin || '',
      Verify_URL: `${origin}/verify?code=${encodeURIComponent(v.iDNo || v.idNo || '')}`,
      StampType: v.stampType || g.qrType,
    }))
    exportRowsCsv(`DotSinhTem_${g.genTimesNo}_QR_PIN.csv`, list.length ? list : [g])
  }

  return (
    <Modal title={g ? `Chi tiết Đợt sinh tem ${g.genTimesNo}` : 'Chi tiết Đợt sinh tem'} size="wide" onClose={onClose} footer={
      g && (
        <>
          <button type="button" className="btn ghost sm no-print" onClick={exportIds}>Xuất CSV QR + PIN</button>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}><Icon name="printer" size={14} /> In đợt tem</button>
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      )
    }>
      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
      {!g ? <p className="muted">Đang tải chi tiết đợt sinh tem...</p> : (
        <>
          <div className="dl">
            <div className="dl-item"><span className="k">Số đợt sinh</span><span className="v mono">{g.genTimesNo}</span></div>
            <div className="dl-item"><span className="k">Sản phẩm</span><span className="v">{g.productCode || '—'} · {g.productName || '—'}</span></div>
            <div className="dl-item"><span className="k">Loại QR / Mẫu tem</span><span className="v">{g.qrType} · {g.printTempCode || '—'}</span></div>
            <div className="dl-item"><span className="k">Số lượng / Dải số</span><span className="v tnum"><b>{fmtNum(g.qty)}</b> ({g.qtyPrintStart} → {g.qtyPrintEnd})</span></div>
            <div className="dl-item"><span className="k">Số lô SX / Ngày SX</span><span className="v mono">{g.productionLotNo || '—'} · {fmtDate(g.productionDate)}</span></div>
            <div className="dl-item"><span className="k">Ghi chú</span><span className="v">{g.remark || '—'}</span></div>
          </div>

          <div className="tabs no-print">
            <button type="button" className={`tab-btn ${subTab === 'ids' ? 'active' : ''}`} onClick={() => setSubTab('ids')}>Tem ID đã sinh ({verifiedIds.length})</button>
            <button type="button" className={`tab-btn ${subTab === 'secrets' ? 'active' : ''}`} onClick={() => setSubTab('secrets')}>Tem bí mật ({secrets.length})</button>
            <button type="button" className={`tab-btn ${subTab === 'boxes' ? 'active' : ''}`} onClick={() => setSubTab('boxes')}>Thùng / Hộp ({boxes.length})</button>
          </div>

          {subTab === 'ids' && (
            <div className="table-wrap" style={{ maxHeight: 320, overflowY: 'auto' }}>
              <table>
                <thead><tr><th>QR SVG</th><th>Mã định danh tem</th><th>PIN</th><th>Loại</th><th>Lô SX</th></tr></thead>
                <tbody>
                  {verifiedIds.length === 0 && <tr><td colSpan={5} className="center muted">Chưa có mã tem ID gắn với đợt này.</td></tr>}
                  {verifiedIds.map(v => {
                    const code = v.iDNo || v.idNo
                    const pin = v.pIN || v.pin
                    const openZoom = () => setZoomQr({
                      qrCode: code,
                      label: code,
                      codeKind: 'IDNo',
                      pin: pin || '',
                      product: v.mp_ProductName || g.productName || '',
                      batchCode: g.genTimesNo,
                      statusText: v.stampType || 'ID',
                      statusTone: 'info',
                    })
                    return (
                      <tr key={v.id}>
                        <td>
                          <button type="button" className="qr-zoom-trigger" title={QR_ZOOM_TOOLTIP} aria-label={`Phóng to QR ${code}`} onClick={e => { e.stopPropagation(); openZoom() }}>
                            <img className="qr-thumb" src={api.stampQrSvgUrl(code, 3)} alt={`QR ${code}`} loading="lazy" />
                          </button>
                        </td>
                        <td className="mono">
                          <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={e => { e.stopPropagation(); openZoom() }}>
                            <b>{code}</b>
                          </button>
                        </td>
                        <td className="mono">{pin || '—'}</td>
                        <td><span className="pill">{v.stampType || 'ID'}</span></td>
                        <td className="mono">{v.productionLotNo || '—'}</td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>
          )}

          {subTab === 'secrets' && (
            <div className="table-wrap" style={{ maxHeight: 320, overflowY: 'auto' }}>
              <table>
                <thead><tr><th>SerialNo</th><th>SecretNo</th><th>Đã dùng</th></tr></thead>
                <tbody>
                  {secrets.length === 0 && <tr><td colSpan={3} className="center muted">Không có tem bí mật thuộc đợt này.</td></tr>}
                  {secrets.map(s => (
                    <tr key={s.id}>
                      <td className="mono">{s.serialNo}</td>
                      <td className="mono">{s.secretNo}</td>
                      <td><StatusBadge value={s.flagUsed} /></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          {subTab === 'boxes' && (
            <div className="table-wrap" style={{ maxHeight: 320, overflowY: 'auto' }}>
              <table>
                <thead><tr><th>QR SVG</th><th>BoxNo</th><th>QR_BoxNo</th><th>Ghép</th><th>Đã dùng</th></tr></thead>
                <tbody>
                  {boxes.length === 0 && <tr><td colSpan={5} className="center muted">Không có thùng/hộp thuộc đợt này.</td></tr>}
                  {boxes.map(bx => {
                    const qrVal = bx.qr_BoxNo || bx.qR_BoxNo || bx.boxNo
                    const openZoom = () => setZoomQr({
                      qrCode: qrVal,
                      label: bx.boxNo,
                      codeKind: 'BoxNo',
                      codeForVerify: bx.boxNo,
                      pin: bx.secretNo || '',
                      batchCode: bx.genTimesBoxNo || g.genTimesNo,
                      statusText: bx.flagUsed === '1' ? 'Đã sử dụng' : 'Sẵn sàng',
                      statusTone: bx.flagUsed === '1' ? 'success' : 'secondary',
                    })
                    return (
                      <tr key={bx.id}>
                        <td>
                          <button type="button" className="qr-zoom-trigger" title={QR_ZOOM_TOOLTIP} aria-label={`Phóng to QR hộp ${bx.boxNo}`} onClick={e => { e.stopPropagation(); openZoom() }}>
                            <img className="qr-thumb" src={api.stampQrSvgUrl(qrVal, 3)} alt={`QR ${bx.boxNo}`} loading="lazy" />
                          </button>
                        </td>
                        <td className="mono">{bx.boxNo}</td>
                        <td className="mono">
                          <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={e => { e.stopPropagation(); openZoom() }}>
                            {qrVal}
                          </button>
                        </td>
                        <td><StatusBadge value={bx.flagMap} /></td>
                        <td><StatusBadge value={bx.flagUsed} /></td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>
          )}
          <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
        </>
      )}
    </Modal>
  )
}

function GenTimesModal({ onClose, onSaved }) {
  const [f, setF] = useState({
    genTimesNo: `GT-${Date.now().toString().slice(-6)}`,
    productCode: '', productName: '', printTempCode: '', qrType: 'PRODID', flagMap: '1', flagPIN: '1',
    qty: 20, productionLotNo: `LSX-${todayIso().replace(/-/g, '')}`, productionDate: todayIso(), remark: ''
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
    <Modal title="Tạo Đợt sinh tem mới" size="wide" onClose={onClose} footer={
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
              <option value="PRODID">Tem sản phẩm (PRODID)</option>
              <option value="BOX">QR Thùng/Hộp (BOX)</option>
              <option value="CARTON">Thùng Carton (CARTON)</option>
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
  const [zoomQr, setZoomQr] = useState(null)

  const load = async () => {
    try {
      const [s, b] = await Promise.all([api.invSecrets({ recordcount: 50 }), api.invBoxes({ qty: 50 })])
      setSecrets(s.items); setBoxes(b.items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Tem bí mật & Thùng hộp',
    onExcel: () => api.exportScreenExcel({
      title: 'Kho Tem Bí mật & Thùng Hộp 3 cấp',
      subtitle: `${secrets.length} tem bí mật · ${boxes.length} thùng/hộp`,
      fileName: 'MiniStamp-TemBiMat',
      columns: [
        { key: 'serialNo', label: 'Serial / Box' },
        { key: 'secretNo', label: 'Secret / QR Box' },
        { key: 'genTimesNo', label: 'Đợt sinh' },
        { key: 'flagUsed', label: 'Đã dùng' },
      ],
      rows: secrets,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Kho Tem Bí mật & Thùng Hộp 3 cấp',
      subtitle: `${secrets.length} tem bí mật · ${boxes.length} thùng/hộp`,
      fileName: 'MiniStamp-TemBiMat',
      columns: [
        { key: 'serialNo', label: 'Serial' },
        { key: 'secretNo', label: 'Secret' },
        { key: 'genTimesNo', label: 'Đợt sinh' },
        { key: 'flagUsed', label: 'Đã dùng' },
      ],
      rows: secrets,
    }),
  }, [secrets, boxes])

  const genBoxes = async () => {
    try {
      await api.invBoxGenerate({ qty: Number(boxQty) || 5, remark: 'Sinh từ SPA' })
      flash(true, `Đã sinh ${boxQty} mã thùng/hộp mới!`)
      load()
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div style={{ display: 'grid', gridTemplateColumns: 'minmax(0, 0.82fr) minmax(0, 1.18fr)', gap: 16 }}>
      <div style={{ minWidth: 0 }}>
        <div className="section-h"><span>Tem bí mật ({secrets.length})</span></div>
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
      <div style={{ minWidth: 0 }}>
        <div className="section-h">
          <span>Thùng / Hộp ({boxes.length})</span>
          <div className="row">
            <input type="number" style={{ width: 64 }} min="1" max="100" value={boxQty} onChange={e => setBoxQty(e.target.value)} />
            <button type="button" className="btn sm" onClick={genBoxes}>+ Sinh hộp</button>
          </div>
        </div>
        <div className="table-wrap" style={{ maxHeight: 380, overflowY: 'auto' }}>
          <table>
            <thead><tr><th>QR</th><th>BoxNo</th><th>QR_BoxNo</th><th>Ghép</th><th>Đã dùng</th></tr></thead>
            <tbody>
              {boxes.map(b => {
                const qrVal = b.qR_BoxNo || b.qr_BoxNo || b.boxNo
                const openZoom = () => setZoomQr({
                  qrCode: qrVal,
                  label: b.boxNo,
                  codeKind: 'BoxNo',
                  codeForVerify: b.boxNo,
                  pin: b.secretNo || '',
                  batchCode: b.genTimesBoxNo || '',
                  statusText: b.flagUsed === '1' ? 'Hoạt động / Đã dùng' : 'Chưa dùng',
                  statusTone: b.flagUsed === '1' ? 'success' : 'secondary',
                })
                return (
                  <tr key={b.id}>
                    <td>
                      <button
                        type="button"
                        className="qr-zoom-trigger"
                        title={QR_ZOOM_TOOLTIP}
                        aria-label={`Phóng to QR hộp ${b.boxNo}`}
                        onClick={e => { e.stopPropagation(); openZoom() }}
                      >
                        <img className="qr-thumb" src={api.stampQrSvgUrl(qrVal, 3)} alt={`QR ${b.boxNo}`} loading="lazy" />
                      </button>
                    </td>
                    <td className="mono" style={{ whiteSpace: 'nowrap', fontSize: 12 }}><b>{b.boxNo}</b></td>
                    <td className="mono" style={{ fontSize: 11.5 }}>
                      <button
                        type="button"
                        className="qr-box-link-btn mono"
                        style={{ fontSize: 11.5 }}
                        title={QR_ZOOM_TOOLTIP}
                        onClick={e => { e.stopPropagation(); openZoom() }}
                      >
                        {qrVal}
                      </button>
                    </td>
                    <td><StatusBadge value={b.flagMap} /></td>
                    <td><StatusBadge value={b.flagUsed} /></td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      </div>
      <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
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

  useVinaPageExport({
    title: 'Mẫu tem in QR',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh mục Mẫu Tem In QR',
      subtitle: `${rows.length} mẫu tem`,
      fileName: 'MiniStamp-MauTemIn',
      columns: [
        { key: 'printTempCode', label: 'Mã mẫu tem' },
        { key: 'printTempName', label: 'Tên mẫu tem' },
        { key: 'tempType', label: 'Loại tem' },
        { key: 'stampMaterial', label: 'Chất liệu' },
        { key: 'printTempStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh mục Mẫu Tem In QR',
      subtitle: `${rows.length} mẫu tem`,
      fileName: 'MiniStamp-MauTemIn',
      columns: [
        { key: 'printTempCode', label: 'Mã mẫu tem' },
        { key: 'printTempName', label: 'Tên mẫu tem' },
        { key: 'tempType', label: 'Loại tem' },
        { key: 'printTempStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
  }, [rows])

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
