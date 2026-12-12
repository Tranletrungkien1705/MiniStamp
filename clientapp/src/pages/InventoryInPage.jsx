import React, { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, exportRowsCsv, fmtDateTime, fmtMoney, fmtNum } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Pager, PickerField, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

export default function InventoryInPage() {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [filter, setFilter] = useState({ ifInvInNo: '', invCodeIn: '', customerCode: '', status: '' })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  const load = async (f = filter) => {
    setLoading(true)
    try {
      const r = await api.inventoryIns(f)
      setRows(r.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
    finally { setLoading(false) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: 'Phiếu nhập kho Tem & Hàng hóa',
    onExcel: () => api.exportScreenExcel({
      title: 'Danh sách Phiếu nhập kho Tem & Hàng hóa',
      subtitle: `${rows.length} phiếu nhập`,
      fileName: 'MiniStamp-PhieuNhapKho',
      columns: [
        { key: 'iF_InvInNo', label: 'Số phiếu nhập' },
        { key: 'invCodeIn', label: 'Kho nhập' },
        { key: 'invInType', label: 'Loại nhập' },
        { key: 'mct_CustomerName', label: 'NCC / Nhà máy' },
        { key: 'lineCount', label: 'Số dòng SP' },
        { key: 'totalQty', label: 'Tổng SL' },
        { key: 'qrCount', label: 'Mã QR đã gán' },
        { key: 'totalValInAfterDesc', label: 'Tổng giá trị' },
        { key: 'iF_InvInStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Danh sách Phiếu nhập kho Tem & Hàng hóa',
      subtitle: `${rows.length} phiếu nhập`,
      fileName: 'MiniStamp-PhieuNhapKho',
      columns: [
        { key: 'iF_InvInNo', label: 'Số phiếu nhập' },
        { key: 'invCodeIn', label: 'Kho nhập' },
        { key: 'mct_CustomerName', label: 'NCC / Nhà máy' },
        { key: 'totalQty', label: 'Tổng SL' },
        { key: 'qrCount', label: 'SL QR' },
        { key: 'iF_InvInStatus', label: 'Trạng thái' },
      ],
      rows,
    }),
  }, [rows])

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Phiếu nhập kho Tem &amp; Hàng hóa</h2>
            <div className="muted">
              Quản lý chứng từ nhập kho đa dòng, hạn sử dụng (NSX/HSD) và danh sách mã QR từng sản phẩm · Nhấp đúp bất kỳ dòng nào hoặc bấm Xem chi tiết để mở màn hình đầy đủ
            </div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('PhieuNhapKho.csv', rows)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => nav('/inventory-in/new')}>+ Tạo phiếu mới</button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="filter-bar">
          <div className="f-item">
            <label>Số phiếu nhập</label>
            <input
              value={filter.ifInvInNo}
              onChange={e => setFilter({ ...filter, ifInvInNo: e.target.value })}
              onKeyDown={e => e.key === 'Enter' && load(filter)}
              placeholder="PNK..."
            />
          </div>
          <div className="f-item" style={{ minWidth: 185 }}>
            <PickerField label="Kho nhập" type="inventory" value={filter.invCodeIn} onChange={v => setFilter({ ...filter, invCodeIn: v })} />
          </div>
          <div className="f-item" style={{ minWidth: 185 }}>
            <PickerField label="NCC / Nhà máy" type="customer" value={filter.customerCode} onChange={v => setFilter({ ...filter, customerCode: v })} />
          </div>
          <div className="f-item">
            <label>Trạng thái</label>
            <select value={filter.status} onChange={e => setFilter({ ...filter, status: e.target.value })}>
              <option value="">Tất cả</option>
              <option value="PENDING">Chờ duyệt</option>
              <option value="APPROVE">Đã duyệt</option>
              <option value="CANCEL">Đã hủy</option>
            </select>
          </div>
          <button type="button" className="btn sm" onClick={() => load(filter)}>Tìm kiếm</button>
          <button
            type="button"
            className="btn gray sm"
            onClick={() => {
              const nf = { ifInvInNo: '', invCodeIn: '', customerCode: '', status: '' }
              setFilter(nf)
              load(nf)
            }}
          >
            Làm mới
          </button>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Số phiếu nhập</th>
                <th>Kho nhập</th>
                <th>NCC / Nhà máy</th>
                <th>Dòng SP &amp; SL nhập</th>
                <th className="center">Tem QR đã gán</th>
                <th>Ngày tạo</th>
                <th className="right">Tổng giá trị</th>
                <th>Trạng thái</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {loading && <tr><td colSpan={9} className="center muted" style={{ padding: 20 }}>Đang tải danh sách phiếu nhập kho...</td></tr>}
              {!loading && rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 20 }}>Chưa có phiếu nhập kho nào.</td></tr>}
              {!loading && rows.slice((page - 1) * pageSize, page * pageSize).map(r => (
                <tr
                  key={r.id}
                  className="clickable"
                  data-no-row-detail="true"
                  title="Nhấp đúp để mở màn hình chi tiết phiếu nhập kho"
                  onDoubleClick={() => nav(`/inventory-in/${r.id}`)}
                >
                  <td className="mono">
                    <Link
                      to={`/inventory-in/${r.id}`}
                      style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}
                    >
                      {r.iF_InvInNo}
                    </Link>
                    {r.productionBatch && <div className="muted" style={{ fontSize: 11.5 }}>Lô: {r.productionBatch}</div>}
                  </td>
                  <td>
                    <div className="mono" style={{ fontWeight: 600 }}>{r.invCodeIn}</div>
                    {r.mii_InvName && <div className="muted" style={{ fontSize: 11.5 }}>{r.mii_InvName}</div>}
                  </td>
                  <td>
                    <div>{r.mct_CustomerName || r.customerCode || '—'}</div>
                    {r.invInType && <div className="muted" style={{ fontSize: 11.5 }}>{r.miit_InvInTypeName || r.invInType}</div>}
                  </td>
                  <td>
                    <span className="pill">{fmtNum(r.lineCount || 0)} dòng · <b>{fmtNum(r.totalQty || 0)}</b> SP</span>
                  </td>
                  <td className="center">
                    <span className={`badge ${(r.qrCount || 0) > 0 ? 'info' : 'secondary'}`}>
                      <Icon name="qr" size={12} /> {fmtNum(r.qrCount || 0)} QR
                    </span>
                  </td>
                  <td>{fmtDateTime(r.createDTimeUTC || r.createDTime)}</td>
                  <td className="right mono"><b>{fmtMoney(r.totalValInAfterDesc ?? r.totalValIn)}</b></td>
                  <td><StatusBadge value={r.iF_InvInStatus} /></td>
                  <td>
                    <button
                      type="button"
                      className="btn ghost xs"
                      onClick={(e) => { e.stopPropagation(); nav(`/inventory-in/${r.id}`) }}
                    >
                      Xem chi tiết
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
      </div>
    </div>
  )
}
