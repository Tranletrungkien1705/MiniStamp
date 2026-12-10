import React, { useEffect, useRef, useState } from 'react'
import { lookups } from '../api'

export function Flash({ msg, onClose }) {
  if (!msg) return null
  return (
    <div className={`flash ${msg.ok ? 'ok' : 'err'}`} role="alert">
      <span>{msg.text}</span>
      {onClose && <button type="button" className="btn xs gray" onClick={onClose}>×</button>}
    </div>
  )
}

export function StatusBadge({ value }) {
  const v = String(value ?? '').toUpperCase()
  const map = {
    PENDING: ['warning', 'Chờ duyệt'],
    P: ['warning', 'Chờ duyệt'],
    APPROVE: ['success', 'Đã duyệt'],
    APPROVED: ['success', 'Đã duyệt'],
    A: ['success', 'Đã duyệt'],
    CANCEL: ['dark', 'Đã hủy'],
    C: ['dark', 'Đã hủy'],
    FINISH: ['primary', 'Hoàn tất'],
    PAID: ['success', 'Đã thanh toán'],
    PARTIAL: ['info', 'Thanh toán 1 phần'],
    UNPAID: ['warning', 'Chưa thanh toán'],
    PROCESSED: ['success', 'Đã xử lý'],
    SUCCESS: ['success', 'Thành công'],
    FAILED: ['danger', 'Thất bại'],
    LOCKED: ['danger', 'Đã khóa'],
    '1': ['success', 'Hoạt động'],
    '0': ['danger', 'Ngưng'],
    ACTIVE: ['success', 'Hiệu lực'],
    INACTIVE: ['danger', 'Ngưng'],
    GENERATED: ['secondary', 'Mới sinh mã'],
    PRINTED: ['info', 'Đã in tem'],
    ASSIGNEDTOOUTBOUND: ['primary', 'Đã xuất kho ĐL'],
    ACTIVATEDBYCUSTOMER: ['success', 'Khách đã KH'],
    RECALLED: ['danger', 'Đã thu hồi'],
    REVOKED: ['dark', 'Đã vô hiệu'],
    OPEN: ['danger', 'Cảnh báo mới'],
    INVESTIGATING: ['warning', 'Đang điều tra'],
    CONFIRMED_FAKE: ['danger', 'Xác nhận giả'],
    DISMISSED: ['dark', 'Đã bỏ qua'],
    CRITICAL: ['danger', 'Khẩn cấp'],
    HIGH: ['danger', 'Cao'],
    MEDIUM: ['warning', 'Trung bình'],
    LOW: ['success', 'Thấp'],
  }
  const [css, text] = map[v] || ['secondary', value ?? '—']
  return <span className={`badge ${css}`}>{text}</span>
}

// Thông báo khuyến mãi khi quét tem: bấm để xem chi tiết + nhận ưu đãi (onClaim = quay thưởng).
export function PromoNotice({ res, onClaim }) {
  const [open, setOpen] = useState(false)
  const promo = res?.promotion || res?.promo || null
  const canClaim = !res?.stamp?.hasSpun
  if (!res?.found || !res?.genuine || (!promo && !canClaim)) return null
  const name = promo?.name || promo?.prmName || 'Vòng quay may mắn dành cho khách hàng quét tem chính hãng'
  const desc = promo?.description || promo?.prmDesc || 'Mỗi tem chính hãng được quay thưởng 1 lần. Giải thưởng được ghi nhận vào tem và hiển thị ngay sau khi nhận.'
  const until = promo?.validTo || promo?.endDate
  return (
    <>
      <button type="button" className="promo-notice" onClick={() => setOpen(true)} aria-haspopup="dialog">
        <span aria-hidden="true">🎁</span>
        <span style={{ flex: 1, textAlign: 'left' }}><strong>Khuyến mãi dành cho bạn:</strong> {name}</span>
        <span className="promo-notice-cta">Xem chi tiết ›</span>
      </button>
      {open && (
        <Modal title="Chi tiết chương trình khuyến mãi" onClose={() => setOpen(false)} footer={
          <>
            <button type="button" className="btn gray sm" onClick={() => setOpen(false)}>Để sau</button>
            {canClaim && <button type="button" className="btn warning sm" onClick={() => { setOpen(false); onClaim?.() }}>Nhận ưu đãi ngay</button>}
          </>
        }>
          <h3 style={{ margin: '0 0 8px' }}>{name}</h3>
          <p style={{ margin: '0 0 10px' }}>{desc}</p>
          <div className="dl">
            {res.product?.name && <div className="dl-item"><span className="k">Sản phẩm áp dụng</span><span className="v">{res.product.name}</span></div>}
            {until && <div className="dl-item"><span className="k">Hiệu lực đến</span><span className="v">{String(until).slice(0, 10)}</span></div>}
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v">{canClaim ? 'Chưa nhận' : 'Đã nhận'}</span></div>
          </div>
        </Modal>
      )}
    </>
  )
}

