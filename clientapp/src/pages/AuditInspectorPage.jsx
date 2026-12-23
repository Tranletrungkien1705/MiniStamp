import React, { useEffect, useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api, fmtDateTime, fmtNum } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Pager } from '../components/UiKit'
import { VinaAuditDiffDrawer, useVinaPageExport } from '../vinacore-ui'

const CHANGE_BADGE = {
  MODIFIED: ['warning', 'Đã sửa'],
  ADDED: ['success', 'Thêm mới'],
  REMOVED: ['danger', 'Đã xóa'],
  UNCHANGED: ['secondary', 'Giữ nguyên'],
}

const ACTION_BADGE = {
  CREATE: 'primary',
  UPDATE: 'warning',
  APPROVE: 'success',
  CANCEL: 'dark',
  PRINT: 'info',
  ASSIGN_OUTBOUND: 'primary',
  GENERATE_QR: 'info',
  RECALL: 'danger',
  REVOKE: 'danger',
  SIMULATE: 'warning',
  QUARANTINE: 'danger',
}

const ACTION_LABEL = {
  CREATE: 'Tạo mới',
  UPDATE: 'Cập nhật',
  APPROVE: 'Duyệt',
  CANCEL: 'Hủy',
  PRINT: 'In',
  ASSIGN_OUTBOUND: 'Gán phiếu xuất',
  GENERATE_QR: 'Sinh mã QR',
  RECALL: 'Thu hồi lô',
  REVOKE: 'Vô hiệu hóa',
  SIMULATE: 'Mô phỏng',
  QUARANTINE: 'Cách ly',
}

const ENTITY_LABEL = {
  StampBatch: 'Lô tem',
  RecallCampaign: 'Chiến dịch thu hồi',
  InvFInventoryIn: 'Phiếu nhập kho',
  InvFInventoryOut: 'Phiếu xuất kho',
}

export function FieldDiffTable({ changes = [], showUnchanged = false }) {
  const rows = useMemo(
    () => (showUnchanged ? changes : changes.filter((c) => c.changeType !== 'UNCHANGED')),
    [changes, showUnchanged]
  )

  if (rows.length === 0) {
    return (
      <div className="muted" style={{ padding: '12px 0' }}>
        Không có trường dữ liệu nào thay đổi trong mốc kiểm toán này.
      </div>
    )
  }

  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Trường dữ liệu</th>
            <th>Loại thay đổi</th>
            <th>Giá trị trước</th>
            <th>Giá trị sau</th>
          </tr>
        </thead>
        <tbody>
          {rows.map((c) => {
            const [cls, txt] = CHANGE_BADGE[c.changeType] || ['secondary', c.changeType]
            return (
              <tr key={c.field}>
                <td>
                  <div style={{ fontWeight: 700 }}>{c.label || c.field}</div>
                  <div className="mono muted" style={{ fontSize: 11 }}>{c.field}</div>
                </td>
                <td><span className={`badge ${cls}`}>{txt}</span></td>
                <td>
                  <div className={`ms-diff-cell ${c.changeType !== 'UNCHANGED' && c.oldValue ? 'is-old' : ''}`}>
                    {c.oldValue ?? '—'}
                  </div>
                </td>
                <td>
                  <div className={`ms-diff-cell ${c.changeType !== 'UNCHANGED' && c.newValue ? 'is-new' : ''}`}>
                    {c.newValue ?? '—'}
                  </div>
                </td>
              </tr>
            )
          })}
        </tbody>
      </table>
    </div>
  )
}

export function BeforeAfterDiff({ diff, restorePreview, restoreBusy, onRunRestorePreview }) {
  if (!diff) return null
  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
      <div className="ms-json-compare">
        <div className="ms-json-pane is-before">
          <div className="ms-json-pane-head">Trước thay đổi (BeforeJson)</div>
          <pre>{JSON.stringify(diff.before ?? {}, null, 2)}</pre>
        </div>
        <div className="ms-json-pane is-after">
          <div className="ms-json-pane-head">Sau thay đổi (AfterJson)</div>
          <pre>{JSON.stringify(diff.after ?? {}, null, 2)}</pre>
        </div>
      </div>

      <div className="card" style={{ marginBottom: 0, background: '#f8fafc' }}>
        <div className="card-header" style={{ marginBottom: 10, paddingBottom: 10 }}>
          <div>
            <h4 className="card-title" style={{ fontSize: 14.5 }}>Xem trước Khôi phục Dry-Run (Restore Preview)</h4>
            <div className="muted">Đối chiếu trạng thái sống hiện tại trong DB với snapshot Before / After mà không ghi đè dữ liệu thật</div>
          </div>
          <div className="row">
            <button
              type="button"
              className="btn ghost sm"
              disabled={restoreBusy}
              onClick={() => onRunRestorePreview('before')}
            >
              {restoreBusy ? 'Đang tính...' : 'Preview khôi phục về Before'}
            </button>
            <button
              type="button"
              className="btn ghost sm"
              disabled={restoreBusy}
              onClick={() => onRunRestorePreview('after')}
            >
              Preview đối chiếu After
            </button>
          </div>
        </div>

        {restorePreview ? (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
            <div className={`flash ${restorePreview.canRestore ? 'ok' : 'err'}`} style={{ marginBottom: 0 }}>
              <span>{restorePreview.summary}</span>
            </div>
            <FieldDiffTable changes={restorePreview.restoreChanges || []} />
          </div>
        ) : (
          <div className="muted">Bấm nút <b>Preview khôi phục về Before</b> để kiểm tra những trường sẽ thay đổi nếu hoàn tác bản ghi này.</div>
        )}
      </div>
    </div>
  )
}

