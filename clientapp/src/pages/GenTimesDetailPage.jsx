import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router-dom'
import { api, exportRowsCsv, fmtDate, fmtDateTime, fmtNum, todayIso } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import QrZoomModal from '../components/QrZoomModal'
import { Flash, Pager, PickerField, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const QR_ZOOM_TOOLTIP = 'Bấm để phóng to mã QR 360×360px để quét'

export default function GenTimesDetailPage({ mode = 'detail' }) {
  const { id } = useParams()
  const isCreate = mode === 'create' || id === 'new'
  if (isCreate) return <GenTimesCreateFullPage />
  return <GenTimesDetailWorkspace id={Number(id)} />
}

/* ============================================================================
   1. DEDICATED FULL-PAGE CREATE FORM (#/gen-times/new)
   ============================================================================ */
function GenTimesCreateFullPage() {
  const nav = useNavigate()
  const [summary, setSummary] = useState(null)
  const [f, setF] = useState({
    genTimesNo: `GT-${todayIso().replace(/-/g, '')}-${Date.now().toString().slice(-4)}`,
    productCode: '',
    productName: '',
    printTempCode: '',
    qrType: 'PRODID',
    flagMap: '1',
    flagPIN: '1',
    qty: 20,
    productionLotNo: `LSX-${todayIso().replace(/-/g, '')}`,
    productionDate: todayIso(),
    remark: '',
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    api.trademarkSummary().then(setSummary).catch(() => {})
  }, [])

  useVinaPageExport({ title: 'Tạo Đợt sinh tem Serial & PIN mới' }, [])

  const submit = async (e) => {
    e.preventDefault()
    setErr('')
    if (!f.productCode.trim()) return setErr('Vui lòng chọn Sản phẩm.')
    setSaving(true)
    try {
      const res = await api.genTimesCreate({ ...f, qty: Number(f.qty) })
      const createdId = res?.id || res?.item?.id
      if (createdId) {
        nav(`/gen-times/${createdId}`, {
          replace: true,
          state: { flash: `Đã tạo đợt sinh tem ${res?.item?.genTimesNo || f.genTimesNo} thành công!` },
        })
      } else {
        nav('/stamp-batches?tab=gentimes', { replace: true })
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
          <Link to="/stamp-batches?tab=gentimes">Đợt sinh tem Serial &amp; PIN</Link>
          <span>/</span>
          <strong>Tạo đợt sinh mới</strong>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => nav('/stamp-batches?tab=gentimes')}>
            ← Quay lại danh sách
          </button>
          <button type="submit" form="gentimes-create-full-form" className="btn sm" disabled={saving}>
            {saving ? 'Đang tạo đợt sinh...' : 'Tạo đợt sinh tem'}
          </button>
        </div>
      </div>

      <div className="inv-hero-card">
        <div className="inv-hero-top">
          <div>
            <div className="inv-hero-title-row">
              <h1 className="inv-hero-title">Khởi tạo Đợt sinh tem Serial &amp; PIN mới</h1>
              <span className="badge primary">Toàn màn hình · Cấp phát theo hạn mức License</span>
            </div>
            <div className="inv-hero-meta">
              <span>Tạo đợt phát hành dải số tem ID/PIN, tem bí mật hoặc mã QR thùng/hộp 3 cấp gắn với sản phẩm và mẫu tem in.</span>
            </div>
          </div>
          {summary && (
            <div className="inv-action-bar">
              <span className="pill">Gói cấp phép: <b>{fmtNum(summary.totalLicenseQty ?? summary.qtyLicense ?? 0)}</b></span>
              <span className="pill">Đã sinh: <b>{fmtNum(summary.totalGenerated ?? 0)}</b></span>
              <span className="badge success">Còn lại: {fmtNum(summary.totalRemaining ?? 0)}</span>
            </div>
          )}
        </div>
      </div>

      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

      <form id="gentimes-create-full-form" onSubmit={submit}>
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Thông số Đợt sinh tem &amp; Dải số</h2>
              <div className="muted">Cấu hình mã đợt sinh, sản phẩm áp dụng, loại QR (PRODID / BOX / CARTON), mẫu tem và số lượng cấp phát</div>
            </div>
          </div>

          <div className="form-grid">
            <div>
              <label>Số đợt sinh *</label>
              <input required className="mono" value={f.genTimesNo} onChange={e => setF(p => ({ ...p, genTimesNo: e.target.value }))} />
            </div>
            <PickerField
              label="Sản phẩm"
              type="product"
              required
              value={f.productCode}
              onChange={v => setF(p => ({ ...p, productCode: v }))}
              onPickRow={r => setF(p => ({
                ...p,
                productCode: getPropCI(r, 'productCode') || getPropCI(r, 'code') || '',
                productName: getPropCI(r, 'productName') || getPropCI(r, 'name') || '',
              }))}
            />
            <div>
              <label>Tên sản phẩm</label>
              <input value={f.productName} onChange={e => setF(p => ({ ...p, productName: e.target.value }))} />
            </div>
            <PickerField label="Mẫu tem in" type="printTemp" value={f.printTempCode} onChange={v => setF(p => ({ ...p, printTempCode: v }))} />
            <div>
              <label>Loại mã QR</label>
              <select value={f.qrType} onChange={e => setF(p => ({ ...p, qrType: e.target.value }))}>
                <option value="PRODID">Tem sản phẩm (PRODID)</option>
                <option value="BOX">QR Thùng/Hộp (BOX)</option>
                <option value="CARTON">Thùng Carton (CARTON)</option>
              </select>
            </div>
            <div>
              <label>Số lượng tem *</label>
              <input type="number" min="1" required value={f.qty} onChange={e => setF(p => ({ ...p, qty: e.target.value }))} />
            </div>
            <div>
              <label>Số lô sản xuất</label>
              <input className="mono" value={f.productionLotNo} onChange={e => setF(p => ({ ...p, productionLotNo: e.target.value }))} />
            </div>
            <div>
              <label>Ngày sản xuất</label>
              <input type="date" value={f.productionDate} onChange={e => setF(p => ({ ...p, productionDate: e.target.value }))} />
            </div>
            <div>
              <label>Cấp mã PIN phủ cào</label>
              <select value={f.flagPIN} onChange={e => setF(p => ({ ...p, flagPIN: e.target.value }))}>
                <option value="1">Có mã PIN (1)</option>
                <option value="0">Không mã PIN (0)</option>
              </select>
            </div>
            <div>
              <label>Tự động ghép SP (FlagMap)</label>
              <select value={f.flagMap} onChange={e => setF(p => ({ ...p, flagMap: e.target.value }))}>
                <option value="1">Có ghép (1)</option>
                <option value="0">Chưa ghép (0)</option>
              </select>
            </div>
            <div style={{ gridColumn: '1 / -1' }}>
              <label>Ghi chú đợt sinh</label>
              <input value={f.remark} onChange={e => setF(p => ({ ...p, remark: e.target.value }))} placeholder="Ghi chú nội bộ / xưởng in..." />
            </div>
          </div>

          <div className="row" style={{ marginTop: 16, justifyContent: 'flex-end' }}>
            <button type="button" className="btn gray" onClick={() => nav('/stamp-batches?tab=gentimes')}>Hủy &amp; Quay lại</button>
            <button type="submit" className="btn" disabled={saving}>
              {saving ? 'Đang tạo đợt sinh...' : 'Tạo Đợt sinh tem'}
            </button>
          </div>
        </div>
      </form>
    </div>
  )
}

/* ============================================================================
   2. DEDICATED FULL-PAGE DETAIL WORKSPACE (#/gen-times/:id)
   ============================================================================ */
function GenTimesDetailWorkspace({ id }) {
  const nav = useNavigate()
  const loc = useLocation()
  const [tab, setTab] = useState('overview') // overview | ids | secrets | boxes
  const [data, setData] = useState(null)
  const [summary, setSummary] = useState(null)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [msg, setMsg] = useState(() => (loc.state?.flash ? { ok: true, text: loc.state.flash } : null))

  // Search & pagination per tab
  const [searchIds, setSearchIds] = useState('')
  const [pageIds, setPageIds] = useState(1)
  const [pageSizeIds, setPageSizeIds] = useState(15)

  const [searchSec, setSearchSec] = useState('')
  const [pageSec, setPageSec] = useState(1)
  const [pageSizeSec, setPageSizeSec] = useState(15)

  const [searchBox, setSearchBox] = useState('')
  const [pageBox, setPageBox] = useState(1)
  const [pageSizeBox, setPageSizeBox] = useState(15)

  const [zoomQr, setZoomQr] = useState(null)

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) window.setTimeout(() => setMsg(prev => (prev?.text === text ? null : prev)), 5000)
  }

  const load = useCallback(async () => {
    if (!id || Number.isNaN(id)) return
    setLoading(prev => (data ? prev : true))
    try {
      const [detailRes, sumRes] = await Promise.all([
        api.genTimesDetail(id),
        api.trademarkSummary().catch(() => null),
      ])
      setData(detailRes)
      if (sumRes) setSummary(sumRes)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }, [id])

  useEffect(() => { load() }, [load])

  const g = data?.item || null
  const verifiedIds = data?.verifiedIds || []
  const secrets = data?.secrets || []
  const boxes = data?.boxes || []

  const filteredIds = useMemo(() => {
    const kw = searchIds.trim().toLowerCase()
    if (!kw) return verifiedIds
    return verifiedIds.filter(v =>
      (v.iDNo || v.idNo || '').toLowerCase().includes(kw)
      || (v.pIN || v.pin || '').toLowerCase().includes(kw)
      || (v.productionLotNo || '').toLowerCase().includes(kw)
    )
  }, [verifiedIds, searchIds])

  const filteredSecrets = useMemo(() => {
    const kw = searchSec.trim().toLowerCase()
    if (!kw) return secrets
    return secrets.filter(s =>
      (s.serialNo || '').toLowerCase().includes(kw)
      || (s.secretNo || '').toLowerCase().includes(kw)
    )
  }, [secrets, searchSec])

  const filteredBoxes = useMemo(() => {
    const kw = searchBox.trim().toLowerCase()
    if (!kw) return boxes
    return boxes.filter(b =>
      (b.boxNo || '').toLowerCase().includes(kw)
      || (b.qR_BoxNo || b.qr_BoxNo || '').toLowerCase().includes(kw)
    )
  }, [boxes, searchBox])

  const exportIdsCsv = () => {
    if (!g) return
    const origin = window.location.origin
    const list = verifiedIds.map(v => ({
      GenTimesNo: g.genTimesNo,
      ProductCode: v.productCode || g.productCode || '',
      ProductName: v.mp_ProductName || g.productName || '',
      LotNo: v.productionLotNo || g.productionLotNo || '',
      IDNo: v.iDNo || v.idNo,
      PIN: v.pIN || v.pin || '',
      Verify_URL: `${origin}/#/public-verify?code=${encodeURIComponent(v.iDNo || v.idNo || '')}`,
      StampType: v.stampType || g.qrType,
    }))
    exportRowsCsv(`DotSinhTem_${g.genTimesNo}_QR_PIN.csv`, list.length ? list : [g])
  }

  const exportExcel = () => {
    if (!g) return Promise.resolve()
    return api.exportTableExcel({
      title: `DotSinh_${g.genTimesNo}`,
      fileName: `DotSinhTem_${g.genTimesNo}.xlsx`,
      headers: ['Số đợt sinh', 'Mã định danh (IDNo)', 'PIN', 'Mã SP', 'Tên SP', 'Lô SX', 'Loại tem'],
      rows: verifiedIds.map(v => [g.genTimesNo, v.iDNo || v.idNo, v.pIN || v.pin || '', v.productCode || g.productCode || '', v.mp_ProductName || g.productName || '', v.productionLotNo || g.productionLotNo || '', v.stampType || g.qrType || '']),
    })
  }

  const exportPdf = () => {
    if (!g) return Promise.resolve()
    return api.exportTablePdf({
      title: `ĐỢT SINH TEM SERIAL & PIN — ${g.genTimesNo}`,
      subtitle: `SP: ${g.productCode || '—'} · ${g.productName || '—'} | Dải số: ${g.qtyPrintStart ?? 0} → ${g.qtyPrintEnd ?? 0} | SL: ${g.qty}`,
      fileName: `DotSinhTem_${g.genTimesNo}.pdf`,
      headers: ['Mã định danh (IDNo)', 'PIN', 'Loại tem', 'Lô SX', 'Ngày tạo'],
      rows: verifiedIds.slice(0, 200).map(v => [v.iDNo || v.idNo, v.pIN || v.pin || '—', v.stampType || g.qrType || 'ID', v.productionLotNo || '—', fmtDateTime(v.createDTimeUTC)]),
    })
  }

  useVinaPageExport({
    title: g ? `Đợt sinh tem ${g.genTimesNo}` : `Chi tiết Đợt sinh #${id}`,
    onExcel: g ? () => exportExcel() : undefined,
    onPdf: g ? () => exportPdf() : undefined,
  }, [g?.genTimesNo, verifiedIds.length])

  const handleDelete = async () => {
    setBusy(true)
    try {
      await api.genTimesDelete(id)
      nav('/stamp-batches?tab=gentimes', { replace: true })
    } catch (e) {
      flash(false, e.message)
      setBusy(false)
    }
  }

  if (loading && !g) {
    return (
      <div className="card">
        <div className="skel" style={{ width: '40%', height: 22, marginBottom: 12 }} />
        <div className="skel" style={{ width: '80%', height: 14, marginBottom: 10 }} />
        <div className="skel" style={{ width: '100%', height: 140 }} />
      </div>
    )
  }

  if (!g) {
    return (
      <div className="card">
        <Flash msg={msg || { ok: false, text: 'Không tìm thấy đợt sinh tem.' }} />
        <button type="button" className="btn ghost sm" onClick={() => nav('/stamp-batches?tab=gentimes')}>
          ← Quay lại danh sách Đợt sinh tem
        </button>
      </div>
    )
  }

  const totalLic = summary?.totalLicenseQty ?? summary?.qtyLicense ?? 0
  const totalRem = summary?.totalRemaining ?? 0

  return (
    <div>
      {/* Breadcrumb & Back */}
      <div className="inv-page-crumb no-print">
        <div className="inv-crumb-trail">
          <Link to="/">MiniStamp</Link>
          <span>/</span>
          <span>Quy trình tem chống giả</span>
          <span>/</span>
          <Link to="/stamp-batches?tab=gentimes">Đợt sinh tem Serial &amp; PIN</Link>
          <span>/</span>
          <strong className="mono">{g.genTimesNo}</strong>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => nav('/stamp-batches?tab=gentimes')}>
            ← Quay lại danh sách
          </button>
          <button type="button" className="btn ghost sm" onClick={() => nav('/gen-times/new')}>
            + Tạo đợt sinh mới
          </button>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      {/* Range & Quota Hero Header */}
      <div className="inv-hero-card">
        <div className="inv-hero-top">
          <div>
            <div className="inv-hero-title-row">
              <h1 className="inv-hero-title mono">Đợt sinh tem {g.genTimesNo}</h1>
              <span className="pill">{g.qrType || 'PRODID'}</span>
              <span className="badge info">Dải số: {fmtNum(g.qtyPrintStart ?? 0)} → {fmtNum(g.qtyPrintEnd ?? g.qty ?? 0)}</span>
              {summary && (
                <span className="badge success">Hạn mức còn: {fmtNum(totalRem)} / {fmtNum(totalLic)}</span>
              )}
            </div>
            <div className="inv-hero-meta">
              <span><b>Sản phẩm:</b> <span className="mono">{g.productCode || '—'}</span> · {g.productName || '—'}</span>
              <span><b>Mẫu tem:</b> <span className="mono">{g.printTempCode || '—'}</span></span>
              <span><b>Lô SX:</b> <span className="mono">{g.productionLotNo || '—'}</span></span>
              <span><b>NSX:</b> {fmtDate(g.productionDate)}</span>
            </div>
          </div>

          <div className="inv-action-bar no-print">
            <button type="button" className="btn ghost sm" onClick={exportIdsCsv}>Xuất CSV QR+PIN</button>
            <button type="button" className="btn ghost sm" onClick={() => exportExcel().catch(e => flash(false, e.message))}>
              <Icon name="order" size={14} /> Xuất Excel
            </button>
            <button type="button" className="btn ghost sm" onClick={() => exportPdf().catch(e => flash(false, e.message))}>
              <Icon name="printer" size={14} /> Tải PDF
            </button>
            <button type="button" className="btn ghost sm" onClick={() => window.print()}>
              <Icon name="printer" size={14} /> In đợt tem
            </button>
            <button type="button" className="btn danger sm" disabled={busy} onClick={handleDelete}>
              Xóa đợt sinh
            </button>
          </div>
        </div>
      </div>

      {/* 4 KPI Summary Cards */}
      <div className="kpi-grid">
        <div className="kpi" onClick={() => setTab('overview')}>
          <div className="kpi-top">
            <span className="kpi-label">Số lượng &amp; Dải số cấp phát</span>
            <span className="kpi-icon"><Icon name="layers" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(g.qty)}</div>
          <div className="kpi-sub">
            <span>Dải: {fmtNum(g.qtyPrintStart ?? 0)} → {fmtNum(g.qtyPrintEnd ?? g.qty ?? 0)}</span>
            <span className="pill">{g.qrType}</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('ids')}>
          <div className="kpi-top">
            <span className="kpi-label">Tem ID / PIN (verifiedIds)</span>
            <span className="kpi-icon"><Icon name="qr" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(verifiedIds.length)}</div>
          <div className="kpi-sub">
            <span>Bấm QR để phóng to 360×360px</span>
            <span className="delta-up">QR+PIN</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('secrets')}>
          <div className="kpi-top">
            <span className="kpi-label">Tem bí mật (secrets)</span>
            <span className="kpi-icon"><Icon name="key" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(secrets.length)}</div>
          <div className="kpi-sub">
            <span>Đã dùng: {fmtNum(secrets.filter(s => s.flagUsed === '1').length)}</span>
            <span className="delta-up">SecretNo</span>
          </div>
        </div>

        <div className="kpi" onClick={() => setTab('boxes')}>
          <div className="kpi-top">
            <span className="kpi-label">Thùng / Hộp 3 cấp (boxes)</span>
            <span className="kpi-icon"><Icon name="warehouse" size={17} /></span>
          </div>
          <div className="kpi-val">{fmtNum(boxes.length)}</div>
          <div className="kpi-sub">
            <span>Đã ghép: {fmtNum(boxes.filter(b => b.flagMap === '1').length)}</span>
            <span className="delta-up">Box QR</span>
          </div>
        </div>
      </div>

      {/* 4 Full-Width Tabs */}
      <div className="inv-tabs-bar no-print" role="tablist" aria-label="Phân khu chi tiết đợt sinh tem">
        <button type="button" role="tab" aria-selected={tab === 'overview'} className={`inv-tab-btn ${tab === 'overview' ? 'active' : ''}`} onClick={() => setTab('overview')}>
          <Icon name="layers" size={15} />
          <span>1. Tổng quan &amp; Dải số</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'ids'} className={`inv-tab-btn ${tab === 'ids' ? 'active' : ''}`} onClick={() => setTab('ids')}>
          <Icon name="qr" size={15} />
          <span>2. Tem ID / PIN (verifiedIds)</span>
          <span className="inv-tab-count">{verifiedIds.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'secrets'} className={`inv-tab-btn ${tab === 'secrets' ? 'active' : ''}`} onClick={() => setTab('secrets')}>
          <Icon name="key" size={15} />
          <span>3. Tem bí mật (secrets)</span>
          <span className="inv-tab-count">{secrets.length}</span>
        </button>
        <button type="button" role="tab" aria-selected={tab === 'boxes'} className={`inv-tab-btn ${tab === 'boxes' ? 'active' : ''}`} onClick={() => setTab('boxes')}>
          <Icon name="warehouse" size={15} />
          <span>4. Thùng / Hộp 3 cấp (boxes)</span>
          <span className="inv-tab-count">{boxes.length}</span>
        </button>
      </div>

      {/* TAB 1: Overview & Range */}
      {tab === 'overview' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Thông tin tổng quan Đợt sinh tem &amp; Hạn mức cấp phát</h2>
              <div className="muted">Dữ liệu cấu hình dải số serial, sản phẩm áp dụng, mẫu tem in, tiến độ in và trạng thái cấp phép</div>
            </div>
          </div>

          <div className="dl" style={{ marginBottom: 0 }}>
            <div className="dl-item"><span className="k">Số đợt sinh (GenTimesNo)</span><span className="v mono"><b>{g.genTimesNo}</b></span></div>
            <div className="dl-item"><span className="k">Loại mã QR (QRType)</span><span className="v"><span className="pill">{g.qrType || 'PRODID'}</span></span></div>
            <div className="dl-item"><span className="k">Mã sản phẩm</span><span className="v mono">{g.productCode || '—'}</span></div>
            <div className="dl-item"><span className="k">Tên sản phẩm</span><span className="v">{g.productName || '—'}</span></div>
            <div className="dl-item"><span className="k">Mẫu tem in (PrintTempCode)</span><span className="v mono">{g.printTempCode || '—'}</span></div>
            <div className="dl-item"><span className="k">Số lượng cấp phát</span><span className="v mono"><b>{fmtNum(g.qty)}</b></span></div>
            <div className="dl-item"><span className="k">Dải số bắt đầu → kết thúc</span><span className="v mono">{fmtNum(g.qtyPrintStart ?? 0)} → {fmtNum(g.qtyPrintEnd ?? g.qty ?? 0)}</span></div>
            <div className="dl-item"><span className="k">Tiến độ in (Tổng / Đã in / Còn)</span><span className="v mono">{fmtNum(g.qtyPrintTotal ?? g.qty ?? 0)} / {fmtNum(g.qtyPrintedTotal ?? 0)} / {fmtNum(g.qtyPrintRemain ?? 0)}</span></div>
            <div className="dl-item"><span className="k">Số lô sản xuất</span><span className="v mono">{g.productionLotNo || '—'}</span></div>
            <div className="dl-item"><span className="k">Ngày sản xuất</span><span className="v">{fmtDate(g.productionDate)}</span></div>
            <div className="dl-item"><span className="k">Cờ ghép SP / Cờ PIN</span><span className="v"><StatusBadge value={g.flagMap} /> · <StatusBadge value={g.flagPIN} /></span></div>
            <div className="dl-item"><span className="k">KCS / Đơn hàng SR</span><span className="v mono">{g.userKCS || '—'} · {g.orderSRNoSys || '—'}</span></div>
            <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Ghi chú</span><span className="v">{g.remark || '—'}</span></div>
          </div>
        </div>
      )}

      {/* TAB 2: Verified IDs / PIN */}
      {tab === 'ids' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Danh sách Tem ID / PIN ({fmtNum(filteredIds.length)} / {fmtNum(verifiedIds.length)})</h2>
              <div className="muted">Bấm vào bất kỳ hình QR hoặc mã IDNo nào để phóng to 360×360px chuẩn quét camera</div>
            </div>
          </div>
          <div className="filter-bar">
            <div className="f-item" style={{ flex: 2, minWidth: 220 }}>
              <label>Tìm IDNo / PIN / Lô SX</label>
              <input value={searchIds} onChange={e => { setSearchIds(e.target.value); setPageIds(1) }} placeholder="Nhập mã định danh tem, mã PIN..." />
            </div>
            <button type="button" className="btn gray sm" onClick={() => { setSearchIds(''); setPageIds(1) }}>Xóa lọc</button>
          </div>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th className="center" style={{ width: 64 }}>QR</th>
                  <th>Mã định danh tem (IDNo)</th>
                  <th>PIN</th>
                  <th>Loại tem</th>
                  <th>Lô SX</th>
                  <th>Ghép / PIN</th>
                  <th>Ngày tạo</th>
                </tr>
              </thead>
              <tbody>
                {filteredIds.length === 0 && (
                  <tr><td colSpan={7} className="center muted" style={{ padding: 22 }}>Chưa có mã tem ID nào gắn với đợt này.</td></tr>
                )}
                {filteredIds.slice((pageIds - 1) * pageSizeIds, pageIds * pageSizeIds).map(v => {
                  const code = v.iDNo || v.idNo || ''
                  const pin = v.pIN || v.pin || ''
                  const openZoom = () => setZoomQr({
                    qrCode: code,
                    label: code,
                    codeKind: 'IDNo',
                    pin,
                    product: v.mp_ProductName || g.productName || '',
                    batchCode: g.genTimesNo,
                    statusText: v.stampType || 'ID',
                    statusTone: 'info',
                  })
                  return (
                    <tr key={v.id}>
                      <td className="center">
                        <button type="button" className="qr-zoom-trigger" title={QR_ZOOM_TOOLTIP} aria-label={`Phóng to QR ${code}`} onClick={openZoom}>
                          <img className="qr-thumb" src={api.stampQrSvgUrl(code, 3)} alt={`QR ${code}`} loading="lazy" />
                        </button>
                      </td>
                      <td className="mono">
                        <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={openZoom}>
                          <b>{code}</b>
                        </button>
                      </td>
                      <td><span className="pill mono">{pin || '—'}</span></td>
                      <td><span className="pill">{v.stampType || 'ID'}</span></td>
                      <td className="mono">{v.productionLotNo || '—'}</td>
                      <td><StatusBadge value={v.flagMap} /></td>
                      <td>{fmtDateTime(v.createDTimeUTC)}</td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
          <Pager page={pageIds} pageSize={pageSizeIds} total={filteredIds.length} onPage={setPageIds} onPageSize={sz => { setPageSizeIds(sz); setPageIds(1) }} />
        </div>
      )}

      {/* TAB 3: Secrets */}
      {tab === 'secrets' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Danh sách Tem bí mật — Secrets ({fmtNum(filteredSecrets.length)} / {fmtNum(secrets.length)})</h2>
              <div className="muted">Mã SerialNo &amp; SecretNo bảo mật chống sao chép; bấm vào hình QR để phóng to 360×360px</div>
            </div>
          </div>
          <div className="filter-bar">
            <div className="f-item" style={{ flex: 2, minWidth: 220 }}>
              <label>Tìm SerialNo / SecretNo</label>
              <input value={searchSec} onChange={e => { setSearchSec(e.target.value); setPageSec(1) }} placeholder="Nhập SerialNo hoặc SecretNo..." />
            </div>
            <button type="button" className="btn gray sm" onClick={() => { setSearchSec(''); setPageSec(1) }}>Xóa lọc</button>
          </div>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th className="center" style={{ width: 64 }}>QR</th>
                  <th>SerialNo</th>
                  <th>SecretNo</th>
                  <th>Đợt sinh</th>
                  <th>Đã sử dụng</th>
                </tr>
              </thead>
              <tbody>
                {filteredSecrets.length === 0 && (
                  <tr><td colSpan={5} className="center muted" style={{ padding: 22 }}>Không có tem bí mật thuộc đợt này.</td></tr>
                )}
                {filteredSecrets.slice((pageSec - 1) * pageSizeSec, pageSec * pageSizeSec).map(s => {
                  const qrVal = s.serialNo || s.secretNo || ''
                  const openZoom = () => setZoomQr({
                    qrCode: qrVal,
                    label: s.serialNo || qrVal,
                    codeKind: 'SerialNo',
                    pin: s.secretNo || '',
                    product: g.productName || '',
                    batchCode: g.genTimesNo,
                    statusText: s.flagUsed === '1' ? 'Đã sử dụng' : 'Chưa sử dụng',
                    statusTone: s.flagUsed === '1' ? 'success' : 'secondary',
                  })
                  return (
                    <tr key={s.id}>
                      <td className="center">
                        <button type="button" className="qr-zoom-trigger" title={QR_ZOOM_TOOLTIP} aria-label={`Phóng to QR ${qrVal}`} onClick={openZoom}>
                          <img className="qr-thumb" src={api.stampQrSvgUrl(qrVal, 3)} alt={`QR ${qrVal}`} loading="lazy" />
                        </button>
                      </td>
                      <td className="mono">
                        <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={openZoom}>
                          <b>{s.serialNo}</b>
                        </button>
                      </td>
                      <td className="mono">{s.secretNo}</td>
                      <td className="mono">{s.genTimesNo || g.genTimesNo}</td>
                      <td><StatusBadge value={s.flagUsed} /></td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
          <Pager page={pageSec} pageSize={pageSizeSec} total={filteredSecrets.length} onPage={setPageSec} onPageSize={sz => { setPageSizeSec(sz); setPageSec(1) }} />
        </div>
      )}

      {/* TAB 4: Boxes (3-Level Packaging) */}
      {tab === 'boxes' && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">Thùng / Hộp đóng gói 3 cấp ({fmtNum(filteredBoxes.length)} / {fmtNum(boxes.length)})</h2>
              <div className="muted">Quản lý mã BoxNo &amp; QR_BoxNo cấp hộp/thùng carton; bấm bất kỳ QR nào để phóng to 360×360px</div>
            </div>
          </div>
          <div className="filter-bar">
            <div className="f-item" style={{ flex: 2, minWidth: 220 }}>
              <label>Tìm BoxNo / QR_BoxNo</label>
              <input value={searchBox} onChange={e => { setSearchBox(e.target.value); setPageBox(1) }} placeholder="Nhập mã hộp / mã QR thùng..." />
            </div>
            <button type="button" className="btn gray sm" onClick={() => { setSearchBox(''); setPageBox(1) }}>Xóa lọc</button>
          </div>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th className="center" style={{ width: 64 }}>QR</th>
                  <th>BoxNo</th>
                  <th>QR_BoxNo</th>
                  <th>Đã ghép (FlagMap)</th>
                  <th>Đã sử dụng</th>
                </tr>
              </thead>
              <tbody>
                {filteredBoxes.length === 0 && (
                  <tr><td colSpan={5} className="center muted" style={{ padding: 22 }}>Không có thùng/hộp thuộc đợt này.</td></tr>
                )}
                {filteredBoxes.slice((pageBox - 1) * pageSizeBox, pageBox * pageSizeBox).map(bx => {
                  const qrVal = bx.qR_BoxNo || bx.qr_BoxNo || bx.boxNo || ''
                  const openZoom = () => setZoomQr({
                    qrCode: qrVal,
                    label: bx.boxNo,
                    codeKind: 'BoxNo',
                    codeForVerify: bx.boxNo,
                    pin: bx.secretNo || '',
                    product: g.productName || '',
                    batchCode: bx.genTimesNo || bx.genTimesBoxNo || g.genTimesNo,
                    statusText: bx.flagUsed === '1' ? 'Đã sử dụng' : 'Sẵn sàng',
                    statusTone: bx.flagUsed === '1' ? 'success' : 'secondary',
                  })
                  return (
                    <tr key={bx.id}>
                      <td className="center">
                        <button type="button" className="qr-zoom-trigger" title={QR_ZOOM_TOOLTIP} aria-label={`Phóng to QR hộp ${bx.boxNo}`} onClick={openZoom}>
                          <img className="qr-thumb" src={api.stampQrSvgUrl(qrVal, 3)} alt={`QR ${bx.boxNo}`} loading="lazy" />
                        </button>
                      </td>
                      <td className="mono"><b>{bx.boxNo}</b></td>
                      <td className="mono">
                        <button type="button" className="qr-box-link-btn mono" title={QR_ZOOM_TOOLTIP} onClick={openZoom}>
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
          <Pager page={pageBox} pageSize={pageSizeBox} total={filteredBoxes.length} onPage={setPageBox} onPageSize={sz => { setPageSizeBox(sz); setPageBox(1) }} />
        </div>
      )}

      <QrZoomModal item={zoomQr} onClose={() => setZoomQr(null)} />
    </div>
  )
}
