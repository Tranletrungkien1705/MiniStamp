import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { Link, useLocation, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { api, exportRowsCsv, fmtDate, fmtDateTime, fmtMoney, fmtNum } from '../api'
import { Icon, WorkflowStepper } from '../components/EnterprisePrimitives'
import QrZoomModal from '../components/QrZoomModal'
import { Flash, Pager, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const QR_ZOOM_TOOLTIP = 'Bấm để phóng to mã QR 360×360px để quét trực tiếp'

export default function DealerDistributionDetailPage() {
  const { id: rawId } = useParams()
  const [searchParams] = useSearchParams()
  const nav = useNavigate()
  const loc = useLocation()

  const decodedId = useMemo(() => {
    try { return decodeURIComponent(rawId || '') } catch { return rawId || '' }
  }, [rawId])
  const requestedType = (searchParams.get('type') || '').toLowerCase()

  const [entityType, setEntityType] = useState(() => (
    ['ordersr', 'ordertemp', 'promo'].includes(requestedType) ? requestedType : 'ordersr'
  ))
  const [tab, setTab] = useState('dossier') // dossier | serials | qrs | receipt
  const [record, setRecord] = useState(null)
  const [lines, setLines] = useState([])
  const [dealer, setDealer] = useState(null)
  const [shipments, setShipments] = useState([])
  const [verifiedStamps, setVerifiedStamps] = useState([])
  const [stamps, setStamps] = useState([])
  const [promoProducts, setPromoProducts] = useState([])

  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [msg, setMsg] = useState(() => (loc.state?.flash ? { ok: true, text: loc.state.flash } : null))
  const [zoomQr, setZoomQr] = useState(null)
  const [copiedCode, setCopiedCode] = useState('')

  // Serials filter & pagination
  const [serialSearch, setSerialSearch] = useState('')
  const [serialPage, setSerialPage] = useState(1)
  const [serialPageSize, setSerialPageSize] = useState(15)

  // Receipt confirmation / edit state
  const [receiptForm, setReceiptForm] = useState({
    receiverName: '',
    receiverPhone: '',
    note: '',
  })
  const [editingTemp, setEditingTemp] = useState(false)
  const [tempPatch, setTempPatch] = useState({})
  const [confirmDelete, setConfirmDelete] = useState(false)

  const flash = useCallback((ok, text) => {
    setMsg({ ok, text })
    if (ok) window.setTimeout(() => setMsg(prev => (prev?.text === text ? null : prev)), 5000)
  }, [])

  const loadEnrichment = useCallback(async (custCode, orderNo, productCodes = []) => {
    const [custRes, outRes, vidRes, stpRes] = await Promise.all([
      custCode ? api.customers({ q: custCode }).catch(() => ({ items: [] })) : Promise.resolve({ items: [] }),
      api.inventoryOuts({ q: custCode || orderNo || '' }).catch(() => ({ items: [] })),
      api.verifiedIds({}).catch(() => ({ items: [] })),
      api.stamps({}).catch(() => ({ items: [] })),
    ])

    const custList = custRes?.items || []
    const matchedDealer = custList.find(c =>
      String(c.customerCode || '').toLowerCase() === String(custCode || '').toLowerCase()
    ) || custList[0] || null
    setDealer(matchedDealer)

    const outItems = outRes?.items || []
    const matchedShipments = outItems.filter(o =>
      (orderNo && String(o.orderNo || o.refNo || '').toLowerCase().includes(String(orderNo).toLowerCase()))
      || (custCode && String(o.customerCode || '').toLowerCase() === String(custCode).toLowerCase())
    )
    setShipments(matchedShipments.length > 0 ? matchedShipments : outItems.slice(0, 10))

    const vidItems = vidRes?.items || []
    const codeSet = new Set(productCodes.map(c => String(c || '').toLowerCase()).filter(Boolean))
    const matchedVids = vidItems.filter(v =>
      (custCode && String(v.customerCode || v.mc_CustomerCode || '').toLowerCase() === String(custCode).toLowerCase())
      || (codeSet.size > 0 && codeSet.has(String(v.productCode || '').toLowerCase()))
    )
    setVerifiedStamps(matchedVids.length > 0 ? matchedVids : vidItems.slice(0, 40))
    setStamps((stpRes?.items || []).slice(0, 60))
  }, [])

  const load = useCallback(async () => {
    if (!decodedId) return
    setLoading(true)
    try {
      const isNumeric = /^\d+$/.test(decodedId)
      let resolvedType = ['ordersr', 'ordertemp', 'promo'].includes(requestedType) ? requestedType : ''

      if (resolvedType === 'promo') {
        const p = await api.promotionGet(Number(decodedId))
        setEntityType('promo')
        setRecord(p)
        setLines([])
        const pp = await api.promotionProducts({ prmCodeSys: p.prmCodeSys }).catch(() => ({ items: [] }))
        setPromoProducts(pp.items || [])
        setLoading(false)
        return
      }

      if (resolvedType === 'ordertemp') {
        const ot = await api.orderTempGet(Number(decodedId))
        setEntityType('ordertemp')
        setRecord(ot)
        setLines([])
        setTempPatch({
          CustomerName: ot.customerName || '',
          CustomerContactName: ot.customerContactName || '',
          CustomerContactPhone: ot.customerContactPhone || '',
          EstimatedDeliverDate: (ot.estimatedDeliverDate || '').slice(0, 10),
          TotalValOrderApprAfterDiffer: ot.totalValOrderApprAfterDiffer ?? ot.totalValOrderAppr ?? 0,
          TotalValPmt: ot.totalValPmt ?? 0,
          Remark: ot.remark || '',
        })
        setReceiptForm({
          receiverName: ot.customerContactName || ot.customerName || '',
          receiverPhone: ot.customerContactPhone || '',
          note: ot.remarkDL || ot.remark || '',
        })
        await loadEnrichment(ot.customerCode, ot.orderNo, [])
        setLoading(false)
        return
      }

      // Default: try OrderSR first, fallback to OrderTemp when numeric
      try {
        const srRes = await api.orderSrGet(decodedId)
        const ord = srRes?.order || null
        const dtls = srRes?.details || []
        if (ord) {
          setEntityType('ordersr')
          setRecord(ord)
          setLines(dtls)
          setReceiptForm({
            receiverName: ord.customerContactName || ord.customerName || '',
            receiverPhone: ord.customerContactPhone || '',
            note: ord.remark || '',
          })
          await loadEnrichment(ord.customerCode, ord.orderNo, dtls.map(d => d.productCode))
          setLoading(false)
          return
        }
      } catch (srErr) {
        if (!isNumeric) throw srErr
      }

      if (isNumeric) {
        const ot = await api.orderTempGet(Number(decodedId))
        setEntityType('ordertemp')
        setRecord(ot)
        setLines([])
        setTempPatch({
          CustomerName: ot.customerName || '',
          CustomerContactName: ot.customerContactName || '',
          CustomerContactPhone: ot.customerContactPhone || '',
          EstimatedDeliverDate: (ot.estimatedDeliverDate || '').slice(0, 10),
          TotalValOrderApprAfterDiffer: ot.totalValOrderApprAfterDiffer ?? ot.totalValOrderAppr ?? 0,
          TotalValPmt: ot.totalValPmt ?? 0,
          Remark: ot.remark || '',
        })
        setReceiptForm({
          receiverName: ot.customerContactName || ot.customerName || '',
          receiverPhone: ot.customerContactPhone || '',
          note: ot.remarkDL || ot.remark || '',
        })
        await loadEnrichment(ot.customerCode, ot.orderNo, [])
      }
    } catch (e) {
      flash(false, e.message)
      setRecord(null)
    } finally {
      setLoading(false)
    }
  }, [decodedId, requestedType, loadEnrichment, flash])

  useEffect(() => { load() }, [load])

  const primaryCode = useMemo(() => {
    if (!record) return decodedId
    if (entityType === 'promo') return record.prmCode || `#${record.id}`
    return record.orderNo || record.orderSRNoSys || `#${record.id}`
  }, [record, entityType, decodedId])

  const totalQtyOrd = useMemo(() => (
    lines.reduce((s, d) => s + (Number(d.qtyOrd) || 0), 0)
  ), [lines])

  const totalQtyAppr = useMemo(() => (
    lines.reduce((s, d) => s + (Number(d.qtyAppr ?? d.qtyOrd) || 0), 0)
  ), [lines])

  const combinedSerials = useMemo(() => {
    const out = []
    for (const v of verifiedStamps) {
      out.push({
        key: `vid-${v.id}`,
        kind: 'Tem kho xác thực',
        serial: v.idNo,
        pin: v.pin || v.qR_PIN || '—',
        productCode: v.productCode || '—',
        productName: v.mp_ProductName || v.productCode || '—',
        lotNo: v.productionLotNo || '—',
        area: v.areaName || v.mma_AreaName || '—',
        invOutNo: v.iF_InvOutNo || '—',
        status: v.flagNG === '1' ? 'NG' : v.warrantyDateStart ? 'ACTIVATED' : 'ACTIVE',
        statusText: v.flagNG === '1' ? 'Đã chặn (NG)' : v.warrantyDateStart ? 'Đã kích hoạt BH' : 'Sẵn sàng phân phối',
        verifyRoute: `/verify-activation/${v.id}?type=verified`,
      })
    }
    for (const s of stamps) {
      if (out.some(x => x.serial === s.qrId)) continue
      out.push({
        key: `stp-${s.id}`,
        kind: 'Tem QR lô SX',
        serial: s.qrId,
        pin: s.pin || '—',
        productCode: s.batch || '—',
        productName: s.product || '—',
        lotNo: s.batch || '—',
        area: dealer?.areaName || record?.customerAreaName || '—',
        invOutNo: shipments[0]?.iF_InvOutNo || '—',
        status: s.status === 1 ? 'ACTIVATED' : s.status === 2 ? 'NG' : 'ACTIVE',
        statusText: s.statusText || 'Hiệu lực',
        verifyRoute: `/verify-activation/${encodeURIComponent(s.qrId)}?type=qr`,
      })
    }
    return out
  }, [verifiedStamps, stamps, dealer, record, shipments])

  const filteredSerials = useMemo(() => {
    const kw = serialSearch.trim().toLowerCase()
    if (!kw) return combinedSerials
    return combinedSerials.filter(s =>
      String(s.serial || '').toLowerCase().includes(kw)
      || String(s.pin || '').toLowerCase().includes(kw)
      || String(s.productCode || '').toLowerCase().includes(kw)
      || String(s.productName || '').toLowerCase().includes(kw)
      || String(s.lotNo || '').toLowerCase().includes(kw)
      || String(s.invOutNo || '').toLowerCase().includes(kw)
    )
  }, [combinedSerials, serialSearch])

  const serialRangeSummary = useMemo(() => {
    if (combinedSerials.length === 0) return { first: '—', last: '—', activated: 0, blocked: 0 }
    const sorted = [...combinedSerials].map(x => String(x.serial || '')).filter(Boolean).sort()
    return {
      first: sorted[0] || '—',
      last: sorted[sorted.length - 1] || '—',
      activated: combinedSerials.filter(x => x.status === 'ACTIVATED').length,
      blocked: combinedSerials.filter(x => x.status === 'NG').length,
    }
  }, [combinedSerials])

  const qrItems = useMemo(() => {
    if (!record) return []
    const list = []
    list.push({
      key: 'primary-dossier',
      qrCode: primaryCode,
      label: primaryCode,
      codeKind: entityType === 'promo' ? 'Mã CT Khuyến mãi' : 'Mã Đơn phân phối ĐL',
      product: record.customerName || record.prmName || 'Phân phối Đại lý',
      batchCode: record.orderSRNoSys || record.prmCodeSys || '',
      statusText: record.orderStatus || record.prmStatus || 'ACTIVE',
      statusTone: (record.orderStatus === 'APPROVE' || record.prmStatus === 'ACTIVE') ? 'success' : record.orderStatus === 'CANCEL' ? 'danger' : 'warning',
    })
    for (const d of lines) {
      if (!d.productCode) continue
      list.push({
        key: `line-${d.id || d.productCode}`,
        qrCode: `${primaryCode}|${d.productCode}`,
        codeForVerify: d.productCode,
        label: d.productCode,
        codeKind: `Mẫu tem · SL ${fmtNum(d.qtyOrd)}`,
        product: d.productName || d.productCode,
        batchCode: primaryCode,
        statusText: d.orderStatusDtl || record.orderStatus || 'PENDING',
        statusTone: (d.orderStatusDtl || record.orderStatus) === 'APPROVE' ? 'success' : 'primary',
      })
    }
    for (const s of combinedSerials.slice(0, 18)) {
      list.push({
        key: `qr-${s.key}`,
        qrCode: s.serial,
        label: s.serial,
        codeKind: s.kind,
        pin: s.pin !== '—' ? s.pin : undefined,
        product: s.productName,
        batchCode: s.lotNo !== '—' ? s.lotNo : undefined,
        statusText: s.statusText,
        statusTone: s.status === 'ACTIVATED' ? 'success' : s.status === 'NG' ? 'danger' : 'primary',
      })
    }
    return list
  }, [record, primaryCode, entityType, lines, combinedSerials])

  const exportExcel = useCallback(() => {
    if (!record) return Promise.resolve()
    if (entityType === 'ordersr') {
      return api.exportTableExcel({
        title: `HoSoPhanPhoi_${primaryCode}`,
        fileName: `PhanPhoiDaiLy_${primaryCode}.xlsx`,
        headers: ['Số đơn', 'Đại lý', 'Mã mẫu tem', 'Tên mẫu tem', 'ĐVT', 'SL đặt', 'Đơn giá', 'Chiết khấu', 'Thành tiền'],
        rows: lines.length > 0
          ? lines.map(d => [primaryCode, record.customerName || record.customerCode || '', d.productCode, d.productName || '', d.unitCode || 'TEM', d.qtyOrd ?? 0, d.upOrd ?? d.upActual ?? 0, d.upDc ?? 0, d.tpAppr ?? d.tpOrd ?? 0])
          : [[primaryCode, record.customerName || '', '—', '—', 'TEM', 0, 0, 0, record.totalValOrderAppr ?? 0]],
      })
    }
    return api.exportTableExcel({
      title: `HoSoDaiLy_${primaryCode}`,
      fileName: `HoSoDaiLy_${primaryCode}.xlsx`,
      headers: ['Mã hồ sơ', 'Đại lý / Tên CT', 'Giá trị / Ngân sách', 'Đã TT', 'Trạng thái', 'Ghi chú'],
      rows: [[
        primaryCode,
        record.customerName || record.prmName || '',
        record.totalValOrderApprAfterDiffer ?? record.totalValOrderAppr ?? record.budgetVal ?? 0,
        record.totalValPmt ?? 0,
        record.orderStatus || record.prmStatus || '',
        record.remark || '',
      ]],
    })
  }, [record, entityType, primaryCode, lines])

  const exportPdf = useCallback(() => {
    if (!record) return Promise.resolve()
    return api.exportTablePdf({
      title: `HỒ SƠ PHÂN PHỐI ĐẠI LÝ — ${primaryCode}`,
      subtitle: `Đại lý: ${record.customerName || record.prmName || '—'} | Trạng thái: ${record.orderStatus || record.prmStatus || '—'}`,
      fileName: `PhanPhoiDaiLy_${primaryCode}.pdf`,
      headers: entityType === 'ordersr'
        ? ['Mã mẫu tem', 'Tên mẫu tem', 'SL đặt', 'Đơn giá', 'Thành tiền']
        : ['Mã hồ sơ', 'Đại lý / Tên', 'Giá trị', 'Trạng thái'],
      rows: entityType === 'ordersr'
        ? lines.map(d => [d.productCode, d.productName || '—', d.qtyOrd ?? 0, d.upActual ?? d.upOrd ?? 0, d.tpAppr ?? d.tpOrd ?? 0])
        : [[primaryCode, record.customerName || record.prmName || '—', record.totalValOrderApprAfterDiffer ?? record.budgetVal ?? 0, record.orderStatus || record.prmStatus || '—']],
    })
  }, [record, entityType, primaryCode, lines])

  useVinaPageExport({
    title: record ? `Hồ sơ Phân phối ${primaryCode}` : `Chi tiết Phân phối ${decodedId}`,
    onExcel: record ? exportExcel : undefined,
    onPdf: record ? exportPdf : undefined,
  }, [record, primaryCode, exportExcel, exportPdf])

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

  const copyVerifyLink = async (code) => {
    const url = `${window.location.origin}/#/public-verify?code=${encodeURIComponent(code)}`
    try {
      if (navigator.clipboard?.writeText) await navigator.clipboard.writeText(url)
      setCopiedCode(code)
      window.setTimeout(() => setCopiedCode(prev => (prev === code ? '' : prev)), 2000)
    } catch { /* ignore */ }
  }

  if (loading && !record) {
    return (
      <div className="card" data-no-row-detail="true">
        <div className="skel" style={{ width: '42%', height: 22, marginBottom: 12 }} />
        <div className="skel" style={{ width: '78%', height: 14, marginBottom: 10 }} />
        <div className="skel" style={{ width: '100%', height: 160 }} />
      </div>
    )
  }

  if (!record) {
    return (
      <div className="card" data-no-row-detail="true">
        <Flash msg={msg || { ok: false, text: `Không tìm thấy hồ sơ phân phối đại lý "${decodedId}".` }} />
        <button type="button" className="btn ghost sm" onClick={() => nav('/dealer-distribution')}>
          ← Quay lại danh sách Đơn đặt hàng &amp; Phân phối Đại lý
        </button>
      </div>
    )
  }

  const statusVal = record.orderStatus || record.prmStatus || 'PENDING'
  const isApproved = statusVal === 'APPROVE' || statusVal === 'ACTIVE'
  const isCancelled = statusVal === 'CANCEL' || statusVal === 'INACTIVE'
  const isDelivered = String(record.deliverStatus || '').toUpperCase() === 'RECEIVED' || String(record.deliverStatus || '').toUpperCase() === 'DELIVERED'
  const stepIdx = isCancelled ? 0 : isDelivered ? 3 : isApproved ? 2 : 1
  const totalVal = record.totalValOrderApprAfterDiffer ?? record.totalValOrderAppr ?? record.budgetVal ?? 0
  const paidVal = record.totalValPmt ?? 0
  const remainVal = record.totalValRemain ?? Math.max(0, totalVal - paidVal)

  return (
    <div data-no-row-detail="true" style={{ maxWidth: '100%', overflowX: 'clip' }}>
      {/* Breadcrumb & Back Link */}
      <div className="inv-page-crumb no-print">
        <div className="inv-crumb-trail">
          <Link to="/">MiniStamp</Link>
          <span>/</span>
          <span>Phát hành &amp; Phân phối đại lý</span>
          <span>/</span>
          <Link to="/dealer-distribution">Đơn đặt hàng &amp; Khuyến mãi</Link>
          <span>/</span>
          <strong className="mono">{primaryCode}</strong>
        </div>
        <div className="row" style={{ flexWrap: 'wrap' }}>
          <button type="button" className="btn ghost sm" onClick={() => nav('/dealer-distribution')}>
            ← Quay lại danh sách
          </button>
          <button type="button" className="btn ghost sm" onClick={() => load()}>
            Làm mới dữ liệu
          </button>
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
              aria-label={`Phóng to mã QR ${primaryCode}`}
              onClick={() => setZoomQr(qrItems[0])}
              style={{ flexShrink: 0 }}
            >
              <img
                className="qr-thumb"
                src={api.stampQrSvgUrl(primaryCode, 4)}
                alt={`QR ${primaryCode}`}
                style={{ width: 64, height: 64 }}
              />
            </button>
            <div style={{ minWidth: 0 }}>
              <div className="inv-hero-title-row">
                <h1 className="inv-hero-title mono">
                  {entityType === 'promo' ? `CT Khuyến mãi ${primaryCode}` : entityType === 'ordertemp' ? `Đơn hàng tạm ${primaryCode}` : `Hồ sơ Phân phối ${primaryCode}`}
                </h1>
                <StatusBadge value={statusVal} />
                {isDelivered && <span className="badge success">Đã xác nhận nhận hàng</span>}
                {record.paymentStatus && <StatusBadge value={record.paymentStatus} />}
              </div>
              <div className="inv-hero-meta">
                {entityType === 'promo' ? (
                  <>
                    <span><b>Tên CT:</b> {record.prmName || '—'}</span>
                    <span><b>Loại:</b> {record.prmMainType || '—'}</span>
                    <span><b>Hiệu lực:</b> {fmtDate(record.effDTimeStart)} → {fmtDate(record.effDTimeEnd)}</span>
                  </>
                ) : (
                  <>
                    <span><b>Đại lý:</b> {record.customerName || '—'} ({record.customerCode || '—'})</span>
                    <span><b>Ngày giao DK:</b> {fmtDate(record.estimatedDeliverDate)}</span>
                    <span><b>Phương thức TT:</b> {record.paymentMethodCode || 'CK'}</span>
                    <span><b>Tạo lúc:</b> {fmtDateTime(record.createDTimeUTC)} · {record.createBy || '—'}</span>
                  </>
                )}
              </div>
            </div>
          </div>

          <div className="inv-action-bar no-print">
            <button type="button" className="btn ghost sm" onClick={() => setZoomQr(qrItems[0])}>
              <Icon name="qr" size={14} /> Phóng to QR
            </button>
            {entityType === 'ordersr' && statusVal === 'PENDING' && (
              <>
                <button
                  type="button"
                  className="btn success sm"
                  disabled={busy}
                  onClick={() => runAction(() => api.orderSrStatus(record.orderNo, 'APPROVE'), `Đã duyệt & xác nhận xuất đơn ${record.orderNo}!`)}
                >
                  ✓ Duyệt đơn
                </button>
                <button
                  type="button"
                  className="btn warning sm"
                  disabled={busy}
                  onClick={() => runAction(() => api.orderSrStatus(record.orderNo, 'CANCEL'), `Đã hủy đơn ${record.orderNo}.`)}
                >
                  Hủy đơn
                </button>
              </>
            )}
            {entityType === 'ordertemp' && statusVal === 'PENDING' && (
              <button
                type="button"
                className="btn success sm"
                disabled={busy}
                onClick={() => runAction(() => api.orderTempApprove(record.id, receiptForm.note || 'Duyệt đơn hàng đại lý'), `Đã duyệt đơn ${record.orderNo}!`)}
              >
                ✓ Duyệt đơn
              </button>
            )}
            {entityType === 'ordertemp' && !isCancelled && !isDelivered && (
              <button
                type="button"
                className="btn sm"
                disabled={busy}
                onClick={() => runAction(
                  () => api.orderTempUpdate(record.id, { DeliverStatus: 'RECEIVED', RemarkDL: receiptForm.note || 'Đại lý xác nhận đã nhận đủ tem' }),
                  `Đã xác nhận Đại lý nhận đủ hàng cho đơn ${record.orderNo}!`
                )}
              >
                ✓ Xác nhận nhận hàng
              </button>
            )}
            {entityType === 'promo' && (
              <button
                type="button"
                className="btn warning sm"
                disabled={busy}
                onClick={() => {
                  const next = record.prmStatus === 'ACTIVE' ? 'INACTIVE' : 'ACTIVE'
                  runAction(() => api.promotionUpdate(record.id, { PRMStatus: next }), `Đã chuyển ${record.prmCode} sang ${next}.`)
                }}
              >
                {record.prmStatus === 'ACTIVE' ? 'Tạm ngưng CT' : 'Kích hoạt lại CT'}
              </button>
            )}
            <button type="button" className="btn ghost sm" onClick={() => window.print()}>
              <Icon name="printer" size={14} /> In biên bản
            </button>
            <button type="button" className="btn ghost sm" onClick={() => exportPdf().catch(e => flash(false, e.message))}>
              Tải PDF
            </button>
            <button type="button" className="btn ghost sm" onClick={() => exportExcel().catch(e => flash(false, e.message))}>
              Xuất Excel
            </button>
          </div>
        </div>

        {entityType !== 'promo' && (
          <div style={{ marginTop: 12 }}>
            <WorkflowStepper
              steps={['Tiếp nhận đơn ĐL', 'Phân bổ dải serial & QR', 'Duyệt & Xuất kho ĐL', 'Xác nhận nhận hàng']}
              currentIdx={stepIdx}
            />
          </div>
        )}
      </div>

      {/* 4 KPI Summary Cards */}
      <div className="kpi-grid">
        <div className="kpi" onClick={() => setTab('dossier')}>
          <div className="kpi-top">
            <span className="kpi-label">{entityType === 'promo' ? 'Ngân sách chương trình' : 'Tổng giá trị đơn phân phối'}</span>
            <span className="kpi-icon"><Icon name="order" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtMoney(totalVal)}</div>
          <div className="kpi-sub">
            <span>{entityType === 'ordersr' ? `${lines.length} dòng mẫu tem` : entityType === 'promo' ? `${promoProducts.length} SP áp dụng` : `Mã hệ thống: ${record.orderSRNoSys || '—'}`}</span>
            <span className="delta-up">{record.currencyCode || 'VND'}</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('serials')}>
          <div className="kpi-top">
            <span className="kpi-label">{entityType === 'ordersr' ? 'Tổng số lượng tem đặt / duyệt' : 'Dải serial & tem liên kết'}</span>
            <span className="kpi-icon"><Icon name="qr" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(entityType === 'ordersr' ? totalQtyOrd : combinedSerials.length)}</div>
          <div className="kpi-sub">
            <span>{entityType === 'ordersr' ? `Đã duyệt: ${fmtNum(totalQtyAppr)} tem` : `${serialRangeSummary.activated} đã kích hoạt BH`}</span>
            <span className="pill">{shipments.length} phiếu xuất</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('receipt')}>
          <div className="kpi-top">
            <span className="kpi-label">{entityType === 'promo' ? 'Thời hạn áp dụng' : 'Thanh toán & Công nợ ĐL'}</span>
            <span className="kpi-icon"><Icon name="finance" size={17} /></span>
          </div>
          <div className="kpi-val" style={{ fontSize: entityType === 'promo' ? 18 : undefined }}>
            {entityType === 'promo' ? fmtDate(record.effDTimeEnd) : fmtMoney(paidVal)}
          </div>
          <div className="kpi-sub">
            <span>{entityType === 'promo' ? `Từ ${fmtDate(record.effDTimeStart)}` : `Còn lại: ${fmtMoney(remainVal)}`}</span>
            <span className={remainVal > 0 && entityType !== 'promo' ? 'delta-down' : 'delta-up'}>
              {entityType === 'promo' ? (record.flagMulti === '1' ? 'Cộng dồn' : 'Đơn mức') : (remainVal <= 0 ? 'Đã đủ' : 'Còn nợ')}
            </span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('qrs')}>
          <div className="kpi-top">
            <span className="kpi-label">Mã QR xác thực &amp; Kiểm tra</span>
            <span className="kpi-icon"><Icon name="shield" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(qrItems.length)}</div>
          <div className="kpi-sub">
            <span>Bấm để phóng to 360×360px</span>
            <span className="delta-up">Quét trực tiếp</span>
          </div>
        </div>
      </div>

      {/* 4 Full-Width Tabs */}
      <div className="inv-tabs-bar no-print" role="tablist" aria-label="Phân khu chi tiết phân phối đại lý">
        <button type="button" role="tab" aria-selected={tab === 'dossier'} className={`inv-tab-btn ${tab === 'dossier' ? 'active' : ''}`} onClick={() => setTab('dossier')}>
          <Icon name="order" size={15} />
          <span>1. Hồ sơ Đại lý &amp; Chi tiết mặt hàng</span>
          <span className="inv-tab-count">{entityType === 'promo' ? promoProducts.length : lines.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'serials'} className={`inv-tab-btn ${tab === 'serials' ? 'active' : ''}`} onClick={() => setTab('serials')}>
          <Icon name="layers" size={15} />
          <span>2. Dải Serial &amp; Phiếu xuất kho</span>
          <span className="inv-tab-count">{combinedSerials.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'qrs'} className={`inv-tab-btn ${tab === 'qrs' ? 'active' : ''}`} onClick={() => setTab('qrs')}>
          <Icon name="qr" size={15} />
          <span>3. Mã QR Xác thực (Phóng to)</span>
          <span className="inv-tab-count">{qrItems.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'receipt'} className={`inv-tab-btn ${tab === 'receipt' ? 'active' : ''}`} onClick={() => setTab('receipt')}>
          <Icon name="shield" size={15} />
          <span>4. Xác nhận Giao nhận &amp; Thao tác</span>
        </button>
      </div>

      {/* TAB 1: Dealer Info & Quantity Breakdown */}
      {tab === 'dossier' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">{entityType === 'promo' ? 'Thông tin Chương trình Khuyến mãi Đại lý' : 'Thông tin Đại lý nhận phân phối & Hồ sơ lô giao'}</h2>
                <div className="muted">Dữ liệu đồng bộ trực tiếp từ danh mục Khách hàng/Đại lý và chứng từ đơn hàng</div>
              </div>
              {entityType === 'ordertemp' && statusVal === 'PENDING' && (
                <button type="button" className="btn ghost sm" onClick={() => setEditingTemp(v => !v)}>
                  {editingTemp ? 'Hủy chỉnh sửa' : 'Chỉnh sửa thông tin'}
                </button>
              )}
            </div>

            {entityType === 'promo' ? (
              <div className="dl">
                <div className="dl-item"><span className="k">Mã chương trình</span><span className="v mono">{record.prmCode}</span></div>
                <div className="dl-item"><span className="k">Mã hệ thống</span><span className="v mono">{record.prmCodeSys || '—'}</span></div>
                <div className="dl-item"><span className="k">Tên chương trình</span><span className="v">{record.prmName || '—'}</span></div>
                <div className="dl-item"><span className="k">Loại / Hình thức</span><span className="v">{record.prmMainType} · {record.prmPrdType}</span></div>
                <div className="dl-item"><span className="k">Ngân sách</span><span className="v tnum">{fmtMoney(record.budgetVal)}</span></div>
                <div className="dl-item"><span className="k">Hiệu lực</span><span className="v">{fmtDate(record.effDTimeStart)} → {fmtDate(record.effDTimeEnd)}</span></div>
                <div className="dl-item"><span className="k">Cộng dồn nhiều mức</span><span className="v">{record.flagMulti === '1' ? 'Có' : 'Không'}</span></div>
                <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={record.prmStatus} /></span></div>
                <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Điều kiện &amp; Ghi chú</span><span className="v">{record.remark || '—'}</span></div>
              </div>
            ) : (
              <div className="dl">
                <div className="dl-item"><span className="k">Số đơn phân phối</span><span className="v mono">{record.orderNo || '—'}</span></div>
                <div className="dl-item"><span className="k">Mã hệ thống (OrderSRNoSys)</span><span className="v mono">{record.orderSRNoSys || '—'}</span></div>
                <div className="dl-item"><span className="k">Mã Đại lý / KH</span><span className="v mono">{record.customerCode || dealer?.customerCode || '—'}</span></div>
                <div className="dl-item"><span className="k">Tên Đại lý / Nhà phân phối</span><span className="v">{record.customerName || dealer?.customerName || '—'}</span></div>
                <div className="dl-item"><span className="k">Mã số thuế (MST)</span><span className="v mono">{record.ct_MST || dealer?.mst || '—'}</span></div>
                <div className="dl-item"><span className="k">Người liên hệ &amp; SĐT</span><span className="v">{record.customerContactName || dealer?.contactName || '—'} · {record.customerContactPhone || dealer?.customerPhoneNo || '—'}</span></div>
                <div className="dl-item"><span className="k">Địa bàn phân phối</span><span className="v">{record.customerAreaName || record.customerAreaCode || dealer?.areaName || dealer?.areaCode || 'Toàn quốc'}</span></div>
                <div className="dl-item"><span className="k">Địa chỉ giao hàng</span><span className="v">{dealer?.customerAddress || 'Theo địa chỉ đại lý đã đăng ký'}</span></div>
                <div className="dl-item"><span className="k">Ngày giao dự kiến</span><span className="v">{fmtDate(record.estimatedDeliverDate)}</span></div>
                <div className="dl-item"><span className="k">Trạng thái duyệt / Giao nhận</span><span className="v"><StatusBadge value={record.orderStatus} /> {record.deliverStatus && <StatusBadge value={record.deliverStatus} />}</span></div>
                <div className="dl-item"><span className="k">Duyệt bởi / Thời điểm</span><span className="v">{record.apprBy ? `${record.apprBy} (${fmtDateTime(record.apprDTimeUTC)})` : 'Chưa duyệt'}</span></div>
                <div className="dl-item"><span className="k">Chiết khấu / Phải thu</span><span className="v tnum">{fmtMoney(record.totalValOrderDc ?? 0)} / {fmtMoney(record.totalValReceivables ?? totalVal)}</span></div>
                <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Ghi chú giao nhận</span><span className="v">{record.remarkDL || record.remark || '—'}</span></div>
              </div>
            )}

            {editingTemp && entityType === 'ordertemp' && (
              <div className="card" style={{ background: 'var(--surface-subtle)', marginTop: 12, marginBottom: 0 }}>
                <div className="form-grid">
                  <div><label>Tên đại lý / KH</label><input value={tempPatch.CustomerName || ''} onChange={e => setTempPatch(p => ({ ...p, CustomerName: e.target.value }))} /></div>
                  <div><label>Người liên hệ</label><input value={tempPatch.CustomerContactName || ''} onChange={e => setTempPatch(p => ({ ...p, CustomerContactName: e.target.value }))} /></div>
                  <div><label>SĐT liên hệ</label><input value={tempPatch.CustomerContactPhone || ''} onChange={e => setTempPatch(p => ({ ...p, CustomerContactPhone: e.target.value }))} /></div>
                  <div><label>Ngày giao DK</label><input type="date" value={tempPatch.EstimatedDeliverDate || ''} onChange={e => setTempPatch(p => ({ ...p, EstimatedDeliverDate: e.target.value }))} /></div>
                  <div><label>Tổng giá trị (VNĐ)</label><input type="number" min="0" value={tempPatch.TotalValOrderApprAfterDiffer ?? 0} onChange={e => setTempPatch(p => ({ ...p, TotalValOrderApprAfterDiffer: Number(e.target.value) }))} /></div>
                  <div><label>Đã thanh toán (VNĐ)</label><input type="number" min="0" value={tempPatch.TotalValPmt ?? 0} onChange={e => setTempPatch(p => ({ ...p, TotalValPmt: Number(e.target.value) }))} /></div>
                  <div style={{ gridColumn: '1 / -1' }}><label>Ghi chú</label><input value={tempPatch.Remark || ''} onChange={e => setTempPatch(p => ({ ...p, Remark: e.target.value }))} /></div>
                </div>
                <div className="row" style={{ marginTop: 12, justifyContent: 'flex-end' }}>
                  <button type="button" className="btn gray sm" onClick={() => setEditingTemp(false)}>Hủy</button>
                  <button
                    type="button"
                    className="btn sm"
                    disabled={busy}
                    onClick={() => runAction(async () => {
                      await api.orderTempUpdate(record.id, tempPatch)
                      setEditingTemp(false)
                    }, `Đã cập nhật thông tin đơn ${record.orderNo}!`)}
                  >
                    Lưu thay đổi
                  </button>
                </div>
              </div>
            )}
          </div>

          {/* Line items breakdown */}
          {entityType === 'ordersr' && (
            <div className="card" style={{ marginBottom: 0 }}>
              <div className="card-header">
                <div>
                  <h2 className="card-title">Bảng phân rã Số lượng &amp; Mẫu tem đặt phân phối ({lines.length} dòng)</h2>
                  <div className="muted">Bấm vào hình QR ở từng dòng để phóng to mã kiểm tra mẫu tem</div>
                </div>
                <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv(`ChiTietDon_${primaryCode}.csv`, lines)}>
                  Xuất CSV dòng tem
                </button>
              </div>
              <div className="table-wrap">
                <table data-no-row-detail="true">
                  <thead>
                    <tr>
                      <th className="center" style={{ width: 62 }}>QR</th>
                      <th>Mã mẫu tem</th>
                      <th>Tên mẫu tem / Sản phẩm</th>
                      <th>ĐVT</th>
                      <th className="right">SL đặt</th>
                      <th className="right">SL duyệt</th>
                      <th className="right">Đơn giá</th>
                      <th className="right">Chiết khấu</th>
                      <th className="right">Thành tiền</th>
                      <th>Trạng thái</th>
                    </tr>
                  </thead>
                  <tbody>
                    {lines.length === 0 && (
                      <tr><td colSpan={10} className="center muted" style={{ padding: 20 }}>Đơn hàng chưa có chi tiết dòng mẫu tem.</td></tr>
                    )}
                    {lines.map((d, idx) => {
                      const lineQr = {
                        qrCode: `${primaryCode}|${d.productCode}`,
                        codeForVerify: d.productCode,
                        label: d.productCode,
                        codeKind: `Dòng #${idx + 1} · SL ${fmtNum(d.qtyOrd)}`,
                        product: d.productName || d.productCode,
                        batchCode: primaryCode,
                        statusText: d.orderStatusDtl || record.orderStatus,
                      }
                      return (
                        <tr key={d.id || idx}>
                          <td className="center">
                            <button type="button" className="qr-zoom-trigger" title={QR_ZOOM_TOOLTIP} onClick={() => setZoomQr(lineQr)}>
                              <img className="qr-thumb" src={api.stampQrSvgUrl(d.productCode || primaryCode, 3)} alt={`QR ${d.productCode}`} loading="lazy" />
                            </button>
                          </td>
                          <td className="mono">
                            <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={() => setZoomQr(lineQr)}>
                              <b>{d.productCode}</b>
                            </button>
                          </td>
                          <td>{d.productName || '—'}</td>
                          <td><span className="pill">{d.unitName || d.unitCode || 'TEM'}</span></td>
                          <td className="right mono"><b>{fmtNum(d.qtyOrd)}</b></td>
                          <td className="right mono">{fmtNum(d.qtyAppr ?? d.qtyOrd)}</td>
                          <td className="right tnum">{fmtMoney(d.upActual ?? d.upOrd)}</td>
                          <td className="right tnum">{fmtMoney(d.upDc ?? 0)}</td>
                          <td className="right tnum"><b>{fmtMoney(d.tpAppr ?? d.tpOrd)}</b></td>
                          <td><StatusBadge value={d.orderStatusDtl || record.orderStatus} /></td>
                        </tr>
                      )
                    })}
                  </tbody>
                </table>
              </div>
            </div>
          )}

          {entityType === 'promo' && (
            <div className="card" style={{ marginBottom: 0 }}>
              <div className="card-header">
                <div>
                  <h2 className="card-title">Sản phẩm áp dụng Khuyến mãi ({promoProducts.length})</h2>
                  <div className="muted">Danh sách sản phẩm và mức ưu đãi thuộc chương trình {record.prmCode}</div>
                </div>
              </div>
              <div className="table-wrap">
                <table data-no-row-detail="true">
                  <thead>
                    <tr>
                      <th>Mã SP</th>
                      <th>Tên sản phẩm</th>
                      <th className="right">SL tối thiểu</th>
                      <th className="right">Giảm giá / ĐV</th>
                      <th className="right">Tỷ lệ CK (%)</th>
                      <th>Ghi chú</th>
                    </tr>
                  </thead>
                  <tbody>
                    {promoProducts.length === 0 && (
                      <tr><td colSpan={6} className="center muted" style={{ padding: 18 }}>Áp dụng chung toàn danh mục theo ngân sách chương trình.</td></tr>
                    )}
                    {promoProducts.map((pp, i) => (
                      <tr key={pp.id || i}>
                        <td className="mono"><b>{pp.productCode || pp.productCodeUser || '—'}</b></td>
                        <td>{pp.productName || '—'}</td>
                        <td className="right mono">{fmtNum(pp.qty ?? 1)}</td>
                        <td className="right tnum">{fmtMoney(pp.upDc ?? 0)}</td>
                        <td className="right mono">{pp.upRateDc ?? 0}%</td>
                        <td>{pp.remark || '—'}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}
        </div>
      )}

      {/* TAB 2: Stamp Serial Range & Related Outbound Shipments */}
      {tab === 'serials' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Tổng hợp Dải Serial Tem phân bổ &amp; Số lượng ({fmtNum(combinedSerials.length)} tem)</h2>
                <div className="muted">Phạm vi serial tem QR gắn với đại lý/sản phẩm trong lô phân phối — bấm mã QR để phóng to hoặc mở hồ sơ truy vết</div>
              </div>
              <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv(`DaiSerial_${primaryCode}.csv`, filteredSerials)}>
                Xuất CSV dải serial
              </button>
            </div>

            <div className="dl">
              <div className="dl-item"><span className="k">Serial bắt đầu (From)</span><span className="v mono">{serialRangeSummary.first}</span></div>
              <div className="dl-item"><span className="k">Serial kết thúc (To)</span><span className="v mono">{serialRangeSummary.last}</span></div>
              <div className="dl-item"><span className="k">Tổng tem trong dải</span><span className="v mono">{fmtNum(combinedSerials.length)}</span></div>
              <div className="dl-item"><span className="k">Đã kích hoạt BH / Bị chặn</span><span className="v mono">{fmtNum(serialRangeSummary.activated)} / {fmtNum(serialRangeSummary.blocked)}</span></div>
            </div>

            <div className="filter-bar">
              <div className="f-item" style={{ flex: 2, minWidth: 220 }}>
                <label>Lọc Serial / QR ID / PIN / Số lô SX / Phiếu xuất</label>
                <input
                  value={serialSearch}
                  onChange={e => { setSerialSearch(e.target.value); setSerialPage(1) }}
                  placeholder="Nhập mã serial, PIN, sản phẩm hoặc phiếu xuất kho..."
                />
              </div>
              <button type="button" className="btn gray sm" onClick={() => { setSerialSearch(''); setSerialPage(1) }}>Xóa lọc</button>
            </div>

            <div className="table-wrap">
              <table data-no-row-detail="true">
                <thead>
                  <tr>
                    <th className="center" style={{ width: 60 }}>QR</th>
                    <th>Serial / QR ID</th>
                    <th>PIN</th>
                    <th>Sản phẩm</th>
                    <th>Lô SX</th>
                    <th>Phiếu xuất</th>
                    <th>Địa bàn</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {filteredSerials.length === 0 && (
                    <tr><td colSpan={9} className="center muted" style={{ padding: 20 }}>Chưa có dải serial tem khớp điều kiện lọc.</td></tr>
                  )}
                  {filteredSerials.slice((serialPage - 1) * serialPageSize, serialPage * serialPageSize).map(s => {
                    const zoomPayload = {
                      qrCode: s.serial,
                      label: s.serial,
                      codeKind: s.kind,
                      pin: s.pin !== '—' ? s.pin : undefined,
                      product: s.productName,
                      batchCode: s.lotNo !== '—' ? s.lotNo : undefined,
                      statusText: s.statusText,
                      statusTone: s.status === 'ACTIVATED' ? 'success' : s.status === 'NG' ? 'danger' : 'primary',
                    }
                    return (
                      <tr key={s.key}>
                        <td className="center">
                          <button type="button" className="qr-zoom-trigger" title={QR_ZOOM_TOOLTIP} onClick={() => setZoomQr(zoomPayload)}>
                            <img className="qr-thumb" src={api.stampQrSvgUrl(s.serial, 3)} alt={`QR ${s.serial}`} loading="lazy" />
                          </button>
                        </td>
                        <td className="mono">
                          <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={() => setZoomQr(zoomPayload)}>
                            <b>{s.serial}</b>
                          </button>
                        </td>
                        <td><span className="pill mono">{s.pin}</span></td>
                        <td>{s.productName}</td>
                        <td className="mono">{s.lotNo}</td>
                        <td className="mono">{s.invOutNo}</td>
                        <td>{s.area}</td>
                        <td>
                          <span className={`badge ${s.status === 'ACTIVATED' ? 'success' : s.status === 'NG' ? 'danger' : 'primary'}`}>
                            {s.statusText}
                          </span>
                        </td>
                        <td>
                          <div className="row" style={{ gap: 6 }}>
                            <button type="button" className="btn ghost xs" onClick={() => setZoomQr(zoomPayload)}>Zoom QR</button>
                            <Link className="btn ghost xs" to={s.verifyRoute}>Truy vết</Link>
                          </div>
                        </td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>
            <Pager page={serialPage} pageSize={serialPageSize} total={filteredSerials.length} onPage={setSerialPage} onPageSize={sz => { setSerialPageSize(sz); setSerialPage(1) }} />
          </div>

          {/* Linked Outbound Shipments */}
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Phiếu xuất kho phân phối liên quan ({shipments.length})</h2>
                <div className="muted">Các phiếu xuất kho giao hàng cho đại lý — bấm vào số phiếu để mở hồ sơ phiếu xuất toàn màn hình</div>
              </div>
            </div>
            <div className="table-wrap">
              <table data-no-row-detail="true">
                <thead>
                  <tr>
                    <th>Số phiếu xuất</th>
                    <th>Kho xuất</th>
                    <th>Đại lý nhận</th>
                    <th>Địa bàn</th>
                    <th>Ngày tạo</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {shipments.length === 0 && (
                    <tr><td colSpan={7} className="center muted" style={{ padding: 18 }}>Chưa có phiếu xuất kho gắn với đơn phân phối này.</td></tr>
                  )}
                  {shipments.map(sh => (
                    <tr key={sh.id}>
                      <td className="mono">
                        <Link to={`/inventory-out/${sh.id}`} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                          {sh.iF_InvOutNo || `PXK-${sh.id}`}
                        </Link>
                      </td>
                      <td className="mono">{sh.invCodeOut || '—'}</td>
                      <td>{sh.mct_CustomerName || sh.customerCode || '—'}</td>
                      <td>{sh.shippingAreaCode || sh.areaCode || '—'}</td>
                      <td>{fmtDate(sh.createDTimeUTC || sh.apprDTimeUTC)}</td>
                      <td><StatusBadge value={sh.iF_InvOutStatus || 'PENDING'} /></td>
                      <td>
                        <Link className="btn ghost xs" to={`/inventory-out/${sh.id}`}>Mở phiếu xuất</Link>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      )}

      {/* TAB 3: Clickable QR Verification Codes Gallery */}
      {tab === 'qrs' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Thư viện Mã QR Xác thực Phân phối ({qrItems.length} mã)</h2>
              <div className="muted">Bấm trực tiếp vào bất kỳ hình QR hoặc mã định danh nào để mở cửa sổ phóng to 360×360px quét bằng camera điện thoại</div>
            </div>
            <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}>
              <Icon name="printer" size={14} /> In bảng QR giao nhận
            </button>
          </div>

          <div className="qr-matrix">
            {qrItems.map(qItem => (
              <div key={qItem.key} className="qr-card">
                <button
                  type="button"
                  className="qr-zoom-trigger"
                  title={QR_ZOOM_TOOLTIP}
                  aria-label={`Phóng to QR ${qItem.label}`}
                  onClick={() => setZoomQr(qItem)}
                >
                  <div className="qr-svg-box">
                    <img src={api.stampQrSvgUrl(qItem.qrCode, 4)} alt={`QR ${qItem.label}`} loading="lazy" />
                  </div>
                </button>
                <button
                  type="button"
                  className="qr-box-link-btn mono"
                  style={{ fontWeight: 700, fontSize: 12 }}
                  title={QR_ZOOM_TOOLTIP}
                  onClick={() => setZoomQr(qItem)}
                >
                  {qItem.label}
                </button>
                <div className="muted" style={{ fontSize: 11 }}>{qItem.codeKind}</div>
                {qItem.pin && <div className="muted mono" style={{ fontSize: 11 }}>PIN: {qItem.pin}</div>}
                <div className="row" style={{ gap: 4, justifyContent: 'center', flexWrap: 'wrap' }}>
                  <button type="button" className="btn ghost xs" onClick={() => setZoomQr(qItem)}>Phóng to</button>
                  <button type="button" className="btn ghost xs" onClick={() => copyVerifyLink(qItem.codeForVerify || qItem.qrCode)}>
                    {copiedCode === (qItem.codeForVerify || qItem.qrCode) ? '✓ Đã chép' : 'Chép link'}
                  </button>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* TAB 4: Receipt Confirmation & Governance Actions */}
      {tab === 'receipt' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div className="card" style={{ marginBottom: 0 }}>
            <div className="card-header">
              <div>
                <h2 className="card-title">Xác nhận Giao nhận &amp; Kiểm duyệt Phân phối Đại lý</h2>
                <div className="muted">Ghi nhận bàn giao lô tem QR cho đại lý, duyệt/hủy đơn đặt hàng và in biên bản đối chiếu</div>
              </div>
            </div>

            <div className="dl">
              <div className="dl-item"><span className="k">Trạng thái đơn hàng</span><span className="v"><StatusBadge value={statusVal} /></span></div>
              <div className="dl-item"><span className="k">Trạng thái giao nhận</span><span className="v"><StatusBadge value={record.deliverStatus || (isApproved ? 'READY' : 'PENDING')} /></span></div>
              <div className="dl-item"><span className="k">Trạng thái thanh toán</span><span className="v"><StatusBadge value={record.paymentStatus || (remainVal <= 0 ? 'PAID' : 'PENDING')} /></span></div>
              <div className="dl-item"><span className="k">Cập nhật cuối</span><span className="v">{fmtDateTime(record.logLUDTimeUTC || record.createDTimeUTC)} · {record.logLUBy || record.createBy || '—'}</span></div>
            </div>

            <div className="form-grid">
              <div>
                <label>Người đại diện nhận hàng (Đại lý)</label>
                <input
                  value={receiptForm.receiverName}
                  onChange={e => setReceiptForm(p => ({ ...p, receiverName: e.target.value }))}
                  placeholder="Họ tên đại diện đại lý..."
                />
              </div>
              <div>
                <label>Số điện thoại xác nhận</label>
                <input
                  value={receiptForm.receiverPhone}
                  onChange={e => setReceiptForm(p => ({ ...p, receiverPhone: e.target.value }))}
                  placeholder="09xxxxxxxx"
                />
              </div>
              <div style={{ gridColumn: '1 / -1' }}>
                <label>Biên bản / Ghi chú xác nhận giao nhận</label>
                <input
                  value={receiptForm.note}
                  onChange={e => setReceiptForm(p => ({ ...p, note: e.target.value }))}
                  placeholder="VD: Đại lý đã kiểm đếm đủ số lượng cuộn tem QR, niêm phong nguyên vẹn..."
                />
              </div>
            </div>

            <div className="row" style={{ marginTop: 14, flexWrap: 'wrap', justifyContent: 'space-between' }}>
              <div className="row" style={{ flexWrap: 'wrap' }}>
                {entityType === 'ordersr' && statusVal === 'PENDING' && (
                  <>
                    <button
                      type="button"
                      className="btn success sm"
                      disabled={busy}
                      onClick={() => runAction(() => api.orderSrStatus(record.orderNo, 'APPROVE'), `Đã duyệt & xác nhận phân phối đơn ${record.orderNo}!`)}
                    >
                      ✓ Duyệt &amp; Xác nhận phân phối
                    </button>
                    <button
                      type="button"
                      className="btn warning sm"
                      disabled={busy}
                      onClick={() => runAction(() => api.orderSrStatus(record.orderNo, 'CANCEL'), `Đã hủy đơn ${record.orderNo}.`)}
                    >
                      Hủy đơn phân phối
                    </button>
                  </>
                )}

                {entityType === 'ordertemp' && (
                  <>
                    {statusVal === 'PENDING' && (
                      <button
                        type="button"
                        className="btn success sm"
                        disabled={busy}
                        onClick={() => runAction(
                          () => api.orderTempApprove(record.id, receiptForm.note || 'Duyệt đơn tạm'),
                          `Đã duyệt đơn ${record.orderNo}!`
                        )}
                      >
                        ✓ Duyệt đơn hàng
                      </button>
                    )}
                    {!isCancelled && (
                      <button
                        type="button"
                        className="btn sm"
                        disabled={busy}
                        onClick={() => runAction(
                          () => api.orderTempUpdate(record.id, {
                            DeliverStatus: 'RECEIVED',
                            CustomerContactName: receiptForm.receiverName || undefined,
                            CustomerContactPhone: receiptForm.receiverPhone || undefined,
                            RemarkDL: receiptForm.note || 'Đã xác nhận bàn giao đủ tem QR cho đại lý',
                          }),
                          `Đã lưu xác nhận Đại lý nhận đủ hàng (${record.orderNo})!`
                        )}
                      >
                        ✓ Xác nhận Đại lý đã nhận hàng
                      </button>
                    )}
                    {statusVal === 'PENDING' && (
                      <button
                        type="button"
                        className="btn warning sm"
                        disabled={busy}
                        onClick={() => runAction(() => api.orderTempUpdate(record.id, { OrderStatus: 'CANCEL' }), `Đã hủy đơn ${record.orderNo}.`)}
                      >
                        Hủy đơn
                      </button>
                    )}
                  </>
                )}

                {entityType === 'promo' && (
                  <button
                    type="button"
                    className="btn warning sm"
                    disabled={busy}
                    onClick={() => {
                      const next = record.prmStatus === 'ACTIVE' ? 'INACTIVE' : 'ACTIVE'
                      runAction(() => api.promotionUpdate(record.id, { PRMStatus: next, Remark: receiptForm.note || record.remark }), `Đã cập nhật trạng thái ${record.prmCode} -> ${next}!`)
                    }}
                  >
                    {record.prmStatus === 'ACTIVE' ? 'Tạm ngưng chương trình' : 'Kích hoạt chương trình'}
                  </button>
                )}

                <button type="button" className="btn ghost sm" onClick={() => window.print()}>
                  <Icon name="printer" size={14} /> In biên bản giao nhận
                </button>
              </div>

              {confirmDelete ? (
                <div className="row">
                  <span className="muted">Xác nhận xóa vĩnh viễn?</span>
                  <button
                    type="button"
                    className="btn danger sm"
                    disabled={busy}
                    onClick={async () => {
                      setBusy(true)
                      try {
                        if (entityType === 'ordersr') await api.orderSrDelete(record.orderNo)
                        else if (entityType === 'ordertemp') await api.orderTempBatchDelete([record.id])
                        else await api.promotionDelete(record.id)
                        nav('/dealer-distribution', { replace: true })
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
                  Xóa hồ sơ
                </button>
              )}
            </div>
          </div>
        </div>
      )}

      <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
    </div>
  )
}
