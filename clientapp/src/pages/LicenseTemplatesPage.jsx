/**
 * LicenseTemplatesPage.jsx — Trung tâm Bản quyền, Mẫu Hóa đơn, Email Thông báo & Phân quyền Kho.
 * Tích hợp đầy đủ:
 * 1. Cửa hàng Gói bản quyền & Nâng cấp hạn mức (ShowPopupLicense)
 * 2. Thư viện 6 Mẫu hóa đơn chuẩn (1VAT, NVAT, Mau1VAT, MauBasic, MauKHX20, MauNVAT) + Áp dụng mẫu
 * 3. Trung tâm Mẫu Email & Nhật ký Gửi (SendMail, SendMailActive, SendMailIsDelete, SendMailRegister)
 * 4. Phân quyền Người dùng theo Kho & Tra cứu Địa bàn (GetUserMapInventory + Province/District)
 */
import React, { useEffect, useState } from 'react'
import { api, fmtDateTime, fmtMoney, fmtNum } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Modal, PickerField, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

/**
 * Trang quản trị Gói bản quyền, Mẫu hóa đơn, Email thông báo và Phân quyền Kho.
 */
export default function LicenseTemplatesPage() {
  const [tab, setTab] = useState('license')
  const [msg, setMsg] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 5000) }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <Icon name="key" size={18} />
            Bản quyền Dịch vụ · Mẫu Hóa đơn · Email &amp; Phân quyền Kho
          </h2>
          <div className="muted">Quản trị gói thuê bao bản quyền tem/hóa đơn, thư viện mẫu hóa đơn điện tử, mẫu thông báo email và phân quyền thủ kho</div>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'license' ? 'active' : ''}`} onClick={() => setTab('license')}>1. Gói Bản quyền &amp; Gia hạn</button>
        <button type="button" className={`tab-btn ${tab === 'invoices' ? 'active' : ''}`} onClick={() => setTab('invoices')}>2. Thư viện Mẫu Hóa đơn (6 mẫu)</button>
        <button type="button" className={`tab-btn ${tab === 'emails' ? 'active' : ''}`} onClick={() => setTab('emails')}>3. Mẫu Email &amp; Nhật ký gửi</button>
        <button type="button" className={`tab-btn ${tab === 'usermap' ? 'active' : ''}`} onClick={() => setTab('usermap')}>4. Phân quyền Kho &amp; Địa bàn</button>
        <button type="button" className={`tab-btn ${tab === 'legaldoc' ? 'active' : ''}`} onClick={() => setTab('legaldoc')}>5. QĐ Sử dụng HĐĐT (.pdf/.docx)</button>
      </div>

      {tab === 'license' && <LicenseStoreTab flash={flash} />}
      {tab === 'invoices' && <InvoicePresetsTab flash={flash} />}
      {tab === 'emails' && <EmailCenterTab flash={flash} />}
      {tab === 'usermap' && <UserMapInventoryTab flash={flash} />}
      {tab === 'legaldoc' && <LegalDocQdHddtTab flash={flash} />}
    </div>
  )
}

function LicenseStoreTab({ flash }) {
  const [packages, setPackages] = useState([])
  const [cart, setCart] = useState({})
  const [mst, setMst] = useState('0106881234')
  const [discountCode, setDiscountCode] = useState('INBRAND10')
  const [paymentMethod, setPaymentMethod] = useState('VNPAY')
  const [calc, setCalc] = useState(null)
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    api.licensePackages().then(r => {
      setPackages(r.items)
      if (r.items[0]) setCart({ [r.items[0].packageId]: 1 })
    }).catch(e => flash(false, e.message))
  }, [])

  useVinaPageExport({
    title: 'Gói Bản quyền Dịch vụ',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Gói Bản quyền Dịch vụ MiniStamp',
      subtitle: `${packages.length} gói bản quyền`,
      fileName: 'MiniStamp-GoiBanQuyen',
      columns: [
        { key: 'packageId', label: 'Mã gói' },
        { key: 'name', label: 'Tên gói' },
        { key: 'subscription', label: 'Chu kỳ' },
        { key: 'price', label: 'Đơn giá' },
        { key: 'description', label: 'Mô tả' },
      ],
      rows: packages,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Gói Bản quyền Dịch vụ MiniStamp',
      subtitle: `${packages.length} gói bản quyền`,
      fileName: 'MiniStamp-GoiBanQuyen',
      columns: [
        { key: 'packageId', label: 'Mã gói' },
        { key: 'name', label: 'Tên gói' },
        { key: 'subscription', label: 'Chu kỳ' },
        { key: 'price', label: 'Đơn giá' },
      ],
      rows: packages,
    }),
  }, [packages])

  const items = Object.entries(cart).filter(([, q]) => Number(q) > 0).map(([packageId, qty]) => ({ packageId, qty: Number(qty) }))

  useEffect(() => {
    if (items.length === 0) { setCalc(null); return }
    api.licenseCalculate({ mst, discountCode, paymentMethod, items })
      .then(setCalc)
      .catch(() => {})
  }, [cart, discountCode])

  const purchase = async () => {
    if (items.length === 0) return flash(false, 'Vui lòng chọn ít nhất 1 gói bản quyền.')
    setBusy(true)
    try {
      const r = await api.licensePurchase({ mst, discountCode, paymentMethod, items })
      flash(true, `Đã kích hoạt gói ${r.order?.orderNo} cho MST ${mst} (+hạn mức ${fmtNum(r.newStampQuota)} tem)!`)
    } catch (e) { flash(false, e.message) }
    finally { setBusy(false) }
  }

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item" style={{ minWidth: 220 }}>
          <PickerField label="Doanh nghiệp / MST áp dụng" type="nnt" value={mst} onChange={setMst} />
        </div>
        <div className="f-item">
          <label>Mã ưu đãi (INBRAND10 / VIP20)</label>
          <input value={discountCode} onChange={e => setDiscountCode(e.target.value)} placeholder="INBRAND10" />
        </div>
        <div className="f-item">
          <label>Cổng thanh toán</label>
          <select value={paymentMethod} onChange={e => setPaymentMethod(e.target.value)}>
            <option value="VNPAY">VNPay QR</option>
            <option value="BANK">Chuyển khoản ngân hàng</option>
            <option value="CASH">Tiền mặt</option>
          </select>
        </div>
      </div>

      <div className="kpi-grid">
        {packages.map(p => {
          const qty = Number(cart[p.packageId] || 0)
          return (
            <div key={p.packageId} className="card" style={{ marginBottom: 0, borderColor: qty > 0 ? 'var(--brand)' : 'var(--border)' }}>
              <div className="row" style={{ justifyContent: 'space-between', marginBottom: 8 }}>
                <span className="pill">{p.packageId}</span>
                <span className="badge primary">{p.subscription}</span>
              </div>
              <h3 style={{ margin: '0 0 6px', fontSize: 15 }}>{p.name}</h3>
              <div style={{ fontSize: 20, fontWeight: 800, color: 'var(--brand)', marginBottom: 8 }}>{fmtMoney(p.price)}</div>
              <p className="muted" style={{ margin: '0 0 12px', minHeight: 38 }}>{p.description}</p>
              <div className="row" style={{ justifyContent: 'space-between' }}>
                <label style={{ margin: 0 }}>Số lượng gói:</label>
                <input type="number" min="0" max="50" style={{ width: 84 }} value={qty}
                  onChange={e => setCart(prev => ({ ...prev, [p.packageId]: Math.max(0, Number(e.target.value) || 0) }))} />
              </div>
            </div>
          )
        })}
      </div>

      {calc && (
        <div className="card" style={{ marginTop: 16, background: 'var(--brand-soft)', borderColor: 'var(--brand-border)' }}>
          <div className="row" style={{ justifyContent: 'space-between' }}>
            <div>
              <div>Tạm tính: <b>{fmtMoney(calc.totalAmount)}</b> · Giảm giá ({Math.round((calc.discountRate || 0) * 100)}%): <b>-{fmtMoney(calc.discountAmount)}</b></div>
              <div style={{ fontSize: 18, fontWeight: 800, color: 'var(--brand)', marginTop: 4 }}>Tổng thanh toán: {fmtMoney(calc.totalCost)}</div>
            </div>
            <button type="button" className="btn" disabled={busy} onClick={purchase}>
              {busy ? 'Đang kích hoạt...' : 'Thanh toán & Kích hoạt Gói bản quyền'}
            </button>
          </div>
        </div>
      )}
    </div>
  )
}

function InvoicePresetsTab({ flash }) {
  const [presets, setPresets] = useState([])
  const [mst, setMst] = useState('0106881234')
  const [preview, setPreview] = useState(null)

  useEffect(() => {
    api.invoiceTemplatePresets().then(r => setPresets(r.items)).catch(e => flash(false, e.message))
  }, [])

  const openPreview = async (code) => {
    try {
      setPreview(await api.invoiceTemplatePreview(code, mst))
    } catch (e) { flash(false, e.message) }
  }

  const applyPreset = async (code) => {
    try {
      const r = await api.invoiceTemplateApply(code, { mst })
      flash(true, `Đã áp dụng mẫu ${code} thành công (Mã mẫu: ${r.tInvoiceCode})!`)
      setPreview(null)
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: 'Thư viện Mẫu Hóa đơn (6 mẫu)',
    onExcel: () => api.exportScreenExcel({
      title: 'Thư viện Mẫu Hóa đơn Chuẩn TT78',
      subtitle: `${presets.length} mẫu`,
      fileName: 'MiniStamp-MauHoaDon',
      columns: [
        { key: 'presetCode', label: 'Mã mẫu' },
        { key: 'presetName', label: 'Tên mẫu' },
        { key: 'vatType', label: 'Loại thuế' },
        { key: 'formNo', label: 'Mẫu số' },
        { key: 'signPattern', label: 'Ký hiệu' },
      ],
      rows: presets,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Thư viện Mẫu Hóa đơn Chuẩn TT78',
      subtitle: `${presets.length} mẫu`,
      fileName: 'MiniStamp-MauHoaDon',
      columns: [
        { key: 'presetCode', label: 'Mã mẫu' },
        { key: 'presetName', label: 'Tên mẫu' },
        { key: 'vatType', label: 'Loại thuế' },
        { key: 'formNo', label: 'Mẫu số' },
      ],
      rows: presets,
    }),
  }, [presets])

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item" style={{ maxWidth: 320 }}>
          <PickerField label="Doanh nghiệp áp dụng mẫu (MST)" type="nnt" value={mst} onChange={setMst} />
        </div>
      </div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã mẫu</th><th>Tên mẫu hóa đơn</th><th>Loại thuế</th><th>Mẫu số</th><th>Ký hiệu</th><th>Mô tả bố cục</th><th>Thao tác</th></tr></thead>
          <tbody>
            {presets.map(p => (
              <tr key={p.presetCode}>
                <td className="mono"><b>{p.presetCode}</b></td>
                <td><b>{p.presetName}</b></td>
                <td><span className="pill">{p.vatType}</span></td>
                <td className="mono">{p.formNo}</td>
                <td className="mono">{p.signPattern}</td>
                <td className="muted">{p.layoutDescription}</td>
                <td>
                  <div className="row">
                    <button type="button" className="btn ghost xs" onClick={() => openPreview(p.presetCode)}>Xem trước</button>
                    <button type="button" className="btn xs" onClick={() => applyPreset(p.presetCode)}>Áp dụng</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {preview && (
        <Modal title={`Xem trước mẫu ${preview.presetCode} — ${preview.nntFullName}`} size="wide" onClose={() => setPreview(null)} footer={
          <>
            <button type="button" className="btn ghost sm" onClick={() => window.print()}><Icon name="printer" size={14} /> In mẫu</button>
            <button type="button" className="btn sm" onClick={() => applyPreset(preview.presetCode)}>Áp dụng cho MST {preview.mst}</button>
            <button type="button" className="btn gray sm" onClick={() => setPreview(null)}>Đóng</button>
          </>
        }>
          <div className="dl">
            <div className="dl-item"><span className="k">Đơn vị bán hàng</span><span className="v">{preview.nntFullName}</span></div>
            <div className="dl-item"><span className="k">Mã số thuế</span><span className="v mono">{preview.mst}</span></div>
            <div className="dl-item"><span className="k">Mẫu số / Ký hiệu</span><span className="v mono">{preview.formNo} · {preview.signPattern}</span></div>
          </div>
          <iframe
            title={`Xem trước mẫu ${preview.presetCode || ''}`}
            srcDoc={preview.renderedHtml || ''}
            sandbox=""
            style={{ width: '100%', minHeight: 360, border: '1px solid #e2e8f0', borderRadius: 10, background: '#fff', display: 'block' }}
          />
        </Modal>
      )}
    </div>
  )
}

function EmailCenterTab({ flash }) {
  const [defs, setDefs] = useState([])
  const [logs, setLogs] = useState([])
  const [form, setForm] = useState({ templateCode: 'SEND_MAIL_INVOICE', mst: '0106881234', recipientEmail: 'ketoan@minhphat.vn', recipientName: 'Công ty TNHH Phân phối Minh Phát', refNo: '0000158' })
  const [prev, setPrev] = useState(null)

  const load = async () => {
    try {
      const [d, l] = await Promise.all([api.emailTemplates(), api.emailLogs({})])
      setDefs(d.items); setLogs(l.items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Mẫu Email & Nhật ký gửi',
    onExcel: () => api.exportScreenExcel({
      title: 'Nhật ký Gửi Email Thông báo Hệ thống',
      subtitle: `${logs.length} email đã gửi`,
      fileName: 'MiniStamp-NhatKyEmail',
      columns: [
        { key: 'templateCode', label: 'Mã mẫu' },
        { key: 'recipientEmail', label: 'Email nhận' },
        { key: 'subject', label: 'Tiêu đề' },
        { key: 'refNo', label: 'Tham chiếu' },
        { key: 'status', label: 'Trạng thái' },
      ],
      rows: logs,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Nhật ký Gửi Email Thông báo Hệ thống',
      subtitle: `${logs.length} email đã gửi`,
      fileName: 'MiniStamp-NhatKyEmail',
      columns: [
        { key: 'templateCode', label: 'Mã mẫu' },
        { key: 'recipientEmail', label: 'Email nhận' },
        { key: 'subject', label: 'Tiêu đề' },
        { key: 'status', label: 'Trạng thái' },
      ],
      rows: logs,
    }),
  }, [logs])

  const doPreview = async () => {
    try { setPrev(await api.emailPreview(form)) }
    catch (e) { flash(false, e.message) }
  }

  const doSend = async () => {
    try {
      const r = await api.emailSend(form)
      flash(true, `Đã gửi email (${r.templateCode}) tới ${r.recipientEmail}!`)
      load()
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div>
      <div className="form-grid">
        <div>
          <label>Chọn mẫu Email thông báo</label>
          <select value={form.templateCode} onChange={e => setForm(p => ({ ...p, templateCode: e.target.value }))}>
            {defs.map(d => <option key={d.templateCode} value={d.templateCode}>{d.title}</option>)}
          </select>
        </div>
        <PickerField label="MST doanh nghiệp" type="nnt" value={form.mst} onChange={v => setForm(p => ({ ...p, mst: v }))} />
        <div><label>Email người nhận *</label><input value={form.recipientEmail} onChange={e => setForm(p => ({ ...p, recipientEmail: e.target.value }))} /></div>
        <div><label>Tên người nhận</label><input value={form.recipientName} onChange={e => setForm(p => ({ ...p, recipientName: e.target.value }))} /></div>
        <div><label>Số tham chiếu / Hóa đơn</label><input value={form.refNo} onChange={e => setForm(p => ({ ...p, refNo: e.target.value }))} /></div>
      </div>

      <div className="row" style={{ marginBottom: 14 }}>
        <button type="button" className="btn ghost sm" onClick={doPreview}>Xem trước nội dung Email</button>
        <button type="button" className="btn sm" onClick={doSend}><Icon name="mail" size={14} /> Gửi thông báo &amp; Lưu nhật ký</button>
      </div>

      {prev && (
        <div className="card" style={{ background: '#fafafa', marginBottom: 16 }}>
          <div className="section-h" style={{ marginTop: 0 }}><span>Tiêu đề: {prev.subject}</span></div>
          <iframe
            title={prev.subject || 'Xem trước nội dung Email'}
            srcDoc={prev.bodyHtml || ''}
            sandbox=""
            style={{ width: '100%', minHeight: 320, border: '1px solid #e2e8f0', borderRadius: 10, background: '#fff', display: 'block' }}
          />
        </div>
      )}

      <div className="section-h"><span>Nhật ký Email đã gửi ({logs.length})</span></div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mẫu</th><th>Email người nhận</th><th>Tiêu đề</th><th>Tham chiếu</th><th>Trạng thái</th><th>Thời gian gửi</th></tr></thead>
          <tbody>
            {logs.map(l => (
              <tr key={l.id}>
                <td className="mono">{l.templateCode}</td>
                <td><b>{l.recipientEmail}</b></td>
                <td>{l.subject}</td>
                <td className="mono">{l.refNo || '—'}</td>
                <td><StatusBadge value={l.status} /></td>
                <td>{fmtDateTime(l.sentDTimeUTC)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}

function UserMapInventoryTab({ flash }) {
  const [invCode, setInvCode] = useState('KHO.TONG')
  const [vm, setVm] = useState(null)
  const [selectedUsers, setSelectedUsers] = useState({})
  const [provinces, setProvinces] = useState([])
  const [districts, setDistricts] = useState([])
  const [provCode, setProvCode] = useState('01')

  const loadMap = async (code = invCode) => {
    try {
      const r = await api.userMapInventoryGet(code)
      setVm(r)
      const init = {}
      ;(r.users || []).forEach(u => { if (u.assigned) init[u.userCode] = true })
      setSelectedUsers(init)
    } catch (e) { flash(false, e.message) }
  }

  useEffect(() => {
    loadMap('KHO.TONG')
    api.lookupProvinces().then(r => setProvinces(r.items)).catch(() => {})
  }, [])

  useEffect(() => {
    api.lookupDistricts(provCode).then(r => setDistricts(r.items)).catch(() => {})
  }, [provCode])

  const saveMap = async () => {
    const userCodes = Object.keys(selectedUsers).filter(k => selectedUsers[k])
    try {
      await api.userMapInventorySave({ invCode, userCodes })
      flash(true, `Đã cập nhật phân quyền ${userCodes.length} người dùng cho kho ${invCode}!`)
      loadMap(invCode)
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: `Phân quyền Kho ${invCode}`,
    onExcel: () => api.exportScreenExcel({
      title: `Phân quyền Thủ kho (${invCode})`,
      subtitle: `${(vm?.users || []).length} người dùng`,
      fileName: 'MiniStamp-PhanQuyenKho',
      columns: [
        { key: 'userCode', label: 'Mã người dùng' },
        { key: 'userName', label: 'Họ tên' },
        { key: 'position', label: 'Chức vụ' },
        { key: 'assigned', label: 'Được phân quyền' },
      ],
      rows: vm?.users || [],
    }),
    onPdf: () => api.exportScreenPdf({
      title: `Phân quyền Thủ kho (${invCode})`,
      subtitle: `${(vm?.users || []).length} người dùng`,
      fileName: 'MiniStamp-PhanQuyenKho',
      columns: [
        { key: 'userCode', label: 'Mã người dùng' },
        { key: 'userName', label: 'Họ tên' },
        { key: 'assigned', label: 'Được phân quyền' },
      ],
      rows: vm?.users || [],
    }),
  }, [invCode, vm])

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '1.35fr 1fr', gap: 16 }}>
      <div>
        <div className="filter-bar">
          <div className="f-item">
            <PickerField label="Chọn Kho hàng / Kho tem" type="inventory" value={invCode}
              onChange={v => setInvCode(v)}
              onPickRow={r => { const c = r.invCode || invCode; setInvCode(c); loadMap(c) }} />
          </div>
          <button type="button" className="btn ghost sm" onClick={() => loadMap(invCode)}>Tải danh sách</button>
          <button type="button" className="btn sm" onClick={saveMap}>Lưu phân quyền</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th className="center" style={{ width: 55 }}>Gán</th><th>Mã người dùng</th><th>Họ tên</th><th>Chức vụ</th></tr></thead>
            <tbody>
              {(vm?.users || []).map(u => (
                <tr key={u.userCode}>
                  <td className="center">
                    <input type="checkbox" checked={Boolean(selectedUsers[u.userCode])}
                      onChange={e => setSelectedUsers(prev => ({ ...prev, [u.userCode]: e.target.checked }))} />
                  </td>
                  <td className="mono"><b>{u.userCode}</b></td>
                  <td>{u.userName}</td>
                  <td>{u.position || '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      <div>
        <div className="section-h" style={{ marginTop: 0 }}><span>Tra cứu Địa bàn Tỉnh/Thành → Quận/Huyện</span></div>
        <div className="form-grid">
          <div>
            <label>Tỉnh / Thành phố ({provinces.length})</label>
            <select value={provCode} onChange={e => setProvCode(e.target.value)}>
              {provinces.map(p => <option key={p.provinceCode} value={p.provinceCode}>{p.provinceCode} - {p.provinceName}</option>)}
            </select>
          </div>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Mã huyện</th><th>Tên Quận / Huyện</th><th>Mã tỉnh</th></tr></thead>
            <tbody>
              {districts.length === 0 && <tr><td colSpan={3} className="center muted">Chưa có quận/huyện cho tỉnh này.</td></tr>}
              {districts.map(d => (
                <tr key={d.districtCode}>
                  <td className="mono">{d.districtCode}</td>
                  <td>{d.districtName}</td>
                  <td className="mono">{d.provinceCode}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  )
}

function LegalDocQdHddtTab({ flash }) {
  const [mst, setMst] = useState('0106881234')
  const [doc, setDoc] = useState(null)
  const [loading, setLoading] = useState(false)

  const loadDoc = async (m = mst) => {
    setLoading(true)
    try { setDoc(await api.legalDocQdHddtJson(m)) }
    catch (e) { flash(false, e.message) }
    finally { setLoading(false) }
  }

  useEffect(() => { loadDoc('0106881234') }, [])

  useVinaPageExport({
    title: `QĐ Sử dụng HĐĐT (${mst})`,
    onExcel: () => api.exportScreenExcel({
      title: `Quyết định Sử dụng Hóa đơn Điện tử (${mst})`,
      subtitle: doc?.companyName || mst,
      fileName: `QDSuDungHDDT-${mst}`,
      columns: [
        { key: 'stt', label: 'STT' },
        { key: 'invoiceTypeName', label: 'Tên loại hóa đơn' },
        { key: 'formNo', label: 'Mẫu số' },
        { key: 'serialNo', label: 'Ký hiệu' },
      ],
      rows: doc?.invoiceTypes || [],
    }),
    onPdf: () => api.legalDocQdHddtPdf(mst),
  }, [mst, doc])

  return (
    <div>
      <div className="filter-bar">
        <div className="f-item" style={{ maxWidth: 320 }}>
          <PickerField label="Doanh nghiệp ban hành QĐ (MST)" type="nnt" value={mst}
            onChange={v => setMst(v)}
            onPickRow={r => { const m = r.mst || mst; setMst(m); loadDoc(m) }} />
        </div>
        <button type="button" className="btn ghost sm" onClick={() => loadDoc(mst)}>Xem dữ liệu QĐ</button>
        <button type="button" className="btn sm" onClick={() => api.legalDocQdHddtPdf(mst).catch(e => flash(false, e.message))}>
          <Icon name="printer" size={14} /> Xem trước &amp; Tải PDF A4 (QĐ HĐĐT)
        </button>
        <button type="button" className="btn ghost sm" onClick={() => api.legalDocQdHddtDocx(mst).catch(e => flash(false, e.message))}>
          <Icon name="order" size={14} /> Tải file Word (.docx)
        </button>
      </div>

      {loading && <div className="muted center" style={{ padding: 20 }}>Đang dựng văn bản Quyết định...</div>}
      {!loading && doc && (
        <div className="card" style={{ background: '#fafafa', marginBottom: 0 }}>
          <div className="row" style={{ justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: 14 }}>
            <div>
              <div className="muted" style={{ fontSize: 12 }}>Số quyết định: <b className="mono">{doc.decisionNo}</b> · Hiệu lực: <b>{doc.effectiveDate}</b></div>
              <h3 style={{ margin: '4px 0', fontSize: 17 }}>{doc.title} — {doc.subtitle}</h3>
              <div className="muted">{doc.companyName} · MST: <span className="mono">{doc.mst}</span> · {doc.address}</div>
            </div>
            <span className="badge primary">TT78 · PdfSharpCore + OOXML</span>
          </div>

          <div style={{ display: 'grid', gap: 8, marginBottom: 14 }}>
            {(doc.articles || []).map(a => (
              <div key={a.articleNo} style={{ background: '#fff', border: '1px solid var(--border)', borderRadius: 8, padding: '10px 12px' }}>
                <b>Điều {a.articleNo}: {a.heading}</b>
                <div className="muted" style={{ marginTop: 4, lineHeight: 1.5 }}>{a.body}</div>
              </div>
            ))}
          </div>

          <div className="table-wrap">
            <table>
              <thead><tr><th>STT</th><th>Tên loại hóa đơn</th><th>Mẫu số</th><th>Ký hiệu</th><th>Trạng thái</th></tr></thead>
              <tbody>
                {(doc.invoiceTypes || []).map(it => (
                  <tr key={it.stt}>
                    <td className="mono">{it.stt}</td>
                    <td><b>{it.invoiceTypeName}</b></td>
                    <td className="mono">{it.formNo}</td>
                    <td className="mono">{it.serialNo}</td>
                    <td><StatusBadge value="ACTIVE" /></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  )
}
