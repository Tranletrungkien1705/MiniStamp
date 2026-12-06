import React, { useEffect, useMemo, useState } from 'react'
import { useParams } from 'react-router-dom'
import { api, exportRowsCsv } from '../api'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'
import { Flash, Modal, Pager, PickerField, StatusBadge, getPropCI } from '../components/UiKit'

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
  const pageSize = 15

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  useEffect(() => {
    setPage(1); setFilters({}); setMsg(null); setEditModal(null)
  }, [mod?.id])

  const load = async (p = page, f = filters) => {
    if (!mod) return
    setLoading(true)
    try {
      const params = mod.pageBase === 0 ? { ...f, page: Math.max(0, p - 1), pageSize } : f
      const r = await api.list(mod.path, params)
      setAllRows(r.items)
      setTotal(r.total)
    } catch (e) { flash(false, e.message); setAllRows([]); setTotal(0) }
    finally { setLoading(false) }
  }

  useEffect(() => { load(page, filters) }, [mod?.id, page])

  const rows = useMemo(() => {
    if (mod?.pageBase === 0) return allRows
    const start = (page - 1) * pageSize
    return allRows.slice(start, start + pageSize)
  }, [allRows, page, mod?.pageBase])

  const cols = useMemo(() => {
    if (allRows.length > 0) {
      const keys = Object.keys(allRows[0]).filter(k => {
        const v = allRows[0][k]
        if (v !== null && typeof v === 'object') return false
        return !['orgID', 'orgId', 'networkID', 'logLUDTimeUTC', 'logLUDTime', 'logLUBy', 'id'].includes(k)
      })
      return keys.slice(0, 8)
    }
    return (mod?.fields || []).slice(0, 7).map(f => f.name)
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

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">{mod.title} <span className="pill">{mod.code}</span></h2>
          <div className="muted">API: <span className="mono">/api/v1{mod.path}</span> · Nhóm: {mod.group}</div>
        </div>
        <div className="row">
          {mod.hasExport && (
            <button type="button" className="btn ghost sm" onClick={() => {
              if (!exportRowsCsv(`${mod.code}.csv`, allRows)) flash(false, 'Không có dữ liệu để xuất CSV.')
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
              {cols.map(c => <th key={c}>{c}</th>)}
              {(mod.canEdit || mod.canDelete || mod.actions.length > 0) && <th>Thao tác</th>}
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={cols.length + 1} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
            {!loading && rows.length === 0 && <tr><td colSpan={cols.length + 1} className="center muted" style={{ padding: 20 }}>Chưa có dữ liệu.</td></tr>}
            {!loading && rows.map((row, idx) => (
              <tr key={getRowKey(row) + '_' + idx}>
                {cols.map(c => {
                  const val = row[c]
                  if (c.toLowerCase().includes('status') || c.toLowerCase() === 'flagactive') {
                    return <td key={c}><StatusBadge value={val} /></td>
                  }
                  return <td key={c} className={c.toLowerCase().endsWith('code') || c.toLowerCase().endsWith('no') ? 'mono' : ''}>{val === null || val === undefined || val === '' ? '—' : String(val)}</td>
                })}
                {(mod.canEdit || mod.canDelete || mod.actions.length > 0) && (
                  <td>
                    <div className="row">
                      {mod.canEdit && (
                        <button type="button" className="btn ghost xs" onClick={() => setEditModal({ mode: 'edit', row, key: getRowKey(row) })}>Sửa</button>
                      )}
                      {mod.actions.map(act => (
                        <button key={act} type="button" className="btn success xs" onClick={() => doAction(row, act)}>{act}</button>
                      ))}
                      {mod.canDelete && (
                        <button type="button" className="btn danger xs" onClick={() => doDelete(row)}>Xóa</button>
                      )}
                    </div>
                  </td>
                )}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={total} onPage={setPage} />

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
        onSaved(`Đã thêm mới ${mod.code} thành công!`)
      } else {
        await api.update(mod.path, editKey, payload)
        onSaved(`Đã cập nhật ${mod.code} (${editKey}) thành công!`)
      }
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal
      title={`${mode === 'create' ? 'Thêm mới' : 'Cập nhật'} — ${mod.title} (${mod.code})`}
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
