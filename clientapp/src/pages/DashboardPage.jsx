/**
 * DashboardPage.jsx — Bảng điều hành tổng quan MiniStamp (VinaCore QR Shield).
 * Hiển thị KPI điều hành, biểu đồ cột sản lượng tem theo sản phẩm, biểu đồ Donut tỷ trọng xác thực
 * và bảng hoạt động quét QR định vị GPS gần nhất.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, fmtDateTime, fmtNum } from '../api'
import { EnterpriseBarChart, EnterpriseDonutChart, Icon } from '../components/EnterprisePrimitives'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { VinaWorkflowMap, useVinaPageExport } from '../vinacore-ui'

/**
 * Trang tổng quan điều hành hệ thống chống giả và bảo hành điện tử.
 */
export default function DashboardPage() {
  const nav = useNavigate()
  const [dash, setDash] = useState(null)
  const [stamps, setStamps] = useState([])
  const [gpsLogs, setGpsLogs] = useState([])
  const [verifiedIds, setVerifiedIds] = useState([])
  const [batches, setBatches] = useState([])
  const [invIns, setInvIns] = useState([])
  const [invOuts, setInvOuts] = useState([])
  const [printerOrders, setPrinterOrders] = useState([])
  const [fraudAlerts, setFraudAlerts] = useState([])
  const [stats, setStats] = useState(null)
  const [err, setErr] = useState('')

  useEffect(() => {
    Promise.allSettled([
      api.dashboard(),
      api.stamps({}),
      api.gpsSearches({}),
      api.customers({}),
      api.inventoryIns({}),
      api.inventoryOuts({}),
      api.verifiedIds({}),
      api.orderSrs({ page: 0, pageSize: 1 }),
      api.printerOrders({}),
      api.fraudAlerts({}),
      api.batches(),
    ]).then(([d, st, gps, cust, invIn, invOut, ver, ord, prn, frd, bat]) => {
      const len = r => r.status === 'fulfilled' ? (r.value?.total ?? r.value?.items?.length ?? 0) : 0
      if (d.status === 'fulfilled') setDash(d.value)
      if (st.status === 'fulfilled') setStamps(st.value.items || [])
      if (gps.status === 'fulfilled') setGpsLogs(gps.value.items || [])
      if (invIn.status === 'fulfilled') setInvIns(invIn.value.items || [])
      if (invOut.status === 'fulfilled') setInvOuts(invOut.value.items || [])
      if (ver.status === 'fulfilled') setVerifiedIds(ver.value.items || [])
      if (prn.status === 'fulfilled') setPrinterOrders(prn.value.items || [])
      if (frd.status === 'fulfilled') setFraudAlerts(frd.value.items || [])
      if (bat.status === 'fulfilled') setBatches(Array.isArray(bat.value) ? bat.value : (bat.value?.items || []))
      setStats({
        customers: len(cust),
        invIn: len(invIn),
        invOut: len(invOut),
        verifiedIds: len(ver),
        orderSrs: len(ord),
      })
    }).catch(e => setErr(e.message))
  }, [])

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

  useVinaPageExport({
    title: 'Tổng quan Chống giả',
    onExcel: () => api.exportScreenExcel(buildDashboardPayload()),
    onPdf: () => api.exportScreenPdf(buildDashboardPayload()),
  }, [dash, stats, gpsLogs])

  const cards = [
    { label: 'Sản phẩm dán tem', val: dash?.products, to: '/catalog/mst-products', hint: 'Danh mục hàng hóa', icon: 'layers', delta: 'Hoạt động' },
    { label: 'Lô tem QR phát hành', val: dash?.batches, to: '/stamp-batches', hint: 'Sinh lô QR & PIN phủ cào', icon: 'qr', delta: 'Sẵn sàng' },
    { label: 'Tem QR đã sinh', val: dash?.stamps, to: '/stamp-batches', hint: 'Mã xác thực duy nhất', icon: 'shield', delta: '100% Độc nhất' },
    { label: 'Đã kích hoạt bảo hành', val: dash?.activated, to: '/verify-activation', hint: 'Bảo hành điện tử', icon: 'chart', delta: 'Chính hãng' },
    { label: 'Đại lý & Khách hàng', val: stats?.customers, to: '/catalog/mst-customers', hint: 'Mạng lưới phân phối', icon: 'users' },
    { label: 'Phiếu nhập / xuất kho', val: stats ? stats.invIn + stats.invOut : null, to: '/inventory-out', hint: 'Quản trị kho tem & lô', icon: 'warehouse' },
    { label: 'Đơn đặt hàng tem ĐL', val: stats?.orderSrs, to: '/dealer-distribution', hint: 'Đơn hàng & Khuyến mãi', icon: 'order' },
    { label: 'Trung tâm Báo cáo', val: REPORTS_CATALOG.length, to: '/reports', hint: `${CATALOG_REGISTRY.length} phân hệ danh mục`, icon: 'finance' },
  ]

  const barData = useMemo(() => {
    const palette = ['#be123c', '#e11d48', '#f43f5e', '#fb7185', '#9f1239', '#881337']
    return (dash?.byProduct || []).map((g, i) => ({
      label: g.product || 'Sản phẩm',
      value: g.count || 0,
      color: palette[i % palette.length]
    }))
  }, [dash])

  const donutSlices = useMemo(() => {
    const totalStamps = dash?.stamps ?? stamps.length
    const activated = dash?.activated ?? stamps.filter(s => s.status === 1).length
    const warning = stamps.filter(s => s.status === 2 || (s.scanCount || 0) > 20).length
    const waiting = Math.max(0, totalStamps - activated - warning)
    return [
      { label: 'Chính hãng chờ kích hoạt', value: waiting, color: '#0284c7' },
      { label: 'Đã kích hoạt bảo hành', value: activated, color: '#059669' },
      { label: 'Cảnh báo / Thu hồi', value: warning, color: '#dc2626' },
    ]
  }, [dash, stamps])

  const workflowSteps = useMemo(() => {
    const printerPending = printerOrders.filter(p => String(p.status || '').toUpperCase() !== 'COMPLETED' && String(p.status || '').toUpperCase() !== 'DONE').length
    const openFraud = fraudAlerts.filter(a => !['RESOLVED', 'IGNORED', 'CLOSED'].includes(String(a.status || '').toUpperCase())).length
    const gpsWarnings = gpsLogs.filter(g => {
      const loc = (g.ipLocation || g.location || '').toLowerCase()
      return loc.includes('cảnh báo') || loc.includes('lấn vùng')
    }).length
    const alertCount = openFraud || gpsWarnings

    return [
      {
        id: 'mst-b1',
        stepNo: 1,
        phase: 'input',
        title: 'Sản phẩm & Xưởng in Tem',
        subtitle: 'Chuẩn hóa danh mục hàng hóa dán tem, mẫu tem QR & thiết bị xưởng in.',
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
        title: 'Sinh Lô Serial / Mã PIN Phủ cào',
        subtitle: 'Tạo đợt sinh tem, cấp phát Serial định danh & cặp mã PIN phủ cào bảo mật.',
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
        title: 'In Tem & Đóng gói 3 cấp',
        subtitle: 'Đẩy hàng đợi máy in Honeywell Spooler, kiểm định QC & ghép hộp/thùng 3 cấp.',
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
        title: 'Nhập kho & Xuất phân phối Đại lý',
        subtitle: 'Nhập kho tem thành phẩm, xuất phân phối theo vùng đại lý & đơn hàng SO/DL.',
        role: 'Kho vận',
        count: stats ? stats.invIn + stats.invOut : 0,
        countLabel: 'phiếu kho ĐL',
        status: 'ok',
        route: '/inventory-out',
      },
      {
        id: 'mst-b5',
        stepNo: 5,
        phase: 'approve',
        title: 'Tra cứu QR & Kích hoạt Bảo hành',
        subtitle: 'Người tiêu dùng quét QR xác thực chính hãng & kích hoạt bảo hành điện tử.',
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
        title: 'Cảnh báo Lấn vùng GPS & Gian lận',
        subtitle: 'Phát hiện quét lấn vùng đại lý, di chuyển bất thường & thu hồi mã nghi giả.',
        role: 'Kiểm soát',
        count: alertCount || gpsLogs.length,
        countLabel: alertCount > 0 ? 'cảnh báo GPS' : 'lượt quét GPS',
        status: alertCount > 0 ? 'danger' : 'ok',
        route: '/fraud-bi?tab=alerts',
      },
      {
        id: 'mst-b7',
        stepNo: 7,
        phase: 'done',
        title: 'Báo cáo Sell-In/Through & Doanh thu Tem',
        subtitle: 'Báo cáo sản lượng Sell-In/Sell-Through, doanh thu phát hành tem & Fraud BI.',
        role: 'Quản lý',
        count: REPORTS_CATALOG.length,
        countLabel: 'báo cáo BI',
        status: 'ok',
        route: '/reports',
      },
    ]
  }, [dash, stats, printerOrders, fraudAlerts, gpsLogs])

  return (
    <div>
      <VinaWorkflowMap
        title="Bản đồ Luồng Tem Chống giả VinaCore QR — 7 Bước Chuẩn"
        subtitle="Lọc theo vai trò (Sản xuất, Vận hành, Xưởng in, Kho vận, Khách hàng, Kiểm soát, Quản lý) hoặc bấm từng bước để thao tác."
        steps={workflowSteps}
        activeStepId="mst-b3"
        onSelectStep={(step) => step?.route && nav(step.route)}
      />

      <div className="card hero-banner">
        <div className="card-header" style={{ marginBottom: 0, paddingBottom: 0, borderBottom: 'none' }}>
          <div>
            <div className="hero-pill">
              <Icon name="shield" size={12} />
              <span>MiniStamp · VinaCore QR Shield Enterprise</span>
            </div>
            <h2 className="card-title" style={{ fontSize: 18 }}>Trung tâm Điều hành Chống giả &amp; Truy xuất Nguồn gốc</h2>
            <div className="muted" style={{ marginTop: 4 }}>
              Giám sát phát hành tem QR phủ cào, luân chuyển kho đại lý, kích hoạt bảo hành điện tử và cảnh báo quét sai địa bàn theo thời gian thực.
            </div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => nav('/fraud-bi')}><Icon name="shield" size={14} /> Chống giả GPS &amp; BI</button>
            <button type="button" className="btn sm" onClick={() => nav('/stamp-batches')}><Icon name="qr" size={14} /> + Sinh lô tem QR</button>
            <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-out')}><Icon name="warehouse" size={14} /> + Xuất kho ĐL</button>
            <button type="button" className="btn ghost sm" onClick={() => nav('/verify-activation')}><Icon name="shield" size={14} /> Tra cứu &amp; Kích hoạt</button>
          </div>
        </div>
        {err && <div className="flash err" style={{ marginTop: 12 }}>{err}</div>}
      </div>

      <div className="kpi-grid">
        {cards.map((c, i) => (
          <div className="kpi" key={i} onClick={() => nav(c.to)}>
            <div className="kpi-top">
              <span className="kpi-label">{c.label}</span>
              <span className="kpi-icon"><Icon name={c.icon} size={17} /></span>
            </div>
            <div className="kpi-val">{c.val !== undefined && c.val !== null ? fmtNum(c.val) : '…'}</div>
            <div className="kpi-sub">
              <span>{c.hint}</span>
              {c.delta && <span className="delta-up">{c.delta}</span>}
            </div>
          </div>
        ))}
      </div>

      <div className="charts-grid">
        <div className="card" style={{ marginBottom: 0 }}>
          <div className="card-header">
            <div>
              <h3 className="card-title">Tem QR đã phát hành theo Sản phẩm</h3>
              <div className="muted">Phân bổ sản lượng tem chống giả đang lưu hành</div>
            </div>
            <button type="button" className="btn ghost xs" onClick={() => nav('/stamp-batches')}>Quản lý lô →</button>
          </div>
          {barData.length === 0 ? (
            <div className="muted center" style={{ padding: 30 }}>Chưa có dữ liệu tem phát hành.</div>
          ) : (
            <EnterpriseBarChart data={barData} height={220} />
          )}
        </div>

        <div className="card" style={{ marginBottom: 0 }}>
          <div className="card-header">
            <div>
              <h3 className="card-title">Tỷ trọng Trạng thái Xác thực</h3>
              <div className="muted">Chính hãng · Bảo hành · Cảnh báo</div>
            </div>
            <button type="button" className="btn ghost xs" onClick={() => nav('/verify-activation')}>Chi tiết →</button>
          </div>
          <EnterpriseDonutChart slices={donutSlices} centerLabel="Tem hệ thống" />
        </div>
      </div>

      <div className="card">
        <div className="card-header">
          <div>
            <h3 className="card-title" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
              <Icon name="map" size={17} />
              Hoạt động Quét QR Định vị GPS Gần nhất · Truy vết Sản xuất &amp; Xuất kho
            </h3>
            <div className="muted">Bấm vào Mã tem, Lô sản xuất hoặc Phiếu xuất kho để mở thẳng hồ sơ nguồn gốc, tọa độ GPS và cảnh báo lấn vùng</div>
          </div>
          <div className="row" style={{ gap: 6 }}>
            <button type="button" className="btn ghost xs" onClick={() => nav('/stamp-batches')}>Lô SX tem →</button>
            <button type="button" className="btn ghost xs" onClick={() => nav('/inventory-out')}>Phiếu xuất kho →</button>
            <button type="button" className="btn ghost xs" onClick={() => nav('/verify-activation')}>Mở nhật ký GPS →</button>
          </div>
        </div>
        <div className="table-wrap">
          <table data-no-row-detail="true">
            <thead>
              <tr>
                <th>Mã tem / QR</th>
                <th>Sản phẩm &amp; Lô Sản xuất</th>
                <th>Kho &amp; Phiếu Xuất kho</th>
                <th>Vị trí GPS &amp; SĐT</th>
                <th>Thời gian &amp; Đánh giá</th>
                <th>Liên kết</th>
              </tr>
            </thead>
            <tbody>
              {gpsLogs.length === 0 && (
                <tr><td colSpan={6} className="center muted" style={{ padding: 18 }}>Chưa có lượt quét GPS.</td></tr>
              )}
              {gpsLogs.slice(0, 8).map(g => {
                const code = String(g.productID || g.productId || '').trim()
                const loc = g.ipLocation || g.location || '—'
                const isWarn = loc.toLowerCase().includes('cảnh báo') || loc.toLowerCase().includes('lấn vùng')
                const st = stamps.find(s => String(s.qrId || s.code || '').toLowerCase() === code.toLowerCase()) || null
                const vid = verifiedIds.find(v => String(v.idNo || '').toLowerCase() === code.toLowerCase() || (code && String(v.productCode || '').toLowerCase() === code.toLowerCase())) || null
                const bat = batches.find(b => (st?.batchId && b.id === st.batchId) || (vid?.productionLotNo && (b.lotNo === vid.productionLotNo || b.code === vid.productionLotNo)) || (st?.batch && (b.code === st.batch || b.lotNo === st.batch))) || batches[0] || null
                const invOutNo = vid?.iF_InvOutNo || bat?.assignedOutNo || ''
                const invInNo = vid?.iF_InvInNo || ''
                const invOutObj = invOuts.find(o => o.iF_InvOutNo === invOutNo) || invOuts[0] || null
                const invInObj = invIns.find(i => i.iF_InvInNo === invInNo) || invIns[0] || null
                const verifyRoute = `/verify-activation/${encodeURIComponent(g.id)}?type=gps`
                const batchRoute = bat?.id ? `/stamp-batches/${bat.id}` : '/stamp-batches'
                const outRoute = invOutObj?.id ? `/inventory-out/${invOutObj.id}` : '/inventory-out'
                const inRoute = invInObj?.id ? `/inventory-in/${invInObj.id}` : '/inventory-in'
                const lat = g.locationX ?? g.latitude
                const lng = g.locationY ?? g.longitude
                const productTitle = vid?.mp_ProductName || bat?.productName || st?.product || 'Tem xác thực QR'
                const dealerName = vid?.mc_CustomerName || vid?.customerName || invOutObj?.mct_CustomerName || bat?.assignedDealerCode || 'Đại lý phân phối'
                return (
                  <tr key={g.id} className="clickable" onClick={() => nav(verifyRoute)}>
                    <td className="mono">
                      <Link to={verifyRoute} onClick={e => e.stopPropagation()} style={{ color: 'var(--brand)', fontWeight: 700, textDecoration: 'none' }}>
                        {code || `#${g.id}`}
                      </Link>
                      <div className="muted" style={{ fontSize: 11 }}>{vid?.warrantyNo ? `BH: ${vid.warrantyNo}` : 'Tra cứu GPS'}</div>
                    </td>
                    <td>
                      <div style={{ fontWeight: 600 }}>{productTitle}</div>
                      <div style={{ fontSize: 11.5 }}>
                        <Link to={batchRoute} onClick={e => e.stopPropagation()} style={{ color: '#0369a1', fontWeight: 600, textDecoration: 'none' }}>
                          SX Lô: {vid?.productionLotNo || bat?.lotNo || bat?.code || 'Xem lô SX'}
                        </Link>
                        {bat?.mfgDate ? ` · ${fmtDateTime(bat.mfgDate).split(' ')[0]}` : ''}
                      </div>
                    </td>
                    <td>
                      <div>
                        <Link to={outRoute} onClick={e => e.stopPropagation()} style={{ color: '#0f766e', fontWeight: 600, textDecoration: 'none' }}>
                          Xuất: {invOutNo || invOutObj?.iF_InvOutNo || 'Xem xuất kho'}
                        </Link>
                      </div>
                      <div className="muted" style={{ fontSize: 11 }}>
                        <Link to={inRoute} onClick={e => e.stopPropagation()} style={{ color: 'var(--muted)', textDecoration: 'none' }}>
                          Nhập: {invInNo || invInObj?.iF_InvInNo || 'Kho tem'}
                        </Link>
                        {` · ${dealerName}`}
                      </div>
                    </td>
                    <td>
                      <div>{loc}</div>
                      <div className="mono muted" style={{ fontSize: 11 }}>
                        {g.phoneNumber || '—'} · {lat != null && lng != null ? `${lat}, ${lng}` : '—'}
                      </div>
                    </td>
                    <td>
                      <div><span className={`badge ${isWarn ? 'danger' : 'success'}`}>{isWarn ? 'Cảnh báo vùng' : 'Hợp lệ'}</span></div>
                      <div className="muted" style={{ fontSize: 11, marginTop: 2 }}>{fmtDateTime(g.createDTimeUTC || g.searchDTimeUTC)}</div>
                    </td>
                    <td>
                      <div className="row" style={{ gap: 4, flexWrap: 'wrap' }}>
                        <Link to={verifyRoute} onClick={e => e.stopPropagation()} className="btn ghost xs">
                          Chi tiết →
                        </Link>
                        {lat != null && lng != null && (
                          <a
                            href={`https://www.openstreetmap.org/?mlat=${encodeURIComponent(lat)}&mlon=${encodeURIComponent(lng)}#map=13/${encodeURIComponent(lat)}/${encodeURIComponent(lng)}`}
                            target="_blank"
                            rel="noreferrer"
                            onClick={e => e.stopPropagation()}
                            className="btn ghost xs"
                          >
                            GPS ↗
                          </a>
                        )}
                      </div>
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  )
}
