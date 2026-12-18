import React, { useEffect, useMemo, useState } from 'react'
import { useLocation, useSearchParams } from 'react-router-dom'
import { api, fmtDateTime, fmtNum } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash, Modal, Pager, StatusBadge } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui'

const TIER_META = [
  { level: 0, type: 'RAW_BATCH', title: '1. Lô Nguyên liệu / SX', tone: '#0f766e', bg: '#f0fdfa' },
  { level: 1, type: 'STAMP_BATCH', title: '2. Lô Tem QR', tone: '#0369a1', bg: '#f0f9ff' },
  { level: 2, type: 'CARTON', title: '3. Thùng / Pallet', tone: '#7c3aed', bg: '#f5f3ff' },
  { level: 3, type: 'WAREHOUSE', title: '4. Kho Lưu trữ', tone: '#b45309', bg: '#fffbeb' },
  { level: 4, type: 'DEALER', title: '5. Đại lý Phân phối', tone: '#00703c', bg: '#ecfdf5' },
  { level: 5, type: 'STAMP_UNIT', title: '6. Mã Tem QR', tone: '#334155', bg: '#f8fafc' },
  { level: 6, type: 'CONSUMER_SCAN', title: '7. Quét / Bảo hành NTD', tone: '#be123c', bg: '#fff1f2' },
]

export function BlastRadiusSummary({ summary, title = 'Phạm vi ảnh hưởng (Blast Radius)', onSimulateLot, activeLot }) {
  if (!summary) return null
  const items = [
    { label: 'Lô tem QR', value: summary.stampBatchesCount ?? 0, sub: (summary.batchCodes || []).slice(0, 2).join(', ') || '—' },
    { label: 'Thùng / Pallet', value: summary.cartonsAndPalletsCount ?? 0, sub: (summary.cartons || []).slice(0, 2).join(', ') || '—' },
    { label: 'Kho lưu trữ', value: summary.warehousesCount ?? 0, sub: (summary.warehouses || []).slice(0, 2).join(', ') || '—' },
    { label: 'Đại lý phân phối', value: summary.dealersCount ?? 0, sub: (summary.dealers || []).slice(0, 2).join(', ') || '—' },
    { label: 'Đơn vị tem QR', value: summary.stampUnitsCount ?? 0, sub: (summary.sampleQrIds || []).slice(0, 2).join(', ') || '—' },
    { label: 'Quét / Bảo hành NTD', value: summary.consumerScansCount ?? 0, sub: 'Lượt tương tác thực tế' },
  ]

  return (
    <div className="ms-blast-box">
      <div className="card-header" style={{ marginBottom: 12, paddingBottom: 10 }}>
        <div>
          <h3 className="card-title" style={{ fontSize: 15 }}>{title}</h3>
          <div className="muted">Tổng hợp đa chặng kho, đại lý, kiện hàng, đơn vị QR và người tiêu dùng</div>
        </div>
        {onSimulateLot && activeLot && (
          <button type="button" className="btn danger sm" onClick={() => onSimulateLot(activeLot)}>
            <Icon name="shield" size={14} /> Mô phỏng thu hồi lô {activeLot}
          </button>
        )}
      </div>

      <div className="ms-blast-grid">
        {items.map((it) => (
          <div key={it.label} className="ms-blast-stat">
            <div className="ms-blast-lbl">{it.label}</div>
            <div className="ms-blast-val tnum">{fmtNum(it.value)}</div>
            <div className="ms-blast-sub" title={it.sub}>{it.sub}</div>
          </div>
        ))}
      </div>

      <div className="ms-blast-lists">
        <div className="ms-blast-pill-card">
          <div className="ms-blast-list-title">Kho liên quan ({(summary.warehouses || []).length})</div>
          <div className="ms-pill-wrap">
            {(summary.warehouses || []).length === 0
              ? <span className="muted">Chưa có bản ghi kho</span>
              : summary.warehouses.map((w) => <span key={w} className="pill">{w}</span>)}
          </div>
        </div>
        <div className="ms-blast-pill-card">
          <div className="ms-blast-list-title">Đại lý liên quan ({(summary.dealers || []).length})</div>
          <div className="ms-pill-wrap">
            {(summary.dealers || []).length === 0
              ? <span className="muted">Chưa xuất cho đại lý</span>
              : summary.dealers.map((d) => <span key={d} className="pill">{d}</span>)}
          </div>
        </div>
        <div className="ms-blast-pill-card">
          <div className="ms-blast-list-title">Thùng / Pallet &amp; Lô tem</div>
          <div className="ms-pill-wrap">
            {(summary.batchCodes || []).map((b) => <span key={b} className="badge info">{b}</span>)}
            {(summary.cartons || []).map((c) => <span key={c} className="badge secondary">{c}</span>)}
            {(summary.batchCodes || []).length === 0 && (summary.cartons || []).length === 0 && (
              <span className="muted">Không có</span>
            )}
          </div>
        </div>
      </div>
    </div>
  )
}