export function AuditDiffViewer({
  diff,
  restorePreview,
  restoreBusy,
  onRunRestorePreview,
  onOpenDrawer,
}) {
  const [showUnchanged, setShowUnchanged] = useState(false)
  const [viewMode, setViewMode] = useState('table')

  if (!diff) {
    return (
      <div className="card" style={{ marginBottom: 0 }}>
        <div className="muted">Chọn một bản ghi nhật ký kiểm toán bên trên để xem chênh lệch cấp trường (trước / sau).</div>
      </div>
    )
  }

  return (
    <div className="card" style={{ marginBottom: 0 }}>
      <div className="card-header">
        <div>
          <div className="row" style={{ gap: 8 }}>
            <h3 className="card-title">{diff.entityDisplay}</h3>
            <span className={`badge ${ACTION_BADGE[diff.action] || 'secondary'}`}>{ACTION_LABEL[diff.action] || diff.action}</span>
            <span className="badge info">{diff.changedCount} trường thay đổi</span>
          </div>
          <div className="muted">
            Mã log: <b className="mono">{diff.entryCode}</b> · Thực thể: <b className="mono">{diff.entityType}:{diff.entityId}</b> · Tác nhân: <b>{diff.actor}</b> · {fmtDateTime(diff.createdAtUtc)}
          </div>
          {diff.reason && <div style={{ marginTop: 4, fontSize: 12.5 }}>Lý do: <b>{diff.reason}</b></div>}
        </div>
        <div className="row">
          <button
            type="button"
            className={`btn ghost sm ${viewMode === 'table' ? 'is-active' : ''}`}
            onClick={() => setViewMode('table')}
          >
            Bảng so sánh trường
          </button>
          <button
            type="button"
            className={`btn ghost sm ${viewMode === 'json' ? 'is-active' : ''}`}
            onClick={() => setViewMode('json')}
          >
            Trước / Sau &amp; Xem trước khôi phục
          </button>
          <button type="button" className="btn sm" onClick={onOpenDrawer}>
            Mở khung chi tiết
          </button>
        </div>
      </div>

      {viewMode === 'table' && (
        <div>
          <div className="row" style={{ justifyContent: 'space-between', marginBottom: 10 }}>
            <label style={{ display: 'inline-flex', alignItems: 'center', gap: 6, fontSize: 12.5, cursor: 'pointer' }}>
              <input
                type="checkbox"
                checked={showUnchanged}
                onChange={(e) => setShowUnchanged(e.target.checked)}
              />
              <span>Hiện cả trường không đổi ({(diff.allFields || []).length} tổng trường)</span>
            </label>
            <button
              type="button"
              className="btn ghost xs"
              onClick={() => {
                setViewMode('json')
                onRunRestorePreview('before')
              }}
            >
              Xem trước khôi phục (không ghi dữ liệu) ›
            </button>
          </div>
          <FieldDiffTable changes={diff.allFields || diff.fieldChanges || []} showUnchanged={showUnchanged} />
        </div>
      )}

      {viewMode === 'json' && (
        <BeforeAfterDiff
          diff={diff}
          restorePreview={restorePreview}
          restoreBusy={restoreBusy}
          onRunRestorePreview={onRunRestorePreview}
        />
      )}
    </div>
  )
}

