/**
 * PrinterMngPage.jsx — Trung tâm Máy in Tem Honeywell & Spooler (port 1:1 2019.6.InBrandCloud/Dev/PrinterMng).
 * Gồm 3 phân hệ: Lệnh in & Spooler (ZPL II + PDF tem nhiệt), Đầu đọc kép Honeywell QC, và Nhật ký Lỗi & In bù.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { api, fmtDateTime, fmtNum } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Modal, Pager, PickerField, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function PrinterMngPage() {
  const [tab, setTab] = useState('orders')
  const [msg, setMsg] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 5000) }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <Icon name="printer" size={18} />
            Quản lý Máy in Tem Nhiệt (Honeywell/ZPL)
          </h2>
          <div className="muted">Hàng đợi lệnh in cuộn tem nhiệt, xem trước ZPL II / TSPL, tải tệp .zpl / in WebSerial USB, đầu đọc Honeywell QC &amp; nhật ký lỗi in bù</div>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'orders' ? 'active' : ''}`} onClick={() => setTab('orders')}>1. Lệnh in &amp; Spooler ZPL/PDF</button>
        <button type="button" className={`tab-btn ${tab === 'scanner' ? 'active' : ''}`} onClick={() => setTab('scanner')}>2. Đầu đọc kép Honeywell QC</button>
        <button type="button" className={`tab-btn ${tab === 'errors' ? 'active' : ''}`} onClick={() => setTab('errors')}>3. Nhật ký Lỗi &amp; In bù</button>
      </div>

      {tab === 'orders' && <PrintOrdersTab flash={flash} />}
      {tab === 'scanner' && <ScannerQcTab flash={flash} />}
      {tab === 'errors' && <SpoolErrorsTab flash={flash} />}
    </div>
  )
}

function PrintOrdersTab({ flash }) {
  const [rows, setRows] = useState([])
  const [q, setQ] = useState('')
  const [status, setStatus] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [showCreate, setShowCreate] = useState(false)
  const [zplModal, setZplModal] = useState(null)
  const [zplLang, setZplLang] = useState('zpl')
  const [serialBusy, setSerialBusy] = useState(false)
  const [form, setForm] = useState({
    orderPDNo: 'PD-2026-001',
    productCode: 'SP001',
    productName: 'Thuốc bảo vệ thực vật Regent 800WG',
    supplierCode: 'SUP01',
    printQty: 70,
    keyPerJob: 7,
    flagOffset: '0',
    printerName: 'Honeywell PM45 · COM3',
    templateCode: 'TPL.BAR.50X30',
  })

  const load = async () => {
    try {
      const r = await api.printerOrders({ q, status })
      setRows(r.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
  }

  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Lệnh in & Spooler ZPL/PDF',
    onExcel: () => api.printerOrdersExcel(),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Lệnh in Tem Honeywell Spooler',
      subtitle: `${rows.length} lệnh in`,
      fileName: 'MiniStamp-LenhInHoneywell',
      columns: [
        { key: 'printOrdNo', label: 'Mã lệnh in' },
        { key: 'productCode', label: 'Mã SP' },
        { key: 'productName', label: 'Sản phẩm' },
        { key: 'printedQty', label: 'Đã in' },
        { key: 'printQty', label: 'SL đặt' },
        { key: 'status', label: 'Trạng thái' },
      ],
      rows,
    }),
  }, [rows])

  const paged = useMemo(() => rows.slice((page - 1) * pageSize, page * pageSize), [rows, page, pageSize])

  const createOrder = async (e) => {
    e.preventDefault()
    try {
      const created = await api.printerOrderCreate({
        ...form,
        printQty: Number(form.printQty) || 70,
        quantity: Number(form.printQty) || 70,
        batchCode: form.orderPDNo,
        labelTemplate: form.templateCode,
        keyPerJob: Number(form.keyPerJob) || 7,
      })
      const job = created.job || created
      flash(true, `Đã tạo lệnh in ${job.printOrdNo} (${fmtNum(job.printQty)} tem) — sẵn sàng ZPL/TSPL.`)
      setShowCreate(false)
      load()
    } catch (err) { flash(false, err.message) }
  }

  const runBatch = async (row) => {
    try {
      const r = await api.printerOrderPrintBatch(row.id, Math.max(1, (row.keyPerJob || 7) * 2))
      const j = r.job || r
      flash(true, `Lệnh ${j.printOrdNo}: Đã in ${fmtNum(j.printedQty)}/${fmtNum(j.printQty)} tem (${j.status}).`)
      load()
    } catch (e) { flash(false, e.message) }
  }

  const openZpl = async (row) => {
    try {
      const payload = await api.printerJobZplTspl(row.id, 12)
      setZplLang('zpl')
      setZplModal({ row, zpl: payload.zpl, tspl: payload.tspl, webSerial: payload.webSerial })
    } catch (e) { flash(false, e.message) }
  }

  const reprintJob = async (row) => {
    try {
      const r = await api.printerJobReprint(row.id, Math.max(1, row.keyPerJob || 7))
      flash(true, `Đã phát lệnh in lại (Reprint) ${r.reprintCount} tem cho ${row.printOrdNo}.`)
      setZplLang('zpl')
      setZplModal({ row, zpl: r.zpl, tspl: r.tspl })
      load()
    } catch (e) { flash(false, e.message) }
  }

  const reportQuickError = async (row) => {
    try {
      const err = await api.printerJobError(row.id, {
        errorCode: 'ERR_RIBBON_BREAK',
        errorDetail: `Báo lỗi rách ruy-băng / lệch tem nhiệt tại lệnh ${row.printOrdNo}`,
        actionTaken: 'REPRINT',
        reprintFromSeq: row.seqStart || 1,
        reprintToSeq: (row.seqStart || 1) + (row.keyPerJob || 7) - 1,
      })
      flash(true, `Đã ghi nhận lỗi #${err.id} (${err.errorCode}) cho lệnh ${row.printOrdNo}.`)
    } catch (e) { flash(false, e.message) }
  }

  const sendWebSerial = async (rawCmd, label) => {
    if (typeof navigator === 'undefined' || !('serial' in navigator)) {
      flash(false, 'Trình duyệt chưa hỗ trợ WebSerial API (cần Chrome/Edge Desktop qua HTTPS/localhost). Hãy dùng nút Tải tệp .zpl/.tspl 1-click.')
      return
    }
    setSerialBusy(true)
    let port = null
    try {
      port = await navigator.serial.requestPort()
      await port.open({ baudRate: 9600, dataBits: 8, stopBits: 1, parity: 'none' })
      const writer = port.writable.getWriter()
      await writer.write(new TextEncoder().encode(rawCmd))
      writer.releaseLock()
      await port.close()
      flash(true, `Đã truyền lệnh ${label} trực tiếp tới máy in nhiệt qua cổng USB WebSerial (9600 baud).`)
    } catch (e) {
      try { if (port?.readable || port?.writable) await port.close() } catch { /* ignore */ }
      flash(false, `Không thể truyền WebSerial: ${e.message || 'Người dùng đã hủy chọn cổng COM/USB'}.`)
    } finally {
      setSerialBusy(false)
    }
  }

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item" style={{ flex: 2 }}>
          <label>Tìm lệnh in / Lệnh SX / Sản phẩm</label>
          <input value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && load()} placeholder="VD: PRN-, PD-, SP001..." />
        </div>
        <div className="f-item">
          <label>Trạng thái Spooler</label>
          <select value={status} onChange={e => setStatus(e.target.value)}>
            <option value="">Tất cả</option>
            <option value="READY">Sẵn sàng (READY)</option>
            <option value="PRINTING">Đang in (PRINTING)</option>
            <option value="PAUSED">Tạm dừng (PAUSED)</option>
            <option value="COMPLETED">Hoàn tất (COMPLETED)</option>
          </select>
        </div>
        <button type="button" className="btn ghost sm" onClick={load}>Lọc dữ liệu</button>
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo lệnh in Honeywell</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Mã lệnh in</th>
              <th>Lệnh sản xuất</th>
              <th>Sản phẩm</th>
              <th>Máy in / Mẫu</th>
              <th className="right">SL In / Kế hoạch</th>
              <th>Khóa/Job</th>
              <th>In bù</th>
              <th>Trạng thái</th>
              <th>Cập nhật</th>
              <th>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {paged.length === 0 && <tr><td colSpan={10} className="center muted" style={{ padding: 18 }}>Chưa có lệnh in nào.</td></tr>}
            {paged.map(r => (
              <tr key={r.id}>
                <td className="mono"><b>{r.printOrdNo}</b></td>
                <td className="mono">{r.orderPDNo}</td>
                <td><b>{r.productCode}</b> · {r.productName || '—'}</td>
                <td><div>{r.printerName}</div><div className="muted mono" style={{ fontSize: 11 }}>{r.templateCode}</div></td>
                <td className="right mono"><b>{fmtNum(r.printedQty)}</b> / {fmtNum(r.printQty)}</td>
                <td className="mono center">{r.keyPerJob}</td>
                <td><span className="pill">{r.flagOffset === '1' ? 'In bù (Offset)' : 'Thường'}</span></td>
                <td><StatusBadge value={r.status} /></td>
                <td className="muted">{fmtDateTime(r.createdDTimeUTC)}</td>
                <td>
                  <div className="row" style={{ gap: 4, flexWrap: 'nowrap' }}>
                    {r.status !== 'COMPLETED' && (
                      <button type="button" className="btn xs" onClick={() => runBatch(r)}>Đẩy Spooler</button>
                    )}
                    <button type="button" className="btn ghost xs" onClick={() => openZpl(r)}>ZPL/TSPL</button>
                    <button type="button" className="btn ghost xs" onClick={() => api.printerJobDownloadZpl(r.id, 12).catch(e => flash(false, e.message))}>.zpl</button>
                    <button type="button" className="btn ghost xs" onClick={() => reprintJob(r)}>In lại</button>
                    <button type="button" className="btn ghost xs" onClick={() => reportQuickError(r)}>Báo lỗi</button>
                    <button type="button" className="btn ghost xs" onClick={() => api.printerOrderLabelsPdf(r.id, 12).catch(e => flash(false, e.message))}>
                      PDF Tem
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />

      {showCreate && (
        <Modal title="Tạo Lệnh In Tem Cuộn Honeywell" onClose={() => setShowCreate(false)} footer={null}>
          <form onSubmit={createOrder}>
            <div className="form-grid">
              <div><label>Mã lệnh SX (OrderPDNo) *</label><input required value={form.orderPDNo} onChange={e => setForm(p => ({ ...p, orderPDNo: e.target.value }))} /></div>
              <div>
                <PickerField label="Sản phẩm *" type="product" value={form.productCode}
                  onChange={v => setForm(p => ({ ...p, productCode: v }))}
                  onPickRow={r => setForm(p => ({ ...p, productCode: r.code || r.productCode, productName: r.name || r.productName || p.productName }))} />
              </div>
              <div><label>Tên sản phẩm</label><input value={form.productName} onChange={e => setForm(p => ({ ...p, productName: e.target.value }))} /></div>
              <div><label>Nhà cung cấp / Tổ in</label><input value={form.supplierCode} onChange={e => setForm(p => ({ ...p, supplierCode: e.target.value }))} /></div>
              <div><label>Số lượng tem cần in</label><input type="number" min="1" max="50000" value={form.printQty} onChange={e => setForm(p => ({ ...p, printQty: e.target.value }))} /></div>
              <div><label>KeyPerJob (mặc định 7)</label><input type="number" min="1" max="50" value={form.keyPerJob} onChange={e => setForm(p => ({ ...p, keyPerJob: e.target.value }))} /></div>
              <div>
                <label>Chế độ Offset (In bù)</label>
                <select value={form.flagOffset} onChange={e => setForm(p => ({ ...p, flagOffset: e.target.value }))}>
                  <option value="0">0 - In thường theo dải tuần tự</option>
                  <option value="1">1 - In bù tem hỏng</option>
                </select>
              </div>
              <div><label>Máy in / Cổng kết nối</label><input value={form.printerName} onChange={e => setForm(p => ({ ...p, printerName: e.target.value }))} /></div>
            </div>
            <div className="row" style={{ justifyContent: 'flex-end', marginTop: 14 }}>
              <button type="button" className="btn gray sm" onClick={() => setShowCreate(false)}>Hủy</button>
              <button type="submit" className="btn sm">Tạo lệnh in</button>
            </div>
          </form>
        </Modal>
      )}

      {zplModal && (
        <Modal title={`Mã ZPL II / TSPL & Cầu nối WebSerial — ${zplModal.row.printOrdNo}`} size="wide" onClose={() => setZplModal(null)} footer={
          <>
            <button type="button" className="btn sm" disabled={serialBusy} onClick={() => sendWebSerial(zplLang === 'tspl' ? zplModal.tspl : zplModal.zpl, zplLang.toUpperCase())}>
              <Icon name="printer" size={14} /> {serialBusy ? 'Đang truyền USB...' : `In ngay qua WebSerial (${zplLang.toUpperCase()})`}
            </button>
            <button type="button" className="btn ghost sm" onClick={() => api.printerJobDownloadZpl(zplModal.row.id, 12).catch(e => flash(false, e.message))}>
              Tải tệp .zpl
            </button>
            <button type="button" className="btn ghost sm" onClick={() => api.printerJobDownloadTspl(zplModal.row.id, 12).catch(e => flash(false, e.message))}>
              Tải tệp .tspl
            </button>
            <button type="button" className="btn ghost sm" onClick={() => api.printerOrderLabelsPdf(zplModal.row.id, 12).catch(e => flash(false, e.message))}>
              Xem trước PDF Tem
            </button>
            <button type="button" className="btn gray sm" onClick={() => setZplModal(null)}>Đóng</button>
          </>
        }>
          <div className="row" style={{ justifyContent: 'space-between', marginBottom: 10 }}>
            <div className="tabs" style={{ marginBottom: 0 }}>
              <button type="button" className={`tab-btn ${zplLang === 'zpl' ? 'active' : ''}`} onClick={() => setZplLang('zpl')}>ZPL II (^XA...^XZ · Zebra/Honeywell)</button>
              <button type="button" className={`tab-btn ${zplLang === 'tspl' ? 'active' : ''}`} onClick={() => setZplLang('tspl')}>TSPL (SIZE/QRCODE/PRINT · TSC/Honeywell)</button>
            </div>
            <span className="pill">USB Serial · 9600 8N1</span>
          </div>
          <pre style={{ background: '#0f172a', color: '#e2e8f0', padding: 12, borderRadius: 8, maxHeight: 340, overflow: 'auto', fontSize: 12 }}>
            {zplLang === 'tspl' ? (zplModal.tspl || '') : (zplModal.zpl || '')}
          </pre>
        </Modal>
      )}
    </div>
  )
}

function ScannerQcTab({ flash }) {
  const [logs, setLogs] = useState([])
  const [form, setForm] = useState({
    printOrdNo: '',
    qrId: '',
    pin: '',
    scannerPort1: 'COM3 · Honeywell 1950g',
    scannerPort2: 'COM4 · Honeywell HF600',
  })

  const load = async () => {
    try { setLogs((await api.printerScannerQc(form.printOrdNo)).items) }
    catch (e) { flash(false, e.message) }
  }

  useEffect(() => {
    load()
    api.printerOrders({}).then(r => {
      if (r.items?.[0]) setForm(p => ({ ...p, printOrdNo: p.printOrdNo || r.items[0].printOrdNo }))
    }).catch(() => {})
  }, [])

  useVinaPageExport({
    title: 'Đầu đọc kép Honeywell QC',
    onExcel: () => api.exportScreenExcel({
      title: 'Nhật ký Kiểm định Đầu đọc Kép Honeywell QC',
      subtitle: `${logs.length} lượt kiểm định`,
      fileName: 'MiniStamp-HoneywellQC',
      columns: [
        { key: 'printOrdNo', label: 'Lệnh in' },
        { key: 'scannerPort1', label: 'Scanner 1' },
        { key: 'scannerPort2', label: 'Scanner 2' },
        { key: 'qrIdScanned', label: 'QR quét' },
        { key: 'readOk', label: 'Đạt QC' },
        { key: 'qcMessage', label: 'Thông báo' },
      ],
      rows: logs,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Nhật ký Kiểm định Đầu đọc Kép Honeywell QC',
      subtitle: `${logs.length} lượt kiểm định`,
      fileName: 'MiniStamp-HoneywellQC',
      columns: [
        { key: 'printOrdNo', label: 'Lệnh in' },
        { key: 'qrIdScanned', label: 'QR quét' },
        { key: 'readOk', label: 'Đạt QC' },
        { key: 'qcMessage', label: 'Thông báo' },
      ],
      rows: logs,
    }),
  }, [logs])

  const submitQc = async (e) => {
    e.preventDefault()
    try {
      const r = await api.printerScannerQcVerify(form)
      flash(r.readOk, `${r.readOk ? 'QC ĐẠT' : 'CẢNH BÁO QC'}: ${r.qcMessage}`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  return (
    <div>
      <form onSubmit={submitQc} className="filter-bar" style={{ background: '#f8fafc' }}>
        <div className="f-item"><label>Mã lệnh in *</label><input required value={form.printOrdNo} onChange={e => setForm(p => ({ ...p, printOrdNo: e.target.value }))} /></div>
        <div className="f-item"><label>Mã QR kiểm chứng *</label><input required value={form.qrId} onChange={e => setForm(p => ({ ...p, qrId: e.target.value }))} placeholder="VD: IB-2026-0001" /></div>
        <div className="f-item"><label>Mã PIN đối chiếu</label><input value={form.pin} onChange={e => setForm(p => ({ ...p, pin: e.target.value }))} placeholder="Để trống hoặc nhập PIN" /></div>
        <div className="f-item"><label>Scanner COM 1</label><input value={form.scannerPort1} onChange={e => setForm(p => ({ ...p, scannerPort1: e.target.value }))} /></div>
        <div className="f-item"><label>Scanner COM 2</label><input value={form.scannerPort2} onChange={e => setForm(p => ({ ...p, scannerPort2: e.target.value }))} /></div>
        <button type="submit" className="btn sm">Quét kiểm định QC</button>
      </form>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Lệnh in</th><th>Cổng Scanner 1</th><th>Cổng Scanner 2</th><th>QR quét</th><th>PIN</th><th>Kết quả QC</th><th>Thông báo</th><th>Thời gian</th></tr></thead>
          <tbody>
            {logs.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Chưa có dữ liệu kiểm định đầu đọc Honeywell.</td></tr>}
            {logs.map(l => (
              <tr key={l.id}>
                <td className="mono"><b>{l.printOrdNo}</b></td>
                <td className="mono">{l.scannerPort1}</td>
                <td className="mono">{l.scannerPort2}</td>
                <td className="mono"><b>{l.qrIdScanned}</b></td>
                <td className="mono">{l.pinScanned || '—'}</td>
                <td><StatusBadge value={l.readOk ? 'PASS' : 'ALARM'} /></td>
                <td>{l.qcMessage}</td>
                <td className="muted">{fmtDateTime(l.scannedDTimeUTC)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}

function SpoolErrorsTab({ flash }) {
  const [errors, setErrors] = useState([])
  const [form, setForm] = useState({
    printOrdNo: 'LENH-IN-2601',
    errorCode: 'RIBBON_OUT',
    errorDetail: 'Hết mực ruy băng trên đầu in Honeywell PM45',
    actionTaken: 'REPRINT',
    reprintFromSeq: 15,
    reprintToSeq: 21,
  })

  const load = async () => {
    try { setErrors((await api.printerErrors()).items) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Nhật ký Lỗi & In bù Spooler',
    onExcel: () => api.exportScreenExcel({
      title: 'Nhật ký Sự cố Máy in & Lịch In bù',
      subtitle: `${errors.length} sự cố`,
      fileName: 'MiniStamp-LoiMayIn',
      columns: [
        { key: 'printOrdNo', label: 'Lệnh in' },
        { key: 'errorCode', label: 'Mã lỗi' },
        { key: 'errorDetail', label: 'Chi tiết' },
        { key: 'actionTaken', label: 'Xử lý' },
        { key: 'resolvedFlag', label: 'Đã sửa' },
      ],
      rows: errors,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Nhật ký Sự cố Máy in & Lịch In bù',
      subtitle: `${errors.length} sự cố`,
      fileName: 'MiniStamp-LoiMayIn',
      columns: [
        { key: 'printOrdNo', label: 'Lệnh in' },
        { key: 'errorCode', label: 'Mã lỗi' },
        { key: 'actionTaken', label: 'Xử lý' },
        { key: 'resolvedFlag', label: 'Đã sửa' },
      ],
      rows: errors,
    }),
  }, [errors])

  const addError = async (e) => {
    e.preventDefault()
    try {
      await api.printerErrorAdd({
        ...form,
        reprintFromSeq: Number(form.reprintFromSeq) || 1,
        reprintToSeq: Number(form.reprintToSeq) || 1,
      })
      flash(true, `Đã ghi nhận lỗi ${form.errorCode} & lên kế hoạch ${form.actionTaken}.`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  const resolve = async (id) => {
    try {
      await api.printerErrorResolve(id)
      flash(true, 'Đã đánh dấu xử lý xong sự cố in.')
      load()
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div>
      <form onSubmit={addError} className="filter-bar" style={{ background: '#f8fafc' }}>
        <div className="f-item"><label>Mã lệnh in *</label><input required value={form.printOrdNo} onChange={e => setForm(p => ({ ...p, printOrdNo: e.target.value }))} /></div>
        <div className="f-item"><label>Mã lỗi *</label><input required value={form.errorCode} onChange={e => setForm(p => ({ ...p, errorCode: e.target.value }))} /></div>
        <div className="f-item" style={{ flex: 2 }}><label>Chi tiết sự cố</label><input value={form.errorDetail} onChange={e => setForm(p => ({ ...p, errorDetail: e.target.value }))} /></div>
        <div className="f-item">
          <label>Hành động</label>
          <select value={form.actionTaken} onChange={e => setForm(p => ({ ...p, actionTaken: e.target.value }))}>
            <option value="REPRINT">REPRINT (In bù)</option>
            <option value="PAUSE_SPOOLER">PAUSE_SPOOLER (Tạm dừng)</option>
            <option value="SKIP_BAD_LABEL">SKIP_BAD_LABEL (Bỏ qua tem hỏng)</option>
          </select>
        </div>
        <div className="f-item" style={{ maxWidth: 95 }}><label>Từ STT</label><input type="number" value={form.reprintFromSeq} onChange={e => setForm(p => ({ ...p, reprintFromSeq: e.target.value }))} /></div>
        <div className="f-item" style={{ maxWidth: 95 }}><label>Đến STT</label><input type="number" value={form.reprintToSeq} onChange={e => setForm(p => ({ ...p, reprintToSeq: e.target.value }))} /></div>
        <button type="submit" className="btn sm">+ Ghi lỗi &amp; In bù</button>
      </form>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Lệnh in</th><th>Mã lỗi</th><th>Chi tiết lỗi</th><th>Xử lý</th><th>Dải in bù</th><th>Trạng thái</th><th>Thời gian</th><th>Thao tác</th></tr></thead>
          <tbody>
            {errors.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Không có lỗi in nào.</td></tr>}
            {errors.map(er => (
              <tr key={er.id}>
                <td className="mono"><b>{er.printOrdNo}</b></td>
                <td className="mono">{er.errorCode}</td>
                <td>{er.errorDetail}</td>
                <td><span className="pill">{er.actionTaken}</span></td>
                <td className="mono">#{er.reprintFromSeq} → #{er.reprintToSeq}</td>
                <td><StatusBadge value={er.resolvedFlag === '1' ? 'RESOLVED' : 'OPEN'} /></td>
                <td className="muted">{fmtDateTime(er.createdDTimeUTC)}</td>
                <td>
                  {er.resolvedFlag !== '1'
                    ? <button type="button" className="btn success xs" onClick={() => resolve(er.id)}>Xác nhận đã sửa</button>
                    : <span className="muted">Đã đóng</span>}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
