import React, { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, exportRowsCsv, fmtDateTime, fmtMoney, fmtNum } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

/**
 * Trang quản lý Phiếu xuất kho đa dòng, gán tem QR và Xuất chéo kho đại lý.
 * Mở chi tiết & tạo mới toàn màn hình tại #/inventory-out/new và #/inventory-out/:id.
 */
export default function InventoryOutPage() {
  const nav = useNavigate()
  const [tab, setTab] = useState('out')
  const [rows, setRows] = useState([])
  const [crossRows, setCrossRows] = useState([])
  const [filter, setFilter] = useState({ ifInvOutNo: '', invCodeOut: '', customerCode: '', status: '' })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  const load = async (f = filter) => {
    setLoading(true)
    try {
      const r = await api.inventoryOuts(f)
      setRows(r.items)
      setPage(1)
    } catch (e) { flash(false, e.message) }
    finally { setLoading(false) }
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    title: tab === 'cross' ? 'Xuất chéo đa kho Đại lý' : 'Phiếu xuất kho & Phân phối ĐL',
    onExcel: () => tab === 'cross'
      ? api.exportScreenExcel({
          title: 'Bảng Kê Phân bổ Xuất chéo Kho Đại lý',
          subtitle: `${crossRows.length} dòng xuất chéo`,
          fileName: 'MiniStamp-XuatCheoKho',
          columns: [
            { key: 'iF_InvOutNo', label: 'Số phiếu xuất' },
            { key: 'productCodeRoot', label: 'Mã hàng gốc' },
            { key: 'mp_root_ProductName', label: 'Tên hàng' },
            { key: 'invCodeOutActual', label: 'Kho xuất thực tế' },
            { key: 'qtyOut', label: 'SL xuất' },
            { key: 'valOutAfterDesc', label: 'Thành tiền' },
          ],
          rows: crossRows,
        })
      : api.exportScreenExcel({
          title: 'Danh sách Phiếu xuất kho Tem & Hàng hóa',
          subtitle: `${rows.length} phiếu xuất`,
          fileName: 'MiniStamp-PhieuXuatKho',
          columns: [
            { key: 'iF_InvOutNo', label: 'Số phiếu xuất' },
            { key: 'invCodeOut', label: 'Kho xuất' },
            { key: 'invOutType', label: 'Loại xuất' },
            { key: 'customerCode', label: 'Đại lý / KH' },
            { key: 'totalValOutAfterDesc', label: 'Tổng tiền' },
            { key: 'iF_InvOutStatus', label: 'Trạng thái' },
          ],
          rows,
        }),
    onPdf: () => tab === 'cross'
      ? api.exportScreenPdf({
          title: 'Bảng Kê Phân bổ Xuất chéo Kho Đại lý',
          subtitle: `${crossRows.length} dòng xuất chéo`,
          fileName: 'MiniStamp-XuatCheoKho',
          columns: [
            { key: 'iF_InvOutNo', label: 'Số phiếu xuất' },
            { key: 'productCodeRoot', label: 'Mã hàng' },
            { key: 'invCodeOutActual', label: 'Kho xuất' },
            { key: 'qtyOut', label: 'SL xuất' },
            { key: 'iF_InvOutStatusDtl', label: 'Trạng thái' },
          ],
          rows: crossRows,
        })
      : api.exportScreenPdf({
          title: 'Danh sách Phiếu xuất kho Tem & Hàng hóa',
          subtitle: `${rows.length} phiếu xuất`,
          fileName: 'MiniStamp-PhieuXuatKho',
          columns: [
            { key: 'iF_InvOutNo', label: 'Số phiếu xuất' },
            { key: 'invCodeOut', label: 'Kho xuất' },
            { key: 'invOutType', label: 'Loại xuất' },
            { key: 'customerCode', label: 'Đại lý / KH' },
            { key: 'iF_InvOutStatus', label: 'Trạng thái' },
          ],
          rows,
        }),
  }, [tab, rows, crossRows])

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Phiếu xuất kho · Xuất chéo &amp; Phân phối Đại lý</h2>
            <div className="muted">
              Chứng từ xuất kho đa dòng, gán mã QR xuất kho, phê duyệt và xuất chéo đa kho · Nhấp đúp dòng bất kỳ hoặc bấm Xem chi tiết để mở màn hình đầy đủ
            </div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('PhieuXuatKho.csv', rows)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => nav('/inventory-out/new')}>+ Tạo phiếu mới</button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="tabs">
          <button type="button" className={`tab-btn ${tab === 'out' ? 'active' : ''}`} onClick={() => setTab('out')}>1. Danh sách Phiếu xuất kho ({rows.length})</button>
          <button type="button" className={`tab-btn ${tab === 'cross' ? 'active' : ''}`} onClick={() => setTab('cross')}>2. Xuất chéo đa kho</button>
        </div>

        {tab === 'cross' ? <ExportCrossTab flash={flash} onRowsChange={setCrossRows} outRows={rows} /> : (
          <>
            <div className="filter-bar">
              <div className="f-item">
                <label>Số phiếu xuất</label>
                <input
                  value={filter.ifInvOutNo}
                  onChange={e => setFilter({ ...filter, ifInvOutNo: e.target.value })}
                  onKeyDown={e => e.key === 'Enter' && load(filter)}
                  placeholder="PXK..."
                />
              </div>
              <div className="f-item" style={{ minWidth: 185 }}>
                <PickerField label="Kho xuất" type="inventory" value={filter.invCodeOut} onChange={v => setFilter({ ...filter, invCodeOut: v })} />
              </div>
              <div className="f-item" style={{ minWidth: 185 }}>
                <PickerField label="Đại lý / KH" type="customer" value={filter.customerCode} onChange={v => setFilter({ ...filter, customerCode: v })} />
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
              <button type="button" className="btn gray sm" onClick={() => { const nf = { ifInvOutNo: '', invCodeOut: '', customerCode: '', status: '' }; setFilter(nf); load(nf) }}>Làm mới</button>
            </div>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Số phiếu xuất</th>
                    <th>Kho xuất</th>
                    <th>Loại xuất</th>
                    <th>Đại lý / Khách hàng</th>
                    <th>Khu vực</th>
                    <th>Ngày tạo</th>
                    <th className="right">Tổng tiền</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {loading && <tr><td colSpan={9} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
                  {!loading && rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 20 }}>Chưa có phiếu xuất kho.</td></tr>}
                  {!loading && rows.slice((page - 1) * pageSize, page * pageSize).map(r => (
                    <tr
                      key={r.id}
                      className="clickable"
                      data-no-row-detail="true"
                      title="Nhấp đúp để mở màn hình chi tiết phiếu xuất kho"
                      onDoubleClick={() => nav(`/inventory-out/${r.id}`)}
                    >
                      <td className="mono">
                        <Link
                          to={`/inventory-out/${r.id}`}
                          style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}
                        >
                          {r.iF_InvOutNo}
                        </Link>
                      </td>
                      <td>
                        <div className="mono" style={{ fontWeight: 600 }}>{r.invCodeOut}</div>
                        {r.mii_InvName && <div className="muted" style={{ fontSize: 11.5 }}>{r.mii_InvName}</div>}
                      </td>
                      <td>{r.miot_InvOutTypeName || r.invOutType || '—'}</td>
                      <td>
                        <div style={{ fontWeight: 600 }}>{r.customerCode || '—'}</div>
                        {r.mct_CustomerName && <div className="muted" style={{ fontSize: 11.5 }}>{r.mct_CustomerName}</div>}
                      </td>
                      <td className="mono">{r.areaCode || r.shippingAreaCode || '—'}</td>
                      <td>{fmtDateTime(r.createDTimeUTC)}</td>
                      <td className="right mono"><b>{fmtMoney(r.totalValOutAfterDesc ?? r.totalValOut)}</b></td>
                      <td><StatusBadge value={r.iF_InvOutStatus} /></td>
                      <td>
                        <button
                          type="button"
                          className="btn ghost xs"
                          onClick={e => { e.stopPropagation(); nav(`/inventory-out/${r.id}`) }}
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
          </>
        )}
      </div>
    </div>
  )
}

