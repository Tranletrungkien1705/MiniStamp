import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { Link, useLocation, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { api, exportRowsCsv, fmtDate, fmtDateTime, fmtNum } from '../api'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'
import QrZoomModal from '../components/QrZoomModal'
import { Flash, Pager, PickerField, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const QR_ZOOM_TOOLTIP = 'Bấm để phóng to mã QR 360×360px để quét trực tiếp'

export default function VerifyActivationDetailPage() {
  const { id: rawId } = useParams()
  const [searchParams] = useSearchParams()
  const nav = useNavigate()
  const loc = useLocation()

  const decodedId = useMemo(() => {
    try { return decodeURIComponent(rawId || '') } catch { return rawId || '' }
  }, [rawId])
  const requestedType = (searchParams.get('type') || '').toLowerCase()

  const [tab, setTab] = useState('trace') // trace | metadata | telemetry | security
  const [verifiedId, setVerifiedId] = useState(null)
  const [gpsEvent, setGpsEvent] = useState(null)
  const [gpsHistory, setGpsHistory] = useState([])
  const [verifyRes, setVerifyRes] = useState(null)
  const [areaCheck, setAreaCheck] = useState(null)
  const [fraudAlerts, setFraudAlerts] = useState([])
  const [stampInfo, setStampInfo] = useState(null)
  const [linkedBatch, setLinkedBatch] = useState(null)
  const [linkedInvIn, setLinkedInvIn] = useState(null)
  const [linkedInvOut, setLinkedInvOut] = useState(null)

  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [msg, setMsg] = useState(() => (loc.state?.flash ? { ok: true, text: loc.state.flash } : null))
  const [zoomQr, setZoomQr] = useState(null)

  // Inline warranty activation form
  const [actForm, setActForm] = useState({ phoneNoUser: '0912345678', dealerNameUser: '', areaName: 'Miền Bắc' })
  // Whitelist region update form
  const [regionForm, setRegionForm] = useState({ mma_AreaCode: '', mma_AreaName: '', areaName: '' })
  // Telemetry table pagination
  const [gpsPage, setGpsPage] = useState(1)
  const [gpsPageSize, setGpsPageSize] = useState(15)
  const [confirmDelete, setConfirmDelete] = useState(false)

  const flash = useCallback((ok, text) => {
    setMsg({ ok, text })
    if (ok) window.setTimeout(() => setMsg(prev => (prev?.text === text ? null : prev)), 5000)
  }, [])

  const loadBySerialCode = useCallback(async (serialCode, seedVid = null, seedGps = null) => {
    const code = String(serialCode || '').trim()
    const [verifyData, areaData, gpsRes, alertRes, stampsRes, vidSearchRes, batchesRes, invInsRes, invOutsRes] = await Promise.all([
      code ? api.verify(code).catch(() => null) : Promise.resolve(null),
      code ? api.verifiedIdCheckAreaByProduct(code).catch(() => null) : Promise.resolve(null),
      code ? api.gpsSearches({ productId: code }).catch(() => ({ items: [] })) : Promise.resolve({ items: [] }),
      code ? api.fraudAlerts({ q: code }).catch(() => ({ items: [] })) : Promise.resolve({ items: [] }),
      code ? api.stamps({ q: code }).catch(() => ({ items: [] })) : Promise.resolve({ items: [] }),
      !seedVid && code ? api.verifiedIds({ idNo: code }).catch(() => ({ items: [] })) : Promise.resolve({ items: [] }),
      api.batches().catch(() => []),
      api.inventoryIns({}).catch(() => ({ items: [] })),
      api.inventoryOuts({}).catch(() => ({ items: [] })),
    ])

    const resolvedVid = seedVid || (vidSearchRes?.items || []).find(v =>
      String(v.idNo || '').toLowerCase() === code.toLowerCase()
    ) || (vidSearchRes?.items || [])[0] || null

    const combinedGps = []
    const seenGps = new Set()
    const pushGps = (g) => {
      if (!g) return
      const key = g.id ?? `${g.productId}-${g.createDTimeUTC}-${g.locationX}-${g.locationY}`
      if (seenGps.has(key)) return
      seenGps.add(key)
      combinedGps.push(g)
    }
    if (seedGps) pushGps(seedGps)
    for (const g of (areaData?.gpsHistory || [])) pushGps(g)
    for (const g of (gpsRes?.items || [])) pushGps(g)

    const matchedStamp = (stampsRes?.items || []).find(s =>
      String(s.qrId || '').toLowerCase() === code.toLowerCase()
    ) || (stampsRes?.items || [])[0] || null

    const batchList = Array.isArray(batchesRes) ? batchesRes : (batchesRes?.items || [])
    const invInList = invInsRes?.items || []
    const invOutList = invOutsRes?.items || []
    const batchHit = batchList.find(b =>
      (verifyData?.batch?.id && b.id === verifyData.batch.id) ||
      (matchedStamp?.batchId && b.id === matchedStamp.batchId) ||
      (resolvedVid?.productionLotNo && (b.lotNo === resolvedVid.productionLotNo || b.code === resolvedVid.productionLotNo)) ||
      (matchedStamp?.batch && (b.code === matchedStamp.batch || b.lotNo === matchedStamp.batch))
    ) || batchList[0] || null
    const invInNo = resolvedVid?.iF_InvInNo || ''
    const invOutNo = resolvedVid?.iF_InvOutNo || batchHit?.assignedOutNo || ''
    const invInHit = invInList.find(i => invInNo && i.iF_InvInNo === invInNo) || invInList[0] || null
    const invOutHit = invOutList.find(o => invOutNo && o.iF_InvOutNo === invOutNo) || invOutList[0] || null

    setVerifiedId(resolvedVid)
    setGpsEvent(seedGps || combinedGps[0] || null)
    setGpsHistory(combinedGps)
    setVerifyRes(verifyData)
    setAreaCheck(areaData)
    setFraudAlerts(alertRes?.items || [])
    setStampInfo(matchedStamp)
    setLinkedBatch(batchHit)
    setLinkedInvIn(invInHit)
    setLinkedInvOut(invOutHit)

    if (resolvedVid) {
      setActForm(prev => ({
        phoneNoUser: prev.phoneNoUser || resolvedVid.phoneNoUser || '0912345678',
        dealerNameUser: resolvedVid.dealerNameUser || resolvedVid.mc_CustomerName || resolvedVid.customerName || prev.dealerNameUser || 'Đại lý phân phối',
        areaName: resolvedVid.areaName || resolvedVid.mma_AreaName || prev.areaName || 'Miền Bắc',
      }))
      setRegionForm({
        mma_AreaCode: resolvedVid.mma_AreaCode || '',
        mma_AreaName: resolvedVid.mma_AreaName || '',
        areaName: resolvedVid.areaName || resolvedVid.mma_AreaName || '',
      })
    }
  }, [])

  const load = useCallback(async () => {
    if (!decodedId) return
    setLoading(true)
    try {
      const isNumeric = /^\d+$/.test(decodedId)

      if (requestedType === 'gps' && isNumeric) {
        const allGps = await api.gpsSearches({})
        const target = (allGps.items || []).find(g => Number(g.id) === Number(decodedId))
        if (!target) throw new Error(`Không tìm thấy bản ghi quét GPS #${decodedId}.`)
        await loadBySerialCode(target.productId || decodedId, null, target)
        setLoading(false)
        return
      }

      if ((requestedType === 'verified' || (!requestedType && isNumeric)) && isNumeric) {
        try {
          const vid = await api.verifiedIdGet(Number(decodedId))
          if (vid) {
            await loadBySerialCode(vid.idNo || decodedId, vid, null)
            setLoading(false)
            return
          }
        } catch (vidErr) {
          if (requestedType === 'verified') throw vidErr
        }
      }

      // Fallback / QR code direct lookup
      await loadBySerialCode(decodedId, null, null)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }, [decodedId, requestedType, loadBySerialCode, flash])

  useEffect(() => { load() }, [load])

  const serialCode = useMemo(() => (
    verifiedId?.idNo || gpsEvent?.productId || stampInfo?.qrId || decodedId
  ), [verifiedId, gpsEvent, stampInfo, decodedId])

  const hasAnyRecord = Boolean(verifiedId || gpsEvent || verifyRes?.found || stampInfo || gpsHistory.length > 0 || fraudAlerts.length > 0)

  const isBlocked = useMemo(() => (
    verifiedId?.flagNG === '1' || stampInfo?.status === 2 || verifyRes?.stamp?.status === 2
  ), [verifiedId, stampInfo, verifyRes])

  const isAreaMismatch = useMemo(() => {
    if (areaCheck?.hasAreaMismatch) return true
    if (verifiedId?.mma_AreaName && verifiedId?.areaName) {
      return !String(verifiedId.areaName).toLowerCase().includes(String(verifiedId.mma_AreaName).toLowerCase())
    }
    return false
  }, [areaCheck, verifiedId])

  const scanCount = useMemo(() => (
    Math.max(Number(verifyRes?.stamp?.scanCount || 0), Number(stampInfo?.scanCount || 0), gpsHistory.length)
  ), [verifyRes, stampInfo, gpsHistory])

  const isActivated = Boolean(verifiedId?.warrantyDateStart || verifyRes?.stamp?.activated || stampInfo?.activatedPhone)

  const anomalyAnalysis = useMemo(() => {
    const factors = []
    let score = 0

    const maxAlertScore = fraudAlerts.reduce((mx, a) => Math.max(mx, Number(a.riskScore || 0)), 0)
    const openAlertCount = fraudAlerts.filter(a => a.status === 'OPEN' || a.status === 'INVESTIGATING').length
    if (maxAlertScore > 0) {
      score = Math.max(score, maxAlertScore)
      factors.push({
        rule: 'Cảnh báo hệ thống Anti-Fraud',
        status: openAlertCount > 0 ? 'NGUY CƠ' : 'ĐÃ XỬ LÝ',
        tone: openAlertCount > 0 ? 'danger' : 'warning',
        points: maxAlertScore,
        detail: `${fraudAlerts.length} cảnh báo (${openAlertCount} đang mở), điểm rủi ro tối đa ${maxAlertScore}/100.`,
      })
    } else {
      factors.push({
        rule: 'Cảnh báo hệ thống Anti-Fraud',
        status: 'AN TOÀN',
        tone: 'success',
        points: 0,
        detail: 'Chưa ghi nhận cảnh báo Impossible Travel hoặc nhân bản mã QR.',
      })
    }

    if (isBlocked) {
      score = Math.min(100, Math.max(score + 40, 85))
      factors.push({
        rule: 'Trạng thái khóa / Blacklist (FlagNG)',
        status: 'ĐÃ CHẶN',
        tone: 'danger',
        points: 40,
        detail: 'Tem đang nằm trong danh sách chặn (FlagNG=1 / Vô hiệu hóa).',
      })
    } else {
      factors.push({
        rule: 'Trạng thái khóa / Whitelist (FlagNG)',
        status: 'WHITELIST',
        tone: 'success',
        points: 0,
        detail: 'Tem hợp lệ, đang được cho phép xác thực bình thường.',
      })
    }

    if (isAreaMismatch) {
      score = Math.min(100, score + 35)
      factors.push({
        rule: 'Kiểm tra địa bàn phân phối GPS',
        status: 'LẤN VÙNG',
        tone: 'danger',
        points: 35,
        detail: areaCheck?.mismatchDetail || `Phân bổ "${verifiedId?.mma_AreaName || '—'}" nhưng phát hiện quét tại "${verifiedId?.areaName || gpsEvent?.ipLocation || 'ngoài vùng'}".`,
      })
    } else {
      factors.push({
        rule: 'Kiểm tra địa bàn phân phối GPS',
        status: 'ĐÚNG VÙNG',
        tone: 'success',
        points: 0,
        detail: `Vùng phân bổ: ${verifiedId?.mma_AreaName || 'Toàn quốc'} · Khớp vị trí quét.`,
      })
    }

    if (scanCount >= 5) {
      const pts = scanCount >= 10 ? 25 : 15
      score = Math.min(100, score + pts)
      factors.push({
        rule: 'Tần suất quét xác thực bất thường',
        status: 'CẢNH BÁO',
        tone: 'warning',
        points: pts,
        detail: `Mã tem đã được quét ${scanCount} lần (ngưỡng theo dõi >= 5 lần).`,
      })
    } else {
      factors.push({
        rule: 'Tần suất quét xác thực',
        status: 'BÌNH THƯỜNG',
        tone: 'success',
        points: 0,
        detail: `${scanCount} lượt quét ghi nhận, nằm trong ngưỡng tiêu chuẩn.`,
      })
    }

    const level = score >= 75 ? { label: 'NGUY CƠ CAO', tone: 'danger' }
      : score >= 35 ? { label: 'CẦN THEO DÕI', tone: 'warning' }
        : { label: 'AN TOÀN', tone: 'success' }

    return { score, level, factors, openAlertCount }
  }, [fraudAlerts, isBlocked, isAreaMismatch, areaCheck, verifiedId, gpsEvent, scanCount])

  const traceEvents = useMemo(() => {
    const evs = []
    if (verifiedId?.createDTimeUTC) {
      evs.push({
        id: 'create',
        time: verifiedId.createDTimeUTC,
        stage: 'Khởi tạo tem xác thực',
        actor: verifiedId.createBy || 'Hệ thống',
        location: verifiedId.invCode || 'Kho tổng',
        detail: `Mã ${verifiedId.idNo} · SP ${verifiedId.mp_ProductName || verifiedId.productCode || '—'} · Lô ${verifiedId.productionLotNo || '—'}`,
        tone: 'primary',
      })
    }
    if (verifiedId?.invInDTime || verifiedId?.iF_InvInNo) {
      evs.push({
        id: 'invin',
        time: verifiedId.invInDTime || verifiedId.mapIDDTimeUTC,
        stage: 'Nhập kho tem & Ghép sản phẩm',
        actor: verifiedId.invBy || verifiedId.mapIDBy || 'Kho',
        location: verifiedId.invName || verifiedId.invCode || '—',
        detail: `Phiếu nhập: ${verifiedId.iF_InvInNo || '—'} · Hộp/Thùng: ${verifiedId.boxNo || verifiedId.canNo || '—'}`,
        tone: 'info',
      })
    }
    if (verifiedId?.invOutDTime || verifiedId?.iF_InvOutNo) {
      evs.push({
        id: 'invout',
        time: verifiedId.invOutDTime,
        stage: 'Xuất kho phân phối đại lý',
        actor: verifiedId.invOutBy || 'Kho xuất',
        location: verifiedId.mma_AreaName || verifiedId.mma_AreaCode || '—',
        detail: `Phiếu xuất: ${verifiedId.iF_InvOutNo || '—'} · Đại lý: ${verifiedId.mc_CustomerName || verifiedId.customerName || verifiedId.customerCode || '—'}`,
        tone: 'info',
      })
    }
    for (const g of gpsHistory) {
      evs.push({
        id: `gps-${g.id || g.createDTimeUTC}`,
        time: g.createDTimeUTC || g.logLUDTimeUTC,
        stage: 'Quét xác thực QR / GPS',
        actor: g.phoneNumber || g.createBy || 'Người tiêu dùng',
        location: g.ipLocation || (g.locationX != null ? `${g.locationX}, ${g.locationY}` : '—'),
        detail: `IP: ${g.ipAdress || '—'} · Tọa độ: ${g.locationX ?? '—'}, ${g.locationY ?? '—'} · ACC: ${g.accCode || '—'}`,
        tone: isAreaMismatch ? 'warning' : 'success',
      })
    }
    if (verifiedId?.warrantyDateStart || verifyRes?.stamp?.activated) {
      evs.push({
        id: 'warranty',
        time: verifiedId?.warrantyDateStart || verifyRes?.stamp?.activated,
        stage: 'Kích hoạt Bảo hành Điện tử',
        actor: verifiedId?.phoneNoUser || stampInfo?.activatedPhone || 'Khách hàng',
        location: verifiedId?.areaName || verifiedId?.dealerNameUser || '—',
        detail: `Số BH: ${verifiedId?.warrantyNo || 'BH-ĐT'} · Đại lý: ${verifiedId?.dealerNameUser || '—'} · Hạn BH: ${fmtDate(verifyRes?.stamp?.warrantyEnd || stampInfo?.warrantyEnd)}`,
        tone: 'success',
      })
    }
    for (const a of fraudAlerts) {
      evs.push({
        id: `alert-${a.id}`,
        time: a.detectedAtUtc,
        stage: `Cảnh báo chống giả (${a.alertType})`,
        actor: a.resolvedBy || 'Anti-Fraud Engine',
        location: `${a.assignedAreaCode || '—'} → ${a.detectedArea || '—'}`,
        detail: `Mã CB: ${a.alertNo} · Mức độ: ${a.severity} · Điểm rủi ro: ${a.riskScore}/100 · Trạng thái: ${a.status}`,
        tone: 'danger',
      })
    }
    return evs
  }, [verifiedId, gpsHistory, verifyRes, stampInfo, fraudAlerts, isAreaMismatch])

  const latestTelemetry = useMemo(() => {
    const g = gpsEvent || gpsHistory[0] || null
    const lat = g?.locationX ?? verifiedId?.mapLatitude ?? null
    const lng = g?.locationY ?? verifiedId?.mapLongitude ?? null
    const ip = g?.ipAdress || verifiedId?.ipAddress || '—'
    const ipLoc = g?.ipLocation || verifiedId?.areaName || '—'
    const phone = g?.phoneNumber || verifiedId?.phoneNoUser || stampInfo?.activatedPhone || '—'
    return { lat, lng, ip, ipLoc, phone, lastScanAt: g?.createDTimeUTC || verifiedId?.logLUDTimeUTC || null }
  }, [gpsEvent, gpsHistory, verifiedId, stampInfo])

  const exportExcel = useCallback(() => {
    return api.exportTableExcel({
      title: `TruyVetXacThuc_${serialCode}`,
      fileName: `TruyVetQR_${serialCode}.xlsx`,
      headers: ['Thời gian', 'Sự kiện', 'Tác nhân / SĐT', 'Địa điểm / Khu vực', 'Chi tiết'],
      rows: traceEvents.map(e => [fmtDateTime(e.time), e.stage, e.actor, e.location, e.detail]),
    })
  }, [serialCode, traceEvents])

  const exportPdf = useCallback(() => {
    return api.exportTablePdf({
      title: `HỒ SƠ TRUY VẾT XÁC THỰC QR — ${serialCode}`,
      subtitle: `Điểm bất thường: ${anomalyAnalysis.score}/100 (${anomalyAnalysis.level.label}) | Lượt quét: ${scanCount} | Trạng thái: ${isBlocked ? 'ĐÃ CHẶN' : 'HỢP LỆ'}`,
      fileName: `TruyVetQR_${serialCode}.pdf`,
      headers: ['Thời gian', 'Sự kiện', 'Tác nhân', 'Địa điểm', 'Chi tiết'],
      rows: traceEvents.map(e => [fmtDateTime(e.time), e.stage, e.actor, e.location, e.detail]),
    })
  }, [serialCode, anomalyAnalysis, scanCount, isBlocked, traceEvents])

  useVinaPageExport({
    title: `Truy vết xác thực ${serialCode}`,
    onExcel: hasAnyRecord ? exportExcel : undefined,
    onPdf: hasAnyRecord ? exportPdf : undefined,
  }, [serialCode, hasAnyRecord, exportExcel, exportPdf])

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

  const openMainQrZoom = () => setZoomQr({
    qrCode: serialCode,
    label: serialCode,
    codeKind: 'Serial / QR xác thực',
    pin: verifiedId?.pin || verifiedId?.qR_PIN || stampInfo?.pin || undefined,
    product: verifiedId?.mp_ProductName || verifyRes?.product?.name || stampInfo?.product || verifiedId?.productCode || undefined,
    batchCode: verifiedId?.productionLotNo || verifyRes?.batch?.lotNo || stampInfo?.batch || undefined,
    statusText: isBlocked ? 'ĐÃ CHẶN (BLACKLIST)' : isActivated ? 'ĐÃ KÍCH HOẠT BH' : 'HỢP LỆ',
    statusTone: isBlocked ? 'danger' : isActivated ? 'success' : 'primary',
  })

  if (loading && !hasAnyRecord) {
    return (
      <div className="card" data-no-row-detail="true">
        <div className="skel" style={{ width: '40%', height: 22, marginBottom: 12 }} />
        <div className="skel" style={{ width: '75%', height: 14, marginBottom: 10 }} />
        <div className="skel" style={{ width: '100%', height: 150 }} />
      </div>
    )
  }

  if (!hasAnyRecord) {
    return (
      <div className="card" data-no-row-detail="true">
        <Flash msg={msg || { ok: false, text: `Không tìm thấy dữ liệu truy vết xác thực cho mã "${decodedId}".` }} />
        <button type="button" className="btn ghost sm" onClick={() => nav('/verify')}>
          ← Quay lại trang Tra cứu QR &amp; Kích hoạt Bảo hành
        </button>
      </div>
    )
  }

  const stepIdx = isBlocked ? 0 : isActivated ? 3 : (scanCount > 0 ? 2 : verifiedId?.iF_InvOutNo ? 1 : 0)
  const productLabel = verifiedId?.mp_ProductName || verifyRes?.product?.name || stampInfo?.product || verifiedId?.productCode || '—'

  return (
    <div data-no-row-detail="true" style={{ maxWidth: '100%', overflowX: 'clip' }}>
      {/* Breadcrumb & Back Link */}
      <div className="inv-page-crumb no-print">
        <div className="inv-crumb-trail">
          <Link to="/">MiniStamp</Link>
          <span>/</span>
          <span>Xác thực &amp; Địa bàn</span>
          <span>/</span>
          <Link to="/verify">Tra cứu QR &amp; Bảo hành điện tử</Link>
          <span>/</span>
          <strong className="mono">{serialCode}</strong>
        </div>
        <div className="row" style={{ flexWrap: 'wrap' }}>
          <button type="button" className="btn ghost sm" onClick={() => nav('/verify')}>
            ← Quay lại danh sách
          </button>
          <a className="btn ghost sm" href={`/#/public-verify?code=${encodeURIComponent(serialCode)}`} target="_blank" rel="noreferrer">
            Mở cổng quét công khai ↗
          </a>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      {/* Executive Hero Header */}
      <div className="inv-hero-card">
        <div className="inv-hero-top">
          <div style={{ display: 'flex', gap: 14, alignItems: 'flex-start', minWidth: 0, flex: 1 }}>
            <button
              type="button"
              className="qr-zoom-trigger no-print"
              title={QR_ZOOM_TOOLTIP}
              aria-label={`Phóng to QR ${serialCode}`}
              onClick={openMainQrZoom}
              style={{ flexShrink: 0 }}
            >
              <img
                className="qr-thumb"
                src={api.stampQrSvgUrl(serialCode, 4)}
                alt={`QR ${serialCode}`}
                style={{ width: 64, height: 64 }}
              />
            </button>
            <div style={{ minWidth: 0 }}>
              <div className="inv-hero-title-row">
                <h1 className="inv-hero-title mono">Truy vết Xác thực {serialCode}</h1>
                <span className={`badge ${isBlocked ? 'danger' : 'success'}`}>
                  {isBlocked ? 'Đã chặn (Blacklist / NG)' : 'Whitelist · Hợp lệ'}
                </span>
                <span className={`badge ${anomalyAnalysis.level.tone}`}>
                  Rủi ro: {anomalyAnalysis.score}/100 · {anomalyAnalysis.level.label}
                </span>
                {isAreaMismatch && <span className="badge danger">Cảnh báo lấn vùng</span>}
                {isActivated && <span className="badge info">Đã kích hoạt BH</span>}
              </div>
              <div className="inv-hero-meta">
                <span><b>Sản phẩm:</b> {productLabel}</span>
                <span>
                  <b>Lô SX:</b>{' '}
                  {linkedBatch?.id ? (
                    <Link to={`/stamp-batches/${linkedBatch.id}`} className="mono" style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                      {verifiedId?.productionLotNo || verifyRes?.batch?.lotNo || linkedBatch.lotNo || linkedBatch.code} ↗
                    </Link>
                  ) : (
                    <span className="mono">{verifiedId?.productionLotNo || verifyRes?.batch?.lotNo || stampInfo?.batch || '—'}</span>
                  )}
                </span>
                <span>
                  <b>Nhập kho:</b>{' '}
                  {linkedInvIn?.id ? (
                    <Link to={`/inventory-in/${linkedInvIn.id}`} className="mono" style={{ color: '#0369a1', fontWeight: 700, textDecoration: 'none' }}>
                      {verifiedId?.iF_InvInNo || linkedInvIn.iF_InvInNo} ↗
                    </Link>
                  ) : (
                    <span className="mono">{verifiedId?.iF_InvInNo || '—'}</span>
                  )}
                </span>
                <span>
                  <b>Xuất kho ĐL:</b>{' '}
                  {linkedInvOut?.id ? (
                    <Link to={`/inventory-out/${linkedInvOut.id}`} className="mono" style={{ color: '#0f766e', fontWeight: 700, textDecoration: 'none' }}>
                      {verifiedId?.iF_InvOutNo || linkedBatch?.assignedOutNo || linkedInvOut.iF_InvOutNo} ↗
                    </Link>
                  ) : (
                    <span className="mono">{verifiedId?.iF_InvOutNo || linkedBatch?.assignedOutNo || '—'}</span>
                  )}
                </span>
                <span>
                  <b>Đại lý:</b>{' '}
                  <Link to="/dealer-distribution" style={{ color: 'var(--ink)', fontWeight: 600, textDecoration: 'none' }}>
                    {verifiedId?.mc_CustomerName || verifiedId?.customerName || verifiedId?.dealerNameUser || linkedInvOut?.mct_CustomerName || linkedBatch?.assignedDealerCode || '—'}
                  </Link>
                </span>
                <span><b>IP gần nhất:</b> <span className="mono">{latestTelemetry.ip}</span></span>
              </div>
            </div>
          </div>

          <div className="inv-action-bar no-print">
            <button type="button" className="btn ghost sm" onClick={openMainQrZoom}>
              <Icon name="qr" size={14} /> Phóng to QR
            </button>
            {verifiedId && (
              isBlocked ? (
                <button
                  type="button"
                  className="btn success sm"
                  disabled={busy}
                  onClick={() => runAction(
                    () => api.verifiedIdUpdate(verifiedId.id, { FlagNG: '0' }),
                    `Đã gỡ chặn và đưa mã ${serialCode} vào danh sách Whitelist!`
                  )}
                >
                  ✓ Gỡ chặn (Whitelist)
                </button>
              ) : (
                <button
                  type="button"
                  className="btn danger sm"
                  disabled={busy}
                  onClick={() => runAction(
                    () => api.verifiedIdUpdate(verifiedId.id, { FlagNG: '1' }),
                    `Đã chặn (Blacklist / FlagNG) mã tem ${serialCode}!`
                  )}
                >
                  Chặn mã (Blacklist)
                </button>
              )
            )}
            <button type="button" className="btn ghost sm" onClick={() => exportPdf().catch(e => flash(false, e.message))}>
              <Icon name="printer" size={14} /> Tải PDF
            </button>
            <button type="button" className="btn ghost sm" onClick={() => exportExcel().catch(e => flash(false, e.message))}>
              <Icon name="order" size={14} /> Xuất Excel
            </button>
          </div>
        </div>

        <div style={{ marginTop: 12 }}>
          <WorkflowStepper
            steps={['Phát hành tem QR', 'Nhập / Xuất kho ĐL', 'Quét xác thực GPS', 'Kích hoạt BH điện tử']}
            currentIdx={stepIdx}
          />
        </div>
      </div>

      {/* 4 KPI Summary Cards */}
      <div className="kpi-grid">
        <div className="kpi" onClick={() => setTab('security')}>
          <div className="kpi-top">
            <span className="kpi-label">Điểm bất thường chống giả</span>
            <span className="kpi-icon"><Icon name="shield" size={17} /></span>
          </div>
          <div className="kpi-val" style={{ color: anomalyAnalysis.score >= 75 ? 'var(--danger)' : anomalyAnalysis.score >= 35 ? 'var(--warn)' : 'var(--ok)' }}>
            {anomalyAnalysis.score} / 100
          </div>
          <div className="kpi-sub">
            <span>{fraudAlerts.length} cảnh báo ({anomalyAnalysis.openAlertCount} mở)</span>
            <span className={anomalyAnalysis.score >= 35 ? 'delta-down' : 'delta-up'}>{anomalyAnalysis.level.label}</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('telemetry')}>
          <div className="kpi-top">
            <span className="kpi-label">Lượt quét &amp; Định vị GPS</span>
            <span className="kpi-icon"><Icon name="map" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(scanCount)}</div>
          <div className="kpi-sub">
            <span>{gpsHistory.length} điểm GPS · IP {latestTelemetry.ip}</span>
            <span className={isAreaMismatch ? 'delta-down' : 'delta-up'}>{isAreaMismatch ? 'Lấn vùng' : 'Đúng vùng'}</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('trace')}>
          <div className="kpi-top">
            <span className="kpi-label">Bảo hành điện tử</span>
            <span className="kpi-icon"><Icon name="key" size={17} /></span>
          </div>
          <div className="kpi-val" style={{ fontSize: 19 }}>
            {isActivated ? (verifiedId?.warrantyNo || 'Đã kích hoạt') : 'Chưa kích hoạt'}
          </div>
          <div className="kpi-sub">
            <span>SĐT: {verifiedId?.phoneNoUser || stampInfo?.activatedPhone || '—'}</span>
            <span className={isActivated ? 'delta-up' : 'pill'}>{isActivated ? fmtDate(verifiedId?.warrantyDateStart || verifyRes?.stamp?.warrantyEnd) : 'Sẵn sàng'}</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('security')}>
          <div className="kpi-top">
            <span className="kpi-label">Kiểm soát Chặn / Whitelist</span>
            <span className="kpi-icon"><Icon name="wrench" size={17} /></span>
          </div>
          <div className="kpi-val" style={{ fontSize: 19, color: isBlocked ? 'var(--danger)' : 'var(--ok)' }}>
            {isBlocked ? 'BỊ CHẶN (NG)' : 'WHITELIST'}
          </div>
          <div className="kpi-sub">
            <span>Vùng phân bổ: {verifiedId?.mma_AreaName || 'Toàn quốc'}</span>
            <span className="pill">{verifiedId?.invCode || 'Kho tổng'}</span>
          </div>
        </div>
      </div>

      {/* 4 Full-Width Tabs */}
      <div className="inv-tabs-bar no-print" role="tablist" aria-label="Phân khu chi tiết xác thực & chống giả">
        <button type="button" role="tab" aria-selected={tab === 'trace'} className={`inv-tab-btn ${tab === 'trace' ? 'active' : ''}`} onClick={() => setTab('trace')}>
          <Icon name="layers" size={15} />
          <span>1. Truy vết Quét &amp; Kích hoạt</span>
          <span className="inv-tab-count">{traceEvents.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'metadata'} className={`inv-tab-btn ${tab === 'metadata' ? 'active' : ''}`} onClick={() => setTab('metadata')}>
          <Icon name="qr" size={15} />
          <span>2. Hồ sơ Serial, SP &amp; Lô SX</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'telemetry'} className={`inv-tab-btn ${tab === 'telemetry' ? 'active' : ''}`} onClick={() => setTab('telemetry')}>
          <Icon name="map" size={15} />
          <span>3. Telemetry Geo / Thiết bị / IP</span>
          <span className="inv-tab-count">{gpsHistory.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'security'} className={`inv-tab-btn ${tab === 'security' ? 'active' : ''}`} onClick={() => setTab('security')}>
          <Icon name="shield" size={15} />
          <span>4. Bất thường &amp; Chặn / Whitelist</span>
          <span className="inv-tab-count">{fraudAlerts.length}</span>
        </button>
      </div>

      {/* TAB 1: Full Scan / Activation Event Trace */}
      {tab === 'trace' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Dòng sự kiện Truy vết Xác thực &amp; Kích hoạt ({traceEvents.length} mốc)</h2>
                <div className="muted">Tổng hợp đầy đủ vòng đời từ phát hành tem, nhập/xuất kho, lượt quét GPS, cảnh báo gian lận đến kích hoạt bảo hành</div>
              </div>
              <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv(`TruyVet_${serialCode}.csv`, traceEvents)}>
                Xuất CSV dòng sự kiện
              </button>
            </div>
            <div className="table-wrap">
              <table data-no-row-detail="true">
                <thead>
                  <tr>
                    <th>Thời gian</th>
                    <th>Giai đoạn / Sự kiện</th>
                    <th>Tác nhân / SĐT</th>
                    <th>Địa điểm / Khu vực</th>
                    <th>Thông tin chi tiết</th>
                  </tr>
                </thead>
                <tbody>
                  {traceEvents.length === 0 && (
                    <tr><td colSpan={5} className="center muted" style={{ padding: 20 }}>Chưa ghi nhận mốc sự kiện nào.</td></tr>
                  )}
                  {traceEvents.map(ev => (
                    <tr key={ev.id}>
                      <td className="mono">{fmtDateTime(ev.time)}</td>
                      <td><span className={`badge ${ev.tone}`}>{ev.stage}</span></td>
                      <td className="mono">{ev.actor}</td>
                      <td>{ev.location}</td>
                      <td>{ev.detail}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          {/* Inline Electronic Warranty Activation */}
          {!isActivated && (verifiedId || verifyRes?.found) && (
            <div className="card" style={{ marginBottom: 0 }}>
              <div className="card-header">
                <div>
                  <h2 className="card-title">Kích hoạt Bảo hành Điện tử trực tiếp</h2>
                  <div className="muted">Ghi nhận số điện thoại người mua, đại lý bán ra và địa bàn kích hoạt cho mã {serialCode}</div>
                </div>
              </div>
              <form
                onSubmit={(e) => {
                  e.preventDefault()
                  if (verifiedId) {
                    runAction(
                      () => api.verifiedIdActivate(verifiedId.id, actForm),
                      `Đã kích hoạt bảo hành điện tử thành công cho mã ${serialCode}!`
                    )
                  } else {
                    runAction(
                      () => api.activateStamp(serialCode, actForm.phoneNoUser.trim()),
                      `Đã kích hoạt bảo hành thành công cho tem QR ${serialCode}!`
                    )
                  }
                }}
              >
                <div className="form-grid">
                  <div>
                    <label>SĐT người mua kích hoạt *</label>
                    <input required value={actForm.phoneNoUser} onChange={e => setActForm(p => ({ ...p, phoneNoUser: e.target.value }))} placeholder="0912345678" />
                  </div>
                  <div>
                    <label>Đại lý kích hoạt</label>
                    <input value={actForm.dealerNameUser} onChange={e => setActForm(p => ({ ...p, dealerNameUser: e.target.value }))} placeholder="Tên đại lý bán hàng" />
                  </div>
                  <div>
                    <label>Khu vực quét / kích hoạt</label>
                    <input value={actForm.areaName} onChange={e => setActForm(p => ({ ...p, areaName: e.target.value }))} placeholder="Miền Bắc / Miền Nam..." />
                  </div>
                </div>
                <div className="row" style={{ marginTop: 12, justifyContent: 'flex-end' }}>
                  <button type="submit" className="btn success sm" disabled={busy || isBlocked}>
                    {busy ? 'Đang kích hoạt...' : isBlocked ? 'Đang bị chặn (gỡ chặn trước)' : 'Xác nhận Kích hoạt Bảo hành'}
                  </button>
                </div>
              </form>
            </div>
          )}
        </div>
      )}

      {/* TAB 2: Serial & Product / Lot Metadata */}
      {tab === 'metadata' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Hồ sơ Serial, Sản phẩm, Lô SX &amp; Chuỗi Kho vận</h2>
              <div className="muted">Toàn bộ siêu dữ liệu định danh tem xác thực, mã PIN phủ cào, đóng hộp/thùng và chứng từ nhập xuất kho</div>
            </div>
            <button type="button" className="btn ghost sm" onClick={openMainQrZoom}>
              <Icon name="qr" size={14} /> Xem QR độ nét cao
            </button>
          </div>

          <div className="dl">
            <div className="dl-item"><span className="k">Mã định danh (IDNo / QR ID)</span><span className="v mono">{serialCode}</span></div>
            <div className="dl-item"><span className="k">Mã PIN phủ cào</span><span className="v mono">{verifiedId?.pin || verifiedId?.qR_PIN || stampInfo?.pin || '—'}</span></div>
            <div className="dl-item"><span className="k">Mã sản phẩm</span><span className="v mono">{verifiedId?.productCode || verifiedId?.mp_ProductCodeUser || '—'}</span></div>
            <div className="dl-item"><span className="k">Tên sản phẩm</span><span className="v">{productLabel}</span></div>
            <div className="dl-item"><span className="k">Nhà sản xuất</span><span className="v">{verifyRes?.product?.manufacturer || verifiedId?.mg_NNTFullName || '—'}</span></div>
            <div className="dl-item">
              <span className="k">Số lô sản xuất (LotNo)</span>
              <span className="v mono">
                {linkedBatch?.id ? (
                  <Link to={`/stamp-batches/${linkedBatch.id}`} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                    {verifiedId?.productionLotNo || verifyRes?.batch?.lotNo || linkedBatch.lotNo || linkedBatch.code} (Mở hồ sơ lô SX →)
                  </Link>
                ) : (verifiedId?.productionLotNo || verifyRes?.batch?.lotNo || stampInfo?.batch || '—')}
              </span>
            </div>
            <div className="dl-item"><span className="k">Ngày sản xuất / Đóng gói</span><span className="v">{fmtDate(verifiedId?.productionDate || verifyRes?.batch?.mfgDate || linkedBatch?.mfgDate)} · {fmtDate(verifiedId?.packageDate)}</span></div>
            <div className="dl-item"><span className="k">Mã Thùng / Hộp (BoxNo / CanNo)</span><span className="v mono">{verifiedId?.boxNo || '—'} / {verifiedId?.canNo || '—'}</span></div>
            <div className="dl-item">
              <span className="k">Phiếu nhập kho</span>
              <span className="v mono">
                {linkedInvIn?.id ? (
                  <Link to={`/inventory-in/${linkedInvIn.id}`} style={{ color: '#0369a1', fontWeight: 700, textDecoration: 'none' }}>
                    {verifiedId?.iF_InvInNo || linkedInvIn.iF_InvInNo} (Mở phiếu nhập →)
                  </Link>
                ) : (verifiedId?.iF_InvInNo || '—')}
              </span>
            </div>
            <div className="dl-item">
              <span className="k">Phiếu xuất kho</span>
              <span className="v mono">
                {linkedInvOut?.id ? (
                  <Link to={`/inventory-out/${linkedInvOut.id}`} style={{ color: '#0f766e', fontWeight: 700, textDecoration: 'none' }}>
                    {verifiedId?.iF_InvOutNo || linkedBatch?.assignedOutNo || linkedInvOut.iF_InvOutNo} (Mở phiếu xuất →)
                  </Link>
                ) : (verifiedId?.iF_InvOutNo || linkedBatch?.assignedOutNo || '—')}
              </span>
            </div>
            <div className="dl-item"><span className="k">Kho lưu trữ</span><span className="v mono">{verifiedId?.invCode || linkedInvOut?.invCodeOut || linkedInvIn?.invCodeIn || '—'} {(verifiedId?.invName || linkedInvOut?.mii_InvName || linkedInvIn?.mii_InvName) ? `· ${verifiedId?.invName || linkedInvOut?.mii_InvName || linkedInvIn?.mii_InvName}` : ''}</span></div>
            <div className="dl-item">
              <span className="k">Đại lý nhận phân phối</span>
              <span className="v">
                <Link to="/dealer-distribution" style={{ color: 'var(--brand)', fontWeight: 600, textDecoration: 'none' }}>
                  {verifiedId?.mc_CustomerName || verifiedId?.customerName || verifiedId?.customerCode || linkedInvOut?.mct_CustomerName || linkedBatch?.assignedDealerCode || 'Xem phân phối ĐL →'}
                </Link>
              </span>
            </div>
            <div className="dl-item"><span className="k">Số Bảo hành / Ngày KH</span><span className="v mono">{verifiedId?.warrantyNo || '—'} · {fmtDateTime(verifiedId?.warrantyDateStart || verifyRes?.stamp?.activated)}</span></div>
            <div className="dl-item"><span className="k">Hạn bảo hành / SĐT KH</span><span className="v">{fmtDate(verifyRes?.stamp?.warrantyEnd || stampInfo?.warrantyEnd)} · {verifiedId?.phoneNoUser || stampInfo?.activatedPhone || '—'}</span></div>
            <div className="dl-item"><span className="k">Phương tiện / Tài xế vận chuyển</span><span className="v">{verifiedId?.plateNo || '—'} · {verifiedId?.driverName || '—'} {verifiedId?.driverPhoneNo ? `(${verifiedId.driverPhoneNo})` : ''}</span></div>
            <div className="dl-item"><span className="k">KCS / Ca sản xuất</span><span className="v">{verifiedId?.userKCS || '—'} · {verifiedId?.shiftInCode || '—'}</span></div>
          </div>
        </div>
      )}

      {/* TAB 3: Geo / Device / IP Telemetry */}
      {tab === 'telemetry' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Telemetry Địa lý (GPS), Thiết bị &amp; Địa chỉ IP</h2>
                <div className="muted">Đối chiếu vùng phân bổ đại lý với tọa độ GPS và vị trí IP thực tế khi người dùng quét mã</div>
              </div>
              {latestTelemetry.lat != null && latestTelemetry.lng != null && (
                <a
                  className="btn ghost sm"
                  href={`https://www.openstreetmap.org/?mlat=${encodeURIComponent(latestTelemetry.lat)}&mlon=${encodeURIComponent(latestTelemetry.lng)}#map=13/${encodeURIComponent(latestTelemetry.lat)}/${encodeURIComponent(latestTelemetry.lng)}`}
                  target="_blank"
                  rel="noreferrer"
                >
                  Xem tọa độ trên bản đồ ↗
                </a>
              )}
            </div>

            {isAreaMismatch && (
              <div className="flash err" style={{ marginBottom: 14 }}>
                <span>
                  <b>Phát hiện sai lệch địa bàn phân phối (Lấn vùng):</b>{' '}
                  {areaCheck?.mismatchDetail || `Phân bổ vùng "${verifiedId?.mma_AreaName || '—'}" nhưng phát hiện quét tại "${latestTelemetry.ipLoc}".`}
                </span>
              </div>
            )}

            <div className="dl">
              <div className="dl-item"><span className="k">Địa bàn phân bổ (Quy định)</span><span className="v">{verifiedId?.mma_AreaName || '—'} ({verifiedId?.mma_AreaCode || '—'})</span></div>
              <div className="dl-item"><span className="k">Vị trí quét thực tế (IP / GPS)</span><span className="v">{latestTelemetry.ipLoc}</span></div>
              <div className="dl-item"><span className="k">Địa chỉ IP gần nhất</span><span className="v mono">{latestTelemetry.ip}</span></div>
              <div className="dl-item"><span className="k">Tọa độ GPS (Lat / Long)</span><span className="v mono">{latestTelemetry.lat != null && latestTelemetry.lng != null ? `${latestTelemetry.lat}, ${latestTelemetry.lng}` : 'Chưa có tọa độ'}</span></div>
              <div className="dl-item"><span className="k">Thiết bị / SĐT quét gần nhất</span><span className="v mono">{latestTelemetry.phone}</span></div>
              <div className="dl-item"><span className="k">Thời điểm telemetry mới nhất</span><span className="v">{fmtDateTime(latestTelemetry.lastScanAt)}</span></div>
            </div>

            <div className="table-wrap">
              <table data-no-row-detail="true">
                <thead>
                  <tr>
                    <th>Thời gian quét</th>
                    <th>Mã QR / ProductID</th>
                    <th>SĐT / Tài khoản</th>
                    <th>Địa chỉ IP</th>
                    <th>Vị trí IP / Địa chỉ</th>
                    <th>Tọa độ GPS (Lat, Long)</th>
                    <th>Mã ACC</th>
                  </tr>
                </thead>
                <tbody>
                  {gpsHistory.length === 0 && (
                    <tr><td colSpan={7} className="center muted" style={{ padding: 20 }}>Chưa có bản ghi định vị GPS nào cho mã tem này.</td></tr>
                  )}
                  {gpsHistory.slice((gpsPage - 1) * gpsPageSize, gpsPage * gpsPageSize).map((g, i) => (
                    <tr key={g.id || i}>
                      <td className="mono">{fmtDateTime(g.createDTimeUTC || g.logLUDTimeUTC)}</td>
                      <td className="mono"><b>{g.productId || serialCode}</b></td>
                      <td className="mono">{g.phoneNumber || g.createBy || '—'}</td>
                      <td className="mono">{g.ipAdress || '—'}</td>
                      <td>{g.ipLocation || g.address || g.location || '—'}</td>
                      <td className="mono">{g.locationX ?? g.latitude ?? '—'}, {g.locationY ?? g.longitude ?? '—'}</td>
                      <td className="mono">{g.accCode || '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={gpsPage} pageSize={gpsPageSize} total={gpsHistory.length} onPage={setGpsPage} onPageSize={sz => { setGpsPageSize(sz); setGpsPage(1) }} />
          </div>
        </div>
      )}

      {/* TAB 4: Anti-Counterfeit Anomaly Score, Alerts & Block / Whitelist Actions */}
      {tab === 'security' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          {/* Anomaly Score Breakdown */}
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Phân tích Điểm bất thường Chống giả ({anomalyAnalysis.score}/100)</h2>
                <div className="muted">Tổng hợp đánh giá tự động từ Anti-Fraud Engine, trạng thái khóa NG, địa bàn phân phối và tần suất quét</div>
              </div>
              <span className={`badge ${anomalyAnalysis.level.tone}`} style={{ fontSize: 13 }}>
                {anomalyAnalysis.level.label} · {anomalyAnalysis.score}/100
              </span>
            </div>

            <div style={{ background: '#e2e8f0', borderRadius: 999, height: 10, overflow: 'hidden', marginBottom: 14 }}>
              <div
                style={{
                  width: `${Math.max(4, anomalyAnalysis.score)}%`,
                  height: '100%',
                  background: anomalyAnalysis.score >= 75 ? '#dc2626' : anomalyAnalysis.score >= 35 ? '#d97706' : '#16a34a',
                  transition: 'width 0.25s ease',
                }}
              />
            </div>

            <div className="table-wrap">
              <table data-no-row-detail="true">
                <thead>
                  <tr>
                    <th>Tiêu chí kiểm định chống giả</th>
                    <th>Đánh giá</th>
                    <th className="right">Điểm rủi ro</th>
                    <th>Chi tiết phân tích</th>
                  </tr>
                </thead>
                <tbody>
                  {anomalyAnalysis.factors.map((f, idx) => (
                    <tr key={idx}>
                      <td><b>{f.rule}</b></td>
                      <td><span className={`badge ${f.tone}`}>{f.status}</span></td>
                      <td className="right mono"><b>+{f.points}</b></td>
                      <td>{f.detail}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          {/* Fraud Alerts Table with Resolve Actions */}
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Cảnh báo Gian lận liên quan ({fraudAlerts.length})</h2>
                <div className="muted">Xác nhận Tem giả (Block) hoặc Bỏ qua / Whitelist từng cảnh báo trực tiếp vào cơ sở dữ liệu</div>
              </div>
            </div>
            <div className="table-wrap">
              <table data-no-row-detail="true">
                <thead>
                  <tr>
                    <th>Mã cảnh báo</th>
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
                    <tr><td colSpan={8} className="center muted" style={{ padding: 18 }}>Không có cảnh báo gian lận nào ghi nhận cho mã tem này.</td></tr>
                  )}
                  {fraudAlerts.map(a => (
                    <tr key={a.id}>
                      <td className="mono"><b>{a.alertNo}</b></td>
                      <td><span className="pill">{a.alertType}</span></td>
                      <td><span className={`badge ${a.severity === 'CRITICAL' || a.severity === 'HIGH' ? 'danger' : 'warning'}`}>{a.severity}</span></td>
                      <td className="right mono"><b>{a.riskScore}</b></td>
                      <td className="mono">{a.assignedAreaCode || '—'} → {a.detectedArea || '—'}</td>
                      <td>{fmtDateTime(a.detectedAtUtc)}</td>
                      <td><StatusBadge value={a.status} /></td>
                      <td>
                        {a.status === 'OPEN' || a.status === 'INVESTIGATING' ? (
                          <div className="row" style={{ gap: 6 }}>
                            <button
                              type="button"
                              className="btn danger xs"
                              disabled={busy}
                              onClick={() => runAction(
                                () => api.resolveFraudAlert(a.id, { status: 'CONFIRMED_FAKE', note: `Xác nhận giả từ hồ sơ truy vết ${serialCode}` }),
                                `Đã xác nhận cảnh báo ${a.alertNo} là Tem giả!`
                              )}
                            >
                              Xác nhận Giả
                            </button>
                            <button
                              type="button"
                              className="btn success xs"
                              disabled={busy}
                              onClick={() => runAction(
                                () => api.resolveFraudAlert(a.id, { status: 'DISMISSED', note: `Whitelist từ hồ sơ truy vết ${serialCode}` }),
                                `Đã bỏ qua / Whitelist cảnh báo ${a.alertNo}.`
                              )}
                            >
                              Whitelist
                            </button>
                          </div>
                        ) : (
                          <span className="muted">{a.resolvedBy || 'Đã xử lý'}</span>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          {/* Block / Whitelist Control Panel */}
          <div className="card" style={{ marginBottom: 0, borderColor: isBlocked ? 'var(--danger)' : undefined }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Hành động Chặn (Blacklist) &amp; Whitelist Mã tem</h2>
                <div className="muted">Cập nhật trực tiếp trạng thái cờ NG (`FlagNG`) và địa bàn phân phối hợp lệ trên bảng `Inv_InventoryVerifiedID`</div>
              </div>
            </div>

            {verifiedId ? (
              <>
                <div className="form-grid">
                  <PickerField
                    label="Mã địa bàn Whitelist"
                    type="area"
                    value={regionForm.mma_AreaCode}
                    onChange={v => setRegionForm(p => ({ ...p, mma_AreaCode: v }))}
                    onPickRow={r => setRegionForm(p => ({
                      ...p,
                      mma_AreaCode: getPropCI(r, 'areaCode') || '',
                      mma_AreaName: getPropCI(r, 'areaName') || '',
                    }))}
                  />
                  <div>
                    <label>Tên địa bàn phân bổ hợp lệ</label>
                    <input value={regionForm.mma_AreaName} onChange={e => setRegionForm(p => ({ ...p, mma_AreaName: e.target.value }))} placeholder="VD: Miền Bắc" />
                  </div>
                  <div>
                    <label>Tên vùng quét ghi nhận</label>
                    <input value={regionForm.areaName} onChange={e => setRegionForm(p => ({ ...p, areaName: e.target.value }))} placeholder="VD: Miền Bắc" />
                  </div>
                </div>

                <div className="row" style={{ marginTop: 14, flexWrap: 'wrap', justifyContent: 'space-between' }}>
                  <div className="row" style={{ flexWrap: 'wrap' }}>
                    <button
                      type="button"
                      className="btn danger sm"
                      disabled={busy || isBlocked}
                      onClick={() => runAction(
                        () => api.verifiedIdUpdate(verifiedId.id, { FlagNG: '1' }),
                        `Đã chặn (Blacklist / FlagNG=1) mã tem ${serialCode}!`
                      )}
                    >
                      Chặn mã tem (Blacklist)
                    </button>
                    <button
                      type="button"
                      className="btn success sm"
                      disabled={busy || !isBlocked}
                      onClick={() => runAction(
                        () => api.verifiedIdUpdate(verifiedId.id, { FlagNG: '0' }),
                        `Đã gỡ chặn & đưa mã ${serialCode} vào Whitelist (FlagNG=0)!`
                      )}
                    >
                      Gỡ chặn &amp; Whitelist mã tem
                    </button>
                    <button
                      type="button"
                      className="btn ghost sm"
                      disabled={busy}
                      onClick={() => runAction(
                        () => api.verifiedIdUpdate(verifiedId.id, {
                          mma_AreaCode: regionForm.mma_AreaCode.trim() || undefined,
                          mma_AreaName: regionForm.mma_AreaName.trim() || undefined,
                          AreaName: regionForm.areaName.trim() || undefined,
                          FlagNG: '0',
                        }),
                        `Đã cập nhật địa bàn Whitelist cho mã ${serialCode}!`
                      )}
                    >
                      Lưu Whitelist địa bàn
                    </button>
                  </div>

                  {confirmDelete ? (
                    <div className="row">
                      <span className="muted">Xác nhận xóa bản ghi tem?</span>
                      <button
                        type="button"
                        className="btn danger sm"
                        disabled={busy}
                        onClick={async () => {
                          setBusy(true)
                          try {
                            await api.verifiedIdDelete(verifiedId.id)
                            nav('/verify', { replace: true })
                          } catch (e) {
                            flash(false, e.message)
                            setBusy(false)
                          }
                        }}
                      >
                        Xác nhận xóa
                      </button>
                      <button type="button" className="btn gray sm" onClick={() => setConfirmDelete(false)}>Hủy</button>
                    </div>
                  ) : (
                    <button type="button" className="btn danger sm" disabled={busy} onClick={() => setConfirmDelete(true)}>
                      Xóa tem xác thực
                    </button>
                  )}
                </div>
              </>
            ) : (
              <div className="muted">
                Mã QR này chỉ tồn tại trong nhật ký quét / kho tem QR chung (chưa gắn bản ghi `Inv_InventoryVerifiedID`). Bạn có thể xử lý cảnh báo gian lận ở bảng phía trên hoặc mở <Link to="/stamp-batches">Lô tem QR</Link> để thu hồi cả lô.
              </div>
            )}
          </div>
        </div>
      )}

      <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
    </div>
  )
}
