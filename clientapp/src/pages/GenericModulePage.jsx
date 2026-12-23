import React, { useEffect, useMemo, useRef, useState } from 'react'
import { useParams } from 'react-router-dom'
import { api, exportRowsCsv, fmtNum } from '../api'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'
import { Flash, Modal, Pager, PickerField, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

function splitMediaList(raw = '') {
  const s = String(raw || '').trim()
  if (!s) return []
  return s.split(/(?:\r?\n|;\s*(?=https?:|data:|\/)|(?<!base64),\s*(?=https?:|data:|\/))/i).map(x => x.trim()).filter(Boolean)
}

const cleanTitle = (t = '') => String(t).replace(/\s*\([^)]*\)\s*$/, '').trim()

const ACTION_LABELS_VI = {
  approve: 'Duyệt',
  cancel: 'Hủy',
  allocate: 'Cấp số',
  sign: 'Ký số',
  'send-mail': 'Gửi email',
  read: 'Đánh dấu đã đọc',
}

function translateActionLabel(act = '') {
  return ACTION_LABELS_VI[String(act).toLowerCase()] || act
}

const COL_LABELS_VI = {
  // Khóa & hệ thống
  id: 'ID',
  code: 'Mã',
  name: 'Tên',
  title: 'Tiêu đề',
  description: 'Mô tả',
  remark: 'Ghi chú',
  note: 'Ghi chú',
  status: 'Trạng thái',
  flagactive: 'Trạng thái',
  so_flagactive: 'Trạng thái',
  flagstatistic: 'Tính thống kê',
  flagin_out: 'Cho phép N/X',
  flagdealer: 'Là đại lý',
  flaglist: 'Danh sách',
  flagquery: 'Truy vấn',
  flagbg: 'Chạy nền',
  flagpin: 'Có mã PIN',
  flagng: 'Hàng lỗi NG',
  flagsysadmin: 'Quản trị HT',
  flagcompleted: 'Hoàn tất',
  flagbroken: 'Hỏng',
  blockstatus: 'Trạng thái khóa',
  orgid: 'Mã tổ chức',
  networkid: 'Mã mạng',
  mst: 'Mã số thuế',
  // Thời gian & người thao tác
  createdat: 'Ngày tạo',
  updatedat: 'Cập nhật cuối',
  createdtimeutc: 'Ngày tạo',
  createdtime: 'Ngày tạo',
  createdby: 'Người tạo',
  createby: 'Người tạo',
  ludtimeutc: 'Cập nhật cuối',
  ludtime: 'Cập nhật cuối',
  luby: 'Người cập nhật',
  apprdtimeutc: 'Ngày duyệt',
  apprdtime: 'Ngày duyệt',
  apprby: 'Người duyệt',
  logludtimeutc: 'Cập nhật cuối',
  logludtime: 'Cập nhật cuối',
  logluby: 'Người cập nhật',
  productiondate: 'Ngày sản xuất',
  expireddate: 'Hạn sử dụng',
  effdateprogramstart: 'CT từ ngày',
  effdateprogramend: 'CT đến ngày',
  effdatepointstart: 'Đổi điểm từ',
  effdatepointend: 'Đổi điểm đến',
  invoicedate: 'Ngày hóa đơn',
  notifydtimeutc: 'Thời gian gửi',
  eventdtimeutc: 'Thời gian sự kiện',
  // Nhập / Xuất thành phẩm & Kho
  if_invinfgno: 'Số phiếu nhập TP',
  invinfgno: 'Số phiếu nhập TP',
  if_invinfgstatus: 'Trạng thái phiếu',
  if_invinfgstatusdtl: 'Trạng thái dòng',
  if_invoutfgno: 'Số phiếu xuất TP',
  invoutfgno: 'Số phiếu xuất TP',
  if_invoutfgstatus: 'Trạng thái phiếu',
  if_invoutfgstatusdtl: 'Trạng thái dòng',
  if_invinno: 'Số phiếu nhập kho',
  if_invoutno: 'Số phiếu xuất kho',
  formintype: 'Hình thức nhập',
  formouttype: 'Hình thức xuất',
  invintype: 'Loại nhập kho',
  invintypename: 'Tên loại nhập kho',
  invouttype: 'Loại xuất kho',
  invouttypename: 'Tên loại xuất kho',
  invfouttype: 'Phân loại xuất',
  dlcode: 'Mã đại lý',
  agentcode: 'Mã đại lý',
  pmtype: 'Hình thức thanh toán',
  invcode: 'Mã kho',
  invname: 'Tên kho',
  invtype: 'Loại kho',
  invtypename: 'Tên loại kho',
  invleveltype: 'Cấp kho',
  invleveltypename: 'Tên cấp kho',
  invcodeparent: 'Kho cha',
  invcodein: 'Kho nhập',
  invcodeinactual: 'Kho nhập thực tế',
  invcodeout: 'Kho xuất',
  invcodeoutactual: 'Kho xuất thực tế',
  invaddress: 'Địa chỉ kho',
  invcontactname: 'Thủ kho',
  invcontactphone: 'SĐT thủ kho',
  invcontactemail: 'Email thủ kho',
  plateno: 'Biển số xe',
  moocno: 'Số rơ-moóc',
  drivername: 'Tên tài xế',
  driverphoneno: 'SĐT tài xế',
  // Sản phẩm, Lô, Serial, Tồn kho
  productcode: 'Mã sản phẩm',
  productcodeuser: 'Mã SP hiển thị',
  productcodeparent: 'Mã SP cha',
  productcodebase: 'Mã SP gốc',
  productname: 'Tên sản phẩm',
  producttype: 'Loại sản phẩm',
  productgrpcode: 'Mã nhóm SP',
  productgrpname: 'Tên nhóm SP',
  productgrpcodeparent: 'Nhóm SP cha',
  productbarcode: 'Mã vạch',
  productorigin: 'Xuất xứ',
  partcode: 'Mã thành phẩm',
  partname: 'Tên thành phẩm',
  brandcode: 'Mã thương hiệu',
  brandname: 'Tên thương hiệu',
  modelcode: 'Mã Model',
  modelname: 'Tên Model',
  speccode: 'Mã quy cách',
  specname: 'Tên quy cách',
  unitcode: 'Đơn vị tính',
  unitcodeuser: 'Mã ĐVT hiển thị',
  unitname: 'Tên đơn vị tính',
  defaultunitcode: 'ĐVT mặc định',
  vatratecode: 'Mã thuế VAT',
  vatrate: 'Thuế suất (%)',
  vatdesc: 'Mô tả thuế',
  upbuy: 'Giá mua',
  upsell: 'Giá bán',
  qty: 'Số lượng',
  totalqty: 'Tổng số lượng',
  qtytotalok: 'SL tồn đạt',
  qtyavailok: 'SL khả dụng',
  qtyblockok: 'SL tạm giữ',
  qtyng: 'SL lỗi NG',
  qtyserial: 'SL Serial',
  lotno: 'Số lô',
  productlotno: 'Số lô SX',
  serialno: 'Số Serial',
  boxno: 'Số thùng',
  qrcode: 'Mã QR',
  qrid: 'Mã QR',
  idno: 'Mã định danh tem',
  gtin: 'Mã GTIN',
  manufacturer: 'Nhà sản xuất',
  warrantymonths: 'Bảo hành (tháng)',
  // Tem in
  printtempcode: 'Mã mẫu tem',
  printtempname: 'Tên mẫu tem',
  printtempstatus: 'Trạng thái mẫu',
  stampmaterial: 'Chất liệu tem',
  stamptype: 'Loại tem',
  temptype: 'Kiểu mẫu',
  // Khách hàng, Đại lý, Địa bàn, Sự kiện
  customercode: 'Mã khách hàng',
  customername: 'Tên khách hàng',
  customertype: 'Loại khách hàng',
  customertypename: 'Tên loại KH',
  customertypedesc: 'Mô tả loại KH',
  customergrpcode: 'Mã nhóm KH',
  customergrpname: 'Tên nhóm KH',
  customersourcecode: 'Mã nguồn KH',
  customersourcename: 'Tên nguồn KH',
  customermobilephone: 'Di động',
  customerphoneno: 'Điện thoại',
  customeremail: 'Email',
  customeraddress: 'Địa chỉ',
  representname: 'Người đại diện',
  areacode: 'Mã khu vực',
  areaname: 'Tên khu vực',
  areacodeparent: 'Khu vực cha',
  arealevel: 'Cấp khu vực',
  areadesc: 'Mô tả khu vực',
  marketareacode: 'Mã vùng thị trường',
  marketareaname: 'Tên vùng thị trường',
  provincecode: 'Mã Tỉnh/TP',
  provincename: 'Tên Tỉnh/TP',
  districtcode: 'Mã Quận/Huyện',
  districtname: 'Tên Quận/Huyện',
  wardcode: 'Mã Phường/Xã',
  wardname: 'Tên Phường/Xã',
  glncode: 'Mã GLN',
  glnname: 'Tên địa điểm GLN',
  glnaddress: 'Địa chỉ GLN',
  eventno: 'Số sự kiện',
  eventstatus: 'Trạng thái sự kiện',
  ctecode: 'Mã sự kiện CTE',
  ctedesc: 'Mô tả sự kiện',
  kdecode: 'Mã trường KDE',
  kdedesc: 'Mô tả trường KDE',
  datatype: 'Kiểu dữ liệu',
  refnolist: 'Nguồn tham chiếu',
  // Hóa đơn, Thông báo, Hệ thống
  invoicecode: 'Mã hóa đơn',
  invoiceno: 'Số hóa đơn',
  invoicestatus: 'Trạng thái HĐ',
  totalamount: 'Tổng tiền',
  totalvat: 'Tiền thuế VAT',
  buyername: 'Người mua',
  buyermst: 'MST người mua',
  notifycode: 'Mã thông báo',
  notifytitle: 'Tiêu đề thông báo',
  notifycontent: 'Nội dung thông báo',
  notifystatus: 'Trạng thái đọc',
  modulecode: 'Mã phân hệ',
  modulename: 'Tên phân hệ',
  solutioncode: 'Mã giải pháp',
  groupcode: 'Mã nhóm',
  groupname: 'Tên nhóm',
  usercode: 'Mã người dùng',
  username: 'Họ tên',
  email: 'Email',
  phoneno: 'Điện thoại',
  position: 'Chức vụ',
  objectcode: 'Mã chức năng',
  so_objectname: 'Tên chức năng',
  so_objecttype: 'Loại chức năng',
  so_servicecode: 'Mã dịch vụ',
  programno: 'Mã chương trình',
  programname: 'Tên chương trình',
  details: 'Danh sách chi tiết',
  master: 'Thông tin chung',
  items: 'Danh mục chi tiết',
  hlevel: 'Cấp phân cấp',
  hleveltitle: 'Tên phân cấp',
}