function ExportCrossTab({ flash, onRowsChange, outRows = [] }) {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [q, setQ] = useState('')
  const [showCreate, setShowCreate] = useState(false)

  const load = async (kw = q) => {
    try {
      const r = await api.exportCrossCovers({ q: kw })
      const items = r.items || []
      setRows(items)
      onRowsChange?.(items)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load() }, [])

  const openReceipt = (invOutNo) => {
    const found = outRows.find(x => x.iF_InvOutNo === invOutNo)
    if (found?.id) nav(`/inventory-out/${found.id}`)
  }

  return (
    <div>
      <div className="toolbar">
        <input style={{ minWidth: 240 }} placeholder="Tìm theo mã hàng / tên hàng xuất chéo..." value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && load()} />
        <button type="button" className="btn gray sm" onClick={() => load()}>Tìm kiếm</button>
        <div className="sp" />
        <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('XuatCheoKho.csv', rows)}>Xuất CSV</button>
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo dòng xuất chéo</button>
      </div>
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Số phiếu xuất</th>
              <th>Mã hàng gốc</th>
              <th>Tên hàng hóa</th>
              <th>Kho xuất thực tế</th>
              <th className="right">SL đặt</th>
              <th className="right">SL xuất</th>
              <th className="right">Thành tiền sau CK</th>
              <th>Trạng thái</th>
              <th>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={9} className="center muted" style={{ padding: 18 }}>Chưa có dòng xuất chéo kho.</td></tr>}
            {rows.map(c => {
              const matchedOut = outRows.find(x => x.iF_InvOutNo === c.iF_InvOutNo)
              return (
                <tr
                  key={c.id}
                  className={matchedOut ? 'clickable' : undefined}
                  data-no-row-detail="true"
                  onDoubleClick={() => openReceipt(c.iF_InvOutNo)}
                >
                  <td className="mono">
                    {matchedOut ? (
                      <Link to={`/inventory-out/${matchedOut.id}`} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                        {c.iF_InvOutNo}
                      </Link>
                    ) : <b>{c.iF_InvOutNo}</b>}
                  </td>
                  <td className="mono">{c.productCodeRoot}</td>
                  <td>{c.mp_root_ProductName || '—'}</td>
                  <td className="mono">{c.invCodeOutActual || c.listInvCodeOutActual || '—'}</td>
                  <td className="right">{fmtNum(c.qty)}</td>
                  <td className="right"><b>{fmtNum(c.qtyOut)}</b></td>
                  <td className="right">{fmtMoney(c.valOutAfterDesc)}</td>
                  <td><StatusBadge value={c.iF_InvOutStatusDtl} /></td>
                  <td>
                    {matchedOut ? (
                      <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); nav(`/inventory-out/${matchedOut.id}`) }}>
                        Mở phiếu
                      </button>
                    ) : <span className="muted">—</span>}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>

      {showCreate && (
        <ExportCrossCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={(no) => { setShowCreate(false); flash(true, `Đã lưu phân bổ xuất chéo cho phiếu ${no}!`); load() }}
        />
      )}
    </div>
  )
}

