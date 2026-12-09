import React, { useEffect, useState } from 'react'
import { api, exportRowsCsv, fmtDate, fmtDateTime, fmtNum, todayIso } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const emptyLine = () => ({
  productCode: '', productName: '', userUnitCode: 'BAO', userQty: 10, valConvert: 1,
  lotNo: `LOT-${todayIso().replace(/-/g, '')}`, productionDate: todayIso(), expiredDate: '', serialNo: '', remark: ''
})

export default function InventoryInPage() {
  const [rows, setRows] = useState([])
  const [filter, setFilter] = useState({ ifInvInNo: '', invCodeIn: '', customerCode: '', status: '' })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [detailId, setDetailId] = useState(null)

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
        { key: 'customerCode', label: 'NCC / Khách hàng' },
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
        { key: 'invInType', label: 'Loại nhập' },
        { key: 'customerCode', label: 'NCC / Khách hàng' },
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
            <div className="muted">Nhập kho đa dòng · Chọn Kho / Loại nhập / NCC / Hàng hóa · Quản lý Số lô SX, NSX, HSD, Serial · Duyệt / Hủy phiếu</div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('PhieuNhapKho.csv', rows)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo phiếu nhập kho</button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="filter-bar">
          <div className="f-item">
            <label>Số phiếu nhập</label>
            <input value={filter.ifInvInNo} onChange={e => setFilter({ ...filter, ifInvInNo: e.target.value })} placeholder="PNK..." />
          </div>
          <div className="f-item" style={{ minWidth: 185 }}>
            <PickerField label="Kho nhập" type="inventory" value={filter.invCodeIn} onChange={v => setFilter({ ...filter, invCodeIn: v })} />
          </div>
          <div className="f-item" style={{ minWidth: 185 }}>
            <PickerField label="NCC / Khách hàng" type="customer" value={filter.customerCode} onChange={v => setFilter({ ...filter, customerCode: v })} />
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
          <button type="button" className="btn gray sm" onClick={() => { const nf = { ifInvInNo: '', invCodeIn: '', customerCode: '', status: '' }; setFilter(nf); load(nf) }}>Làm mới</button>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Số phiếu nhập</th>
                <th>Kho nhập</th>
                <th>Loại nhập</th>
                <th>NCC / Khách hàng</th>
                <th>Ngày tạo</th>
                <th className="right">Tổng giá trị</th>
                <th>Trạng thái</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {loading && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
              {!loading && rows.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Chưa có phiếu nhập kho.</td></tr>}
              {!loading && rows.slice((page - 1) * pageSize, page * pageSize).map(r => (
                <tr key={r.id} className="clickable" onClick={() => setDetailId(r.id)}>
                  <td className="mono"><b>{r.iF_InvInNo}</b></td>
                  <td className="mono">{r.invCodeIn} {r.mii_InvName ? `· ${r.mii_InvName}` : ''}</td>
                  <td>{r.invInType || '—'}</td>
                  <td>{r.customerCode || '—'} {r.mct_CustomerName ? `· ${r.mct_CustomerName}` : ''}</td>
                  <td>{fmtDateTime(r.createDTimeUTC || r.createDTime)}</td>
                  <td className="right">{fmtNum(r.totalValInAfterDesc ?? r.totalValIn)}</td>
                  <td><StatusBadge value={r.iF_InvInStatus} /></td>
                  <td><button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setDetailId(r.id) }}>Chi tiết / Duyệt</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
      </div>

      {showCreate && (
        <InventoryInCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={(no) => { setShowCreate(false); flash(true, `Đã tạo phiếu nhập kho ${no} thành công!`); load(filter) }}
        />
      )}

      {detailId && (
        <InventoryInDetailModal
          id={detailId}
          onClose={() => setDetailId(null)}
          onChanged={(text) => { if (text) flash(true, text); load(filter) }}
        />
      )}
    </div>
  )
}

function InventoryInCreateModal({ onClose, onSaved }) {
  const [form, setForm] = useState({
    iF_InvInNo: `PNK-${Date.now().toString().slice(-6)}`,
    invCodeIn: 'KHO.TONG',
    mii_InvName: '',
    invInType: 'NHAPKHO_SX',
    customerCode: '',
    mct_CustomerName: '',
    remark: '',
    approveNow: false,
  })
  const [lines, setLines] = useState([emptyLine()])
  const [picker, setPicker] = useState(null) // { rowIdx } or { multi: true }
  const [saving, setSaving] = useState(false)
  const [err, setErr] = useState('')

  const setLine = (idx, patch) => setLines(prev => prev.map((l, i) => i === idx ? { ...l, ...patch } : l))

  const submit = async (e) => {
    e.preventDefault(); setErr('')
    if (!form.invCodeIn.trim()) return setErr('Vui lòng chọn Kho nhập.')
    const valid = lines.filter(l => l.productCode.trim() && Number(l.userQty) > 0)
    if (valid.length === 0) return setErr('Cần ít nhất 1 dòng hàng hóa có Mã SP và SL > 0.')
    setSaving(true)
    try {
      const created = await api.inventoryInCreate({
        IF_InvInNo: form.iF_InvInNo.trim(),
        InvCodeIn: form.invCodeIn.trim(),
        mii_InvName: form.mii_InvName || undefined,
        InvInType: form.invInType.trim(),
        CustomerCode: form.customerCode.trim() || undefined,
        mct_CustomerName: form.mct_CustomerName || undefined,
        Remark: form.remark || undefined,
      })
      const masterId = created.id || created.item?.id
      const invNo = created.item?.iF_InvInNo || form.iF_InvInNo.trim()
      await api.inventoryInTemplateBatch({
        IF_InvInNo: invNo,
        Lines: valid.map(l => ({
          ProductCode: l.productCode.trim(),
          UserUnitCode: l.userUnitCode || 'CAI',
          UserQty: Number(l.userQty),
          ValConvert: Number(l.valConvert) || 1,
          InvCodeIn: form.invCodeIn.trim(),
          InvCodeInActual: form.invCodeIn.trim(),
          LotNo: l.lotNo || undefined,
          ProductionDate: l.productionDate || undefined,
          ExpiredDate: l.expiredDate || undefined,
          SerialNo: l.serialNo || undefined,
          Remark: l.remark || undefined,
        }))
      })
      if (form.approveNow && masterId) {
        await api.inventoryInApprove(masterId, form.remark || 'Duyệt ngay khi tạo')
      }
      onSaved(invNo)
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Phiếu nhập kho Đa dòng" size="xl" onClose={onClose} footer={
      <>
        <label style={{ display: 'inline-flex', alignItems: 'center', gap: 6, marginRight: 'auto', marginBottom: 0 }}>
          <input type="checkbox" checked={form.approveNow} onChange={e => setForm(p => ({ ...p, approveNow: e.target.checked }))} />
          Duyệt phiếu nhập ngay sau khi lưu
        </label>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="invin-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Lưu Phiếu nhập'}</button>
      </>
    }>
      <form id="invin-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Số phiếu nhập *</label><input required value={form.iF_InvInNo} onChange={e => setForm(p => ({ ...p, iF_InvInNo: e.target.value }))} /></div>
          <PickerField
            label="Kho nhập" type="inventory" required value={form.invCodeIn}
            onChange={v => setForm(p => ({ ...p, invCodeIn: v }))}
            onPickRow={r => setForm(p => ({ ...p, invCodeIn: getPropCI(r, 'invCode') || '', mii_InvName: getPropCI(r, 'invName') || '' }))}
          />
          <PickerField label="Loại nhập kho" type="invInType" value={form.invInType} onChange={v => setForm(p => ({ ...p, invInType: v }))} />
          <PickerField
            label="NCC / Khách hàng" type="customer" value={form.customerCode}
            onChange={v => setForm(p => ({ ...p, customerCode: v }))}
            onPickRow={r => setForm(p => ({ ...p, customerCode: getPropCI(r, 'customerCode') || '', mct_CustomerName: getPropCI(r, 'customerName') || '' }))}
          />
          <div><label>Ghi chú</label><input value={form.remark} onChange={e => setForm(p => ({ ...p, remark: e.target.value }))} placeholder="Nhập lô hàng mới..." /></div>
        </div>

        <div className="section-h">
          <span>Chi tiết hàng hóa nhập kho ({lines.length} dòng)</span>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => setPicker({ multi: true })}>+ Chọn nhiều SP (Popup)</button>
            <button type="button" className="btn ghost sm" onClick={() => setLines([...lines, emptyLine()])}>+ Thêm dòng</button>
          </div>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>#</th>
                <th style={{ minWidth: 165 }}>Mã sản phẩm *</th>
                <th style={{ minWidth: 135 }}>Tên sản phẩm</th>
                <th style={{ width: 72 }}>ĐVT</th>
                <th style={{ width: 78 }}>SL *</th>
                <th style={{ width: 120 }}>Số lô SX</th>
                <th style={{ width: 128 }}>Ngày SX</th>
                <th style={{ width: 128 }}>Hạn sử dụng</th>
                <th style={{ width: 125 }}>Số Serial</th>
                <th style={{ width: 42 }}></th>
              </tr>
            </thead>
            <tbody>
              {lines.map((l, idx) => (
                <tr key={idx}>
                  <td className="center">{idx + 1}</td>
                  <td>
                    <div className="picker-box">
                      <input value={l.productCode} onChange={e => setLine(idx, { productCode: e.target.value })} placeholder="PRD..." />
                      <button type="button" className="btn ghost xs" onClick={() => setPicker({ rowIdx: idx })}>…</button>
                    </div>
                  </td>
                  <td><input value={l.productName} onChange={e => setLine(idx, { productName: e.target.value })} placeholder="Tên SP" /></td>
                  <td><input value={l.userUnitCode} onChange={e => setLine(idx, { userUnitCode: e.target.value })} /></td>
                  <td><input type="number" min="1" value={l.userQty} onChange={e => setLine(idx, { userQty: e.target.value })} /></td>
                  <td><input value={l.lotNo} onChange={e => setLine(idx, { lotNo: e.target.value })} /></td>
                  <td><input type="date" aria-label="Ngày sản xuất" value={l.productionDate} onChange={e => setLine(idx, { productionDate: e.target.value })} /></td>
                  <td><input type="date" aria-label="Hạn sử dụng" value={l.expiredDate} onChange={e => setLine(idx, { expiredDate: e.target.value })} /></td>
                  <td><input aria-label="Số Serial" value={l.serialNo} onChange={e => setLine(idx, { serialNo: e.target.value })} placeholder="SN..." /></td>
                  <td><button type="button" className="btn danger xs" onClick={() => setLines(lines.filter((_, i) => i !== idx))}>×</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>

      {picker && (
        <PopupPickerModal
          type="stockProduct"
          multi={Boolean(picker.multi)}
          onClose={() => setPicker(null)}
          onSelect={(sel) => {
            if (picker.multi) {
              const pickedLines = sel.map(r => ({
                ...emptyLine(),
                productCode: getPropCI(r, 'productCode') || getPropCI(r, 'code') || '',
                productName: getPropCI(r, 'productName') || getPropCI(r, 'name') || '',
                userUnitCode: getPropCI(r, 'unitCode') || 'CAI',
                valConvert: getPropCI(r, 'valConvert') || 1,
              }))
              setLines(prev => {
                const kept = prev.filter(x => x.productCode.trim() !== '')
                return [...kept, ...pickedLines]
              })
            } else {
              setLine(picker.rowIdx, {
                productCode: getPropCI(sel, 'productCode') || getPropCI(sel, 'code') || '',
                productName: getPropCI(sel, 'productName') || getPropCI(sel, 'name') || '',
                userUnitCode: getPropCI(sel, 'unitCode') || 'CAI',
                valConvert: getPropCI(sel, 'valConvert') || 1,
              })
            }
          }}
        />
      )}
    </Modal>
  )
}

function InventoryInDetailModal({ id, onClose, onChanged }) {
  const [m, setM] = useState(null)
  const [dtls, setDtls] = useState([])
  const [editing, setEditing] = useState(false)
  const [editRemark, setEditRemark] = useState('')
  const [editInv, setEditInv] = useState('')
  const [err, setErr] = useState('')
  const [busy, setBusy] = useState(false)

  const load = async () => {
    try {
      const master = await api.inventoryInGet(id)
      setM(master)
      setEditRemark(master.remark || '')
      setEditInv(master.invCodeIn || '')
      const d = await api.inventoryInDtls({ ifInvInNo: master.iF_InvInNo })
      setDtls(d.items)
    } catch (e) { setErr(e.message) }
  }
  useEffect(() => { load() }, [id])

  const act = async (fn, okText) => {
    setBusy(true); setErr('')
    try { await fn(); onChanged(okText); load() }
    catch (e) { setErr(e.message) }
    finally { setBusy(false) }
  }

  return (
    <Modal title={m ? `Phiếu nhập kho ${m.iF_InvInNo}` : 'Chi tiết Phiếu nhập'} size="wide" onClose={onClose} footer={
      m && (
        <>
          <button type="button" className="btn ghost sm no-print" onClick={() => window.print()}><Icon name="printer" size={14} /> In phiếu nhập</button>
          {m.iF_InvInStatus === 'PENDING' && (
            <>
              <button type="button" className="btn ghost sm no-print" onClick={() => setEditing(v => !v)}>{editing ? 'Hủy sửa' : 'Sửa phiếu'}</button>
              <button type="button" className="btn success sm" disabled={busy} onClick={() => act(() => api.inventoryInApprove(id, 'Duyệt phiếu'), `Đã duyệt phiếu nhập ${m.iF_InvInNo}!`)}>Duyệt phiếu</button>
              <button type="button" className="btn warning sm" disabled={busy} onClick={() => act(() => api.inventoryInCancel(id, 'Hủy phiếu'), `Đã hủy phiếu nhập ${m.iF_InvInNo}!`)}>Hủy phiếu</button>
              <button type="button" className="btn danger sm" disabled={busy} onClick={() => act(async () => { await api.inventoryInDelete(id); onClose() }, `Đã xóa phiếu nhập ${m.iF_InvInNo}!`)}>Xóa</button>
            </>
          )}
          <button type="button" className="btn gray sm no-print" onClick={onClose}>Đóng</button>
        </>
      )
    }>
      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
      {!m ? <p className="muted">Đang tải...</p> : (
        <>
          <div className="dl">
            <div className="dl-item"><span className="k">Số phiếu</span><span className="v mono">{m.iF_InvInNo}</span></div>
            <div className="dl-item"><span className="k">Kho nhập</span><span className="v">{m.invCodeIn} {m.mii_InvName ? `· ${m.mii_InvName}` : ''}</span></div>
            <div className="dl-item"><span className="k">NCC / Khách hàng</span><span className="v">{m.customerCode || '—'} {m.mct_CustomerName ? `· ${m.mct_CustomerName}` : ''}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={m.iF_InvInStatus} /></span></div>
            {m.remark && <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Ghi chú</span><span className="v">{m.remark}</span></div>}
          </div>
          {editing && m.iF_InvInStatus === 'PENDING' && (
            <div className="filter-bar" style={{ marginBottom: 14 }}>
              <div className="f-item" style={{ minWidth: 180 }}>
                <PickerField label="Kho nhập" type="inventory" value={editInv} onChange={setEditInv} />
              </div>
              <div className="f-item" style={{ flex: 2 }}>
                <label>Ghi chú phiếu nhập</label>
                <input value={editRemark} onChange={e => setEditRemark(e.target.value)} />
              </div>
              <button type="button" className="btn sm" disabled={busy} onClick={() => act(async () => {
                await api.inventoryInUpdate(id, { InvCodeIn: editInv, Remark: editRemark })
                setEditing(false)
              }, `Đã cập nhật phiếu nhập ${m.iF_InvInNo}!`)}>Lưu thay đổi</button>
            </div>
          )}
          <div className="section-h"><span>Dòng hàng hóa chi tiết ({dtls.length})</span></div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>Mã sản phẩm</th><th>Tên sản phẩm</th><th>ĐVT</th><th className="right">SL</th><th>Số lô SX</th><th>NSX / HSD</th><th>Số Serial</th><th>Trạng thái</th></tr></thead>
              <tbody>
                {dtls.length === 0 && <tr><td colSpan={8} className="center muted">Chưa có dòng chi tiết.</td></tr>}
                {dtls.map(d => (
                  <tr key={d.id}>
                    <td className="mono">{d.productCode}</td>
                    <td>{d.mp_ProductName || '—'}</td>
                    <td>{d.userUnitCode || d.unitCode}</td>
                    <td className="right"><b>{fmtNum(d.userQty || d.qty)}</b></td>
                    <td className="mono">{d.lotNo || '—'}</td>
                    <td className="mono">{d.productionDate ? fmtDate(d.productionDate) : '—'} / {d.expiredDate ? fmtDate(d.expiredDate) : '—'}</td>
                    <td className="mono">{d.serialNo || '—'}</td>
                    <td><StatusBadge value={d.iF_InvInStatusDtl} /></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </Modal>
  )
}
