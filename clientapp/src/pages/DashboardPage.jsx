/**
 * DashboardPage.jsx: máy in tem chạy ngang đầu trang, mỗi cuộn một lô; dưới là việc chờ xử lý và lượt quét mới nhất.
 */
import React, { useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, fmtDateTime, fmtNum } from '../api'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { VinaWorkflowMap, useVinaPageExport } from '../vinacore-ui'
import { VinaScene } from '../scene/VinaScene.jsx'
import { Part, useSources } from './useSources.jsx'
import '@fontsource-variable/bricolage-grotesque/wght.css'
import './dashboard.css'

const SOURCES = {
  dash: () => api.dashboard(),
  batches: () => api.batches(),
  gps: () => api.gpsSearches({}),
  fraud: () => api.fraudAlerts({}),
  printer: () => api.printerOrders({}),
  customers: () => api.customers({}),
  invIn: () => api.inventoryIns({}),
  invOut: () => api.inventoryOuts({}),
}
const rowsOf = (v) => (Array.isArray(v) ? v : v?.items || [])
const totalOf = (v) => v?.total ?? rowsOf(v).length
const upper = (v) => String(v || '').toUpperCase()

export default function DashboardPage() {
  const nav = useNavigate()
  const { data, part } = useSources(SOURCES)
  const [err, setErr] = useState('')
  const dash = data.dash
  const batches = rowsOf(data.batches)
  const gpsLogs = rowsOf(data.gps)
  const fraudAlerts = rowsOf(data.fraud)
  const printerOrders = rowsOf(data.printer)
  const stats = data.invIn && data.invOut ? { customers: totalOf(data.customers), invIn: totalOf(data.invIn), invOut: totalOf(data.invOut) } : null

  const buildDashboardPayload = () => {
    const summaryRows = [
      { nhom: 'KPI', chiTieu: 'Sản phẩm dán tem', giaTri: dash?.products ?? 0, ghiChu: 'Danh mục hàng hóa' },
      { nhom: 'KPI', chiTieu: 'Lô tem QR phát hành', giaTri: dash?.batches ?? 0, ghiChu: 'Sinh lô QR & PIN phủ cào' },
      { nhom: 'KPI', chiTieu: 'Tem QR đã sinh', giaTri: dash?.stamps ?? 0, ghiChu: 'Mã xác thực duy nhất' },
      { nhom: 'KPI', chiTieu: 'Đã kích hoạt bảo hành', giaTri: dash?.activated ?? 0, ghiChu: 'Bảo hành điện tử' },
      { nhom: 'KPI', chiTieu: 'Đại lý & Khách hàng', giaTri: stats?.customers ?? 0, ghiChu: 'Mạng lưới phân phối' },
      { nhom: 'KPI', chiTieu: 'Phiếu nhập / xuất kho', giaTri: stats ? stats.invIn + stats.invOut : 0, ghiChu: 'Quản trị kho tem' },
      ...gpsLogs.slice(0, 20).map(g => ({
        nhom: 'Quét GPS gần nhất',
        chiTieu: g.productID || g.productId || '—',
        giaTri: g.phoneNumber || '—',
        ghiChu: `${g.ipLocation || g.location || '—'} (${g.locationX || g.latitude || ''}, ${g.locationY || g.longitude || ''})`,
      })),
    ]
    return {
      title: 'Tổng quan Điều hành Chống giả & Bảo hành Điện tử',
      subtitle: `MiniStamp VinaCore QR Shield · ${summaryRows.length} chỉ số & nhật ký GPS`,
      fileName: 'MiniStamp-TongQuanDieuHanh',
      columns: [
        { key: 'nhom', label: 'Nhóm' },
        { key: 'chiTieu', label: 'Chỉ tiêu / Mã QR' },
        { key: 'giaTri', label: 'Giá trị / SĐT' },
        { key: 'ghiChu', label: 'Diễn giải / Vị trí GPS' },
      ],
      rows: summaryRows,
    }
  }

  const fail = (e) => setErr(e?.message || 'Không xuất được tệp.')
  useVinaPageExport({
    title: 'Tổng quan Chống giả',
    onExcel: () => api.exportScreenExcel(buildDashboardPayload()).catch(fail),
    onPdf: () => api.exportScreenPdf(buildDashboardPayload()).catch(fail),
  }, [dash, stats, gpsLogs])

  // Sáu lô đang có nhiều tem nhất: mỗi lô một cuộn trên máy
  const rolls = useMemo(() => data.batches && [...batches].sort((a, b) => b.quantity - a.quantity || b.id - a.id).slice(0, 6), [data.batches]) // eslint-disable-line react-hooks/exhaustive-deps
  const scene = useMemo(() => rolls && rolls.map((b) => ({ name: b.product || b.code, qty: Number(b.quantity) || 0, active: Number(b.activated) || 0 })), [rolls])

  const openFraud = fraudAlerts.filter((a) => !['RESOLVED', 'IGNORED', 'CLOSED'].includes(upper(a.status)))
  const printing = printerOrders.filter((p) => !['COMPLETED', 'DONE'].includes(upper(p.status)))
  const left = printing.reduce((s, p) => s + (Number(p.printRemainQty) || 0), 0)
  const suspicious = gpsLogs.filter((g) => /cảnh báo|lấn vùng/i.test(g.ipLocation || g.location || ''))
  const alertCount = openFraud.length || suspicious.length
  const printerPending = printing.length
  const products = [...(dash?.byProduct || [])]
  const most = Math.max(1, ...products.map((p) => p.count))

  const workflowSteps = useMemo(() => {
    return [
      {
        id: 'mst-b1',
        stepNo: 1,
        phase: 'input',
        title: 'Sản phẩm và mẫu tem',
        subtitle: 'Hàng dán tem, mẫu tem và máy in.',
        role: 'Sản xuất',
        count: dash?.products ?? 0,
        countLabel: 'sản phẩm',
        status: 'ok',
        route: '/catalog/mst-products',
      },
      {
        id: 'mst-b2',
        stepNo: 2,
        phase: 'input',
        title: 'Sinh lô tem và mã PIN',
        subtitle: 'Mỗi tem một mã QR và một mã PIN phủ cào.',
        role: 'Vận hành',
        count: dash?.batches ?? 0,
        countLabel: 'lô tem QR',
        status: 'ok',
        route: '/stamp-batches?tab=gentimes',
      },
      {
        id: 'mst-b3',
        stepNo: 3,
        phase: 'process',
        title: 'In tem, đóng hộp',
        subtitle: 'Lệnh in, kiểm tem, ghép hộp và thùng.',
        role: 'Xưởng in',
        count: printerOrders.length || (dash?.stamps ?? 0),
        countLabel: printerOrders.length ? 'lệnh in tem' : 'tem QR',
        status: printerPending > 0 ? 'warn' : 'ok',
        route: '/printer-mng',
      },
      {
        id: 'mst-b4',
        stepNo: 4,
        phase: 'process',
        title: 'Nhập kho, xuất cho đại lý',
        subtitle: 'Phiếu nhập, phiếu xuất theo vùng đại lý.',
        role: 'Kho vận',
        count: stats ? stats.invIn + stats.invOut : 0,
        countLabel: 'phiếu kho',
        status: 'ok',
        route: '/inventory-out',
      },
      {
        id: 'mst-b5',
        stepNo: 5,
        phase: 'approve',
        title: 'Khách quét và kích hoạt',
        subtitle: 'Xác thực hàng thật, mở bảo hành điện tử.',
        role: 'Khách hàng',
        count: dash?.activated ?? 0,
        countLabel: 'đã kích hoạt',
        status: 'ok',
        route: '/verify-activation',
      },
      {
        id: 'mst-b6',
        stepNo: 6,
        phase: 'finance',
        title: 'Cảnh báo tem nghi giả',
        subtitle: 'Quét sai vùng, quét lặp, thu hồi mã.',
        role: 'Kiểm soát',
        count: alertCount || gpsLogs.length,
        countLabel: alertCount > 0 ? 'cảnh báo' : 'lượt quét GPS',
        status: alertCount > 0 ? 'danger' : 'ok',
        route: '/fraud-bi?tab=alerts',
      },
      {
        id: 'mst-b7',
        stepNo: 7,
        phase: 'done',
        title: 'Báo cáo',
        subtitle: 'Sản lượng, doanh thu và gian lận.',
        role: 'Quản lý',
        count: REPORTS_CATALOG.length,
        countLabel: 'báo cáo',
        status: 'ok',
        route: '/reports',
      },
    ]
  }, [dash, stats, printerOrders, printerPending, alertCount, gpsLogs]) // eslint-disable-line react-hooks/exhaustive-deps

  return (
    <div className="lp" data-dash="dai-ngang">
      <VinaScene className="lp-scene" load={() => import('../scene/labelpress.js')} data={scene} label="Máy in tem, mỗi cuộn một lô" onPick={(i) => nav(`/stamp-batches/${rolls[i].id}`)}
        items={(rolls || []).map((b) => ({ label: b.product || b.code, note: `lô ${b.lotNo || b.code}, ${fmtNum(b.activated)}/${fmtNum(b.quantity)} đã kích hoạt` }))} />
      {err && <div className="flash err">{err}</div>}

      <section className="lp-lead">
        <Part of={part('dash')} height={150}>
          <h1><b>{fmtNum(dash?.activated)}</b><span>tem đã kích hoạt<small>trong {fmtNum(dash?.stamps)} tem của {fmtNum(dash?.batches)} lô</small></span></h1>
        </Part>
        <div className="lp-do">
          <button type="button" className="main" onClick={() => nav('/stamp-batches')}>Sinh lô tem</button>
          <button type="button" onClick={() => nav('/verify-activation')}>Tra cứu tem</button>
        </div>
      </section>

      <section className="lp-now">
        <Part of={part('fraud')} height={70}>
          <button type="button" className={openFraud.length ? 'hot' : ''} onClick={() => nav('/fraud-bi?tab=alerts')}><b>{fmtNum(openFraud.length)}</b>cảnh báo tem nghi giả chưa xử lý</button>
        </Part>
        <Part of={part('printer')} height={70}>
          <button type="button" onClick={() => nav('/printer-mng')}><b>{fmtNum(printing.length)}</b>lệnh in còn dở, thiếu {fmtNum(left)} tem</button>
        </Part>
        <Part of={part('gps')} height={70}>
          <button type="button" onClick={() => nav('/verify-activation')}><b>{fmtNum(suspicious.length)}</b>lượt quét sai vùng hoặc quét lặp</button>
        </Part>
      </section>

      <div className="lp-two">
        <section>
          <h2>Lượt quét mới nhất</h2>
          <Part of={part('gps')} height={320}>
            {gpsLogs.length === 0 ? <p>Chưa có lượt quét nào.</p> : (
              <table data-no-row-detail="true">
                <thead><tr><th>Mã tem</th><th>Nơi quét</th><th>Lúc</th></tr></thead>
                <tbody>
                  {gpsLogs.slice(0, 8).map((g) => {
                    const place = g.ipLocation || g.location || 'Không rõ nơi quét'
                    const note = place.match(/\(([^)]*)\)/)?.[1]
                    const bad = /cảnh báo|lấn vùng/i.test(place)
                    return (
                      <tr key={g.id} onClick={() => nav(`/verify-activation/${encodeURIComponent(g.id)}?type=gps`)}>
                        <td><button type="button">{g.productID || g.productId || `Lượt ${g.id}`}</button></td>
                        <td>{place.replace(/\s*\([^)]*\)/, '')}{note && <em className={bad ? 'bad' : ''}>{note.replace('!', '')}</em>}</td>
                        <td>{fmtDateTime(g.createDTimeUTC || g.searchDTimeUTC)}</td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            )}
          </Part>
        </section>
        <section>
          <h2>Tem theo sản phẩm</h2>
          <Part of={part('dash')} height={320}>
            {products.length === 0 ? <p>Chưa có tem nào.</p> : (
              <ul className="lp-reel">{products.map((p, i) => <li key={p.product}><span>{p.product}</span><i className={`r${i % 6}`} style={{ width: `${(p.count / most) * 100}%` }} /><b>{fmtNum(p.count)}</b></li>)}</ul>
            )}
          </Part>
        </section>
      </div>

      <VinaWorkflowMap title="Đường đi của con tem" subtitle="" steps={dash ? workflowSteps : workflowSteps.map((s) => ({ ...s, count: '…' }))} activeStepId="mst-b3" onSelectStep={(step) => step?.route && nav(step.route)} />
    </div>
  )
}
