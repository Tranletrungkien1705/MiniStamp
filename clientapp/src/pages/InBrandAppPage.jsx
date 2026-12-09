/**
 * InBrandAppPage.jsx — Cổng Mobile InBrandApp: Mst_Param, Voucher Khuyến mãi (Issue/Evict/Redeem) và Đơn hàng Mobile (DL/SO/SR).
 */
import React, { useEffect, useMemo, useState } from 'react'
import { api, fmtDateTime, fmtMoney, fmtNum } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Modal, Pager, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function InBrandAppPage() {
  const [tab, setTab] = useState('vouchers')
  const [msg, setMsg] = useState(null)
  const [syncSnap, setSyncSnap] = useState(null)
  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 5000) }

  const doMobileSync = async () => {
    try {
      const r = await api.inbrandMobileSync()
      setSyncSnap(r)
      flash(true, `Mobile Delta Sync thành công: ${r.paramCount} tham số, ${r.activeVoucherCount} voucher hiệu lực, ${r.orderCounts?.dl || 0} DL / ${r.orderCounts?.so || 0} SO / ${r.orderCounts?.sr || 0} SR.`)
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <Icon name="order" size={18} />
            Cổng InBrandApp Mobile · Voucher &amp; Đơn hàng DL / SO / SR
          </h2>
          <div className="muted">Cấu hình tham số Mobile (`Mst_Param`), phát hành/quy đổi Voucher và tiếp nhận đơn hàng đại lý DL / bán hàng SO / trả hàng SR</div>
        </div>
        <div className="row">
          <button type="button" className="btn sm" onClick={doMobileSync}>Đồng bộ Mobile Sync</button>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      {syncSnap && (
        <div className="card" style={{ background: '#f8fafc', marginBottom: 14 }}>
          <div className="row" style={{ justifyContent: 'space-between' }}>
            <div><b>Snapshot Mobile Sync ({fmtDateTime(syncSnap.syncedAtUtc)}):</b> {syncSnap.paramCount} tham số · {syncSnap.activeVoucherCount} voucher đang phát hành</div>
            <div className="mono">DL: {syncSnap.orderCounts?.dl} · SO: {syncSnap.orderCounts?.so} · SR: {syncSnap.orderCounts?.sr}</div>
          </div>
        </div>
      )}

      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'vouchers' ? 'active' : ''}`} onClick={() => setTab('vouchers')}>1. Phát hành &amp; Quy đổi Voucher</button>
        <button type="button" className={`tab-btn ${tab === 'orders' ? 'active' : ''}`} onClick={() => setTab('orders')}>2. Đơn hàng Mobile (DL · SO · SR)</button>
        <button type="button" className={`tab-btn ${tab === 'params' ? 'active' : ''}`} onClick={() => setTab('params')}>3. Tham số Mst_Param &amp; Private</button>
      </div>

      {tab === 'vouchers' && <VouchersTab flash={flash} />}
      {tab === 'orders' && <MobileOrdersTab flash={flash} />}
      {tab === 'params' && <ParamsTab flash={flash} />}
    </div>
  )
}

function VouchersTab({ flash }) {
  const [vouchers, setVouchers] = useState([])
  const [redemptions, setRedemptions] = useState([])
  const [showCreate, setShowCreate] = useState(false)
  const [redeemForm, setRedeemForm] = useState({ issueCodeOrVoucherCode: '', customerCode: 'KH001', orderNo: '', orderTotal: 1500000 })
  const [createForm, setCreateForm] = useState({
    issueName: 'Voucher Tri ân Đại lý Q4',
    qtyVoucher: 100,
    favorType: 'DISCOUNT',
    issueForm: 'GIVE',
    valIssue: 150000,
    minOrderVal: 800000,
    remark: 'Áp dụng trên App InBrand Mobile',
  })

  const load = async () => {
    try {
      const [v, r] = await Promise.all([api.inbrandVouchers({}), api.inbrandVoucherRedemptions()])
      setVouchers(v.items); setRedemptions(r.items)
      if (v.items?.[0] && !redeemForm.issueCodeOrVoucherCode) {
        setRedeemForm(p => ({ ...p, issueCodeOrVoucherCode: v.items[0].issueCode }))
      }
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Voucher InBrandApp Mobile',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Đợt Phát hành Voucher InBrandApp',
      subtitle: `${vouchers.length} đợt voucher`,
      fileName: 'MiniStamp-VoucherInBrand',
      columns: [
        { key: 'issueCode', label: 'Mã đợt' },
        { key: 'issueName', label: 'Tên chương trình' },
        { key: 'favorType', label: 'Loại' },
        { key: 'qtyVoucher', label: 'Số lượng' },
        { key: 'valIssue', label: 'Giá trị' },
        { key: 'status', label: 'Trạng thái' },
      ],
      rows: vouchers,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Đợt Phát hành Voucher InBrandApp',
      subtitle: `${vouchers.length} đợt voucher`,
      fileName: 'MiniStamp-VoucherInBrand',
      columns: [
        { key: 'issueCode', label: 'Mã đợt' },
        { key: 'issueName', label: 'Tên chương trình' },
        { key: 'qtyVoucher', label: 'Số lượng' },
        { key: 'status', label: 'Trạng thái' },
      ],
      rows: vouchers,
    }),
  }, [vouchers])

  const createVoucher = async (e) => {
    e.preventDefault()
    try {
      const r = await api.inbrandVoucherCreate({
        ...createForm,
        qtyVoucher: Number(createForm.qtyVoucher) || 50,
        valIssue: Number(createForm.valIssue) || 100000,
        minOrderVal: Number(createForm.minOrderVal) || 500000,
      })
      flash(true, `Đã tạo đợt Voucher ${r.issueCode} (${r.issueName}).`)
      setShowCreate(false)
      load()
    } catch (err) { flash(false, err.message) }
  }

  const doAction = async (v, act) => {
    try {
      const r = await api.inbrandVoucherAction(v.id, act)
      flash(true, `Đã chuyển trạng thái voucher ${r.issueCode} → ${r.status}.`)
      load()
    } catch (e) { flash(false, e.message) }
  }

  const doRedeem = async (e) => {
    e.preventDefault()
    try {
      const r = await api.inbrandVoucherRedeem({
        ...redeemForm,
        orderTotal: Number(redeemForm.orderTotal) || 1000000,
      })
      flash(true, `Quy đổi Voucher thành công! Mã ${r.voucherCode}, giảm ${fmtMoney(r.discountApplied)}.`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  return (
    <div>
      <div className="row" style={{ justifyContent: 'space-between', marginBottom: 10 }}>
        <div className="muted">Quản lý vòng đời Mst_IssueVoucher (`DRAFT` → `ISSUED` / `EVICTED` / `CANCELLED`) và API quy đổi trên Mobile</div>
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo đợt phát hành Voucher</button>
      </div>

      <form onSubmit={doRedeem} className="filter-bar" style={{ background: '#f8fafc' }}>
        <div className="f-item"><label>Mã phát hành / Mã Voucher *</label><input required value={redeemForm.issueCodeOrVoucherCode} onChange={e => setRedeemForm(p => ({ ...p, issueCodeOrVoucherCode: e.target.value }))} /></div>
        <div className="f-item"><label>Mã khách hàng</label><input value={redeemForm.customerCode} onChange={e => setRedeemForm(p => ({ ...p, customerCode: e.target.value }))} /></div>
        <div className="f-item"><label>Tổng tiền đơn hàng</label><input type="number" value={redeemForm.orderTotal} onChange={e => setRedeemForm(p => ({ ...p, orderTotal: e.target.value }))} /></div>
        <button type="submit" className="btn success sm">Quy đổi Voucher (Mobile Redeem)</button>
      </form>

      <div className="table-wrap" style={{ marginBottom: 16 }}>
        <table>
          <thead><tr><th>Mã phát hành</th><th>Tên chương trình Voucher</th><th>Ưu đãi</th><th className="right">Mệnh giá</th><th className="right">Đơn tối thiểu</th><th className="right">Đã dùng / Tổng SL</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {vouchers.map(v => (
              <tr key={v.id}>
                <td className="mono"><b>{v.issueCode}</b></td>
                <td><b>{v.issueName}</b><div className="muted" style={{ fontSize: 11.5 }}>{v.effDateStart} → {v.effDateEnd}</div></td>
                <td><span className="pill">{v.favorType} · {v.issueForm}</span></td>
                <td className="right mono"><b>{fmtMoney(v.valIssue)}</b></td>
                <td className="right mono">{fmtMoney(v.minOrderVal)}</td>
                <td className="right mono">{fmtNum(v.qtyUsed)} / {fmtNum(v.qtyVoucher)}</td>
                <td><StatusBadge value={v.status} /></td>
                <td>
                  <div className="row" style={{ gap: 4 }}>
                    {(v.status === 'DRAFT' || v.status === 'EVICTED') && <button type="button" className="btn xs" onClick={() => doAction(v, 'issue')}>Phát hành</button>}
                    {v.status === 'ISSUED' && <button type="button" className="btn ghost xs" onClick={() => doAction(v, 'evict')}>Thu hồi</button>}
                    {v.status !== 'CANCELLED' && <button type="button" className="btn gray xs" onClick={() => doAction(v, 'cancel')}>Hủy</button>}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="section-h"><span>Lịch sử Quy đổi Voucher từ Mobile App ({redemptions.length})</span></div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã Voucher</th><th>Đợt phát hành</th><th>Khách hàng</th><th>Đơn hàng</th><th className="right">Giảm giá áp dụng</th><th>Thời gian</th></tr></thead>
          <tbody>
            {redemptions.map(r => (
              <tr key={r.id}>
                <td className="mono"><b>{r.voucherCode}</b></td>
                <td className="mono">{r.issueCodeSys}</td>
                <td className="mono">{r.customerCode}</td>
                <td className="mono">{r.orderNo || '—'}</td>
                <td className="right mono"><b>{fmtMoney(r.discountApplied)}</b></td>
                <td className="muted">{fmtDateTime(r.redeemedDTimeUTC)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {showCreate && (
        <Modal title="Tạo Đợt Phát hành Voucher Mới" onClose={() => setShowCreate(false)} footer={null}>
          <form onSubmit={createVoucher}>
            <div className="form-grid">
              <div><label>Tên đợt phát hành *</label><input required value={createForm.issueName} onChange={e => setCreateForm(p => ({ ...p, issueName: e.target.value }))} /></div>
              <div><label>Số lượng Voucher</label><input type="number" value={createForm.qtyVoucher} onChange={e => setCreateForm(p => ({ ...p, qtyVoucher: e.target.value }))} /></div>
              <div><label>Mệnh giá giảm (VNĐ)</label><input type="number" value={createForm.valIssue} onChange={e => setCreateForm(p => ({ ...p, valIssue: e.target.value }))} /></div>
              <div><label>Đơn hàng tối thiểu</label><input type="number" value={createForm.minOrderVal} onChange={e => setCreateForm(p => ({ ...p, minOrderVal: e.target.value }))} /></div>
            </div>
            <div className="row" style={{ justifyContent: 'flex-end', marginTop: 14 }}>
              <button type="button" className="btn gray sm" onClick={() => setShowCreate(false)}>Hủy</button>
              <button type="submit" className="btn sm">Tạo đợt Voucher</button>
            </div>
          </form>
        </Modal>
      )}
    </div>
  )
}

function MobileOrdersTab({ flash }) {
  const [sub, setSub] = useState('dl')
  const [dls, setDls] = useState([])
  const [sos, setSos] = useState([])
  const [srs, setSrs] = useState([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [formDL, setFormDL] = useState({ customerCode: 'KH001', customerName: 'Đại lý Phân phối Lâm Thao', phone: '0904123456', areaCode: 'MB', totalValOrderAppr: 4500000, voucherCode: '', shipperAddress: 'Hà Nội' })
  const [formSO, setFormSO] = useState({ customerCode: 'KH002', customerName: 'NPP Miền Trung', phoneNo: '0918654321', areaCode: 'MT', totalValOrderAppr: 2800000, voucherCode: '' })

  const load = async () => {
    try {
      const [dlRes, soRes, srRes] = await Promise.all([api.inbrandOrderDLs({}), api.inbrandOrderSOs({}), api.inbrandOrderSRs({})])
      setDls(dlRes.items); setSos(soRes.items); setSrs(srRes.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  const createDL = async (e) => {
    e.preventDefault()
    try {
      const r = await api.inbrandOrderDLCreate({ ...formDL, totalValOrderAppr: Number(formDL.totalValOrderAppr) || 0 })
      flash(true, `Đã tạo đơn OrderDL ${r.orderNo}.`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  const createSO = async (e) => {
    e.preventDefault()
    try {
      const r = await api.inbrandOrderSOCreate({ ...formSO, totalValOrderAppr: Number(formSO.totalValOrderAppr) || 0 })
      flash(true, `Đã tạo đơn OrderSO ${r.orderNo}.`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  const rows = sub === 'dl' ? dls : sub === 'so' ? sos : srs
  const paged = useMemo(() => rows.slice((page - 1) * pageSize, page * pageSize), [rows, page, pageSize])

  useVinaPageExport({
    title: `Đơn hàng Mobile Order.${sub.toUpperCase()}`,
    onExcel: () => api.exportScreenExcel({
      title: `Danh sách Đơn hàng Mobile Order.${sub.toUpperCase()}`,
      subtitle: `${rows.length} đơn hàng`,
      fileName: `MiniStamp-Order${sub.toUpperCase()}`,
      columns: [
        { key: 'orderNo', label: 'Số đơn hàng' },
        { key: 'customerName', label: 'Khách hàng / Đại lý' },
        { key: 'totalValOrderAppr', label: 'Tổng tiền' },
        { key: 'voucherCode', label: 'Voucher' },
        { key: 'orderStatus', label: 'Trạng thái' },
      ],
      rows: rows.map(r => ({ ...r, orderNo: r.orderNo || r.orderNoSys || '' })),
    }),
    onPdf: () => api.exportScreenPdf({
      title: `Danh sách Đơn hàng Mobile Order.${sub.toUpperCase()}`,
      subtitle: `${rows.length} đơn hàng`,
      fileName: `MiniStamp-Order${sub.toUpperCase()}`,
      columns: [
        { key: 'orderNo', label: 'Số đơn hàng' },
        { key: 'customerName', label: 'Khách hàng / Đại lý' },
        { key: 'totalValOrderAppr', label: 'Tổng tiền' },
        { key: 'orderStatus', label: 'Trạng thái' },
      ],
      rows: rows.map(r => ({ ...r, orderNo: r.orderNo || r.orderNoSys || '' })),
    }),
  }, [sub, rows])

  return (
    <div>
      <div className="row" style={{ marginBottom: 12, gap: 6 }}>
        <button type="button" className={`btn sm ${sub === 'dl' ? '' : 'ghost'}`} onClick={() => { setSub('dl'); setPage(1) }}>Order.DL ({dls.length})</button>
        <button type="button" className={`btn sm ${sub === 'so' ? '' : 'ghost'}`} onClick={() => { setSub('so'); setPage(1) }}>Order.SO ({sos.length})</button>
        <button type="button" className={`btn sm ${sub === 'sr' ? '' : 'ghost'}`} onClick={() => { setSub('sr'); setPage(1) }}>Order.SR ({srs.length})</button>
      </div>

      {sub === 'dl' && (
        <form onSubmit={createDL} className="filter-bar" style={{ background: '#f8fafc' }}>
          <div className="f-item"><label>Mã đại lý</label><input value={formDL.customerCode} onChange={e => setFormDL(p => ({ ...p, customerCode: e.target.value }))} /></div>
          <div className="f-item"><label>Tên đại lý</label><input value={formDL.customerName} onChange={e => setFormDL(p => ({ ...p, customerName: e.target.value }))} /></div>
          <div className="f-item"><label>Giá trị đơn</label><input type="number" value={formDL.totalValOrderAppr} onChange={e => setFormDL(p => ({ ...p, totalValOrderAppr: e.target.value }))} /></div>
          <div className="f-item"><label>Mã Voucher (tùy chọn)</label><input value={formDL.voucherCode} onChange={e => setFormDL(p => ({ ...p, voucherCode: e.target.value }))} /></div>
          <button type="submit" className="btn sm">+ Tạo đơn Order.DL</button>
        </form>
      )}

      {sub === 'so' && (
        <form onSubmit={createSO} className="filter-bar" style={{ background: '#f8fafc' }}>
          <div className="f-item"><label>Mã khách hàng</label><input value={formSO.customerCode} onChange={e => setFormSO(p => ({ ...p, customerCode: e.target.value }))} /></div>
          <div className="f-item"><label>Tên khách hàng</label><input value={formSO.customerName} onChange={e => setFormSO(p => ({ ...p, customerName: e.target.value }))} /></div>
          <div className="f-item"><label>Giá trị đơn SO</label><input type="number" value={formSO.totalValOrderAppr} onChange={e => setFormSO(p => ({ ...p, totalValOrderAppr: e.target.value }))} /></div>
          <div className="f-item"><label>Mã Voucher</label><input value={formSO.voucherCode} onChange={e => setFormSO(p => ({ ...p, voucherCode: e.target.value }))} /></div>
          <button type="submit" className="btn sm">+ Tạo đơn Order.SO</button>
        </form>
      )}

      <div className="table-wrap">
        <table>
          <thead><tr><th>Số đơn hàng</th><th>Khách hàng / Đại lý</th><th>Địa bàn</th><th className="right">Tổng tiền</th><th>Voucher</th><th>Trạng thái</th><th>Cập nhật</th><th>Thao tác</th></tr></thead>
          <tbody>
            {paged.map(r => (
              <tr key={r.id || r.orderNo}>
                <td className="mono"><b>{r.orderNo || r.orderNoSys}</b></td>
                <td><b>{r.customerName || r.customerCode}</b></td>
                <td className="mono">{r.customerAreaCode || r.areaCode || '—'}</td>
                <td className="right mono"><b>{fmtMoney(r.totalValOrderAppr)}</b></td>
                <td className="mono">{r.voucherCode || '—'}</td>
                <td><StatusBadge value={r.orderStatus} /></td>
                <td className="muted">{fmtDateTime(r.createDTimeUTC)}</td>
                <td>
                  {sub === 'dl' && r.orderStatus === 'PENDING' && (
                    <button type="button" className="btn xs" onClick={() => api.inbrandOrderDLAction(r.id, 'approve').then(() => { flash(true, `Đã duyệt ${r.orderNo}`); load() }).catch(e => flash(false, e.message))}>Duyệt DL</button>
                  )}
                  {sub === 'so' && r.orderStatus === 'PENDING' && (
                    <button type="button" className="btn xs" onClick={() => api.inbrandOrderSOApprove(r.id).then(() => { flash(true, `Đã duyệt ${r.orderNo}`); load() }).catch(e => flash(false, e.message))}>Duyệt SO</button>
                  )}
                  {(sub === 'sr' || r.orderStatus !== 'PENDING') && <span className="muted">—</span>}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
    </div>
  )
}

function ParamsTab({ flash }) {
  const [params, setParams] = useState([])
  const [form, setForm] = useState({ paramCode: 'MOBILE_SYNC_INTERVAL_SEC', paramScope: 'GLOBAL', paramValue: '120', description: 'Chu kỳ đồng bộ nền InBrandApp' })

  const load = async () => {
    try { setParams((await api.inbrandParams({})).items) }
    catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Tham số Mst_Param & Private',
    onExcel: () => api.exportScreenExcel({
      title: 'Cấu hình Tham số InBrandApp (Mst_Param)',
      subtitle: `${params.length} tham số`,
      fileName: 'MiniStamp-MstParam',
      columns: [
        { key: 'paramCode', label: 'Mã tham số' },
        { key: 'paramScope', label: 'Phạm vi' },
        { key: 'paramValue', label: 'Giá trị' },
        { key: 'description', label: 'Mô tả' },
        { key: 'flagActive', label: 'Trạng thái' },
      ],
      rows: params,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Cấu hình Tham số InBrandApp (Mst_Param)',
      subtitle: `${params.length} tham số`,
      fileName: 'MiniStamp-MstParam',
      columns: [
        { key: 'paramCode', label: 'Mã tham số' },
        { key: 'paramScope', label: 'Phạm vi' },
        { key: 'paramValue', label: 'Giá trị' },
        { key: 'flagActive', label: 'Trạng thái' },
      ],
      rows: params,
    }),
  }, [params])

  const save = async (e) => {
    e.preventDefault()
    try {
      await api.inbrandParamSave(form)
      flash(true, `Đã lưu tham số ${form.paramCode}.`)
      load()
    } catch (err) { flash(false, err.message) }
  }

  return (
    <div>
      <form onSubmit={save} className="filter-bar" style={{ background: '#f8fafc' }}>
        <div className="f-item"><label>Mã tham số *</label><input required value={form.paramCode} onChange={e => setForm(p => ({ ...p, paramCode: e.target.value }))} /></div>
        <div className="f-item">
          <label>Phạm vi</label>
          <select value={form.paramScope} onChange={e => setForm(p => ({ ...p, paramScope: e.target.value }))}>
            <option value="GLOBAL">GLOBAL (Mst_Param)</option>
            <option value="PRIVATE">PRIVATE (Mst_ParamPrivate)</option>
          </select>
        </div>
        <div className="f-item"><label>Giá trị *</label><input required value={form.paramValue} onChange={e => setForm(p => ({ ...p, paramValue: e.target.value }))} /></div>
        <div className="f-item" style={{ flex: 2 }}><label>Mô tả tham số</label><input value={form.description} onChange={e => setForm(p => ({ ...p, description: e.target.value }))} /></div>
        <button type="submit" className="btn sm">Lưu tham số</button>
      </form>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã tham số</th><th>Phạm vi</th><th>Giá trị</th><th>Mô tả</th><th>Trạng thái</th><th>Cập nhật</th><th>Thao tác</th></tr></thead>
          <tbody>
            {params.map(p => (
              <tr key={p.id}>
                <td className="mono"><b>{p.paramCode}</b></td>
                <td><span className="pill">{p.paramScope}</span></td>
                <td className="mono"><b>{p.paramValue}</b></td>
                <td>{p.description || '—'}</td>
                <td><StatusBadge value={p.flagActive} /></td>
                <td className="muted">{fmtDateTime(p.logLUDTimeUTC)}</td>
                <td>
                  <button type="button" className="btn gray xs" onClick={() => api.inbrandParamDelete(p.id).then(() => { flash(true, `Đã xóa ${p.paramCode}`); load() }).catch(e => flash(false, e.message))}>Xóa</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