export function GenealogyGraph({ graph, onSelectNode }) {
  const [edgePage, setEdgePage] = useState(1)
  const [edgePageSize, setEdgePageSize] = useState(15)

  useEffect(() => {
    setEdgePage(1)
  }, [graph?.query, graph?.direction, graph?.depth])

  const nodesByTier = useMemo(() => {
    const map = new Map(TIER_META.map((t) => [t.level, []]))
    for (const n of graph?.nodes || []) {
      const bucket = map.get(n.level) || map.get(3)
      bucket.push(n)
    }
    return TIER_META.map((t) => ({ ...t, nodes: map.get(t.level) || [] })).filter((t) => t.nodes.length > 0)
  }, [graph])

  if (!graph || !graph.found) {
    return (
      <div className="empty-box" style={{ padding: 24, textAlign: 'center', border: '1px dashed var(--border)', borderRadius: 12 }}>
        <div style={{ fontWeight: 700, marginBottom: 4 }}>Chưa tìm thấy cây phả hệ cho mã truy vấn</div>
        <div className="muted">Hãy nhập Số lô SX (vd: <code>L2026-001</code>), Mã lô tem (<code>LOTSEED01</code>), Mã thùng (<code>BOX-2026-001</code>) hoặc chọn nhanh từ danh sách bên trên.</div>
      </div>
    )
  }

  const edges = graph.edges || []
  const pagedEdges = edges.slice((edgePage - 1) * edgePageSize, edgePage * edgePageSize)

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
      <div className="ms-tree-scroll">
        <div className="ms-tree-board">
          {nodesByTier.map((tier, idx) => (
            <div key={tier.level} className="ms-tree-col">
              <div className="ms-tree-col-head" style={{ borderColor: tier.tone, background: tier.bg, color: tier.tone }}>
                <span>{tier.title}</span>
                <span className="ms-tree-count">{tier.nodes.length}</span>
              </div>
              <div className="ms-tree-nodes">
                {tier.nodes.slice(0, 12).map((n) => {
                  const isSeed = n.direction === 'seed'
                  const isRecalled = String(n.status || '').toUpperCase() === 'RECALLED'
                  return (
                    <button
                      key={n.id}
                      type="button"
                      className={`ms-tree-node ${isSeed ? 'is-seed' : ''} ${isRecalled ? 'is-recalled' : ''}`}
                      onClick={() => onSelectNode && onSelectNode(n.code)}
                      title={`Bấm để truy vết từ ${n.code}`}
                    >
                      <div className="ms-tree-node-top">
                        <span className="mono ms-tree-code">{n.code}</span>
                        <span className={`badge ${isSeed ? 'primary' : isRecalled ? 'danger' : n.direction === 'upstream' ? 'info' : 'secondary'}`}>
                          {isSeed ? 'Gốc tìm' : isRecalled ? 'RECALLED' : n.direction === 'upstream' ? `Ngược -${n.hop}` : `Xuôi +${n.hop}`}
                        </span>
                      </div>
                      <div className="ms-tree-node-lbl">{n.label}</div>
                      <div className="ms-tree-node-meta">
                        {n.areaCode ? <span>KV: <b>{n.areaCode}</b></span> : null}
                        {n.quantity > 0 ? <span>SL: <b>{fmtNum(n.quantity)}</b> {n.unit || ''}</span> : null}
                        {n.eventRefNo ? <span className="mono">{n.eventRefNo}</span> : null}
                      </div>
                    </button>
                  )
                })}
                {tier.nodes.length > 12 && (
                  <div className="muted" style={{ fontSize: 11.5, textAlign: 'center', padding: 4 }}>
                    + {tier.nodes.length - 12} nút khác trong tầng này
                  </div>
                )}
              </div>
              {idx < nodesByTier.length - 1 && <div className="ms-tree-connector" aria-hidden="true">→</div>}
            </div>
          ))}
        </div>
      </div>

      <div>
        <div className="card-header" style={{ marginBottom: 8, paddingBottom: 8 }}>
          <h3 className="card-title" style={{ fontSize: 14.5 }}>Danh sách Chặng liên kết Đa tầng ({edges.length} liên kết BFS)</h3>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Tầng nguồn</th>
                <th>Mã nguồn</th>
                <th>Quan hệ chuỗi cung ứng</th>
                <th>Tầng đích</th>
                <th>Mã đích</th>
                <th className="right">Số lượng</th>
                <th>Chứng từ</th>
                <th>Khu vực</th>
              </tr>
            </thead>
            <tbody>
              {pagedEdges.map((e) => (
                <tr key={e.id}>
                  <td><span className="badge secondary">{e.fromNodeType}</span></td>
                  <td className="mono">
                    <button type="button" className="btn-link" onClick={() => onSelectNode && onSelectNode(e.fromNodeCode)}>
                      {e.fromNodeCode}
                    </button>
                  </td>
                  <td><span className="badge info">{e.relationLabel || e.relationType}</span></td>
                  <td><span className="badge secondary">{e.toNodeType}</span></td>
                  <td className="mono">
                    <button type="button" className="btn-link" onClick={() => onSelectNode && onSelectNode(e.toNodeCode)}>
                      {e.toNodeCode}
                    </button>
                  </td>
                  <td className="right mono">{e.quantity > 0 ? `${fmtNum(e.quantity)} ${e.unit || ''}` : '—'}</td>
                  <td className="mono">{e.eventRefNo || '—'}</td>
                  <td>{e.areaCode || '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <Pager
          page={edgePage}
          pageSize={edgePageSize}
          total={edges.length}
          onPage={setEdgePage}
          onPageSize={(sz) => { setEdgePageSize(sz); setEdgePage(1) }}
        />
      </div>
    </div>
  )
}

export function QuarantineActionModal({ open, campaign, onClose, onConfirm, busy }) {
  const [reason, setReason] = useState('')

  useEffect(() => {
    if (open && campaign) {
      setReason(campaign.reason || '')
    }
  }, [open, campaign])

  if (!open || !campaign) return null

  return (
    <Modal
      title={`Xác nhận Cách ly Khẩn cấp (Quarantine) · ${campaign.campaignCode}`}
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn gray sm" onClick={onClose} disabled={busy}>Hủy bỏ</button>
          <button
            type="button"
            className="btn danger sm"
            disabled={busy}
            onClick={() => onConfirm(campaign.id, reason)}
          >
            {busy ? 'Đang khóa nguyên tử...' : 'Khóa RECALLED & Phát thông báo'}
          </button>
        </>
      }
    >
      <div className="flash err" style={{ marginBottom: 12 }}>
        <span>
          Hành động này thực thi giao dịch DB nguyên tử (Atomic Transaction): chuyển toàn bộ lô tem thuộc{' '}
          <b>{campaign.lotCode}</b> sang <code>Recalled</code> và khóa <b>{fmtNum(campaign.impactedStampsCount)}</b> mã QR sang trạng thái <b>RECALLED</b>.
        </span>
      </div>
      <div className="dl" style={{ marginBottom: 12 }}>
        <div className="dl-item"><span className="k">Chiến dịch</span><span className="v mono">{campaign.campaignCode}</span></div>
        <div className="dl-item"><span className="k">Mã lô / Batch</span><span className="v mono">{campaign.lotCode} · {campaign.batchCode || '—'}</span></div>
        <div className="dl-item"><span className="k">Kho bị phong tỏa</span><span className="v">{fmtNum(campaign.impactedWarehousesCount)} kho</span></div>
        <div className="dl-item"><span className="k">Đại lý nhận thông báo</span><span className="v">{fmtNum(campaign.impactedDealersCount)} đại lý</span></div>
      </div>
      <div className="f-item" style={{ width: '100%' }}>
        <label>Lý do thu hồi &amp; cách ly chính thức</label>
        <textarea
          rows={3}
          value={reason}
          onChange={(e) => setReason(e.target.value)}
          placeholder="Nhập nguyên nhân thu hồi khẩn cấp để ghi vào Audit Log & Phiếu thông báo PDF..."
        />
      </div>
    </Modal>
  )
}

export function RecallSimulator({ flash, prefillLot = '', onSimulated }) {
  const [lotCode, setLotCode] = useState(prefillLot || 'L2026-001')
  const [reason, setReason] = useState('Kiểm tra chất lượng lô định kỳ & truy xuất phạm vi phân phối')
  const [busy, setBusy] = useState(false)
  const [quarantineBusy, setQuarantineBusy] = useState(false)
  const [campaigns, setCampaigns] = useState([])
  const [activeDetail, setActiveDetail] = useState(null)
  const [modalCampaign, setModalCampaign] = useState(null)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)

  useEffect(() => {
    if (prefillLot) setLotCode(prefillLot)
  }, [prefillLot])

  const loadList = async (selectId = null) => {
    try {
      const r = await api.recalls()
      const items = r.items || []
      setCampaigns(items)
      const targetId = selectId || activeDetail?.campaign?.id || items[0]?.id
      if (targetId) {
        const detail = await api.recallGet(targetId)
        setActiveDetail(detail)
      }
    } catch (e) {
      flash(false, e.message)
    }
  }

  useEffect(() => { loadList() }, [])

  const runSimulate = async (e) => {
    e?.preventDefault()
    if (!lotCode.trim()) return flash(false, 'Vui lòng nhập Mã lô hoặc Mã QR.')
    setBusy(true)
    try {
      const detail = await api.simulateRecall({ lotCode: lotCode.trim(), reason: reason.trim() })
      setActiveDetail(detail)
      flash(true, `Đã mô phỏng thu hồi ${detail.campaign.campaignCode}: ${detail.campaign.impactedStampsCount} tem QR, ${detail.campaign.impactedDealersCount} đại lý.`)
      await loadList(detail.campaign.id)
      onSimulated && onSimulated(detail)
    } catch (err) {
      flash(false, err.message)
    } finally {
      setBusy(false)
    }
  }

  const executeQuarantine = async (campaignId, finalReason) => {
    setQuarantineBusy(true)
    try {
      const res = await api.quarantineRecall(campaignId, { reason: finalReason, confirmQuarantine: true })
      setModalCampaign(null)
      flash(true, `Đã cách ly nguyên tử ${res.quarantinedStampsCount} tem QR (${res.quarantinedBatchesCount} lô) sang RECALLED.`)
      await loadList(campaignId)
    } catch (err) {
      flash(false, err.message)
    } finally {
      setQuarantineBusy(false)
    }
  }

  const pagedCampaigns = campaigns.slice((page - 1) * pageSize, page * pageSize)

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
      <form className="card" style={{ marginBottom: 0, background: '#f8fafc' }} onSubmit={runSimulate}>
        <div className="form-grid">
          <div className="f-item">
            <label>Mã lô SX / Mã lô tem / Serial QR</label>
            <input
              value={lotCode}
              onChange={(e) => setLotCode(e.target.value)}
              placeholder="VD: L2026-001 hoặc LOTSEED01"
            />
          </div>
          <div className="f-item" style={{ gridColumn: 'span 2' }}>
            <label>Lý do mô phỏng / Thu hồi</label>
            <input
              value={reason}
              onChange={(e) => setReason(e.target.value)}
              placeholder="Nhập nguyên nhân kiểm tra hoặc thu hồi..."
            />
          </div>
        </div>
        <div className="row" style={{ marginTop: 12, justifyContent: 'flex-end' }}>
          <button type="submit" className="btn" disabled={busy}>
            <Icon name="shield" size={14} /> {busy ? 'Đang tính Blast Radius...' : '1. Chạy Mô phỏng Thu hồi (Mock Recall)'}
          </button>
        </div>
      </form>

      {activeDetail?.campaign && (
        <div className="card" style={{ marginBottom: 0, borderColor: activeDetail.campaign.status === 'QUARANTINED' ? '#fecaca' : 'var(--brand-border)' }}>
          <div className="card-header">
            <div>
              <div className="row" style={{ gap: 8 }}>
                <h3 className="card-title">Chiến dịch {activeDetail.campaign.campaignCode}</h3>
                <StatusBadge value={activeDetail.campaign.status === 'QUARANTINED' ? 'RECALLED' : activeDetail.campaign.status} />
              </div>
              <div className="muted">
                Lô: <b className="mono">{activeDetail.campaign.lotCode}</b> · SP: <b>{activeDetail.campaign.productName || '—'}</b> · Tạo lúc {fmtDateTime(activeDetail.campaign.simulatedAtUtc)}
              </div>
            </div>
            <div className="row">
              <button
                type="button"
                className="btn ghost sm"
                onClick={() => api.recallNoticePdfPreview(activeDetail.campaign.id, activeDetail.campaign.campaignCode).catch((e) => flash(false, e.message))}
              >
                <Icon name="printer" size={14} /> Xem / In Thông báo PDF
              </button>
              {activeDetail.campaign.status !== 'QUARANTINED' && (
                <button
                  type="button"
                  className="btn danger sm"
                  onClick={() => setModalCampaign(activeDetail.campaign)}
                >
                  <Icon name="shield" size={14} /> 2. Cách ly 1-Click (Quarantine RECALLED)
                </button>
              )}
            </div>
          </div>

          <BlastRadiusSummary
            summary={activeDetail.blastRadius}
            title={`Phạm vi ảnh hưởng · ${activeDetail.campaign.campaignCode}`}
          />

          <div style={{ marginTop: 14 }}>
            <div style={{ fontWeight: 700, fontSize: 13, marginBottom: 6 }}>Biên bản Thông báo Thu hồi (Printable Notice)</div>
            <pre className="ms-notice-pre">{activeDetail.printableNotice}</pre>
          </div>
        </div>
      )}

      <div>
        <div className="card-header" style={{ marginBottom: 8, paddingBottom: 8 }}>
          <h3 className="card-title" style={{ fontSize: 15 }}>Lịch sử Chiến dịch Mô phỏng &amp; Thu hồi ({campaigns.length})</h3>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Mã chiến dịch</th>
                <th>Lô SX / Lô tem</th>
                <th>Sản phẩm</th>
                <th>Trạng thái</th>
                <th className="right">Kho</th>
                <th className="right">Đại lý</th>
                <th className="right">Tem ảnh hưởng</th>
                <th className="right">Đã khóa RECALLED</th>
                <th>Thời điểm</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {pagedCampaigns.length === 0 ? (
                <tr><td colSpan={10} className="muted" style={{ textAlign: 'center' }}>Chưa có chiến dịch mô phỏng thu hồi nào.</td></tr>
              ) : pagedCampaigns.map((c) => (
                <tr key={c.id} className={activeDetail?.campaign?.id === c.id ? 'is-selected' : ''}>
                  <td className="mono"><b>{c.campaignCode}</b></td>
                  <td className="mono">{c.lotCode} {c.batchCode ? `(${c.batchCode})` : ''}</td>
                  <td>{c.productName || '—'}</td>
                  <td><StatusBadge value={c.status === 'QUARANTINED' ? 'RECALLED' : c.status} /></td>
                  <td className="right tnum">{fmtNum(c.impactedWarehousesCount)}</td>
                  <td className="right tnum">{fmtNum(c.impactedDealersCount)}</td>
                  <td className="right tnum">{fmtNum(c.impactedStampsCount)}</td>
                  <td className="right tnum"><b>{fmtNum(c.quarantinedStampsCount)}</b></td>
                  <td className="mono">{fmtDateTime(c.simulatedAtUtc)}</td>
                  <td>
                    <div className="row" style={{ gap: 6 }}>
                      <button
                        type="button"
                        className="btn ghost xs"
                        onClick={() => api.recallGet(c.id).then(setActiveDetail).catch((e) => flash(false, e.message))}
                      >
                        Chi tiết
                      </button>
                      <button
                        type="button"
                        className="btn ghost xs"
                        onClick={() => api.recallNoticePdfPreview(c.id, c.campaignCode).catch((e) => flash(false, e.message))}
                      >
                        PDF
                      </button>
                      {c.status !== 'QUARANTINED' && (
                        <button type="button" className="btn danger xs" onClick={() => setModalCampaign(c)}>
                          Cách ly
                        </button>
                      )}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <Pager
          page={page}
          pageSize={pageSize}
          total={campaigns.length}
          onPage={setPage}
          onPageSize={(sz) => { setPageSize(sz); setPage(1) }}
        />
      </div>

      <QuarantineActionModal
        open={Boolean(modalCampaign)}
        campaign={modalCampaign}
        onClose={() => setModalCampaign(null)}
        onConfirm={executeQuarantine}
        busy={quarantineBusy}
      />
    </div>
  )
}

export default function LotGenealogyPage({ initialTab }) {
  const loc = useLocation()
  const [searchParams] = useSearchParams()
  const qLot = searchParams.get('lot') || ''
  const defaultTab = loc.pathname.includes('mock-recall') ? 'recall' : (initialTab || 'genealogy')
  const [tab, setTab] = useState(defaultTab)
  const [msg, setMsg] = useState(null)
  const [overview, setOverview] = useState({ totalEdges: 0, totalBatches: 0, totalRecallCampaigns: 0, lots: [] })
  const [query, setQuery] = useState(qLot || 'L2026-001')
  const [direction, setDirection] = useState('both')
  const [depth, setDepth] = useState(6)
  const [graph, setGraph] = useState(null)
  const [loading, setLoading] = useState(false)
  const [prefillRecallLot, setPrefillRecallLot] = useState(qLot || '')

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 5000)
  }

  useEffect(() => {
    if (loc.pathname.includes('mock-recall')) setTab('recall')
    else if (loc.pathname.includes('genealogy')) setTab('genealogy')
  }, [loc.pathname])

  const runTrace = async (targetCode = query, dir = direction, d = depth) => {
    const clean = String(targetCode || '').trim()
    if (!clean) return
    setLoading(true)
    try {
      const res = await api.traceGenealogy(clean, dir, d)
      setGraph(res)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    api.genealogyOverview()
      .then((ov) => {
        setOverview(ov)
        const initialCode = qLot || ov?.lots?.[0]?.lotNo || 'L2026-001'
        setQuery(initialCode)
        runTrace(initialCode, direction, depth)
      })
      .catch((e) => flash(false, e.message))
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [])

  useVinaPageExport({
    title: tab === 'recall' ? 'Mô phỏng Thu hồi & Cách ly Lô' : 'Phả hệ Lô & Truy xuất Nguồn gốc Đa chặng',
    onExcel: () => api.exportScreenExcel({
      title: 'Phả hệ Lô & Liên kết Truy xuất Nguồn gốc',
      subtitle: `Truy vấn: ${graph?.query || query} (${graph?.edges?.length || 0} chặng)`,
      fileName: 'MiniStamp-LotGenealogy',
      columns: [
        { key: 'fromNodeType', label: 'Tầng nguồn' },
        { key: 'fromNodeCode', label: 'Mã nguồn' },
        { key: 'relationLabel', label: 'Quan hệ' },
        { key: 'toNodeType', label: 'Tầng đích' },
        { key: 'toNodeCode', label: 'Mã đích' },
        { key: 'quantity', label: 'Số lượng' },
        { key: 'eventRefNo', label: 'Chứng từ' },
        { key: 'areaCode', label: 'Khu vực' },
      ],
      rows: graph?.edges || [],
    }),
    onPdf: () => api.exportScreenPdf({
      title: 'Báo cáo Phả hệ Lô & Truy xuất Đa chặng',
      subtitle: `Truy vấn: ${graph?.query || query} (${graph?.edges?.length || 0} chặng)`,
      fileName: 'MiniStamp-LotGenealogy',
      columns: [
        { key: 'fromNodeType', label: 'Tầng nguồn' },
        { key: 'fromNodeCode', label: 'Mã nguồn' },
        { key: 'relationLabel', label: 'Quan hệ' },
        { key: 'toNodeCode', label: 'Mã đích' },
        { key: 'eventRefNo', label: 'Chứng từ' },
      ],
      rows: graph?.edges || [],
    }),
  }, [tab, graph, query])

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
      <div className="card hero-banner" style={{ marginBottom: 0 }}>
        <div className="card-header" style={{ marginBottom: 10, paddingBottom: 10 }}>
          <div>
            <h2 className="card-title">Phả hệ Lô hàng Đa chặng &amp; Mô phỏng Thu hồi Cách ly (Lot Genealogy &amp; Mock Recall)</h2>
            <div className="muted">
              Truy xuất BFS xuôi/ngược dòng từ Lô nguyên liệu → Lô tem QR → Thùng/Pallet → Kho → Đại lý → Quét người tiêu dùng &amp; Khóa cách ly 1-Click
            </div>
          </div>
          <div className="row">
            <span className="badge primary">{fmtNum(overview.totalBatches)} lô tem</span>
            <span className="badge info">{fmtNum(overview.totalEdges)} cạnh phả hệ</span>
            <span className="badge warning">{fmtNum(overview.totalRecallCampaigns)} chiến dịch thu hồi</span>
          </div>
        </div>

        <div className="tabs" style={{ marginBottom: 0 }}>
          <button
            type="button"
            className={`tab-btn ${tab === 'genealogy' ? 'active' : ''}`}
            onClick={() => setTab('genealogy')}
          >
            1. Cây Phả hệ Lô (Forward / Backward BFS)
          </button>
          <button
            type="button"
            className={`tab-btn ${tab === 'recall' ? 'active' : ''}`}
            onClick={() => setTab('recall')}
          >
            2. Mô phỏng Thu hồi &amp; Cách ly Khẩn cấp
          </button>
        </div>
      </div>

      <Flash msg={msg} onClose={() => setMsg(null)} />

      {tab === 'genealogy' && (
        <div className="card" style={{ marginBottom: 0 }}>
          <form
            className="filter-bar"
            onSubmit={(e) => {
              e.preventDefault()
              runTrace(query, direction, depth)
            }}
          >
            <div className="f-item" style={{ flex: 2 }}>
              <label>Mã lô SX / Mã lô tem / Thùng / Serial QR</label>
              <input
                value={query}
                onChange={(e) => setQuery(e.target.value)}
                placeholder="VD: L2026-001, LOTSEED01, BOX-2026-001, KHO.HN.A01..."
              />
            </div>
            <div className="f-item">
              <label>Hướng truy vết BFS</label>
              <select value={direction} onChange={(e) => { setDirection(e.target.value); runTrace(query, e.target.value, depth) }}>
                <option value="both">Hai chiều (Ngược + Xuôi)</option>
                <option value="forward">Xuôi dòng (Forward)</option>
                <option value="backward">Ngược dòng (Backward)</option>
              </select>
            </div>
            <div className="f-item">
              <label>Độ sâu (Hops)</label>
              <select value={depth} onChange={(e) => { const d = Number(e.target.value); setDepth(d); runTrace(query, direction, d) }}>
                {[2, 4, 6, 8, 10].map((d) => <option key={d} value={d}>{d} tầng</option>)}
              </select>
            </div>
            <div className="f-item" style={{ justifyContent: 'flex-end' }}>
              <button type="submit" className="btn" disabled={loading}>
                <Icon name="search" size={14} /> {loading ? 'Đang truy vết...' : 'Truy xuất Phả hệ'}
              </button>
            </div>
          </form>

          {(overview.lots || []).length > 0 && (
            <div className="ms-chip-bar">
              <span className="muted" style={{ fontWeight: 600 }}>Chọn nhanh lô:</span>
              {overview.lots.slice(0, 8).map((l) => (
                <button
                  key={l.batchId}
                  type="button"
                  className={`ms-chip-btn ${query === l.lotNo || query === l.batchCode ? 'is-active' : ''}`}
                  onClick={() => {
                    const nextCode = l.lotNo || l.batchCode
                    setQuery(nextCode)
                    runTrace(nextCode, direction, depth)
                  }}
                >
                  <span className="mono">{l.lotNo || l.batchCode}</span>
                  <span>({l.batchCode})</span>
                </button>
              ))}
            </div>
          )}

          {graph?.found && (
            <div style={{ marginBottom: 16 }}>
              <BlastRadiusSummary
                summary={graph.summary}
                activeLot={graph.query}
                onSimulateLot={(lot) => {
                  setPrefillRecallLot(lot)
                  setTab('recall')
                }}
              />
            </div>
          )}

          <GenealogyGraph
            graph={graph}
            onSelectNode={(code) => {
              setQuery(code)
              runTrace(code, direction, depth)
            }}
          />
        </div>
      )}

      {tab === 'recall' && (
        <div className="card" style={{ marginBottom: 0 }}>
          <RecallSimulator
            flash={flash}
            prefillLot={prefillRecallLot}
            onSimulated={() => runTrace(query, direction, depth)}
          />
        </div>
      )}
    </div>
  )
}