export function translateColName(rawKey = '') {
  if (!rawKey) return ''
  const norm = String(rawKey).trim()
  const lower = norm.toLowerCase()
  if (COL_LABELS_VI[lower]) return COL_LABELS_VI[lower]
  const stripped = lower.replace(/^(if_|mp_|mii_|so_|os_|mst_|sys_|inv_)/, '')
  if (COL_LABELS_VI[stripped]) return COL_LABELS_VI[stripped]
  // Heuristic fallback for any unknown camelCase/PascalCase property
  if (lower.endsWith('status')) return 'Trạng thái'
  if (lower.endsWith('dtimeutc') || lower.endsWith('dtime') || lower.endsWith('date')) return 'Thời gian'
  if (lower.endsWith('remark') || lower.endsWith('note')) return 'Ghi chú'
  if (lower.endsWith('qty') || lower.startsWith('qty')) return 'Số lượng'
  if (lower.endsWith('amount') || lower.endsWith('price')) return 'Số tiền'
  if (lower.endsWith('email')) return 'Email'
  if (lower.endsWith('phone') || lower.endsWith('phoneno')) return 'Điện thoại'
  if (lower.endsWith('address')) return 'Địa chỉ'
  if (lower.endsWith('name')) return 'Tên'
  if (lower.endsWith('code')) return 'Mã'
  if (lower.endsWith('no')) return 'Số chứng từ'
  if (lower.endsWith('by')) return 'Người thực hiện'
  if (lower.endsWith('desc') || lower.endsWith('description')) return 'Mô tả'
  if (lower.endsWith('type')) return 'Phân loại'
  return norm.replace(/_/g, ' ').replace(/([a-z])([A-Z])/g, '$1 $2').replace(/^./, s => s.toUpperCase())
}

