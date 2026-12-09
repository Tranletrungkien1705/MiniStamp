/**
 * MediaLibraryPage.jsx — Trung tâm Quản lý Tệp phương tiện & Thiết kế Mẫu tem Enterprise.
 * Hỗ trợ duyệt thư mục, tải tệp nhanh (QuickUpload), xem thông số MIME và chọn tệp cho sản phẩm/mẫu tem.
 */
import React, { useEffect, useState } from 'react'
import { api, exportRowsCsv, fmtDateTime, fmtNum } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Modal } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const FOLDERS = ['/StampTemplates', '/ProductImages', '/Logos', '/Invoices']

/**
 * Trang quản lý thư viện tệp phương tiện và mẫu tem.
 */
export default function MediaLibraryPage() {
  const [folder, setFolder] = useState('/StampTemplates')
  const [q, setQ] = useState('')
  const [files, setFiles] = useState([])
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [showUpload, setShowUpload] = useState(false)
  const [selected, setSelected] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  const load = async (fl = folder, kw = q) => {
    setLoading(true)
    try {
      const r = await api.mediaList({ folder: fl, q: kw })
      setFiles(r.items)
    } catch (e) { flash(false, e.message) }
    finally { setLoading(false) }
  }

  useEffect(() => { load(folder, q) }, [folder])

  useVinaPageExport({
    title: `Thư viện Media (${folder === '/' ? 'Tất cả' : folder})`,
    onExcel: () => api.exportScreenExcel({
      title: `Thư viện Phương tiện & Mẫu tem (${folder})`,
      subtitle: `${files.length} tệp`,
      fileName: 'MiniStamp-ThuVienMedia',
      columns: [
        { key: 'fileCode', label: 'Mã tệp' },
        { key: 'fileName', label: 'Tên tệp' },
        { key: 'folder', label: 'Thư mục' },
        { key: 'mimeType', label: 'MIME' },
        { key: 'sizeBytes', label: 'Kích thước (B)' },
        { key: 'url', label: 'URL' },
      ],
      rows: files,
    }),
    onPdf: () => api.exportScreenPdf({
      title: `Thư viện Phương tiện & Mẫu tem (${folder})`,
      subtitle: `${files.length} tệp`,
      fileName: 'MiniStamp-ThuVienMedia',
      columns: [
        { key: 'fileCode', label: 'Mã tệp' },
        { key: 'fileName', label: 'Tên tệp' },
        { key: 'folder', label: 'Thư mục' },
        { key: 'mimeType', label: 'MIME' },
        { key: 'sizeBytes', label: 'Kích thước (B)' },
      ],
      rows: files,
    }),
  }, [folder, files])

  const remove = async (f) => {
    try {
      await api.mediaDelete(f.id)
      flash(true, `Đã xóa tệp ${f.fileName}.`)
      load(folder, q)
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <Icon name="image" size={18} />
            Thư viện Phương tiện &amp; Thiết kế Mẫu tem
          </h2>
          <div className="muted">Quản lý tập trung ảnh sản phẩm, logo chống giả, file mẫu tem PDF và biểu mẫu hóa đơn</div>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" onClick={() => exportRowsCsv('ThuVienMedia.csv', files)}>Xuất CSV</button>
          <button type="button" className="btn sm" onClick={() => setShowUpload(true)}>+ Tải tệp lên</button>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="tabs">
        {FOLDERS.map(fl => (
          <button key={fl} type="button" className={`tab-btn ${folder === fl ? 'active' : ''}`} onClick={() => setFolder(fl)}>
            {fl}
          </button>
        ))}
        <button type="button" className={`tab-btn ${folder === '/' ? 'active' : ''}`} onClick={() => setFolder('/')}>
          Tất cả thư mục
        </button>
      </div>

      <div className="filter-bar">
        <div className="f-item">
          <label>Từ khóa (Tên tệp / Mã tệp / Ghi chú)</label>
          <input value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && load(folder, q)} placeholder="Nhập tên tệp..." />
        </div>
        <button type="button" className="btn sm" onClick={() => load(folder, q)}>Tìm kiếm</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Mã tệp</th>
              <th>Tên tệp</th>
              <th>Thư mục</th>
              <th>Định dạng MIME</th>
              <th className="right">Kích thước</th>
              <th>Đường dẫn URL</th>
              <th>Ngày tải lên</th>
              <th>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Đang tải thư viện tệp...</td></tr>}
            {!loading && files.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Chưa có tệp trong thư mục này.</td></tr>}
            {!loading && files.map(f => (
              <tr key={f.id} className="clickable" onClick={() => setSelected(f)}>
                <td className="mono"><b>{f.fileCode}</b></td>
                <td><b>{f.fileName}</b></td>
                <td className="mono">{f.folder}</td>
                <td><span className="pill">{f.mimeType}</span></td>
                <td className="right tnum">{fmtNum(Math.round((f.sizeBytes || 0) / 1024))} KB</td>
                <td className="mono">{f.url}</td>
                <td>{fmtDateTime(f.createdDTimeUTC)}</td>
                <td>
                  <div className="row" onClick={e => e.stopPropagation()}>
                    <button type="button" className="btn ghost xs" onClick={() => setSelected(f)}>Chi tiết</button>
                    <button type="button" className="btn danger xs" onClick={() => remove(f)}>Xóa</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {showUpload && (
        <MediaUploadModal
          defaultFolder={folder === '/' ? '/StampTemplates' : folder}
          onClose={() => setShowUpload(false)}
          onSaved={(f) => { setShowUpload(false); flash(true, `Đã tải lên ${f.fileName} thành công!`); load(folder, q) }}
        />
      )}

      {selected && (
        <Modal title={`Chi tiết tệp: ${selected.fileName}`} onClose={() => setSelected(null)} footer={
          <button type="button" className="btn gray sm" onClick={() => setSelected(null)}>Đóng</button>
        }>
          <div className="dl">
            <div className="dl-item"><span className="k">Mã tệp</span><span className="v mono">{selected.fileCode}</span></div>
            <div className="dl-item"><span className="k">Thư mục</span><span className="v mono">{selected.folder}</span></div>
            <div className="dl-item"><span className="k">MIME Type</span><span className="v">{selected.mimeType}</span></div>
            <div className="dl-item"><span className="k">Kích thước</span><span className="v tnum">{fmtNum(selected.sizeBytes)} bytes</span></div>
            <div className="dl-item"><span className="k">Đường dẫn URL</span><span className="v mono">{selected.url}</span></div>
            <div className="dl-item"><span className="k">Ghi chú</span><span className="v">{selected.remark || '—'}</span></div>
          </div>
        </Modal>
      )}
    </div>
  )
}

function MediaUploadModal({ defaultFolder, onClose, onSaved }) {
  const [f, setF] = useState({ fileName: '', folder: defaultFolder, sizeBytes: 32768, remark: '' })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      const res = await api.mediaConnector({
        command: 'QuickUpload',
        folder: f.folder,
        fileName: f.fileName,
        sizeBytes: Number(f.sizeBytes) || 32768,
        remark: f.remark
      })
      onSaved(res.affectedFile || { fileName: f.fileName })
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tải tệp phương tiện mới (QuickUpload)" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="media-upload-form" className="btn" disabled={saving}>{saving ? 'Đang tải lên...' : 'Xác nhận tải lên'}</button>
      </>
    }>
      <form id="media-upload-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div><label>Tên tệp (.png, .jpg, .svg, .pdf, .xlsx) *</label><input required value={f.fileName} onChange={e => setF(p => ({ ...p, fileName: e.target.value }))} placeholder="tem-chong-gia-2026.png" /></div>
          <div>
            <label>Thư mục lưu trữ</label>
            <select value={f.folder} onChange={e => setF(p => ({ ...p, folder: e.target.value }))}>
              {FOLDERS.map(fl => <option key={fl} value={fl}>{fl}</option>)}
            </select>
          </div>
          <div><label>Dung lượng (Bytes)</label><input type="number" min="1" value={f.sizeBytes} onChange={e => setF(p => ({ ...p, sizeBytes: e.target.value }))} /></div>
          <div><label>Ghi chú mô tả</label><input value={f.remark} onChange={e => setF(p => ({ ...p, remark: e.target.value }))} placeholder="Mẫu tem chống giả mới" /></div>
        </div>
      </form>
    </Modal>
  )
}
