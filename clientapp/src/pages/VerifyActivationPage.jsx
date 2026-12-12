import React, { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, exportRowsCsv, fmtDate, fmtDateTime } from '../api'
import { Flash, Modal, Pager, PromoNotice, PickerField, StatusBadge, getPropCI } from '../components/UiKit'
import PublicVerifyPortalPage from './PublicVerifyPortalPage'
import { useVinaPageExport } from '../vinacore-ui'

export default function VerifyActivationPage() {
  const [tab, setTab] = useState('qr')
  const [msg, setMsg] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  return (
    <div className="card" data-no-row-detail="true">
      <div className="card-header">
        <div>
          <h2 className="card-title">Kích hoạt Bảo hành · Tra cứu QR · Kiểm tra Lấn vùng</h2>
          <div className="muted">Quét mã QR xác thực chính hãng, kích hoạt bảo hành điện tử, vòng quay may mắn &amp; kiểm tra địa bàn phân phối GPS · Bấm dòng bất kỳ để mở hồ sơ truy vết toàn màn hình</div>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'qr' ? 'active' : ''}`} onClick={() => setTab('qr')}>1. Tra cứu QR &amp; Kích hoạt BH</button>
        <button type="button" className={`tab-btn ${tab === 'verified' ? 'active' : ''}`} onClick={() => setTab('verified')}>2. Tem Xác thực Kho</button>
        <button type="button" className={`tab-btn ${tab === 'gps' ? 'active' : ''}`} onClick={() => setTab('gps')}>3. Lịch sử Quét GPS &amp; Cảnh báo</button>
        <button type="button" className={`tab-btn ${tab === 'portal' ? 'active' : ''}`} onClick={() => setTab('portal')}>4. Cổng Quét GPS &amp; Impossible Travel</button>
      </div>
      {tab === 'qr' && <QrVerifyTab flash={flash} />}
      {tab === 'verified' && <VerifiedIdsTab flash={flash} />}
      {tab === 'gps' && <GpsHistoryTab flash={flash} />}
      {tab === 'portal' && <PublicVerifyPortalPage />}
    </div>
  )
}

function QrVerifyTab({ flash }) {
  const nav = useNavigate()
  const [code, setCode] = useState('')
  const [res, setRes] = useState(null)
  const [phone, setPhone] = useState('0912345678')

  useVinaPageExport({
    title: 'Tra cứu QR & Kích hoạt Bảo hành',
    onExcel: () => api.exportScreenExcel({
      title: 'Tra cứu Xác thực QR & Bảo hành ĐT',
      subtitle: res ? `QR: ${res.stamp?.qrId || code}` : 'Tra cứu nhanh',
      fileName: 'MiniStamp-TraCuuQR',
      columns: [
        { key: 'qrId', label: 'Mã QR' },
        { key: 'title', label: 'Kết quả' },
        { key: 'message', label: 'Thông điệp' },
        { key: 'product', label: 'Sản phẩm' },
      ],
      rows: res ? [{ qrId: code, title: res.title, message: res.message, product: res.product?.name || '' }] : [],
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Tra cứu Xác thực QR & Bảo hành ĐT',
      subtitle: res ? `QR: ${res.stamp?.qrId || code}` : 'Tra cứu nhanh',
      fileName: 'MiniStamp-TraCuuQR',
      columns: [
        { key: 'qrId', label: 'Mã QR' },
        { key: 'title', label: 'Kết quả' },
        { key: 'message', label: 'Thông điệp' },
      ],
      rows: res ? [{ qrId: code, title: res.title, message: res.message }] : [],
    }),
  }, [res, code])

  const doVerify = async (qr = code) => {
    const c = (qr || '').trim()
    if (!c) return flash(false, 'Vui lòng nhập hoặc chọn mã QR.')
    try {
      const r = await api.verify(c)
      setRes(r)
    } catch (e) { flash(false, e.message) }
  }

  const doActivate = async () => {
    try {
      const r = await api.activateStamp(code.trim(), phone.trim())
      flash(true, r.msg || 'Đã kích hoạt bảo hành thành công!')
      doVerify(code)
    } catch (e) { flash(false, e.message) }
  }

  const doSpin = async () => {
    try {
      const r = await api.spinStamp(code.trim())
      flash(true, `Kết quả vòng quay: ${r.prize}`)
      doVerify(code)
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item" style={{ minWidth: 280, flex: 1 }}>
          <PickerField
            label="Mã QR trên tem (nhập hoặc bấm Chọn từ kho tem)"
            type="stamp"
            value={code}
            onChange={setCode}
            onPickRow={r => { const q = getPropCI(r, 'qrId') || ''; setCode(q); doVerify(q) }}
            placeholder="VD: A1B2C3D4E5F6"
          />
        </div>
        <button type="button" className="btn sm" onClick={() => doVerify(code)}>Kiểm tra QR</button>
        {code.trim() && (
          <button
            type="button"
            className="btn ghost sm"
            onClick={() => nav(`/verify-activation/${encodeURIComponent(code.trim())}?type=qr`)}
          >
            Hồ sơ truy vết đầy đủ →
          </button>
        )}
      </div>

      {res && (
        <div className="card" style={{ borderLeft: `5px solid ${res.genuine ? 'var(--success)' : 'var(--danger)'}` }}>
          <div className="row" style={{ justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', marginBottom: 6 }}>
            <h3 style={{ margin: 0, color: res.genuine ? 'var(--success)' : 'var(--danger)' }}>{res.title}</h3>
            {code.trim() && (
              <button
                type="button"
                className="btn ghost xs"
                onClick={() => nav(`/verify-activation/${encodeURIComponent(code.trim())}?type=qr`)}
              >
                Chi tiết truy vết &amp; Anti-Fraud →
              </button>
            )}
          </div>
          <p style={{ margin: '0 0 10px' }}>{res.message}</p>
          {res.warnings?.length > 0 && (
            <ul style={{ margin: '0 0 10px', paddingLeft: 18 }}>
              {res.warnings.map((w, i) => <li key={i} className="muted">{w}</li>)}
            </ul>
          )}
          {res.product && (
            <div className="dl">
              <div className="dl-item"><span className="k">Sản phẩm</span><span className="v">{res.product.name}</span></div>
              <div className="dl-item"><span className="k">Nhà sản xuất</span><span className="v">{res.product.manufacturer || '—'}</span></div>
              {res.batch && <div className="dl-item"><span className="k">Lô SX / NSX</span><span className="v">{res.batch.lotNo} · {fmtDate(res.batch.mfgDate)}</span></div>}
              <div className="dl-item"><span className="k">Số lần quét</span><span className="v">{res.stamp?.scanCount}</span></div>
              {res.stamp?.warrantyEnd && <div className="dl-item"><span className="k">Bảo hành đến</span><span className="v">{fmtDate(res.stamp.warrantyEnd)}</span></div>}
            </div>
          )}
          <PromoNotice res={res} onClaim={doSpin} />
          {res.found && res.genuine && (
            <div className="row" style={{ flexWrap: 'wrap', marginTop: 10 }}>
              {!res.stamp?.activated && (
                <>
                  <input style={{ width: 220 }} placeholder="SĐT kích hoạt bảo hành" value={phone} onChange={e => setPhone(e.target.value)} />
                  <button type="button" className="btn success sm" onClick={doActivate}>Kích hoạt bảo hành</button>
                </>
              )}
              {!res.stamp?.hasSpun && (
                <button type="button" className="btn warning sm" onClick={doSpin}>Quay thưởng may mắn</button>
              )}
              {res.stamp?.prize && <span className="pill">Đã trúng: {res.stamp.prize}</span>}
            </div>
          )}
        </div>
      )}
    </div>
  )
}

function VerifiedIdsTab({ flash }) {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [filter, setFilter] = useState({ idNo: '', productCode: '' })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [showCreate, setShowCreate] = useState(false)
  const [actModal, setActModal] = useState(null)
  const [areaAlerts, setAreaAlerts] = useState(null)

  const load = async (f = filter) => {
    try {
      const r = await api.verifiedIds(f)
      setRows(r.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Tem Xác thực Kho',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Tem Xác thực Kho & Địa bàn Phân phối',
      subtitle: `${rows.length} tem`,
      fileName: 'MiniStamp-TemXacThucKho',
      columns: [
        { key: 'idNo', label: 'IDNo' },
        { key: 'productCode', label: 'Sản phẩm' },
        { key: 'customerCode', label: 'Đại lý / KH' },
        { key: 'invCode', label: 'Kho' },
        { key: 'warrantyNo', label: 'Số BH' },
        { key: 'areaName', label: 'Vùng quét' },
      ],
      rows,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Tem Xác thực Kho & Địa bàn Phân phối',
      subtitle: `${rows.length} tem`,
      fileName: 'MiniStamp-TemXacThucKho',
      columns: [
        { key: 'idNo', label: 'IDNo' },
        { key: 'productCode', label: 'Sản phẩm' },
        { key: 'customerCode', label: 'Đại lý / KH' },
        { key: 'warrantyNo', label: 'Số BH' },
      ],
      rows,
    }),
  }, [rows])

  const checkArea = async () => {
    try {
      const list = await api.verifiedIdCheckArea(filter)
      setAreaAlerts(list)
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item"><label>Mã xác thực tem</label><input value={filter.idNo} onChange={e => setFilter({ ...filter, idNo: e.target.value })} placeholder="ID..." /></div>
        <div className="f-item" style={{ minWidth: 190 }}>
          <PickerField label="Sản phẩm" type="product" value={filter.productCode} onChange={v => setFilter({ ...filter, productCode: v })} />
        </div>
        <button type="button" className="btn sm" onClick={() => load(filter)}>Tìm kiếm</button>
        <button type="button" className="btn ghost sm" onClick={checkArea}>Kiểm tra lấn vùng</button>
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('TemXacThucKho.csv', rows)}>Xuất CSV</button>
        <div className="sp" />
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Thêm tem xác thực</button>
      </div>

      {areaAlerts && (
        <div className="card" style={{ background: '#f8fafc', marginBottom: 12 }}>
          <div className="card-header">
            <h3 className="card-title">Kết quả Kiểm tra Lấn vùng ({areaAlerts.length} tem)</h3>
            <button type="button" className="btn gray xs" onClick={() => setAreaAlerts(null)}>Đóng</button>
          </div>
          <div className="table-wrap">
            <table data-no-row-detail="true">
              <thead><tr><th>IDNo</th><th>Sản phẩm</th><th>Đại lý</th><th>Vùng xuất</th><th>Vùng quét</th><th>Cảnh báo</th><th>Thao tác</th></tr></thead>
              <tbody>
                {areaAlerts.map((a, i) => {
                  const targetUrl = `/verify-activation/${encodeURIComponent(a.idNo)}?type=qr`
                  return (
                    <tr key={i} className="clickable" data-no-row-detail="true" onClick={() => nav(targetUrl)}>
                      <td className="mono">
                        <Link to={targetUrl} onClick={e => e.stopPropagation()} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                          {a.idNo}
                        </Link>
                      </td>
                      <td>{a.productName || a.productCode}</td>
                      <td>{a.customerName || a.customerCode || '—'}</td>
                      <td>{a.mma_AreaName || '—'}</td>
                      <td>{a.areaName || '—'}</td>
                      <td><span className={`badge ${a.isOutOfArea ? 'danger' : 'success'}`}>{a.isOutOfArea ? 'LẤN VÙNG' : 'Đúng vùng'}</span></td>
                      <td><button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); nav(targetUrl) }}>Chi tiết</button></td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        </div>
      )}

      <div className="table-wrap">
        <table data-no-row-detail="true">
          <thead><tr><th>IDNo</th><th>Sản phẩm</th><th>Đại lý / KH</th><th>Kho</th><th>Số BH</th><th>SĐT kích hoạt</th><th>Vùng quét</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 18 }}>Chưa có tem xác thực kho.</td></tr>}
            {rows.slice((page - 1) * pageSize, page * pageSize).map(v => {
              const targetUrl = `/verify-activation/${v.id}?type=verified`
              return (
                <tr key={v.id} className="clickable" data-no-row-detail="true" onClick={() => nav(targetUrl)}>
                  <td className="mono">
                    <Link to={targetUrl} onClick={e => e.stopPropagation()} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                      {v.idNo}
                    </Link>
                  </td>
                  <td>{v.mp_ProductName || v.productCode}</td>
                  <td>{v.mc_CustomerName || v.customerName || v.customerCode || '—'}</td>
                  <td className="mono">{v.invCode || '—'}</td>
                  <td className="mono">{v.warrantyNo || '—'}</td>
                  <td>{v.phoneNoUser || '—'}</td>
                  <td>{v.areaName || v.mma_AreaName || '—'}</td>
                  <td>
                    <span className={`badge ${v.flagNG === '1' ? 'danger' : v.warrantyDateStart ? 'success' : 'primary'}`}>
                      {v.flagNG === '1' ? 'Đã chặn (NG)' : v.warrantyDateStart ? 'Đã KH BH' : 'Hợp lệ'}
                    </span>
                  </td>
                  <td>
                    <div className="row" onClick={e => e.stopPropagation()}>
                      <button type="button" className="btn ghost xs" onClick={() => nav(targetUrl)}>Chi tiết</button>
                      {!v.warrantyDateStart && (
                        <button type="button" className="btn success xs" onClick={() => setActModal(v)}>Kích hoạt BH</button>
                      )}
                      <button type="button" className="btn danger xs" onClick={async () => {
                        try { await api.verifiedIdDelete(v.id); flash(true, 'Đã xóa tem xác thực.'); load(filter) }
                        catch (e) { flash(false, e.message) }
                      }}>Xóa</button>
                    </div>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />

      {showCreate && <VerifiedIdCreateModal onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); flash(true, 'Đã thêm tem xác thực kho!'); load(filter) }} />}
      {actModal && <ActivateWarrantyModal item={actModal} onClose={() => setActModal(null)} onSaved={() => { setActModal(null); flash(true, `Đã kích hoạt bảo hành cho ${actModal.idNo}!`); load(filter) }} />}
    </div>
  )
}

function VerifiedIdCreateModal({ onClose, onSaved }) {
  const [f, setF] = useState({
    idNo: `VID-${Date.now().toString().slice(-6)}`,
    productCode: '', mp_ProductName: '', invCode: 'KHO.TONG',
    customerCode: '', customerName: '', mma_AreaCode: 'MB', mma_AreaName: 'Miền Bắc',
    productionLotNo: '', flagMap: '1'
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      await api.verifiedIdCreate(f)
      onSaved()
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Thêm Tem Xác thực Kho" size="wide" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="vid-create-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu tem'}</button>
      </>
    }>
      <form id="vid-create-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Mã định danh tem *</label><input required value={f.idNo} onChange={e => setF(p => ({ ...p, idNo: e.target.value }))} /></div>
          <PickerField
            label="Sản phẩm" type="product" required value={f.productCode}
            onChange={v => setF(p => ({ ...p, productCode: v }))}
            onPickRow={r => setF(p => ({ ...p, productCode: getPropCI(r, 'productCode') || '', mp_ProductName: getPropCI(r, 'productName') || getPropCI(r, 'name') || '' }))}
          />
          <PickerField label="Kho hàng" type="inventory" value={f.invCode} onChange={v => setF(p => ({ ...p, invCode: v }))} />
          <PickerField
            label="Đại lý / Khách hàng" type="customer" value={f.customerCode}
            onChange={v => setF(p => ({ ...p, customerCode: v }))}
            onPickRow={r => setF(p => ({ ...p, customerCode: getPropCI(r, 'customerCode') || '', customerName: getPropCI(r, 'customerName') || '' }))}
          />
          <PickerField
            label="Khu vực xuất" type="area" value={f.mma_AreaCode}
            onChange={v => setF(p => ({ ...p, mma_AreaCode: v }))}
            onPickRow={r => setF(p => ({ ...p, mma_AreaCode: getPropCI(r, 'areaCode') || '', mma_AreaName: getPropCI(r, 'areaName') || '' }))}
          />
          <div><label>Số lô SX</label><input value={f.productionLotNo} onChange={e => setF(p => ({ ...p, productionLotNo: e.target.value }))} /></div>
        </div>
      </form>
    </Modal>
  )
}

function ActivateWarrantyModal({ item, onClose, onSaved }) {
  const [f, setF] = useState({ phoneNoUser: '0912345678', dealerNameUser: item.customerName || 'Đại lý Minh Phát', areaName: item.mma_AreaName || 'Miền Bắc' })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      await api.verifiedIdActivate(item.id, f)
      onSaved()
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title={`Kích hoạt bảo hành tem ${item.idNo}`} onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="act-w-form" className="btn success" disabled={saving}>{saving ? 'Đang kích hoạt...' : 'Xác nhận Kích hoạt'}</button>
      </>
    }>
      <form id="act-w-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>SĐT người mua *</label><input required value={f.phoneNoUser} onChange={e => setF(p => ({ ...p, phoneNoUser: e.target.value }))} /></div>
          <div><label>Đại lý kích hoạt</label><input value={f.dealerNameUser} onChange={e => setF(p => ({ ...p, dealerNameUser: e.target.value }))} /></div>
          <div><label>Khu vực quét</label><input value={f.areaName} onChange={e => setF(p => ({ ...p, areaName: e.target.value }))} /></div>
        </div>
      </form>
    </Modal>
  )
}

function GpsHistoryTab({ flash }) {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [productId, setProductId] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)

  const load = async () => {
    try {
      const r = await api.gpsSearches({ productId })
      setRows(r.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Lịch sử Quét GPS & Cảnh báo',
    onExcel: () => api.exportScreenExcel({
      title: 'Nhật ký Quét QR Định vị GPS',
      subtitle: `${rows.length} lượt quét`,
      fileName: 'MiniStamp-NhatKyGPS',
      columns: [
        { key: 'productId', label: 'ProductId / QR' },
        { key: 'address', label: 'Địa điểm GPS' },
        { key: 'provinceName', label: 'Tỉnh/TP' },
        { key: 'latitude', label: 'Vĩ độ' },
        { key: 'longitude', label: 'Kinh độ' },
      ],
      rows: rows.map(g => ({ ...g, address: g.address || g.location || '' })),
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Nhật ký Quét QR Định vị GPS',
      subtitle: `${rows.length} lượt quét`,
      fileName: 'MiniStamp-NhatKyGPS',
      columns: [
        { key: 'productId', label: 'ProductId / QR' },
        { key: 'address', label: 'Địa điểm GPS' },
        { key: 'provinceName', label: 'Tỉnh/TP' },
      ],
      rows: rows.map(g => ({ ...g, address: g.address || g.location || '' })),
    }),
  }, [rows])

  return (
    <div>
      <div className="toolbar">
        <input style={{ minWidth: 240 }} placeholder="Lọc theo ProductId / Mã tem..." value={productId} onChange={e => setProductId(e.target.value)} onKeyDown={e => e.key === 'Enter' && load()} />
        <button type="button" className="btn sm" onClick={load}>Tìm kiếm</button>
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('LichSuQuetGPS.csv', rows)}>Xuất CSV</button>
      </div>
      <div className="table-wrap">
        <table data-no-row-detail="true">
          <thead><tr><th>ProductId / QR</th><th>Vị trí IP / Địa điểm</th><th>Địa chỉ IP</th><th>Tọa độ GPS (Lat / Long)</th><th>Thời gian quét</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={6} className="center muted" style={{ padding: 18 }}>Chưa có lịch sử quét GPS.</td></tr>}
            {rows.slice((page - 1) * pageSize, page * pageSize).map(g => {
              const targetUrl = `/verify-activation/${g.id}?type=gps`
              return (
                <tr key={g.id} className="clickable" data-no-row-detail="true" onClick={() => nav(targetUrl)}>
                  <td className="mono">
                    <Link to={targetUrl} onClick={e => e.stopPropagation()} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                      {g.productId}
                    </Link>
                  </td>
                  <td>{g.ipLocation || g.address || g.location || '—'}</td>
                  <td className="mono">{g.ipAdress || g.provinceName || '—'}</td>
                  <td className="mono">{g.locationX ?? g.latitude ?? '—'}, {g.locationY ?? g.longitude ?? '—'}</td>
                  <td>{fmtDateTime(g.searchDTimeUTC || g.createDTimeUTC)}</td>
                  <td>
                    <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); nav(targetUrl) }}>
                      Chi tiết
                    </button>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
    </div>
  )
}