export default function AuditInspectorPage() {
  const [searchParams] = useSearchParams()
  const [filter, setFilter] = useState({
    entityType: searchParams.get('entityType') || '',
    entityId: searchParams.get('entityId') || '',
    action: '',
    q: '',
  })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [data, setData] = useState({ total: 0, items: [], entityTypes: [], actions: [] })
  const [selectedDiff, setSelectedDiff] = useState(null)
  const [restorePreview, setRestorePreview] = useState(null)
  const [restoreBusy, setRestoreBusy] = useState(false)
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 4500)
  }

  const loadList = async (f = filter, p = page, ps = pageSize) => {
    try {
      const res = await api.auditTrail({ ...f, page: p, pageSize: ps })
      setData(res)
      if ((res.items || []).length > 0) {
        const keepId = selectedDiff?.id && res.items.some((x) => x.id === selectedDiff.id)
          ? selectedDiff.id
          : res.items[0].id
        loadDiff(keepId)
      } else {
        setSelectedDiff(null)
      }
    } catch (e) {
      flash(false, e.message)
    }
  }

  const loadDiff = async (entryId) => {
    try {
      const d = await api.auditDiff(entryId)
      setSelectedDiff(d)
      setRestorePreview(null)
    } catch (e) {
      flash(false, e.message)
    }
  }

  const runRestorePreview = async (target = 'before') => {
    if (!selectedDiff?.id) return
    setRestoreBusy(true)
    try {
      const res = await api.auditRestorePreview(selectedDiff.id, target)
      setRestorePreview(res)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setRestoreBusy(false)
    }
  }

  useEffect(() => {
    loadList(filter, 1, pageSize)
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [])

  useVinaPageExport({
    title: 'Nhật ký Kiểm toán & So sánh Diff cấp trường',
    onExcel: () => api.exportScreenExcel({
      title: 'Nhật ký Kiểm toán & Thay đổi Dữ liệu (EntityAuditLog)',
      subtitle: `Tổng ${data.total || 0} bản ghi kiểm toán`,
      fileName: 'MiniStamp-AuditTrail',
      columns: [
        { key: 'entryCode', label: 'Mã Log' },
        { key: 'entityType', label: 'Loại thực thể' },
        { key: 'entityId', label: 'Mã đối tượng' },
        { key: 'action', label: 'Hành động' },
        { key: 'actor', label: 'Người thao tác' },
        { key: 'changedCount', label: 'Số trường đổi' },
        { key: 'reason', label: 'Lý do' },
        { key: 'createdAtUtc', label: 'Thời điểm UTC' },
      ],
      rows: data.items || [],
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Báo cáo Nhật ký Kiểm toán Cấp trường',
      subtitle: `Tổng ${data.total || 0} bản ghi kiểm toán`,
      fileName: 'MiniStamp-AuditTrail',
      columns: [
        { key: 'entryCode', label: 'Mã Log' },
        { key: 'entityType', label: 'Loại' },
        { key: 'entityId', label: 'Đối tượng' },
        { key: 'action', label: 'Hành động' },
        { key: 'actor', label: 'Người thao tác' },
        { key: 'changedCount', label: 'Đổi' },
      ],
      rows: data.items || [],
    }),
  }, [data])

  const drawerEntries = useMemo(() => {
    if (!selectedDiff) return []
    const sameEntity = (data.items || []).filter(
      (it) => it.entityType === selectedDiff.entityType && it.entityId === selectedDiff.entityId
    )
    if (sameEntity.length <= 1) {
      return [{
        id: selectedDiff.entryCode,
        actionLabel: ACTION_LABEL[selectedDiff.action] || selectedDiff.action,
        actor: selectedDiff.actor,
        actorRole: selectedDiff.actorRole || '',
        timestamp: selectedDiff.createdAtUtc,
        note: selectedDiff.reason || '',
        before: selectedDiff.before,
        after: selectedDiff.after,
      }]
    }
    return [{
      id: selectedDiff.entryCode,
      actionLabel: ACTION_LABEL[selectedDiff.action] || selectedDiff.action,
      actor: selectedDiff.actor,
      actorRole: selectedDiff.actorRole || '',
      timestamp: selectedDiff.createdAtUtc,
      note: selectedDiff.reason || '',
      before: selectedDiff.before,
      after: selectedDiff.after,
    }]
  }, [selectedDiff, data.items])

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
      <div className="card hero-banner" style={{ marginBottom: 0 }}>
        <div className="card-header" style={{ marginBottom: 0, paddingBottom: 0, borderBottom: 'none' }}>
          <div>
            <h2 className="card-title">Nhật ký Kiểm toán &amp; Thay đổi Cấp trường</h2>
            <div className="muted">
              Tự động ghi giá trị trước và sau của từng trường khi phát hành tem, thu hồi lô và phiếu nhập/xuất kho
            </div>
          </div>
          <div className="row">
            <span className="badge primary">{fmtNum(data.total)} bản ghi kiểm toán</span>
          </div>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="card" style={{ marginBottom: 0 }}>
        <form
          className="filter-bar"
          onSubmit={(e) => {
            e.preventDefault()
            setPage(1)
            loadList(filter, 1, pageSize)
          }}
        >
          <div className="f-item">
            <label>Loại thực thể</label>
            <select
              value={filter.entityType}
              onChange={(e) => {
                const next = { ...filter, entityType: e.target.value }
                setFilter(next)
                setPage(1)
                loadList(next, 1, pageSize)
              }}
            >
              <option value="">Tất cả thực thể</option>
              {(data.entityTypes || []).map((t) => <option key={t} value={t}>{ENTITY_LABEL[t] || t}</option>)}
            </select>
          </div>
          <div className="f-item">
            <label>Hành động</label>
            <select
              value={filter.action}
              onChange={(e) => {
                const next = { ...filter, action: e.target.value }
                setFilter(next)
                setPage(1)
                loadList(next, 1, pageSize)
              }}
            >
              <option value="">Tất cả hành động</option>
              {(data.actions || []).map((a) => <option key={a} value={a}>{ACTION_LABEL[a] || a}</option>)}
            </select>
          </div>
          <div className="f-item">
            <label>Mã đối tượng (EntityId)</label>
            <input
              value={filter.entityId}
              onChange={(e) => setFilter({ ...filter, entityId: e.target.value })}
              placeholder="VD: LOTSEED01, PNK20260001..."
            />
          </div>
          <div className="f-item" style={{ flex: 1.5 }}>
            <label>Tìm nhanh (Người thao tác / Lý do / Mã log)</label>
            <input
              value={filter.q}
              onChange={(e) => setFilter({ ...filter, q: e.target.value })}
              placeholder="Tìm theo từ khóa..."
            />
          </div>
          <div className="f-item" style={{ justifyContent: 'flex-end' }}>
            <button type="submit" className="btn">
              <Icon name="search" size={14} /> Lọc nhật ký
            </button>
          </div>
        </form>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Mã Log</th>
                <th>Loại thực thể</th>
                <th>Đối tượng</th>
                <th>Hành động</th>
                <th>Trường đổi</th>
                <th>Người thao tác</th>
                <th>Thời điểm</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {(data.items || []).length === 0 ? (
                <tr><td colSpan={8} className="muted" style={{ textAlign: 'center' }}>Chưa có bản ghi kiểm toán khớp bộ lọc.</td></tr>
              ) : (data.items || []).map((row) => (
                <tr
                  key={row.id}
                  className={selectedDiff?.id === row.id ? 'is-selected' : ''}
                  onClick={() => loadDiff(row.id)}
                  style={{ cursor: 'pointer' }}
                >
                  <td className="mono"><b>{row.entryCode}</b></td>
                  <td><span className="badge secondary">{ENTITY_LABEL[row.entityType] || row.entityType}</span></td>
                  <td>
                    <div className="mono" style={{ fontWeight: 700 }}>{row.entityId}</div>
                    <div className="muted" style={{ fontSize: 11.5 }}>{row.entityDisplay}</div>
                  </td>
                  <td><span className={`badge ${ACTION_BADGE[row.action] || 'secondary'}`}>{ACTION_LABEL[row.action] || row.action}</span></td>
                  <td>
                    <span className="badge info">{row.changedCount} trường</span>
                  </td>
                  <td>{row.actor}</td>
                  <td className="mono">{fmtDateTime(row.createdAtUtc)}</td>
                  <td>
                    <button
                      type="button"
                      className="btn ghost xs"
                      onClick={(e) => {
                        e.stopPropagation()
                        loadDiff(row.id)
                      }}
                    >
                      Xem thay đổi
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
          total={data.total || 0}
          onPage={(p) => { setPage(p); loadList(filter, p, pageSize) }}
          onPageSize={(sz) => { setPageSize(sz); setPage(1); loadList(filter, 1, sz) }}
        />
      </div>

      <AuditDiffViewer
        diff={selectedDiff}
        restorePreview={restorePreview}
        restoreBusy={restoreBusy}
        onRunRestorePreview={runRestorePreview}
        onOpenDrawer={() => setDrawerOpen(true)}
      />

      <VinaAuditDiffDrawer
        open={drawerOpen}
        onClose={() => setDrawerOpen(false)}
        title={selectedDiff ? `Chi tiết thay đổi · ${selectedDiff.entityDisplay}` : 'Nhật ký thay đổi'}
        subtitle={selectedDiff ? `${selectedDiff.entryCode} · ${selectedDiff.changedCount} trường thay đổi` : ''}
        entries={drawerEntries}
      />
    </div>
  )
}
