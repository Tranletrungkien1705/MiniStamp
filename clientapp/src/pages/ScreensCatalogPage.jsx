import React, { useMemo, useState } from 'react'
import { SCREENS_CATALOG_213 } from '../data/screensCatalog213'
import { api, apiFetch, extractList } from '../api'
import { Flash, Modal, Pager, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'
import '../screensCatalogLegacyPresentation.css'

export default function ScreensCatalogPage() {
  const [search, setSearch] = useState('')
  const [folder, setFolder] = useState('ALL')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [activeScreen, setActiveScreen] = useState(null)
  const [msg, setMsg] = useState(null)

  const folders = useMemo(
    () => ['ALL', ...Array.from(new Set(SCREENS_CATALOG_213.map(s => s.folder))).sort()],
    []
  )

  const filtered = useMemo(() => {
    const q = search.trim().toLowerCase()
    return SCREENS_CATALOG_213.filter(s => {
      if (folder !== 'ALL' && s.folder !== folder) return false
      if (!q) return true
      return (
        (s.title || '').toLowerCase().includes(q) ||
        (s.folder || '').toLowerCase().includes(q) ||
        (s.fileSlug || '').toLowerCase().includes(q) ||
        (s.endpoint || '').toLowerCase().includes(q)
      )
    })
  }, [search, folder])

  const pageRows = useMemo(() => {
    const start = (page - 1) * pageSize
    return filtered.slice(start, start + pageSize)
  }, [filtered, page, pageSize])

  const exportCatalogExcel = () => {
    api.exportTableExcel({
      title: 'Danh mục 209 Màn hình Nghiệp vụ MiniStamp SPA',
      subtitle: `Tổng ${filtered.length} màn hình`,
      fileName: 'MiniStamp-209-Screens-Catalog.xlsx',
      headers: ['STT', 'Phân hệ', 'Mã màn hình', 'Tên màn hình', 'API Endpoint'],
      rows: filtered.map((s, idx) => [idx + 1, s.folder, s.fileSlug, s.title, s.endpoint]),
    }).catch(e => setMsg({ ok: false, text: e.message }))
  }

  const exportCatalogPdf = () => {
    return api.exportTablePdf({
      title: 'DANH MỤC 209 MÀN HÌNH NGHIỆP VỤ MINISTAMP SPA',
      subtitle: `Hiển thị ${Math.min(filtered.length, 209)} màn hình Pure React SPA`,
      fileName: 'MiniStamp-209-Screens-Catalog.pdf',
      headers: ['Phân hệ', 'Mã màn hình', 'Tên màn hình', 'Endpoint'],
      rows: filtered.slice(0, 209).map(s => [s.folder, s.fileSlug, s.title, s.endpoint]),
    }, { staticCatalog: true })
  }

  useVinaPageExport({
    title: 'Danh mục 209 Màn hình 1:1',
    onExportExcel: () => api.exportTableExcel({
      title: 'Danh mục 209 Màn hình Nghiệp vụ MiniStamp SPA',
      subtitle: `Tổng ${filtered.length} màn hình`,
      fileName: 'MiniStamp-209-Screens-Catalog.xlsx',
      headers: ['STT', 'Phân hệ', 'Mã màn hình', 'Tên màn hình', 'API Endpoint'],
      rows: filtered.map((s, idx) => [idx + 1, s.folder, s.fileSlug, s.title, s.endpoint]),
    }, { staticCatalog: true }),
    onExportPdf: () => exportCatalogPdf(),
  }, [filtered])

  return (
    <div className="card" data-stamp-catalog="legacy">
      <div className="card-header">
        <div>
          <h2 className="card-title">Danh mục 209 Màn hình Nghiệp vụ (100% Pure React SPA)</h2>
          <div className="muted">
            Trình điều hướng &amp; chạy thử trực tiếp dữ liệu thật của toàn bộ {SCREENS_CATALOG_213.length} màn hình đối chiếu chuẩn gốc bằng React
          </div>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="filter-bar">
        <div className="f-item" style={{ flex: 2 }}>
          <label htmlFor="stamp-catalog-search">Tìm màn hình (Tên / Mã / Endpoint)</label>
          <input
            id="stamp-catalog-search"
            value={search}
            onChange={e => { setSearch(e.target.value); setPage(1) }}
            placeholder="Nhập từ khóa VD: InvF, Product, Warranty, PrintTemp..."
          />
        </div>
        <div className="f-item">
          <label htmlFor="stamp-catalog-folder">Nhóm màn hình ({folders.length - 1} nhóm)</label>
          <select id="stamp-catalog-folder" value={folder} onChange={e => { setFolder(e.target.value); setPage(1) }}>
            {folders.map(f => <option key={f} value={f}>{f === 'ALL' ? 'Tất cả nhóm' : f}</option>)}
          </select>
        </div>
      </div>

      <div className="table-wrap">
        <table data-stamp-catalog-table="true" aria-label="Danh mục màn hình" role="table">
          <thead role="rowgroup">
            <tr role="row">
              <th scope="col" role="columnheader">#</th>
              <th scope="col" role="columnheader">Nhóm</th>
              <th scope="col" role="columnheader">Mã màn hình</th>
              <th scope="col" role="columnheader">Tên màn hình</th>
              <th scope="col" role="columnheader">Nguồn gốc</th>
              <th scope="col" role="columnheader">API Endpoint</th>
              <th scope="col" role="columnheader">Thao tác</th>
            </tr>
          </thead>
          <tbody role="rowgroup">
            {pageRows.length === 0 && (
              <tr role="row"><td role="cell" colSpan={7} className="center muted" style={{ padding: 18 }}>Không có màn hình phù hợp.</td></tr>
            )}
            {pageRows.map((s, idx) => (
              <tr role="row" key={s.fileSlug} className="clickable" onClick={() => setActiveScreen(s)}>
                <td role="cell" data-stamp-col="number" data-stamp-label="#" className="mono">{(page - 1) * pageSize + idx + 1}</td>
                <td role="cell" data-stamp-col="group" data-stamp-label="Nhóm"><span className="pill">{s.folder}</span></td>
                <td role="cell" data-stamp-col="code" data-stamp-label="Mã màn hình" className="mono"><b>{s.fileSlug}</b></td>
                <td role="cell" data-stamp-col="title" data-stamp-label="Tên màn hình">{s.title}</td>
                <td role="cell" data-stamp-col="source" data-stamp-label="Nguồn gốc" className="muted mono" style={{ fontSize: 11.5 }}>{s.provenance}</td>
                <td role="cell" data-stamp-col="endpoint" data-stamp-label="API Endpoint" className="mono" style={{ fontSize: 11.5 }}>{s.endpoint}</td>
                <td role="cell" data-stamp-col="action" data-stamp-label="Thao tác">
                  <button
                    type="button"
                    className="btn sm"
                    onClick={e => { e.stopPropagation(); setActiveScreen(s) }}
                  >
                    Mở trong SPA
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <Pager
        page={page}
        pageSize={pageSize}
        total={filtered.length}
        onPage={setPage}
        onPageSize={sz => { setPageSize(sz); setPage(1) }}
      />

      {activeScreen && (
        <ScreenLiveRunnerModal screen={activeScreen} onClose={() => setActiveScreen(null)} />
      )}
    </div>
  )
}

function resolveCell(row, key) {
  if (!row || !key) return undefined
  if (!key.includes('.')) return row[key]
  return key.split('.').reduce((acc, part) => (acc != null ? acc[part] : undefined), row)
}

function ScreenLiveRunnerModal({ screen, onClose }) {
  const [filters, setFilters] = useState({})
  const [rows, setRows] = useState([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [loading, setLoading] = useState(true)
  const [msg, setMsg] = useState(null)
  const [createForm, setCreateForm] = useState(() => {
    const obj = {}
    ;(screen.createFields || []).forEach(f => { obj[f.name] = f.defaultVal ?? '' })
    return obj
  })

  const runFetch = async (flt = filters) => {
    setLoading(true); setMsg(null)
    try {
      const sp = new URLSearchParams()
      Object.entries(flt).forEach(([k, v]) => { if (v !== '' && v != null) sp.set(k, String(v).trim()) })
      const url = screen.endpoint + (sp.toString() ? (screen.endpoint.includes('?') ? '&' : '?') + sp.toString() : '')
      const raw = await apiFetch(url)
      const ext = extractList(raw)
      let items = ext.items
      if (items.length === 0 && Array.isArray(raw)) items = raw
      else if (items.length === 0 && raw && typeof raw === 'object') {
        const nestedArr = ['logs', 'objects', 'users', 'files', 'lines', 'list']
          .map(k => raw[k])
          .find(v => Array.isArray(v) && v.length > 0 && typeof v[0] === 'object')
        items = nestedArr || [raw]
      }
      setRows(items)
      setPage(1)
    } catch (e) {
      setMsg({ ok: false, text: e.message })
      setRows([])
    } finally { setLoading(false) }
  }

  React.useEffect(() => { runFetch({}) }, [screen.fileSlug])

  const cols = useMemo(() => {
    if (Array.isArray(screen.columns) && screen.columns.length > 0) {
      return screen.columns
    }
    if (rows.length === 0) return []
    return Object.keys(rows[0])
      .filter(k => rows[0][k] === null || typeof rows[0][k] !== 'object')
      .map(k => ({ key: k, label: k }))
  }, [screen.columns, rows])

  const paged = rows.slice((page - 1) * pageSize, page * pageSize)

  const handleCreate = async (e) => {
    e.preventDefault()
    if (!screen.createEndpoint) return
    try {
      await apiFetch(screen.createEndpoint, { method: 'POST', body: createForm })
      setMsg({ ok: true, text: `Đã gửi lệnh tạo mới thành công tại ${screen.createEndpoint}` })
      runFetch(filters)
    } catch (err) { setMsg({ ok: false, text: err.message }) }
  }

  return (
    <Modal
      title={`${screen.title} (${screen.fileSlug})`}
      size="xl"
      onClose={onClose}
      footer={
        <>
          <button
            type="button"
            className="btn ghost sm"
            onClick={() => api.exportTableExcel({
              title: screen.title,
              fileName: `${screen.fileSlug}.xlsx`,
              headers: cols.map(c => c.label),
              rows: rows.map(r => cols.map(c => resolveCell(r, c.key) ?? '')),
            }).catch(e => setMsg({ ok: false, text: e.message }))}
          >Xuất Excel (.xlsx)</button>
          <button
            type="button"
            className="btn ghost sm"
            onClick={() => api.exportTablePdf({
              title: screen.title,
              subtitle: `${screen.provenance} · ${rows.length} dòng`,
              fileName: `${screen.fileSlug}.pdf`,
              headers: cols.slice(0, 10).map(c => c.label),
              rows: rows.slice(0, 150).map(r => cols.slice(0, 10).map(c => resolveCell(r, c.key) ?? '')),
            }).catch(e => setMsg({ ok: false, text: e.message }))}
          >In / Tải PDF</button>
          <button type="button" className="btn gray sm" onClick={onClose}>Đóng</button>
        </>
      }
    >
      <div className="muted" style={{ marginBottom: 10 }}>
        Nguồn: <span className="mono">{screen.provenance}</span> · API: <span className="mono">{screen.endpoint}</span>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />

      {(screen.filters || []).length > 0 && (
        <div className="filter-bar">
          {screen.filters.map(f => (
            <div className="f-item" key={f.name}>
              <label>{f.label}</label>
              <input value={filters[f.name] || ''} onChange={e => setFilters(p => ({ ...p, [f.name]: e.target.value }))} />
            </div>
          ))}
          <button type="button" className="btn sm" onClick={() => runFetch(filters)}>Truy vấn</button>
        </div>
      )}

      {screen.createEndpoint && (screen.createFields || []).length > 0 && (
        <form onSubmit={handleCreate} className="filter-bar" style={{ background: '#f8fafc' }}>
          {screen.createFields.map(f => (
            <div className="f-item" key={f.name}>
              <label>{f.label}</label>
              <input value={createForm[f.name] ?? ''} onChange={e => setCreateForm(p => ({ ...p, [f.name]: e.target.value }))} />
            </div>
          ))}
          <button type="submit" className="btn success sm">+ Thêm dữ liệu</button>
        </form>
      )}

      <div className="table-wrap" style={{ maxHeight: 340, overflowY: 'auto' }}>
        <table>
          <thead>
            <tr>{cols.length > 0 ? cols.map(c => <th key={c.key}>{c.label}</th>) : <th>Kết quả</th>}</tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={Math.max(1, cols.length)} className="center muted" style={{ padding: 18 }}>Đang tải dữ liệu...</td></tr>}
            {!loading && paged.length === 0 && <tr><td colSpan={Math.max(1, cols.length)} className="center muted" style={{ padding: 18 }}>Không có dữ liệu.</td></tr>}
            {!loading && paged.map((r, i) => (
              <tr key={i}>
                {cols.map(c => {
                  const val = resolveCell(r, c.key)
                  const kl = c.key.toLowerCase()
                  return (
                    <td key={c.key}>
                      {kl.includes('status') || kl === 'flagactive' || kl.endsWith('.flagactive')
                        ? <StatusBadge value={val} />
                        : (val === null || val === undefined || val === '' ? '—' : String(val))}
                    </td>
                  )
                })}
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <Pager
        page={page}
        pageSize={pageSize}
        total={rows.length}
        onPage={setPage}
        onPageSize={sz => { setPageSize(sz); setPage(1) }}
      />
    </Modal>
  )
}
