import React, { useEffect, useState } from 'react'
import { useLocation } from 'react-router-dom'
import { api, fmtDate } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, PromoNotice } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const GEO_PRESETS = [
  { label: 'Hà Nội (Miền Bắc)', area: 'MB', lat: 21.0285, lng: 105.8542 },
  { label: 'Đà Nẵng (Miền Trung)', area: 'MT', lat: 16.0544, lng: 108.2022 },
  { label: 'TP.HCM (Miền Nam)', area: 'MN', lat: 10.8231, lng: 106.6297 },
]

export default function PublicVerifyPortalPage({ onGoAdmin }) {
  const loc = useLocation()
  const [samples, setSamples] = useState([])
  const [qrId, setQrId] = useState('')
  const [pin, setPin] = useState('')
  const [area, setArea] = useState('MB')
  const [lat, setLat] = useState(21.0285)
  const [lng, setLng] = useState(105.8542)
  const [res, setRes] = useState(null)
  const [busy, setBusy] = useState(false)
  const [msg, setMsg] = useState(null)

  const [phone, setPhone] = useState('')
  const [customerName, setCustomerName] = useState('')
  const [vinOrSerial, setVinOrSerial] = useState('')
  const [pdplConsent, setPdplConsent] = useState(true)
  const [cert, setCert] = useState(null)

  useEffect(() => {
    api.publicSampleStamps(4).then(r => setSamples(r.items || [])).catch(() => {})
    const sp = new URLSearchParams(loc.search)
    const c = sp.get('code') || sp.get('id')
    if (c) {
      setQrId(c)
      runVerify(c)
    }
  }, [loc.search])

  const runVerify = async (codeArg = qrId, pinArg = pin, latArg = lat, lngArg = lng, areaArg = area) => {
    const code = (codeArg || '').trim()
    if (!code) return setMsg({ ok: false, text: 'Vui lòng nhập hoặc chọn mã QR cần tra cứu.' })
    setBusy(true); setMsg(null); setCert(null)
    try {
      const r = await api.publicVerify({
        qrId: code,
        pin: pinArg.trim() || undefined,
        latitude: Number(latArg) || undefined,
        longitude: Number(lngArg) || undefined,
        detectedArea: areaArg || undefined,
        deviceFingerprint: navigator.userAgent?.slice(0, 80) || 'web-portal',
      })
      setRes(r)
    } catch (e) { setMsg({ ok: false, text: e.message }) }
    finally { setBusy(false) }
  }

  const detectBrowserGps = () => {
    if (!navigator.geolocation) return setMsg({ ok: false, text: 'Trình duyệt không hỗ trợ định vị GPS.' })
    navigator.geolocation.getCurrentPosition(
      pos => {
        setLat(Number(pos.coords.latitude.toFixed(5)))
        setLng(Number(pos.coords.longitude.toFixed(5)))
        setMsg({ ok: true, text: `Đã lấy tọa độ GPS: ${pos.coords.latitude.toFixed(4)}, ${pos.coords.longitude.toFixed(4)}` })
      },
      err => setMsg({ ok: false, text: 'Không đọc được GPS thiết bị: ' + err.message })
    )
  }

  const handleActivateWarranty = async (e) => {
    e.preventDefault()
    if (!res?.qrId) return
    setBusy(true); setMsg(null)
    try {
      const r = await api.publicActivateWarranty({
        qrId: res.qrId,
        pin: pin.trim() || undefined,
        phone: phone.trim(),
        customerName: customerName.trim() || undefined,
        vinOrSerial: vinOrSerial.trim() || undefined,
        latitude: Number(lat) || undefined,
        longitude: Number(lng) || undefined,
        detectedArea: area,
        pdplConsent,
      })
      setCert(r.certificate)
      setMsg({ ok: true, text: r.msg })
      runVerify(res.qrId)
    } catch (ex) { setMsg({ ok: false, text: ex.message }) }
    finally { setBusy(false) }
  }

  const handleSpin = async () => {
    if (!res?.qrId) return
    try {
      const r = await api.publicSpin(res.qrId)
      setMsg({ ok: true, text: `Chúc mừng! Kết quả vòng quay may mắn: ${r.prize}` })
      runVerify(res.qrId)
    } catch (ex) { setMsg({ ok: false, text: ex.message }) }
  }

  const riskColor = res?.riskScore >= 75 ? '#dc2626' : res?.riskScore >= 40 ? '#d97706' : '#059669'

  useVinaPageExport({
    title: 'Cổng Xác thực Tem QR & GPS',
    onExcel: () => api.exportScreenExcel({
      title: 'Kết quả Xác thực Tem QR & Bảo hành ĐT',
      subtitle: res ? `QR: ${res.qrId} · Risk: ${res.riskScore}/100` : `${samples.length} mã QR mẫu`,
      fileName: 'MiniStamp-XacThucQR',
      columns: [
        { key: 'qrId', label: 'Mã QR' },
        { key: 'product', label: 'Sản phẩm' },
        { key: 'result', label: 'Kết quả / Risk' },
        { key: 'area', label: 'Khu vực' },
      ],
      rows: res
        ? [{ qrId: res.qrId || qrId, product: res.product?.name || '—', result: `${res.title} (${res.riskScore}/100)`, area }]
        : samples.map(s => ({ qrId: s.qrId, product: s.product || '', result: s.statusText || 'Sẵn sàng', area })),
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Kết quả Xác thực Tem QR & Bảo hành ĐT',
      subtitle: res ? `QR: ${res.qrId} · Risk: ${res.riskScore}/100` : `${samples.length} mã QR mẫu`,
      fileName: 'MiniStamp-XacThucQR',
      columns: [
        { key: 'qrId', label: 'Mã QR' },
        { key: 'product', label: 'Sản phẩm' },
        { key: 'result', label: 'Kết quả / Risk' },
        { key: 'area', label: 'Khu vực' },
      ],
      rows: res
        ? [{ qrId: res.qrId || qrId, product: res.product?.name || '—', result: `${res.title} (${res.riskScore}/100)`, area }]
        : samples.map(s => ({ qrId: s.qrId, product: s.product || '', result: s.statusText || 'Sẵn sàng', area })),
    }),
  }, [res, samples, qrId, area])

  return (
    <div style={{ minHeight: '100vh', background: 'linear-gradient(160deg, #fff1f2 0%, #f6f8fb 48%, #ffffff 100%)', padding: '24px 16px' }}>
      <div style={{ maxWidth: 960, margin: '0 auto' }}>
        <div className="card" style={{ borderTop: '4px solid var(--brand)' }}>
          <div className="card-header">
            <div className="row">
              <div className="brand-mark"><Icon name="shield" size={18} /></div>
              <div>
                <h1 className="card-title" style={{ fontSize: 19 }}>Cổng Xác thực Tem QR Chống giả &amp; Bảo hành Điện tử</h1>
                <div className="muted">Tra cứu nguồn gốc sản phẩm, phát hiện quét lấn vùng GPS &amp; kích hoạt bảo hành chính hãng 24/7</div>
              </div>
            </div>
            {onGoAdmin && (
              <button type="button" className="btn ghost sm" onClick={onGoAdmin}>
                Đăng nhập Quản trị
              </button>
            )}
          </div>

          <Flash msg={msg} onClose={() => setMsg(null)} />

          {samples.length > 0 && (
            <div style={{ marginBottom: 14 }}>
              <div className="muted" style={{ fontSize: 12, marginBottom: 6 }}>Mã QR mẫu kiểm thử nhanh:</div>
              <div className="row" style={{ flexWrap: 'wrap', gap: 6 }}>
                {samples.map(s => (
                  <button
                    key={s.qrId}
                    type="button"
                    className="btn ghost xs mono"
                    onClick={() => { setQrId(s.qrId); setPin(s.pin || ''); runVerify(s.qrId, s.pin || '') }}
                  >
                    {s.qrId} ({s.product})
                  </button>
                ))}
              </div>
            </div>
          )}

          <div className="filter-bar">
            <div className="f-item" style={{ flex: 2 }}>
              <label>Mã QR trên tem chống giả *</label>
              <input
                value={qrId}
                onChange={e => setQrId(e.target.value)}
                onKeyDown={e => e.key === 'Enter' && runVerify()}
                placeholder="Nhập hoặc quét mã QR (VD: QR...)"
              />
            </div>
            <div className="f-item">
              <label>Mã PIN phủ cào (nếu có)</label>
              <input value={pin} onChange={e => setPin(e.target.value)} placeholder="6 ký tự PIN" />
            </div>
            <div className="f-item">
              <label>Khu vực quét GPS</label>
              <select
                value={area}
                onChange={e => {
                  const p = GEO_PRESETS.find(g => g.area === e.target.value)
                  setArea(e.target.value)
                  if (p) { setLat(p.lat); setLng(p.lng) }
                }}
              >
                {GEO_PRESETS.map(p => <option key={p.area} value={p.area}>{p.label} ({p.area})</option>)}
              </select>
            </div>
            <button type="button" className="btn ghost sm" onClick={detectBrowserGps}>Lấy GPS thật</button>
            <button type="button" className="btn sm" disabled={busy} onClick={() => runVerify()}>
              {busy ? 'Đang kiểm tra...' : 'Xác thực QR'}
            </button>
          </div>

          <div className="muted mono" style={{ fontSize: 11.5, marginBottom: 14 }}>
            Tọa độ kiểm tra hiện tại: Lat {lat}, Lng {lng} · Khu vực {area}
          </div>

          {res && (
            <div className="card" style={{ borderLeft: `5px solid ${res.genuine ? (res.riskScore >= 40 ? '#d97706' : '#059669') : '#dc2626'}`, background: '#fcfcfd' }}>
              <div className="row" style={{ justifyContent: 'space-between', marginBottom: 8 }}>
                <h2 style={{ margin: 0, fontSize: 18, color: res.genuine ? 'var(--ok)' : 'var(--danger)' }}>{res.title}</h2>
                <span className="pill" style={{ borderColor: riskColor, color: riskColor, background: '#fff' }}>
                  Risk Score: {res.riskScore}/100 ({res.riskLevel})
                </span>
              </div>
              <p style={{ margin: '0 0 10px' }}>{res.message}</p>

              {res.warnings?.length > 0 && (
                <div className="flash err" style={{ flexDirection: 'column', alignItems: 'flex-start' }}>
                  <strong>Cảnh báo An ninh / Lấn vùng:</strong>
                  <ul style={{ margin: '4px 0 0', paddingLeft: 18 }}>
                    {res.warnings.map((w, i) => <li key={i}>{w}</li>)}
                  </ul>
                </div>
              )}

              {res.product && (
                <>
                  {(res.product.productImagePathList || res.product.productFilePathList || res.product.productIntro || res.product.description) && (
                    <div className="card" style={{ padding: 12, marginBottom: 12, background: '#fff', display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: 14, alignItems: 'center' }}>
                      {res.product.productImagePathList && (
                        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
                          {String(res.product.productImagePathList).split(/(?:\r?\n|;\s*(?=https?:|data:|\/)|(?<!base64),\s*(?=https?:|data:|\/))/i).map(u => u.trim()).filter(Boolean).slice(0, 3).map((src, idx) => (
                            <img key={idx} src={src} alt={res.product.name || 'Ảnh sản phẩm'} style={{ width: '100%', maxWidth: 260, maxHeight: 190, objectFit: 'cover', borderRadius: 10, border: '1px solid var(--border)' }} onError={e => { e.currentTarget.style.display = 'none' }} />
                          ))}
                        </div>
                      )}
                      <div>
                        <div style={{ fontWeight: 700, fontSize: 15, marginBottom: 4 }}>{res.product.name}</div>
                        {(res.product.productIntro || res.product.description) && (
                          <p className="muted" style={{ margin: '0 0 8px' }}>{res.product.productIntro || res.product.description}</p>
                        )}
                        {res.product.productFilePathList && String(res.product.productFilePathList).split(/(?:\r?\n|;\s*(?=https?:|data:|\/)|(?<!base64),\s*(?=https?:|data:|\/))/i).map(u => u.trim()).filter(Boolean).map((fUrl, idx) => (
                          /\.(mp4|webm|mov)(\?|$)/i.test(fUrl) || fUrl.startsWith('data:video/') ? (
                            <video key={idx} src={fUrl} controls preload="metadata" style={{ width: '100%', maxHeight: 200, borderRadius: 10, background: '#0f172a', marginTop: 6 }} />
                          ) : (
                            <a key={idx} href={fUrl} target="_blank" rel="noreferrer" className="btn ghost xs" style={{ marginRight: 6, marginTop: 6 }}>
                              Tài liệu / Catalog PDF ↗
                            </a>
                          )
                        ))}
                      </div>
                    </div>
                  )}
                  <div className="dl">
                    <div className="dl-item"><span className="k">Sản phẩm</span><span className="v">{res.product.name}</span></div>
                    <div className="dl-item"><span className="k">Nhà sản xuất</span><span className="v">{res.product.manufacturer || '—'}</span></div>
                    <div className="dl-item"><span className="k">Lô tem / SX</span><span className="v mono">{res.batch?.code} · {res.batch?.lotNo}</span></div>
                    <div className="dl-item"><span className="k">Vòng đời lô</span><span className="v">{res.batch?.lifecycleStatus} ({res.batch?.assignedAreaCode || 'Toàn quốc'})</span></div>
                    <div className="dl-item"><span className="k">Lượt quét tích lũy</span><span className="v tnum">{res.stamp?.scanCount} lần</span></div>
                    <div className="dl-item"><span className="k">Thời hạn BH</span><span className="v">{res.stamp?.warrantyEnd ? fmtDate(res.stamp.warrantyEnd) : `${res.product.warrantyMonths} tháng từ ngày KH`}</span></div>
                  </div>
                </>
              )}

              <PromoNotice res={res} onClaim={handleSpin} />

              {res.found && res.genuine && (
                <div style={{ marginTop: 14, borderTop: '1px solid var(--border)', paddingTop: 14 }}>
                  {!res.stamp?.activated ? (
                    <form onSubmit={handleActivateWarranty}>
                      <h3 style={{ margin: '0 0 10px', fontSize: 15 }}>Kích hoạt Bảo hành Điện tử Chính hãng</h3>
                      <div className="form-grid">
                        <div>
                          <label>Số điện thoại khách hàng *</label>
                          <input required value={phone} onChange={e => setPhone(e.target.value)} placeholder="0912345678" />
                        </div>
                        <div>
                          <label>Họ tên khách hàng</label>
                          <input value={customerName} onChange={e => setCustomerName(e.target.value)} placeholder="Nguyễn Văn An" />
                        </div>
                        <div>
                          <label>Số khung / Serial thiết bị (tùy chọn)</label>
                          <input value={vinOrSerial} onChange={e => setVinOrSerial(e.target.value)} placeholder="SN-2026-..." />
                        </div>
                      </div>
                      <label style={{ display: 'flex', alignItems: 'center', gap: 8, marginBottom: 12 }}>
                        <input type="checkbox" checked={pdplConsent} onChange={e => setPdplConsent(e.target.checked)} />
                        <span>Tôi đồng ý cung cấp thông tin để kích hoạt bảo hành điện tử theo Nghị định 13/2023/NĐ-CP.</span>
                      </label>
                      <div className="row">
                        <button type="submit" className="btn success sm" disabled={busy}>Kích hoạt Bảo hành Ngay</button>
                        {!res.stamp?.hasSpun && (
                          <button type="button" className="btn warning sm" onClick={handleSpin}>Quay thưởng may mắn</button>
                        )}
                      </div>
                    </form>
                  ) : (
                    <div className="row" style={{ flexWrap: 'wrap' }}>
                      <span className="badge success">Tem đã kích hoạt bảo hành đến {fmtDate(res.stamp.warrantyEnd)}</span>
                      {!res.stamp?.hasSpun && (
                        <button type="button" className="btn warning sm" onClick={handleSpin}>Quay thưởng may mắn</button>
                      )}
                      {res.stamp?.prize && <span className="pill">Giải thưởng đã nhận: {res.stamp.prize}</span>}
                    </div>
                  )}
                </div>
              )}
            </div>
          )}

          {cert && (
            <div className="card" style={{ border: '2px solid var(--ok)', background: '#ecfdf5', marginTop: 12 }}>
              <h3 style={{ margin: '0 0 8px', color: '#065f46' }}>CHỨNG NHẬN BẢO HÀNH ĐIỆN TỬ CHÍNH HÃNG</h3>
              <div className="dl">
                <div className="dl-item"><span className="k">Mã QR</span><span className="v mono">{cert.qrId}</span></div>
                <div className="dl-item"><span className="k">Sản phẩm</span><span className="v">{cert.productName}</span></div>
                <div className="dl-item"><span className="k">Khách hàng / SĐT</span><span className="v">{cert.customerName} · {cert.phone}</span></div>
                <div className="dl-item"><span className="k">Serial / VIN</span><span className="v mono">{cert.vinOrSerial || '—'}</span></div>
                <div className="dl-item"><span className="k">Hiệu lực đến</span><span className="v">{fmtDate(cert.warrantyEnd)} ({cert.warrantyMonths} tháng)</span></div>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  )
}
