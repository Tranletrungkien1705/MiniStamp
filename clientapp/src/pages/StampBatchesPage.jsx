import React, { useEffect, useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { api, exportRowsCsv, fmtDate, fmtNum } from '../api'
import QrZoomModal from '../components/QrZoomModal'
import { Flash, Modal, Pager, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const QR_ZOOM_TOOLTIP = 'Bấm để phóng to mã QR để quét'

/**
 * Trang quản lý Lô tem QR, Đợt sinh tem, Kho bí mật & Thùng hộp và Mẫu tem in.
 * Tạo mới và Xem chi tiết Lô tem / Đợt sinh tem mở toàn màn hình tại
 * #/stamp-batches/new, #/stamp-batches/:id, #/gen-times/new, #/gen-times/:id.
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
            <div className="muted">Quản trị phát hành mã QR/PIN chống giả, đợt sinh tem, tem bí mật, thùng hộp và mẫu tem in · Nhấp đúp dòng bất kỳ để mở chi tiết toàn màn hình</div>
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
  const nav = useNavigate()
  const [batches, setBatches] = useState([])
  const [stamps, setStamps] = useState([])
  const [q, setQ] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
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
        <button type="button" className="btn sm" onClick={() => nav('/stamp-batches/new')}>+ Sinh lô tem QR mới</button>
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
                <tr
                  key={b.id}
                  className="clickable"
                  data-no-row-detail="true"
                  title="Nhấp đúp để mở màn hình chi tiết lô tem QR"
                  onDoubleClick={() => nav(`/stamp-batches/${b.id}`)}
                >
                  <td className="mono">
                    <Link to={`/stamp-batches/${b.id}`} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                      {b.code}
                    </Link>
                  </td>
                  <td>{b.product || '—'}</td>
                  <td className="mono">{b.lotNo || '—'}</td>
                  <td>{fmtDate(b.mfgDate)}</td>
                  <td className="right"><b>{fmtNum(b.quantity)}</b></td>
                  <td><span className={`badge ${allVoid ? 'danger' : 'success'}`}>{allVoid ? 'Đã thu hồi' : 'Hiệu lực'}</span></td>
                  <td>{fmtDate(b.createdAt)}</td>
                  <td>
                    <button
                      type="button"
                      className="btn ghost xs"
                      onClick={e => { e.stopPropagation(); nav(`/stamp-batches/${b.id}`) }}
                    >
                      Xem QR / PIN
                    </button>
                  </td>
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

      <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
    </div>
  )
}

function GenTimesTab({ flash }) {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [summary, setSummary] = useState(null)
  const [q, setQ] = useState('')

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
        <button type="button" className="btn sm" onClick={() => nav('/gen-times/new')}>+ Tạo đợt sinh tem</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Số đợt sinh</th><th>Mã SP</th><th>Tên sản phẩm</th><th>Mẫu tem</th><th>Loại QR</th><th className="right">SL</th><th>Lô SX</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Chưa có đợt sinh tem.</td></tr>}
            {rows.map(g => (
              <tr
                key={g.id}
                className="clickable"
                data-no-row-detail="true"
                title="Nhấp đúp để mở màn hình chi tiết đợt sinh tem"
                onDoubleClick={() => nav(`/gen-times/${g.id}`)}
              >
                <td className="mono">
                  <Link to={`/gen-times/${g.id}`} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                    {g.genTimesNo}
                  </Link>
                </td>
                <td className="mono">{g.productCode}</td>
                <td>{g.productName}</td>
                <td className="mono">{g.printTempCode || '—'}</td>
                <td><span className="pill">{g.qrType}</span></td>
                <td className="right">{fmtNum(g.qty)}</td>
                <td className="mono">{g.productionLotNo || '—'}</td>
                <td>
                  <div className="row" onClick={e => e.stopPropagation()}>
                    <button type="button" className="btn ghost xs" onClick={() => nav(`/gen-times/${g.id}`)}>Chi tiết</button>
                    <button type="button" className="btn danger xs" onClick={() => del(g.id)}>Xóa</button>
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