function flattenItemRows(items = []) {
  return items.map(row => {
    if (row && typeof row === 'object' && row.item && typeof row.item === 'object' && !Array.isArray(row.item)) {
      return { ...row.item, hLevel: row.hLevel, hlevelTitle: row.hlevelTitle }
    }
    return row
  })
}

function detectPickerType(fieldName = '') {
  const n = fieldName.toLowerCase()
  if (n === 'productcode' || n === 'productcodeparent') return 'product'
  if (n === 'productcodeuser') return 'productUserCode'
  if (n === 'customercode') return 'customer'
  if (n === 'customercodesys') return 'customerSys'
  if (n === 'invcode' || n === 'invcodein' || n === 'invcodeout' || n === 'invcodeparent') return 'inventory'
  if (n === 'invintype') return 'invInType'
  if (n === 'invouttype') return 'invOutType'
  if (n === 'printtempcode') return 'printTemp'
  if (n === 'provincecode') return 'province'
  if (n === 'districtcode') return 'district'
  if (n === 'wardcode') return 'ward'
  if (n === 'areacode' || n === 'areacodeparent') return 'area'
  if (n === 'marketareacode') return 'marketArea'
  if (n === 'customertype') return 'customerType'
  if (n === 'customergrpcode') return 'customerGroup'
  if (n === 'customersourcecode') return 'customerSource'
  if (n === 'productgrpcode' || n === 'productgrpcodparent') return 'productGroup'
  if (n === 'brandcode') return 'brand'
  if (n === 'modelcode') return 'model'
  if (n === 'speccode') return 'spec'
  if (n === 'unitcode' || n === 'defaultunitcode') return 'unit'
  if (n === 'vatratecode') return 'vatRate'
  if (n === 'ctecode') return 'cte'
  if (n === 'kdecode') return 'kde'
  if (n === 'glncode' || n === 'glnorgcode') return 'gln'
  if (n === 'mst') return 'nnt'
  if (n === 'groupcode') return 'sysGroup'
  return null
}

