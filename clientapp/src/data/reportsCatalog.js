// Danh mục 24 Báo cáo quản trị & thống kê MiniStamp (InBrandCloud V21)
export const REPORTS_CATALOG = [
  {
    id: 'rpt-inv-balance',
    wave: 'Tồn kho',
    code: 'RptInv_InventoryBalance',
    title: 'Báo cáo Tồn kho Tổng hợp (theo Kho & Sản phẩm)',
    path: '/reports/rpt-inv-balance',
    filters: [
      { name: 'invCodes', label: 'Mã kho (invCode)', type: 'text' },
      { name: 'productCode', label: 'Sản phẩm', type: 'text' },
      { name: 'productGrpCode', label: 'Nhóm sản phẩm', type: 'text' },
    ]
  },
  {
    id: 'rpt-inv-balance-lot',
    wave: 'Tồn kho',
    code: 'RptInv_InventoryBalance_Lot',
    title: 'Báo cáo Tồn kho theo Số lô SX',
    path: '/reports/tonkho-lot',
    filters: [
      { name: 'productCode', label: 'Sản phẩm', type: 'text' },
      { name: 'invCode', label: 'Mã kho', type: 'text' },
      { name: 'lotNo', label: 'Số lô SX', type: 'text' },
    ]
  },
  {
    id: 'rpt-inv-balance-serial',
    wave: 'Tồn kho',
    code: 'RptInv_InventoryBalance_Serial',
    title: 'Báo cáo Tồn kho theo Serial',
    path: '/turbo-b/w2/reports/balance-serial',
    filters: [
      { name: 'partcode', label: 'Mã sản phẩm', type: 'text' },
      { name: 'q', label: 'Từ khóa', type: 'text' },
    ]
  },
  {
    id: 'rpt-inv-balance-month',
    wave: 'Tồn kho',
    code: 'RptInv_InventoryBalanceMonth',
    title: 'Báo cáo Nhập - Xuất - Tồn theo Tháng',
    path: '/turbo-b/w2/reports/inventory-balance-month',
    filters: [
      { name: 'productCode', label: 'Sản phẩm', type: 'text' },
      { name: 'invCode', label: 'Mã kho', type: 'text' },
    ]
  },
  {
    id: 'rpt-stamp-balance',
    wave: 'Tem QR',
    code: 'DVP_Inv_StampGeneralBalance',
    title: 'Báo cáo Tổng hợp Nhập - Xuất - Tồn Tem QR',
    path: '/turbo-b/w8/reports/stamp-balance',
    filters: [
      { name: 'productCode', label: 'Sản phẩm', type: 'text' },
      { name: 'invCode', label: 'Mã kho', type: 'text' },
    ]
  },
  {
    id: 'rpt-verified-id-inout-period',
    wave: 'Tem QR',
    code: 'RptInv_VerifiedIDInOut_ByPeriod',
    title: 'Báo cáo Nhập xuất Tem Xác thực theo Kỳ',
    path: '/reports/verified-id-inout-by-period',
    filters: [
      { name: 'unitcode', label: 'Đơn vị (BOX / DONVI)', type: 'select', options: [
        { value: '', label: 'Tất cả' }, { value: 'BOX', label: 'Hộp (BOX)' }, { value: 'DONVI', label: 'Đơn vị (DONVI)' }
      ]},
      { name: 'createddatefrom', label: 'Từ ngày', type: 'date' },
      { name: 'createddateto', label: 'Đến ngày', type: 'date' },
      { name: 'q', label: 'Từ khóa', type: 'text' },
    ]
  },
  {
    id: 'rpt-verified-id-inout-doubt',
    wave: 'Tem QR',
    code: 'RptInv_VerifiedIDInOutDoubt',
    title: 'Báo cáo Tem Nghi ngờ Quét Lấn Vùng / Bất thường',
    path: '/turbo-b/w2/reports/verified-id-inout-doubt',
    filters: [
      { name: 'productCode', label: 'Sản phẩm', type: 'text' },
    ]
  },
  {
    id: 'rpt-life-circle-id',
    wave: 'Tem QR',
    code: 'RptInv_IVIDLifeCircleIDNo',
    title: 'Báo cáo Vòng đời Tem xác thực (Life Circle ID)',
    path: '/turbo-b/w2/reports/life-circle-id',
    filters: [
      { name: 'idNo', label: 'Mã tem (IDNo)', type: 'text' },
    ]
  },
  {
    id: 'rpt-map-id-in-box',
    wave: 'Tem QR',
    code: 'RptMapIDInBoxByPeriod',
    title: 'Báo cáo Ghép Tem vào Thùng / Hộp theo Kỳ',
    path: '/turbo-b/w2/reports/map-id-in-box',
    filters: [
      { name: 'boxNo', label: 'Mã hộp', type: 'text' },
    ]
  },
  {
    id: 'rpt-verified-id-sales',
    wave: 'Tem QR',
    code: 'RptVerifiedIDAndSalesByPeriod',
    title: 'Báo cáo Đối chiếu Tem Kích hoạt & Doanh số Đại lý',
    path: '/turbo-b/w2/reports/verified-id-sales',
    filters: [
      { name: 'customerCode', label: 'Đại lý / KH', type: 'text' },
      { name: 'productCode', label: 'Sản phẩm', type: 'text' },
    ]
  },
  {
    id: 'rpt-production-broken',
    wave: 'Sản xuất',
    code: 'RptProductionAndBroken',
    title: 'Báo cáo Sản lượng Sản xuất & Tem Hỏng',
    path: '/turbo-b/reports/production-broken',
    filters: [
      { name: 'productCode', label: 'Sản phẩm', type: 'text' },
    ]
  },
  {
    id: 'rpt-production-broken-year',
    wave: 'Sản xuất',
    code: 'RptProductionAndBrokenYear',
    title: 'Báo cáo Sản xuất & Tem Hỏng theo Năm',
    path: '/turbo-b/w2/reports/production-broken-year',
    filters: [
      { name: 'year', label: 'Năm', type: 'text' },
    ]
  },
  {
    id: 'rpt-import-error',
    wave: 'Sản xuất',
    code: 'DVP_RptStampUserImportErrSum',
    title: 'Báo cáo Tổng hợp Tem Lỗi Import',
    path: '/turbo-b/w7/reports/import-error',
    filters: [
      { name: 'maDotSx', label: 'Mã đợt SX', type: 'text' },
      { name: 'fromDate', label: 'Từ ngày', type: 'date' },
      { name: 'toDate', label: 'Đến ngày', type: 'date' },
    ]
  },
  {
    id: 'rpt-inv-out-fg-sum',
    wave: 'Tồn kho',
    code: 'RptInvF_InventoryOutFGSum',
    title: 'Báo cáo Tổng hợp Xuất Thành phẩm',
    path: '/turbo-b/w7/reports/inv-out-fg-sum',
    filters: [
      { name: 'partCode', label: 'Mã thành phẩm', type: 'text' },
      { name: 'fromDate', label: 'Từ ngày', type: 'date' },
      { name: 'toDate', label: 'Đến ngày', type: 'date' },
    ]
  },
  {
    id: 'rpt-inv-in-fg-sum',
    wave: 'Tồn kho',
    code: 'RptInvF_InventoryInFGSum',
    title: 'Báo cáo Tổng hợp Nhập Thành phẩm',
    path: '/turbo-b/w7/reports/inv-in-fg-sum',
    filters: [
      { name: 'partCode', label: 'Mã thành phẩm', type: 'text' },
      { name: 'fromDate', label: 'Từ ngày', type: 'date' },
      { name: 'toDate', label: 'Đến ngày', type: 'date' },
    ]
  },
  {
    id: 'rpt-order-summary-products',
    wave: 'Đại lý',
    code: 'Rpt_OrderSummaryTotalProductForInv',
    title: 'Báo cáo Tổng hợp Đặt hàng Đại lý theo Sản phẩm',
    path: '/order-summary-products',
    filters: [
      { name: 'orderNoSys', label: 'Số ĐH Sys', type: 'text' },
      { name: 'customerCodeSys', label: 'Mã KH Sys', type: 'text' },
      { name: 'q', label: 'Từ khóa', type: 'text' },
    ]
  },
  {
    id: 'rpt-store-points',
    wave: 'Đại lý',
    code: 'RptSv_ND_StorePoint',
    title: 'Báo cáo Tích điểm Tiêu dùng / Đại lý',
    path: '/store-points',
    filters: [
      { name: 'phoneNumber', label: 'Số điện thoại', type: 'text' },
      { name: 'programNo', label: 'Mã CT tích điểm', type: 'text' },
    ]
  },
  {
    id: 'rpt-invoice-summary-01',
    wave: 'Hóa đơn',
    code: 'RptSv_RptInvoiceSummary_01',
    title: 'Báo cáo Bảng kê Hóa đơn Đầu ra (01)',
    path: '/turbo-b/w6/reports/invoice-summary-01',
    filters: [
      { name: 'mst', label: 'MST', type: 'text' },
      { name: 'fromDate', label: 'Từ ngày', type: 'date' },
      { name: 'toDate', label: 'Đến ngày', type: 'date' },
    ]
  },
  {
    id: 'rpt-invoice-result-used',
    wave: 'Hóa đơn',
    code: 'RptInvoice_InvoiceResultUsed',
    title: 'Báo cáo Tình hình Sử dụng Hóa đơn (BC26)',
    path: '/turbo-b/w6/reports/result-used',
    filters: [
      { name: 'mst', label: 'MST', type: 'text' },
      { name: 'fromDate', label: 'Từ ngày', type: 'date' },
      { name: 'toDate', label: 'Đến ngày', type: 'date' },
    ]
  },
]