export function Modal({ title, onClose, size = '', top = false, footer, children }) {
  const downOnBackdrop = useRef(false)
  return (
    <div
      className={`modal-bg ${top ? 'top' : ''}`}
      onMouseDown={e => { downOnBackdrop.current = e.target === e.currentTarget }}
      onClick={e => {
        if (downOnBackdrop.current && e.target === e.currentTarget) onClose?.()
        downOnBackdrop.current = false
      }}
    >
      <div className={`modal ${size}`} onMouseDown={e => e.stopPropagation()} onClick={e => e.stopPropagation()}>
        <div className="modal-head">
          <h2>{title}</h2>
          <button type="button" className="btn gray sm" onClick={onClose}>Đóng</button>
        </div>
        <div className="modal-body">{children}</div>
        {footer && <div className="modal-foot">{footer}</div>}
      </div>
    </div>
  )
}

export function Pager({ page, pageSize, total, onPage, onPageSize }) {
  const pages = Math.max(1, Math.ceil((total || 0) / (pageSize || 15)))
  return (
    <div className="pager">
      <span>Tổng <b>{total}</b> bản ghi · Trang <b>{page}/{pages}</b></span>
      <div className="row">
        {onPageSize && (
          <select
            aria-label="Số dòng mỗi trang"
            style={{ width: 'auto', padding: '4px 8px', fontSize: 12 }}
            value={pageSize}
            onChange={e => onPageSize(Number(e.target.value))}
          >
            <option value={15}>15 / trang</option>
            <option value={25}>25 / trang</option>
            <option value={50}>50 / trang</option>
          </select>
        )}
        <button type="button" className="btn sm gray" disabled={page <= 1} onClick={() => onPage(page - 1)}>← Trước</button>
        <button type="button" className="btn sm gray" disabled={page >= pages} onClick={() => onPage(page + 1)}>Sau →</button>
      </div>
    </div>
  )
}

export function getPropCI(obj, key) {
  if (!obj || !key) return undefined
  if (obj[key] !== undefined) return obj[key]
  const low = key.toLowerCase()
  for (const k of Object.keys(obj)) {
    if (k.toLowerCase() === low) return obj[k]
  }
  return undefined
}

