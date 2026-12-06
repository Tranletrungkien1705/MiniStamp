import React, { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, fmtNum } from '../api'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'
import { REPORTS_CATALOG } from '../data/reportsCatalog'

export default function DashboardPage() {
  const nav = useNavigate()
  const [dash, setDash] = useState(null)
  const [stats, setStats] = useState(null)
  const [err, setErr] = useState('')

  useEffect(() => {
    Promise.allSettled([
      api.dashboard(),
      api.customers({}),
      api.inventoryIns({}),
      api.inventoryOuts({}),
      api.verifiedIds({}),
      api.genTimes({}),
      api.orderSrs({ page: 0, pageSize: 1 }),
      api.promotions({}),
    ]).then(([d, cust, invIn, invOut, ver, gt, ord, prm]) => {
      const len = r => r.status === 'fulfilled' ? (r.value?.total ?? r.value?.items?.length ?? 0) : 0
      if (d.status === 'fulfilled') setDash(d.value)
      setStats({
        customers: len(cust),
        invIn: len(invIn),
        invOut: len(invOut),
        verifiedIds: len(ver),
        genTimes: len(gt),
        orderSrs: len(ord),
        promotions: len(prm),
      })
    }).catch(e => setErr(e.message))
  }, [])

  const cards = [
    { label: 'Sản phẩm dán tem (Mst_Product)', val: dash?.products, to: '/catalog/mst-products', hint: '68 cột chuẩn · Đồng bộ PIM' },
    { label: 'Lô tem QR (StampBatch)', val: dash?.batches, to: '/stamp-batches', hint: 'Sinh lô QR/PIN duy nhất' },
    { label: 'Tem QR đã phát hành', val: dash?.stamps, to: '/stamp-batches', hint: 'Tra cứu QR / PIN' },
    { label: 'Đã kích hoạt bảo hành', val: dash?.activated, to: '/verify', hint: 'Kích hoạt điện tử & Quay thưởng' },
    { label: 'Lượt quét QR xác thực', val: dash?.scans, to: '/verify', hint: 'Chống giả · Cảnh báo quét nhiều lần' },
    { label: 'Đợt sinh tem InBrand (Inv_GenTimes)', val: stats?.genTimes, to: '/stamp-batches', hint: 'Sinh tem theo mẫu · Kho bí mật · Hộp' },
    { label: 'Phiếu nhập kho (InvF_InventoryIn)', val: stats?.invIn, to: '/inventory-in', hint: 'Đa dòng · Số lô · Duyệt / Hủy' },
    { label: 'Phiếu xuất kho ĐL (InvF_InventoryOut)', val: stats?.invOut, to: '/inventory-out', hint: 'Đa dòng · Gán QR · Duyệt / Hủy' },
    { label: 'Tem xác thực kho (Inv_InventoryVerifiedID)', val: stats?.verifiedIds, to: '/verify', hint: 'Kích hoạt BH · Kiểm tra lấn vùng GPS' },
    { label: 'Đại lý & Khách hàng (Mst_Customer)', val: stats?.customers, to: '/catalog/mst-customers', hint: '76 cột · Tỉnh/Huyện/Xã/Khu vực' },
    { label: 'Đơn đặt hàng tem (Ord_OrderSR)', val: stats?.orderSrs, to: '/dealer-distribution', hint: 'Đa dòng · Duyệt đơn & Khuyến mãi' },
    { label: 'Trung tâm Báo cáo (Rpt*)', val: REPORTS_CATALOG.length, to: '/reports', hint: `${REPORTS_CATALOG.length} báo cáo · Xuất CSV` },
  ]

  const byProduct = dash?.byProduct || []
  const max = Math.max(1, ...byProduct.map(g => g.count || 0))

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Tổng quan Hệ thống MiniStamp (InBrandCloud V21 — React SPA)</h2>
            <div className="muted" style={{ marginTop: 4 }}>
              Quản trị Tem QR Chống Giả · Sinh lô &amp; Đóng hộp · Nhập xuất kho đa dòng · Kích hoạt bảo hành &amp; Truy xuất nguồn gốc · {CATALOG_REGISTRY.length} phân hệ danh mục.
            </div>
          </div>
          <div className="row">
            <button type="button" className="btn sm" onClick={() => nav('/stamp-batches')}>+ Sinh lô tem QR</button>
            <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-out')}>+ Phiếu xuất kho ĐL</button>
            <button type="button" className="btn ghost sm" onClick={() => nav('/verify')}>Tra cứu &amp; Kích hoạt</button>
          </div>
        </div>
        {err && <div className="flash err">{err}</div>}
      </div>

      <div className="kpi-grid">
        {cards.map((c, i) => (
          <div className="kpi" key={i} onClick={() => nav(c.to)}>
            <div className="l">{c.label}</div>
            <div className="v">{c.val !== undefined && c.val !== null ? fmtNum(c.val) : '…'}</div>
            <div className="s">{c.hint} →</div>
          </div>
        ))}
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(380px, 1fr))', gap: 16 }}>
        <div className="card">
          <div className="card-header">
            <h3 className="card-title">Tem QR đã phát hành theo Sản phẩm</h3>
            <button type="button" className="btn ghost xs" onClick={() => nav('/stamp-batches')}>Quản lý lô →</button>
          </div>
          {byProduct.length === 0 && <div className="muted">Chưa có dữ liệu tem phát hành.</div>}
          {byProduct.map((g, i) => (
            <div className="bar" key={i}>
              <div className="lbl" title={g.product}>{g.product}</div>
              <div className="track"><div className="fill" style={{ width: `${((g.count || 0) / max) * 100}%` }} /></div>
              <div className="n">{fmtNum(g.count)}</div>
            </div>
          ))}
        </div>

        <div className="card">
          <div className="card-header">
            <h3 className="card-title">Quy trình Nghiệp vụ Chuẩn Đầu-Cuối (End-to-End Stamp Flow)</h3>
          </div>
          <div className="row" style={{ flexWrap: 'wrap', gap: 8 }}>
            <button type="button" className="btn ghost sm" onClick={() => nav('/catalog/mst-products')}>1. Danh mục SP &amp; Mẫu tem</button>
            <span className="muted">→</span>
            <button type="button" className="btn ghost sm" onClick={() => nav('/stamp-batches')}>2. Sinh lô QR / Đợt InBrand</button>
            <span className="muted">→</span>
            <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-in')}>3. Nhập kho tem &amp; Lô SX</button>
            <span className="muted">→</span>
            <button type="button" className="btn ghost sm" onClick={() => nav('/inventory-out')}>4. Xuất kho &amp; Phân phối ĐL</button>
            <span className="muted">→</span>
            <button type="button" className="btn ghost sm" onClick={() => nav('/dealer-distribution')}>5. Đơn hàng tem &amp; KM</button>
            <span className="muted">→</span>
            <button type="button" className="btn ghost sm" onClick={() => nav('/verify')}>6. Quét QR &amp; Kích hoạt BH</button>
            <span className="muted">→</span>
            <button type="button" className="btn ghost sm" onClick={() => nav('/reports')}>7. Trung tâm Báo cáo</button>
          </div>
        </div>
      </div>
    </div>
  )
}
