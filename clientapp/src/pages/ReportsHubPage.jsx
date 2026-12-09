import React, { useEffect, useMemo, useState } from 'react'
import { api, exportRowsCsv, extractList } from '../api'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { Flash, Pager, PickerField } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

function detectRptPicker(name = '') {
  const n = name.toLowerCase()
  if (n === 'productcode' || n === 'partcode') return 'product'
  if (n === 'productgrpcode') return 'productGroup'
  if (n === 'invcode' || n === 'invcodes') return 'inventory'
  if (n === 'customercode') return 'customer'
  if (n === 'customercodesys') return 'customerSys'
  if (n === 'mst') return 'nnt'
  return null
}

export default function ReportsHubPage() {
  const [search, setSearch] = useState('')
  const [group, setGroup] = useState('ALL')
  const [selectedId, setSelectedId] = useState(REPORTS_CATALOG[0]?.id || '')
  const [filters, setFilters] = useState({})
  const [result, setResult] = useState(null)
  const [loading, setLoading] = useState(false)
  const [err, setErr] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)

  const groups = useMemo(() => ['ALL', ...Array.from(new Set(REPORTS_CATALOG.map(r => r.wave)))], [])

  const filteredList = useMemo(() => {
    const q = search.trim().toLowerCase()
    return REPORTS_CATALOG.filter(r => {
      if (group !== 'ALL' && r.wave !== group) return false
      if (!q) return true
      return r.code.toLowerCase().includes(q) || r.title.toLowerCase().includes(q) || r.path.toLowerCase().includes(q)
    })
  }, [search, group])

  const active = useMemo(() => REPORTS_CATALOG.find(r => r.id === selectedId) || filteredList[0], [selectedId, filteredList])

  const runReport = async (rpt = active, flt = filters) => {
    if (!rpt) return
    setLoading(true); setErr('')
    try {
      const data = await api.report(rpt.path, flt)
      setResult(data)
    } catch (e) { setErr(e.message); setResult(null) }
    finally { setLoading(false) }
  }

  useEffect(() => {
    setFilters({}); setResult(null); setErr(''); setPage(1)
    if (active) runReport(active, {})
  }, [active?.id])

  const rows = useMemo(() => {
    if (!result) return []
    const ext = extractList(result)
    if (ext.items.length > 0) return ext.items
    if (typeof result === 'object') {
      for (const k of Object.keys(result)) {
        if (Array.isArray(result[k])) return result[k]
      }
      return [result]
    }
    return []
  }, [result])

  const pageRows = useMemo(() => rows.slice((page - 1) * pageSize, page * pageSize), [rows, page, pageSize])

  const cols = useMemo(() => {
    if (rows.length === 0) return []
    return Object.keys(rows[0]).filter(k => rows[0][k] === null || typeof rows[0][k] !== 'object').slice(0, 14)
  }, [rows])

  useVinaPageExport({
    title: active?.title || 'Trung tâm Báo cáo',
    onExcel: () => {
      const hdrs = cols.length > 0 ? cols : ['Thông báo']
      const matrix = rows.length > 0 && cols.length > 0 ? rows.map(r => cols.map(c => r[c] ?? '')) : [['Chưa có dữ liệu báo cáo']]
      return api.exportTableExcel({
        title: active?.title || 'Báo cáo MiniStamp',
        subtitle: `${active?.wave || ''} · ${rows.length} dòng`,
        fileName: `${active?.id || 'report'}.xlsx`,
        headers: hdrs,
        rows: matrix,
      })
    },
    onPdf: () => {
      const pdfCols = cols.slice(0, 10)
      const hdrs = pdfCols.length > 0 ? pdfCols : ['Thông báo']
      const matrix = rows.length > 0 && pdfCols.length > 0 ? rows.slice(0, 200).map(r => pdfCols.map(c => r[c] ?? '')) : [['Chưa có dữ liệu báo cáo']]
      return api.exportTablePdf({
        title: active?.title || 'Báo cáo MiniStamp',
        subtitle: `${active?.wave || ''} · ${rows.length} dòng`,
        fileName: `${active?.id || 'report'}.pdf`,
        headers: hdrs,
        rows: matrix,
      })
    },
  }, [active?.id, active?.title, active?.wave, cols, rows])

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '300px minmax(0, 1fr)', gap: 16, alignItems: 'start' }}>
      <div className="card" style={{ padding: 12, position: 'sticky', top: 68, maxHeight: 'calc(100vh - 90px)', display: 'flex', flexDirection: 'column', minWidth: 0 }}>
        <h3 className="card-title" style={{ marginBottom: 8 }}>Trung tâm Báo cáo ({filteredList.length}/{REPORTS_CATALOG.length})</h3>
        <input
          placeholder="Tìm tên hoặc phân loại báo cáo..."
          value={search}
          onChange={e => setSearch(e.target.value)}
          style={{ marginBottom: 8 }}
        />
        <div className="row" style={{ marginBottom: 8, flexWrap: 'wrap', gap: 4 }}>
          {groups.map(g => (
            <button key={g} type="button" className={`btn xs ${group === g ? '' : 'gray'}`} onClick={() => setGroup(g)}>
              {g === 'ALL' ? 'Tất cả' : g}
            </button>
          ))}
        </div>
        <div style={{ overflowY: 'auto', flex: 1, display: 'flex', flexDirection: 'column', gap: 3 }}>
          {filteredList.map(r => (
            <button
              key={r.id}
              type="button"
              onClick={() => setSelectedId(r.id)}
              style={{
                textAlign: 'left', padding: '7px 9px', borderRadius: 6, border: '1px solid',
                borderColor: active?.id === r.id ? 'var(--brand-border)' : 'transparent',
                background: active?.id === r.id ? 'var(--brand-soft)' : 'transparent',
                cursor: 'pointer'
              }}
            >
              <div style={{ fontWeight: 700, fontSize: 12.5, color: active?.id === r.id ? 'var(--brand)' : 'var(--ink)' }}>{r.title}</div>
              <div className="muted" style={{ fontSize: 11 }}>{r.wave}</div>
            </button>
          ))}
        </div>
      </div>

      <div style={{ minWidth: 0 }}>
        {active && (
          <div className="card">
            <div className="card-header">
              <div>
                <h2 className="card-title">{active.title} <span className="pill">{active.wave}</span></h2>
                <div className="muted">Thống kê quản trị thời gian thực · Xuất Excel (.xlsx), PDF &amp; CSV</div>
              </div>
              <div className="row">
                <button type="button" className="btn sm" onClick={() => runReport(active, filters)}>Chạy báo cáo</button>
                <button type="button" className="btn ghost sm" onClick={() => {
                  if (!exportRowsCsv(`${active.id}.csv`, rows)) setErr('Không có dữ liệu báo cáo để xuất CSV.')
                }}>Xuất CSV</button>
              </div>
            </div>

            {active.filters.length > 0 && (
              <div className="filter-bar">
                {active.filters.map(f => {
                  if (f.type === 'select' && f.options) {
                    return (
                      <div className="f-item" key={f.name}>
                        <label>{f.label}</label>
                        <select value={filters[f.name] || ''} onChange={e => setFilters(p => ({ ...p, [f.name]: e.target.value }))}>
                          {f.options.map((o, i) => <option key={i} value={o.value}>{o.label}</option>)}
                        </select>
                      </div>
                    )
                  }
                  const pk = detectRptPicker(f.name)
                  if (pk) {
                    return (
                      <div className="f-item" key={f.name} style={{ minWidth: 195 }}>
                        <PickerField label={f.label} type={pk} value={filters[f.name] || ''}
                          onChange={v => setFilters(p => ({ ...p, [f.name]: v }))} />
                      </div>
                    )
                  }
                  return (
                    <div className="f-item" key={f.name}>
                      <label>{f.label}</label>
                      <input
                        type={f.type === 'date' ? 'date' : f.type === 'number' ? 'number' : 'text'}
                        value={filters[f.name] || ''}
                        onChange={e => setFilters(p => ({ ...p, [f.name]: e.target.value }))}
                      />
                    </div>
                  )
                })}
              </div>
            )}

            {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

            <div className="muted" style={{ marginBottom: 8 }}>
              {loading ? 'Đang truy vấn dữ liệu báo cáo...' : `Kết quả: ${rows.length} dòng hiển thị.`}
            </div>

            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    {cols.length > 0 ? cols.map(c => <th key={c}>{c}</th>) : <th>Dữ liệu</th>}
                  </tr>
                </thead>
                <tbody>
                  {!loading && rows.length === 0 && (
                    <tr><td colSpan={Math.max(1, cols.length)} className="center muted" style={{ padding: 20 }}>
                      Không có bản ghi nào khớp điều kiện lọc hiện tại.
                    </td></tr>
                  )}
                  {pageRows.map((r, i) => (
                    <tr key={i}>
                      {cols.map(c => <td key={c}>{r[c] === null || r[c] === undefined ? '—' : String(r[c])}</td>)}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager page={page} pageSize={pageSize} total={rows.length} onPage={setPage} onPageSize={sz => { setPageSize(sz); setPage(1) }} />
          </div>
        )}
      </div>
    </div>
  )
}