// Cấu hình toàn bộ Popup Picker cho MiniStamp (Sản phẩm, Đại lý/KH, Kho, Loại N/X, Mẫu tem, Lô, ĐVVC, Địa bàn, Truy xuất, User...)
export const PICKER_CONFIGS = {
  product: {
    title: 'Chọn Hàng hóa / Sản phẩm',
    fetch: lookups.products,
    keyField: 'productCode',
    labelField: 'productName',
    cols: [
      { k: 'productCode', l: 'Mã hệ thống' },
      { k: 'code', l: 'Mã SP' },
      { k: 'name', l: 'Tên sản phẩm' },
      { k: 'unitCode', l: 'ĐVT' },
      { k: 'upSell', l: 'Giá bán' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  stockProduct: {
    title: 'Chọn Hàng hóa Xuất/Nhập Kho',
    fetch: lookups.stockProducts,
    keyField: 'productCode',
    labelField: 'productName',
    cols: [
      { k: 'productCode', l: 'Mã hệ thống' },
      { k: 'code', l: 'Mã SP' },
      { k: 'name', l: 'Tên sản phẩm' },
      { k: 'unitCode', l: 'ĐVT' },
      { k: 'qtyEffSt', l: 'Tồn' },
      { k: 'upSell', l: 'Giá bán' },
    ]
  },
  productUserCode: {
    title: 'Chọn Mã Sản phẩm',
    fetch: lookups.products,
    keyField: 'code',
    labelField: 'name',
    cols: [
      { k: 'code', l: 'Mã SP' },
      { k: 'productCode', l: 'Mã hệ thống' },
      { k: 'name', l: 'Tên sản phẩm' },
      { k: 'unitCode', l: 'ĐVT' },
      { k: 'warrantyMonths', l: 'BH (tháng)' },
    ]
  },
  productId: {
    title: 'Chọn Sản phẩm (theo lô tem)',
    fetch: lookups.products,
    keyField: 'id',
    labelField: 'name',
    cols: [
      { k: 'id', l: 'ID' },
      { k: 'code', l: 'Mã SP' },
      { k: 'name', l: 'Tên sản phẩm' },
      { k: 'manufacturer', l: 'Nhà SX' },
      { k: 'warrantyMonths', l: 'BH (tháng)' },
    ]
  },
  customer: {
    title: 'Chọn Đại lý / Khách hàng',
    fetch: lookups.customers,
    keyField: 'customerCode',
    labelField: 'customerName',
    cols: [
      { k: 'customerCode', l: 'Mã KH/ĐL' },
      { k: 'customerCodeSys', l: 'Mã Sys' },
      { k: 'customerName', l: 'Tên khách hàng / đại lý' },
      { k: 'customerPhoneNo', l: 'SĐT' },
      { k: 'areaCode', l: 'Khu vực' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  customerSys: {
    title: 'Chọn Khách hàng theo Mã Hệ thống',
    fetch: lookups.customers,
    keyField: 'customerCodeSys',
    labelField: 'customerName',
    cols: [
      { k: 'customerCodeSys', l: 'Mã hệ thống' },
      { k: 'customerCode', l: 'Mã KH' },
      { k: 'customerName', l: 'Tên khách hàng / đại lý' },
      { k: 'mst', l: 'MST' },
    ]
  },
  inventory: {
    title: 'Chọn Kho hàng / Kho tem',
    fetch: lookups.inventories,
    keyField: 'invCode',
    labelField: 'invName',
    cols: [
      { k: 'invCode', l: 'Mã kho' },
      { k: 'invName', l: 'Tên kho' },
      { k: 'invType', l: 'Loại kho' },
      { k: 'flagIn_Out', l: 'N/X' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  invInType: {
    title: 'Chọn Loại nhập kho',
    fetch: lookups.invInTypes,
    keyField: 'invInType',
    labelField: 'invInTypeName',
    cols: [
      { k: 'invInType', l: 'Mã loại nhập' },
      { k: 'invInTypeName', l: 'Tên loại nhập' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  invOutType: {
    title: 'Chọn Loại xuất kho',
    fetch: lookups.invOutTypes,
    keyField: 'invOutType',
    labelField: 'invOutTypeName',
    cols: [
      { k: 'invOutType', l: 'Mã loại xuất' },
      { k: 'invOutTypeName', l: 'Tên loại xuất' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  printTemp: {
    title: 'Chọn Mẫu tem in',
    fetch: lookups.printTemps,
    keyField: 'printTempCode',
    labelField: 'printTempName',
    cols: [
      { k: 'printTempCode', l: 'Mã mẫu tem' },
      { k: 'printTempName', l: 'Tên mẫu tem' },
      { k: 'stampMaterial', l: 'Chất liệu' },
      { k: 'tempType', l: 'Loại tem' },
      { k: 'printTempStatus', l: 'TT' },
    ]
  },
  stamp: {
    title: 'Chọn Tem QR đã phát hành',
    fetch: lookups.stamps,
    keyField: 'qrId',
    labelField: 'product',
    cols: [
      { k: 'qrId', l: 'QR ID' },
      { k: 'pin', l: 'PIN' },
      { k: 'product', l: 'Sản phẩm' },
      { k: 'batch', l: 'Lô' },
      { k: 'statusText', l: 'Trạng thái' },
    ]
  },
  genTimes: {
    title: 'Chọn Đợt sinh tem',
    fetch: lookups.genTimes,
    keyField: 'genTimesNo',
    labelField: 'productName',
    cols: [
      { k: 'genTimesNo', l: 'Số đợt sinh' },
      { k: 'productCode', l: 'Mã SP' },
      { k: 'productName', l: 'Tên SP' },
      { k: 'qrType', l: 'Loại QR' },
      { k: 'qty', l: 'SL' },
    ]
  },
  inventoryIn: {
    title: 'Chọn Phiếu nhập kho',
    fetch: lookups.inventoryIns,
    keyField: 'iF_InvInNo',
    labelField: 'invCodeIn',
    cols: [
      { k: 'iF_InvInNo', l: 'Số phiếu nhập' },
      { k: 'invCodeIn', l: 'Kho nhập' },
      { k: 'invInType', l: 'Loại' },
      { k: 'mct_CustomerName', l: 'NCC/KH' },
      { k: 'iF_InvInStatus', l: 'TT' },
    ]
  },
  inventoryOut: {
    title: 'Chọn Phiếu xuất kho',
    fetch: lookups.inventoryOuts,
    keyField: 'iF_InvOutNo',
    labelField: 'customerCode',
    cols: [
      { k: 'iF_InvOutNo', l: 'Số phiếu xuất' },
      { k: 'invCodeOut', l: 'Kho xuất' },
      { k: 'mct_CustomerName', l: 'Đại lý/KH' },
      { k: 'iF_InvOutStatus', l: 'TT' },
    ]
  },
  province: {
    title: 'Chọn Tỉnh / Thành phố',
    fetch: lookups.provinces,
    keyField: 'provinceCode',
    labelField: 'provinceName',
    cols: [
      { k: 'provinceCode', l: 'Mã tỉnh' },
      { k: 'provinceName', l: 'Tên tỉnh/TP' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  district: {
    title: 'Chọn Quận / Huyện',
    fetch: lookups.districts,
    keyField: 'districtCode',
    labelField: 'districtName',
    cols: [
      { k: 'districtCode', l: 'Mã huyện' },
      { k: 'districtName', l: 'Tên quận/huyện' },
      { k: 'provinceCode', l: 'Mã tỉnh' },
    ]
  },
  ward: {
    title: 'Chọn Phường / Xã',
    fetch: lookups.wards,
    keyField: 'wardCode',
    labelField: 'wardName',
    cols: [
      { k: 'wardCode', l: 'Mã xã' },
      { k: 'wardName', l: 'Tên phường/xã' },
      { k: 'districtCode', l: 'Mã huyện' },
    ]
  },
  area: {
    title: 'Chọn Khu vực',
    fetch: lookups.areas,
    keyField: 'areaCode',
    labelField: 'areaName',
    cols: [
      { k: 'areaCode', l: 'Mã khu vực' },
      { k: 'areaName', l: 'Tên khu vực' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  marketArea: {
    title: 'Chọn Vùng thị trường',
    fetch: lookups.marketAreas,
    keyField: 'marketAreaCode',
    labelField: 'marketAreaName',
    cols: [
      { k: 'marketAreaCode', l: 'Mã vùng TT' },
      { k: 'marketAreaName', l: 'Tên vùng thị trường' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  customerType: {
    title: 'Chọn Loại khách hàng',
    fetch: lookups.customerTypes,
    keyField: 'customerType',
    labelField: 'customerTypeName',
    cols: [
      { k: 'customerType', l: 'Mã loại' },
      { k: 'customerTypeName', l: 'Tên loại khách hàng' },
    ]
  },
  customerGroup: {
    title: 'Chọn Nhóm khách hàng',
    fetch: lookups.customerGroups,
    keyField: 'customerGrpCode',
    labelField: 'customerGrpName',
    cols: [
      { k: 'customerGrpCode', l: 'Mã nhóm' },
      { k: 'customerGrpName', l: 'Tên nhóm khách hàng' },
    ]
  },
  customerSource: {
    title: 'Chọn Nguồn khách hàng',
    fetch: lookups.customerSources,
    keyField: 'customerSourceCode',
    labelField: 'customerSourceName',
    cols: [
      { k: 'customerSourceCode', l: 'Mã nguồn' },
      { k: 'customerSourceName', l: 'Tên nguồn khách hàng' },
    ]
  },
  productGroup: {
    title: 'Chọn Nhóm sản phẩm',
    fetch: lookups.productGroups,
    keyField: 'productGrpCode',
    labelField: 'productGrpName',
    cols: [
      { k: 'productGrpCode', l: 'Mã nhóm SP' },
      { k: 'productGrpName', l: 'Tên nhóm SP' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  brand: {
    title: 'Chọn Thương hiệu',
    fetch: lookups.brands,
    keyField: 'brandCode',
    labelField: 'brandName',
    cols: [
      { k: 'brandCode', l: 'Mã thương hiệu' },
      { k: 'brandName', l: 'Tên thương hiệu' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  model: {
    title: 'Chọn Model sản phẩm',
    fetch: lookups.models,
    keyField: 'modelCode',
    labelField: 'modelName',
    cols: [
      { k: 'modelCode', l: 'Mã Model' },
      { k: 'modelName', l: 'Tên Model' },
      { k: 'brandCode', l: 'Thương hiệu' },
    ]
  },
  spec: {
    title: 'Chọn Quy cách sản phẩm',
    fetch: lookups.specs,
    keyField: 'specCode',
    labelField: 'specName',
    cols: [
      { k: 'specCode', l: 'Mã quy cách' },
      { k: 'specName', l: 'Tên quy cách' },
      { k: 'modelCode', l: 'Model' },
    ]
  },
  unit: {
    title: 'Chọn Đơn vị tính',
    fetch: lookups.units,
    keyField: 'unitCode',
    labelField: 'unitName',
    cols: [
      { k: 'unitCode', l: 'Mã ĐVT' },
      { k: 'unitName', l: 'Tên đơn vị' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  vatRate: {
    title: 'Chọn Thuế suất VAT',
    fetch: lookups.vatRates,
    keyField: 'vatRateCode',
    labelField: 'vatDesc',
    cols: [
      { k: 'vatRateCode', l: 'Mã VAT' },
      { k: 'vatRate', l: 'Thuế suất (%)' },
      { k: 'vatDesc', l: 'Mô tả' },
    ]
  },
  promotion: {
    title: 'Chọn Chương trình khuyến mãi',
    fetch: lookups.promotions,
    keyField: 'prmCodeSys',
    labelField: 'prmName',
    cols: [
      { k: 'prmCodeSys', l: 'Mã hệ thống' },
      { k: 'prmCode', l: 'Mã CT' },
      { k: 'prmName', l: 'Tên chương trình' },
      { k: 'prmStatus', l: 'TT' },
    ]
  },
  cte: {
    title: 'Chọn Sự kiện truy xuất CTE',
    fetch: lookups.ctes,
    keyField: 'cteCode',
    labelField: 'cteDesc',
    cols: [
      { k: 'cteCode', l: 'Mã CTE' },
      { k: 'cteDesc', l: 'Mô tả sự kiện' },
      { k: 'tplVECode', l: 'Mẫu hiển thị' },
    ]
  },
  kde: {
    title: 'Chọn Trường dữ liệu truy xuất KDE',
    fetch: lookups.kdes,
    keyField: 'kdeCode',
    labelField: 'kdeDesc',
    cols: [
      { k: 'kdeCode', l: 'Mã KDE' },
      { k: 'kdeDesc', l: 'Mô tả' },
      { k: 'dataType', l: 'Kiểu DL' },
    ]
  },
  gln: {
    title: 'Chọn Mã địa điểm toàn cầu GLN',
    fetch: lookups.glns,
    keyField: 'glnCode',
    labelField: 'glnName',
    cols: [
      { k: 'glnCode', l: 'Mã GLN' },
      { k: 'glnName', l: 'Tên địa điểm' },
    ]
  },
  nnt: {
    title: 'Chọn Tổ chức / Doanh nghiệp',
    fetch: lookups.nnts,
    keyField: 'mst',
    labelField: 'nntFullName',
    cols: [
      { k: 'mst', l: 'MST' },
      { k: 'nntFullName', l: 'Tên tổ chức' },
      { k: 'orgID', l: 'Mã đơn vị' },
    ]
  },
  sysUser: {
    title: 'Chọn Người dùng',
    fetch: lookups.sysUsers,
    keyField: 'userCode',
    labelField: 'userName',
    cols: [
      { k: 'userCode', l: 'Tài khoản' },
      { k: 'userName', l: 'Họ tên' },
      { k: 'eMail', l: 'Email' },
      { k: 'organCode', l: 'Đơn vị' },
    ]
  },
  sysGroup: {
    title: 'Chọn Nhóm quyền',
    fetch: lookups.sysGroups,
    keyField: 'groupCode',
    labelField: 'groupName',
    cols: [
      { k: 'groupCode', l: 'Mã nhóm' },
      { k: 'groupName', l: 'Tên nhóm' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
}

export function PopupPickerModal({ type, multi = false, onSelect, onClose, title }) {
  const cfg = PICKER_CONFIGS[type]
  const [q, setQ] = useState('')
  const [rows, setRows] = useState([])
  const [loading, setLoading] = useState(true)
  const [err, setErr] = useState('')
  const [picked, setPicked] = useState({})

  const load = async (kw = q) => {
    if (!cfg) return
    setLoading(true); setErr('')
    try {
      const r = await cfg.fetch(kw)
      setRows(r.items || [])
    } catch (e) { setErr(e.message) }
    finally { setLoading(false) }
  }
  useEffect(() => { load('') }, [type])

  const toggle = (row) => {
    const k = String(getPropCI(row, cfg.keyField) ?? '')
    setPicked(prev => {
      const next = { ...prev }
      if (next[k]) delete next[k]
      else next[k] = row
      return next
    })
  }

  const confirmMulti = () => {
    const arr = Object.values(picked)
    if (arr.length > 0) onSelect(arr)
    onClose()
  }

  if (!cfg) return null

  return (
    <Modal
      title={title || cfg.title}
      size="wide"
      top
      onClose={onClose}
      footer={multi ? (
        <>
          <span className="muted" style={{ marginRight: 'auto' }}>Đã chọn: <b>{Object.keys(picked).length}</b> dòng</span>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="button" className="btn" disabled={Object.keys(picked).length === 0} onClick={confirmMulti}>
            Áp dụng ({Object.keys(picked).length})
          </button>
        </>
      ) : null}
    >
      <div className="toolbar">
        <input
          style={{ flex: 1 }}
          placeholder="Nhập mã / tên để lọc nhanh..."
          value={q}
          onChange={e => setQ(e.target.value)}
          onKeyDown={e => e.key === 'Enter' && load(q)}
          autoFocus
        />
        <button type="button" className="btn sm" onClick={() => load(q)}>Tìm kiếm</button>
      </div>
      {err && <Flash msg={{ ok: false, text: err }} />}
      <div className="table-wrap" style={{ maxHeight: 420, overflowY: 'auto' }}>
        <table>
          <thead>
            <tr>
              {multi && <th style={{ width: 34 }}>Chọn</th>}
              {cfg.cols.map(c => <th key={c.k}>{c.l}</th>)}
              {!multi && <th style={{ width: 76 }}>Thao tác</th>}
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={cfg.cols.length + 1} className="muted center" style={{ padding: 18 }}>Đang tải dữ liệu...</td></tr>}
            {!loading && rows.length === 0 && <tr><td colSpan={cfg.cols.length + 1} className="muted center" style={{ padding: 18 }}>Không có dữ liệu phù hợp.</td></tr>}
            {!loading && rows.map((row, idx) => {
              const kv = String(getPropCI(row, cfg.keyField) ?? idx)
              const isSel = Boolean(picked[kv])
              return (
                <tr key={kv + '_' + idx} className="clickable" onClick={() => multi ? toggle(row) : (onSelect(row), onClose())}>
                  {multi && <td className="center"><input type="checkbox" checked={isSel} onChange={() => toggle(row)} onClick={e => e.stopPropagation()} /></td>}
                  {cfg.cols.map(c => <td key={c.k} className={c.k === cfg.keyField ? 'mono' : ''}>{String(getPropCI(row, c.k) ?? '—')}</td>)}
                  {!multi && (
                    <td>
                      <button type="button" className="btn xs" onClick={e => { e.stopPropagation(); onSelect(row); onClose() }}>Chọn</button>
                    </td>
                  )}
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
    </Modal>
  )
}

export function PickerField({ label, type, value, onChange, onPickRow, placeholder, required, readOnly }) {
  const [open, setOpen] = useState(false)
  const cfg = PICKER_CONFIGS[type]
  return (
    <div>
      {label && <label>{label}{required && <span style={{ color: 'var(--danger)' }}> *</span>}</label>}
      <div className="picker-box">
        <input
          value={value ?? ''}
          onChange={e => onChange(e.target.value)}
          placeholder={placeholder || `Nhập hoặc chọn ${label || type}...`}
          readOnly={readOnly}
          required={required}
        />
        <button type="button" className="btn ghost sm" title={`Mở popup chọn ${cfg?.title || type}`} onClick={() => setOpen(true)}>
          Chọn
        </button>
      </div>
      {open && (
        <PopupPickerModal
          type={type}
          onClose={() => setOpen(false)}
          onSelect={(row) => {
            const val = getPropCI(row, cfg.keyField) ?? ''
            onChange(String(val))
            if (onPickRow) onPickRow(row)
          }}
        />
      )}
    </div>
  )
}