function ExportCrossCreateModal({ onClose, onSaved }) {
  const [invOutNo, setInvOutNo] = useState('')
  const [lines, setLines] = useState([{ productCodeRoot: '', invCodeOutActual: 'KHO.TONG', unitCode: 'BAO', qty: 10, qtyOut: 5, upOut: 265000, upOutDesc: 0, remark: '' }])
  const [picker, setPicker] = useState(null)
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  const setLine = (idx, patch) => setLines(prev => prev.map((l, i) => i === idx ? { ...l, ...patch } : l))

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!invOutNo.trim()) return setErr('Vui lòng chọn Phiếu xuất kho (trạng thái Chờ duyệt).')
    const valid = lines.filter(l => l.productCodeRoot.trim() && Number(l.qty) > 0 && Number(l.qtyOut) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng hàng hóa xuất chéo hợp lệ.')
    setSaving(true)
    try {
      await api.exportCrossSave({
        IF_InvOutNo: invOutNo.trim(),
        ReplaceAll: false,
        Lines: valid.map(l => ({
          ProductCodeRoot: l.productCodeRoot.trim(),
          InvCodeOutActual: l.invCodeOutActual.trim() || 'KHO.TONG',
          UnitCode: l.unitCode || 'CAI',
          Qty: Number(l.qty),
          QtyOut: Number(l.qtyOut),
          UPOut: Number(l.upOut) || 0,
          UPOutDesc: Number(l.upOutDesc) || 0,
          Remark: l.remark || undefined,
        }))
      })
      onSaved(invOutNo.trim())
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo / Cập nhật Phân bổ Xuất chéo Kho" size="xl" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="exp-cross-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu Xuất chéo'}</button>
      </>
    }>
      <form id="exp-cross-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <PickerField
            label="Số phiếu xuất kho (Chờ duyệt)"
            type="inventoryOut"
            required
            value={invOutNo}
            onChange={setInvOutNo}
            placeholder="Chọn phiếu xuất PENDING..."
          />
        </div>
        <div className="section-h">
          <span>Danh sách hàng xuất chéo ({lines.length} dòng)</span>
          <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, { productCodeRoot: '', invCodeOutActual: 'KHO.TONG', unitCode: 'BAO', qty: 10, qtyOut: 5, upOut: 265000, upOutDesc: 0, remark: '' }])}>+ Thêm dòng</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>#</th>
                <th style={{ minWidth: 170 }}>Mã hàng gốc *</th>
                <th style={{ width: 130 }}>Kho xuất thực tế</th>
                <th style={{ width: 80 }}>SL đặt</th>
                <th style={{ width: 80 }}>SL xuất</th>
                <th style={{ width: 115 }}>Đơn giá</th>
                <th style={{ width: 100 }}>Giảm giá</th>
                <th style={{ width: 42 }}></th>
              </tr>
            </thead>
            <tbody>
              {lines.map((l, idx) => (
                <tr key={idx}>
                  <td className="center">{idx + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input value={l.productCodeRoot} onChange={e => setLine(idx, { productCodeRoot: e.target.value })} placeholder="Mã SP..." />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker(idx)}>…</button>
                    </div>
                  </td>
                  <td><input value={l.invCodeOutActual} onChange={e => setLine(idx, { invCodeOutActual: e.target.value })} /></td>
                  <td><input type="number" min="1" value={l.qty} onChange={e => setLine(idx, { qty: e.target.value })} /></td>
                  <td><input type="number" min="1" value={l.qtyOut} onChange={e => setLine(idx, { qtyOut: e.target.value })} /></td>
                  <td><input type="number" min="0" value={l.upOut} onChange={e => setLine(idx, { upOut: e.target.value })} /></td>
                  <td><input type="number" min="0" value={l.upOutDesc} onChange={e => setLine(idx, { upOutDesc: e.target.value })} /></td>
                  <td><button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, i) => i !== idx))}>×</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
      {picker !== null && (
        <PopupPickerModal
          type="stockProduct"
          onClose={() => setPicker(null)}
          onSelect={(sel) => setLine(picker, {
            productCodeRoot: getPropCI(sel, 'productCode') || getPropCI(sel, 'code') || '',
            unitCode: getPropCI(sel, 'unitCode') || 'CAI',
            upOut: Number(getPropCI(sel, 'upSell') ?? 200000),
          })}
        />
      )}
    </Modal>
  )
}