export default function GenericModulePage() {
  const { moduleId } = useParams()
  const mod = useMemo(() => CATALOG_REGISTRY.find(x => x.id === moduleId) || CATALOG_REGISTRY[0], [moduleId])

  const [allRows, setAllRows] = useState([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [filters, setFilters] = useState({})
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [editModal, setEditModal] = useState(null)
  const [detailRow, setDetailRow] = useState(null)
  const [pageSize, setPageSize] = useState(15)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  useEffect(() => {
    setPage(1); setFilters({}); setMsg(null); setEditModal(null); setDetailRow(null)
  }, [mod?.id])

  const load = async (p = page, f = filters, ps = pageSize) => {
    if (!mod) return
    setLoading(true)
    try {
      const params = mod.pageBase === 0 ? { ...f, page: Math.max(0, p - 1), pageSize: ps } : f
      const r = await api.list(mod.path, params)
      const flat = flattenItemRows(r.items)
      setAllRows(flat)
      setTotal(r.total)
    } catch (e) { flash(false, e.message); setAllRows([]); setTotal(0) }
    finally { setLoading(false) }
  }

  useEffect(() => { load(page, filters, pageSize) }, [mod?.id, page, pageSize])

  const rows = useMemo(() => {
    if (mod?.pageBase === 0) return allRows
    const start = (page - 1) * pageSize
    return allRows.slice(start, start + pageSize)
  }, [allRows, page, pageSize, mod?.pageBase])

  const colDefs = useMemo(() => {
    if (mod?.columns && mod.columns.length > 0) {
      return mod.columns.map(c => ({ ...c, label: cleanTitle(c.label || translateColName(c.key)) }))
    }
    const fieldLabels = new Map()
    ;(mod?.fields || []).forEach(f => fieldLabels.set(f.name.toLowerCase(), cleanTitle(f.label || '')))
    if (allRows.length > 0) {
      const keys = Object.keys(allRows[0]).filter(k => {
        const v = allRows[0][k]
        if (v !== null && typeof v === 'object') return false
        return !['orgID', 'orgId', 'networkID', 'networkId', 'logLUDTimeUTC', 'logLUDTime', 'logLUBy', 'id'].includes(k)
      })
      return keys.map(k => ({
        key: k,
        label: fieldLabels.get(k.toLowerCase()) || translateColName(k),
      }))
    }
    return (mod?.fields || []).map(f => ({ key: f.name, label: cleanTitle(f.label || translateColName(f.name)) }))
  }, [allRows, mod])

  if (!mod) return <div className="card">Không tìm thấy phân hệ.</div>

  const getRowKey = (row) => {
    const val = getPropCI(row, mod.keyParam)
    if (val !== undefined && val !== null && val !== '') return String(val)
    const firstKey = Object.keys(row).find(k => k.toLowerCase().endsWith('code') || k.toLowerCase() === 'id')
    return firstKey ? String(row[firstKey]) : ''
  }

  const doDelete = async (row) => {
    const k = getRowKey(row)
    if (!k) return flash(false, 'Không xác định được khóa bản ghi để xóa.')
    try {
      await api.remove(mod.path, k)
      flash(true, `Đã xóa bản ghi ${k}!`)
      load(page, filters)
    } catch (e) { flash(false, e.message) }
  }

  const doAction = async (row, act) => {
    const k = getRowKey(row)
    try {
      await api.action(mod.path, k, act, {})
      flash(true, `Đã thực hiện ${act} cho ${k}!`)
      load(page, filters)
    } catch (e) { flash(false, e.message) }
  }

  const displayTitle = cleanTitle(mod.title)

  const handleExportExcel = async () => {
    if (allRows.length === 0 || colDefs.length === 0) return flash(false, 'Không có dữ liệu để xuất Excel.')
    try {
      await api.exportTableExcel({
        title: displayTitle,
        subtitle: `${mod.group} · ${allRows.length} bản ghi`,
        fileName: `${mod.id}.xlsx`,
        headers: colDefs.map(c => c.label),
        rows: allRows.map(r => colDefs.map(c => {
          const v = getPropCI(r, c.key)
          return v === null || v === undefined ? '' : String(v)
        }))
      })
    } catch (e) { flash(false, e.message) }
  }

  const handleExportPdf = async () => {
    if (allRows.length === 0 || colDefs.length === 0) return flash(false, 'Không có dữ liệu để xuất PDF.')
    try {
      await api.exportTablePdf({
        title: displayTitle,
        subtitle: `${mod.group} · ${allRows.length} bản ghi`,
        fileName: `${mod.id}.pdf`,
        headers: colDefs.map(c => c.label),
        rows: allRows.slice(0, 200).map(r => colDefs.map(c => {
          const v = getPropCI(r, c.key)
          return v === null || v === undefined ? '' : String(v)
        }))
      })
    } catch (e) { flash(false, e.message) }
  }

  useVinaPageExport({
    title: mod ? displayTitle : 'Danh mục Master',
    onExcel: () => {
      if (colDefs.length === 0) return Promise.resolve()
      return api.exportTableExcel({
        title: displayTitle,
        subtitle: `${mod.group} · ${allRows.length} bản ghi`,
        fileName: `${mod.id}.xlsx`,
        headers: colDefs.map(c => c.label),
        rows: allRows.map(r => colDefs.map(c => {
          const v = getPropCI(r, c.key)
          return v === null || v === undefined ? '' : String(v)
        }))
      })
    },
    onPdf: () => {
      if (colDefs.length === 0) return Promise.resolve()
      return api.exportTablePdf({
        title: displayTitle,
        subtitle: `${mod.group} · ${allRows.length} bản ghi`,
        fileName: `${mod.id}.pdf`,
        headers: colDefs.slice(0, 10).map(c => c.label),
        rows: allRows.slice(0, 200).map(r => colDefs.slice(0, 10).map(c => {
          const v = getPropCI(r, c.key)
          return v === null || v === undefined ? '' : String(v)
        }))
      })
    },
  }, [mod?.id, mod?.group, displayTitle, allRows, colDefs])

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">{displayTitle}</h2>
          <div className="muted">Phân hệ: {mod.group} · Tổng {fmtNum(total)} bản ghi · Nhấn vào dòng để xem chi tiết đầy đủ</div>
        </div>
        <div className="row">
          {mod.hasExport && (
            <button type="button" className="btn ghost sm" onClick={() => {
              if (!exportRowsCsv(`${mod.id}.csv`, allRows)) flash(false, 'Không có dữ liệu để xuất CSV.')
            }}>Xuất CSV</button>
          )}
          {mod.canCreate && (
            <button type="button" className="btn sm" onClick={() => {
              const init = {}
              mod.fields.forEach(f => { init[f.name] = f.defaultVal ?? (f.name.toLowerCase() === 'flagactive' ? '1' : '') })
              setEditModal({ mode: 'create', row: init })
            }}>+ Thêm mới</button>
          )}
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="filter-bar">
        {(mod.filters.length > 0 ? mod.filters : [{ name: 'q', label: 'Từ khóa', type: 'text' }]).map(fl => {
          if (fl.type === 'select' && fl.options) {
            return (
              <div className="f-item" key={fl.name}>
                <label>{fl.label}</label>
                <select value={filters[fl.name] || ''} onChange={e => setFilters(p => ({ ...p, [fl.name]: e.target.value }))}>
                  {fl.options.map((o, i) => <option key={i} value={o.value}>{o.label}</option>)}
                </select>
              </div>
            )
          }
          const ptype = detectPickerType(fl.name)
          if (ptype) {
            return (
              <div className="f-item" key={fl.name} style={{ minWidth: 190 }}>
                <PickerField label={fl.label} type={ptype} value={filters[fl.name] || ''}
                  onChange={v => setFilters(prev => ({ ...prev, [fl.name]: v }))} />
              </div>
            )
          }
          return (
            <div className="f-item" key={fl.name}>
              <label>{fl.label}</label>
              <input
                type={fl.type === 'date' ? 'date' : fl.type === 'number' ? 'number' : 'text'}
                value={filters[fl.name] || ''}
                onChange={e => setFilters(prev => ({ ...prev, [fl.name]: e.target.value }))}
                onKeyDown={e => e.key === 'Enter' && (setPage(1), load(1, filters))}
              />
            </div>
          )
        })}
        <button type="button" className="btn sm" onClick={() => { setPage(1); load(1, filters) }}>Tìm kiếm</button>
        <button type="button" className="btn gray sm" onClick={() => { setFilters({}); setPage(1); load(1, {}) }}>Làm mới</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              {colDefs.map(c => <th key={c.key}>{c.label}</th>)}
              <th>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={colDefs.length + 1} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
            {!loading && rows.length === 0 && <tr><td colSpan={colDefs.length + 1} className="center muted" style={{ padding: 20 }}>Chưa có dữ liệu.</td></tr>}
            {!loading && rows.map((row, idx) => (
              <tr key={getRowKey(row) + '_' + idx} className="clickable" onClick={() => setDetailRow(row)}>
                {colDefs.map(c => {
                  const val = getPropCI(row, c.key)
                  const kLow = c.key.toLowerCase()
                  if (c.type === 'image' || kLow === 'productimagepathlist') {
                    const firstImg = splitMediaList(val)[0]
                    return (
                      <td key={c.key}>
                        {firstImg ? (
                          <img src={firstImg} alt={getPropCI(row, 'name') || 'SP'} style={{ width: 42, height: 34, objectFit: 'cover', borderRadius: 6, border: '1px solid var(--border)', display: 'block' }} onError={e => { e.currentTarget.style.display = 'none' }} />
                        ) : <span className="muted">—</span>}
                      </td>
                    )
                  }
                  if (kLow.includes('status') || kLow === 'flagactive' || kLow === 'so_flagactive') {
                    return <td key={c.key}><StatusBadge value={val} /></td>
                  }
                  const isMono = kLow.endsWith('code') || kLow.endsWith('no') || kLow === 'mst' || kLow.endsWith('id')
                  return <td key={c.key} className={isMono ? 'mono' : ''}>{val === null || val === undefined || val === '' ? '—' : String(val)}</td>
                })}
                <td>
                  <div className="row" onClick={e => e.stopPropagation()}>
                    <button type="button" className="btn ghost xs" onClick={() => setDetailRow(row)}>Chi tiết</button>
                    {mod.canEdit && (
                      <button type="button" className="btn ghost xs" onClick={() => setEditModal({ mode: 'edit', row, key: getRowKey(row) })}>Sửa</button>
                    )}
                    {mod.actions.map(act => (
                      <button key={act} type="button" className="btn success xs" onClick={() => doAction(row, act)}>{translateActionLabel(act)}</button>
                    ))}
                    {mod.canDelete && (
                      <button type="button" className="btn danger xs" onClick={() => doDelete(row)}>Xóa</button>
                    )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={total} onPage={setPage} onPageSize={s => { setPageSize(s); setPage(1) }} />

      {detailRow && (
        <GenericDetailDrawer
          mod={mod}
          row={detailRow}
          rowKey={getRowKey(detailRow)}
          onClose={() => setDetailRow(null)}
          onEdit={() => {
            const target = detailRow
            setDetailRow(null)
            setEditModal({ mode: 'edit', row: target, key: getRowKey(target) })
          }}
          onAction={async (act) => {
            await doAction(detailRow, act)
            setDetailRow(null)
          }}
          onDelete={async () => {
            await doDelete(detailRow)
            setDetailRow(null)
          }}
        />
      )}

      {editModal && (
        <GenericEditModal
          mod={mod}
          mode={editModal.mode}
          initialRow={editModal.row}
          editKey={editModal.key}
          onClose={() => setEditModal(null)}
          onSaved={(text) => { setEditModal(null); flash(true, text); load(page, filters) }}
        />
      )}
    </div>
  )
}

const SELF_CODE_BY_MODULE = {
  'mst-customers': 'customerCode',
  'mst-inventories': 'invCode',
  'mst-inventory-types': 'invType',
  'mst-inventory-level-types': 'invLevelType',
  'mst-units': 'unitCode',
  'mst-template-nw-types': 'tplNWType',
  'mst-tpl-view-events': 'tplVECode',
  'mst-column-config-groups': 'columnConfigGrpCode',
  'mst-gov-id-types': 'govIDType',
  'mst-gov-tax-ids': 'govTaxID',
  'loyalty-programs': 'programNo',
  'temp-print-temps': 'printTempCode',
  'prd-groups': 'productGrpCode',
  'os-brands': 'brandCode',
  'os-models': 'modelCode',
  'os-specs': 'specCode',
  'os-units': 'unitCode',
  'os-vat-rates': 'vatRateCode',
  'mst-inv-in-types': 'invInType',
  'mst-inv-out-types': 'invOutType',
  'mst-ctes': 'cteCode',
  'mst-kdes': 'kdeCode',
  'mst-glns': 'glnCode',
  'mst-provinces': 'provinceCode',
  'mst-districts': 'districtCode',
  'mst-wards': 'wardCode',
  'mst-areas': 'areaCode',
  'mst-market-areas': 'marketAreaCode',
  'mst-customer-types': 'customerType',
  'mst-customer-groups': 'customerGrpCode',
  'mst-customer-sources': 'customerSourceCode',
  'sys-groups': 'groupCode',
  'mst-nnt': 'mst',
}

function GenericEditModal({ mod, mode, initialRow, editKey, onClose, onSaved }) {
  const [form, setForm] = useState(() => {
    const obj = {}
    mod.fields.forEach(f => {
      const existing = getPropCI(initialRow, f.name)
      obj[f.name] = existing !== undefined && existing !== null ? String(existing) : (f.defaultVal !== undefined ? String(f.defaultVal) : '')
    })
    return obj
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      const payload = {}
      mod.fields.forEach(f => {
        const raw = form[f.name]
        if (f.type === 'number') {
          if (raw !== '' && raw !== undefined) payload[f.name] = Number(raw)
        } else {
          if (raw !== '' || f.required) payload[f.name] = raw ?? ''
        }
      })
      if (mode === 'create') {
        await api.create(mod.path, payload)
        onSaved(`Đã thêm mới ${cleanTitle(mod.title)} thành công!`)
      } else {
        await api.update(mod.path, editKey, payload)
        onSaved(`Đã cập nhật ${cleanTitle(mod.title)} (${editKey}) thành công!`)
      }
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal
      title={`${mode === 'create' ? 'Thêm mới' : 'Cập nhật'} — ${cleanTitle(mod.title)}`}
      size="wide"
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="gen-edit-form" className="btn" disabled={saving}>
            {saving ? 'Đang lưu...' : 'Lưu dữ liệu'}
          </button>
        </>
      }
    >
      <form id="gen-edit-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          {mod.fields.map(f => {
            const isSelfCode = SELF_CODE_BY_MODULE[mod.id] === f.name
            const ptype = isSelfCode ? null : detectPickerType(f.name)
            const isKeyEdit = mode === 'edit' && f.name.toLowerCase() === mod.keyParam.toLowerCase()
            if (f.type === 'select' && f.options) {
              return (
                <div key={f.name}>
                  <label>{f.label}{f.required && <span style={{ color: 'var(--danger)' }}> *</span>}</label>
                  <select value={form[f.name] ?? ''} onChange={e => setForm(p => ({ ...p, [f.name]: e.target.value }))}>
                    {f.options.map((o, i) => <option key={i} value={o.value}>{o.label}</option>)}
                  </select>
                </div>
              )
            }
            if (ptype && !isKeyEdit) {
              return (
                <PickerField
                  key={f.name}
                  label={f.label}
                  type={ptype}
                  required={f.required}
                  value={form[f.name]}
                  onChange={v => setForm(prev => ({ ...prev, [f.name]: v }))}
                />
              )
            }
            if (f.name.toLowerCase() === 'flagactive') {
              return (
                <div key={f.name}>
                  <label>{f.label}</label>
                  <select value={form[f.name] || '1'} onChange={e => setForm(prev => ({ ...prev, [f.name]: e.target.value }))}>
                    <option value="1">Hoạt động (1)</option>
                    <option value="0">Ngưng (0)</option>
                  </select>
                </div>
              )
            }
            if (f.type === 'media-image' || f.type === 'media-file') {
              const isImg = f.type === 'media-image'
              const curVal = String(form[f.name] ?? '')
              return (
                <div key={f.name} style={{ gridColumn: '1 / -1' }}>
                  <label>{f.label}</label>
                  <div style={{ display: 'flex', gap: 8, alignItems: 'center', flexWrap: 'wrap' }}>
                    <input
                      type="text"
                      style={{ flex: 1, minWidth: 220 }}
                      placeholder={isImg ? 'Dán URL ảnh PNG/JPG hoặc chọn tệp từ máy...' : 'Dán URL Video MP4 / Tài liệu PDF hoặc chọn tệp...'}
                      value={curVal}
                      onChange={e => setForm(prev => ({ ...prev, [f.name]: e.target.value }))}
                    />
                    <label className="btn ghost sm" style={{ margin: 0, cursor: 'pointer' }}>
                      {isImg ? '+ Chọn ảnh' : '+ Chọn Video/PDF'}
                      <input
                        type="file"
                        accept={isImg ? 'image/*' : 'video/mp4,video/webm,.pdf,image/*'}
                        style={{ display: 'none' }}
                        onChange={ev => {
                          const file = ev.target.files?.[0]
                          if (!file) return
                          const rd = new FileReader()
                          rd.onload = () => setForm(prev => ({ ...prev, [f.name]: String(rd.result || '') }))
                          rd.readAsDataURL(file)
                        }}
                      />
                    </label>
                  </div>
                  {curVal && (
                    <div style={{ marginTop: 8, display: 'flex', gap: 8, flexWrap: 'wrap', alignItems: 'center' }}>
                      {isImg || curVal.startsWith('data:image/') || /\.(png|jpe?g|webp|svg)(\?|$)/i.test(curVal) ? (
                        <img src={splitMediaList(curVal)[0] || curVal} alt={f.label} style={{ maxWidth: 160, maxHeight: 110, objectFit: 'cover', borderRadius: 8, border: '1px solid var(--border)' }} />
                      ) : curVal.startsWith('data:video/') || /\.(mp4|webm|mov)(\?|$)/i.test(curVal) ? (
                        <video src={splitMediaList(curVal)[0] || curVal} controls preload="metadata" style={{ maxWidth: 280, maxHeight: 150, borderRadius: 8, background: '#0f172a' }} />
                      ) : (
                        <span className="pill mono">{curVal.slice(0, 60)}</span>
                      )}
                    </div>
                  )}
                </div>
              )
            }
            return (
              <div key={f.name}>
                <label>{f.label}{f.required && <span style={{ color: 'var(--danger)' }}> *</span>}</label>
                <input
                  type={f.type === 'date' ? 'date' : f.type === 'number' ? 'number' : 'text'}
                  step={f.type === 'number' ? 'any' : undefined}
                  required={f.required}
                  readOnly={isKeyEdit}
                  value={form[f.name] ?? ''}
                  onChange={e => setForm(prev => ({ ...prev, [f.name]: e.target.value }))}
                />
              </div>
            )
          })}
        </div>
      </form>
    </Modal>
  )
}

function GenericDetailDrawer({ mod, row, rowKey, onClose, onEdit, onAction, onDelete }) {
  const downOnBackdrop = useRef(false)
  useEffect(() => {
    const onKey = (e) => { if (e.key === 'Escape') onClose() }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [onClose])

  const labelByKey = useMemo(() => {
    const m = new Map()
    ;(mod.columns || []).forEach(c => m.set(c.key.toLowerCase(), c.label))
    ;(mod.fields || []).forEach(f => {
      if (!m.has(f.name.toLowerCase())) m.set(f.name.toLowerCase(), cleanTitle(f.label))
    })
    return m
  }, [mod])

  const scalarEntries = []
  const nestedEntries = []
  Object.entries(row || {}).forEach(([k, v]) => {
    if (v !== null && typeof v === 'object') nestedEntries.push([k, v])
    else scalarEntries.push([k, v])
  })

  return (
    <div
      className="drawer-bg"
      onMouseDown={e => { downOnBackdrop.current = e.target === e.currentTarget }}
      onClick={e => {
        if (downOnBackdrop.current && e.target === e.currentTarget) onClose?.()
        downOnBackdrop.current = false
      }}
      role="dialog"
      aria-modal="true"
      aria-label={`Chi tiết ${cleanTitle(mod.title)}`}
    >
      <div className="drawer" onMouseDown={e => e.stopPropagation()} onClick={e => e.stopPropagation()}>
        <div className="drawer-head">
          <div>
            <h2>Chi tiết — {cleanTitle(mod.title)}</h2>
            <div className="muted mono" style={{ fontSize: 12 }}>Mã bản ghi: {rowKey || '—'}</div>
          </div>
          <button type="button" className="btn gray sm" onClick={onClose}>Đóng</button>
        </div>

        <div className="drawer-body">
          {getPropCI(row, 'productImagePathList') && (
            <div style={{ marginBottom: 14, display: 'flex', gap: 8, flexWrap: 'wrap' }}>
              {splitMediaList(getPropCI(row, 'productImagePathList')).map((src, i) => (
                <img key={i} src={src} alt={getPropCI(row, 'name') || 'Ảnh sản phẩm'} style={{ maxWidth: 220, maxHeight: 160, objectFit: 'cover', borderRadius: 10, border: '1px solid var(--border)' }} onError={e => { e.currentTarget.style.display = 'none' }} />
              ))}
            </div>
          )}
          {getPropCI(row, 'productFilePathList') && (
            <div style={{ marginBottom: 14 }}>
              {splitMediaList(getPropCI(row, 'productFilePathList')).map((src, i) => (
                src.startsWith('data:video/') || /\.(mp4|webm|mov)(\?|$)/i.test(src)
                  ? <video key={i} src={src} controls preload="metadata" style={{ width: '100%', maxHeight: 210, borderRadius: 10, background: '#0f172a', marginBottom: 6 }} />
                  : <a key={i} href={src} target="_blank" rel="noreferrer" className="btn ghost xs" style={{ marginRight: 6 }}>Tài liệu đính kèm #{i + 1} ↗</a>
              ))}
            </div>
          )}
          <div className="dl">
            {scalarEntries.map(([k, v]) => {
              const lbl = labelByKey.get(k.toLowerCase()) || translateColName(k)
              const isBadge = k.toLowerCase().includes('status') || k.toLowerCase() === 'flagactive'
              const isMono = k.toLowerCase().endsWith('code') || k.toLowerCase().endsWith('no') || k.toLowerCase() === 'id'
              return (
                <div className="dl-item" key={k}>
                  <span className="k">{lbl}</span>
                  <span className={`v ${isMono ? 'mono' : ''}`}>
                    {isBadge ? <StatusBadge value={v} /> : (v === null || v === undefined || v === '' ? '—' : String(v))}
                  </span>
                </div>
              )
            })}
          </div>

          {nestedEntries.map(([k, v]) => (
            <div key={k} style={{ marginTop: 14 }}>
              <div className="section-h"><span>{translateColName(k)} {Array.isArray(v) ? `(${v.length})` : ''}</span></div>
              {Array.isArray(v) && v.length > 0 && typeof v[0] === 'object' ? (
                <div className="table-wrap">
                  <table>
                    <thead>
                      <tr>
                        {Object.keys(v[0]).filter(subK => v[0][subK] === null || typeof v[0][subK] !== 'object').slice(0, 6).map(subK => (
                          <th key={subK}>{translateColName(subK)}</th>
                        ))}
                      </tr>
                    </thead>
                    <tbody>
                      {v.slice(0, 30).map((it, i) => (
                        <tr key={i}>
                          {Object.keys(v[0]).filter(subK => v[0][subK] === null || typeof v[0][subK] !== 'object').slice(0, 6).map(subK => (
                            <td key={subK}>{it[subK] === null || it[subK] === undefined || it[subK] === '' ? '—' : String(it[subK])}</td>
                          ))}
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              ) : (
                <pre style={{ background: 'var(--surface-subtle)', border: '1px solid var(--border)', borderRadius: 8, padding: 10, fontSize: 12, overflowX: 'auto' }}>
                  {JSON.stringify(v, null, 2)}
                </pre>
              )}
            </div>
          ))}
        </div>

        <div className="drawer-foot">
          {mod.canEdit && <button type="button" className="btn sm" onClick={onEdit}>Chỉnh sửa</button>}
          {mod.actions.map(act => (
            <button key={act} type="button" className="btn success sm" onClick={() => onAction(act)}>{translateActionLabel(act)}</button>
          ))}
          {mod.canDelete && <button type="button" className="btn danger sm" onClick={onDelete}>Xóa</button>}
          <button type="button" className="btn gray sm" onClick={onClose}>Đóng</button>
        </div>
      </div>
    </div>
  )
}
