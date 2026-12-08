// Danh sách 209 màn hình 1:1 MiniStamp (Pure React SPA — chuẩn hóa cột nghiệp vụ)
export const SCREENS_CATALOG_209 = [
  {
    "title": "Đăng ký Tài khoản Người dùng",
    "provenance": "port 1:1 Create.cshtml",
    "folder": "Account",
    "fileSlug": "Account-Create",
    "endpoint": "/api/v1/turbo-b/w11/sys-users",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa (UserCode / Tên)"
      }
    ],
    "createEndpoint": "/api/v1/turbo-b/w11/sys-users",
    "createFields": [
      {
        "name": "userCode",
        "label": "UserCode (Email)",
        "defaultVal": ""
      },
      {
        "name": "userName",
        "label": "Họ và tên",
        "defaultVal": ""
      },
      {
        "name": "userPassword",
        "label": "Mật khẩu",
        "defaultVal": "123456"
      },
      {
        "name": "phoneNo",
        "label": "Điện thoại",
        "defaultVal": "0901234567"
      }
    ],
    "columns": [
      {
        "key": "userCode",
        "label": "Mã người dùng"
      },
      {
        "key": "userName",
        "label": "Họ tên"
      },
      {
        "key": "eMail",
        "label": "Email"
      },
      {
        "key": "phoneNo",
        "label": "Điện thoại"
      },
      {
        "key": "mst",
        "label": "Mã đơn vị"
      },
      {
        "key": "position",
        "label": "Chức vụ"
      },
      {
        "key": "flagSysAdmin",
        "label": "QT HT"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Quên mật khẩu Tài khoản",
    "provenance": "port 1:1 Forget.cshtml",
    "folder": "Account",
    "fileSlug": "Account-Forget",
    "endpoint": "/api/v1/turbo-b/w5/password-resets",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa (Email / Mã)"
      }
    ],
    "createEndpoint": "/api/v1/turbo-b/w5/account/forget",
    "createFields": [
      {
        "name": "email",
        "label": "Email đăng ký",
        "defaultVal": "admin@lamthao.vn"
      }
    ],
    "columns": [
      {
        "key": "resetCode",
        "label": "Mã đặt lại MK"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "userCode",
        "label": "Tài khoản"
      },
      {
        "key": "status",
        "label": "Trạng thái"
      },
      {
        "key": "createdDTimeUTC",
        "label": "Created DTime UTC"
      },
      {
        "key": "expiresDTimeUTC",
        "label": "Expires DTime UTC"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "email",
        "label": "Email"
      }
    ]
  },
  {
    "title": "Nhật ký Đăng nhập Hệ thống",
    "provenance": "port 1:1 Login.cshtml",
    "folder": "Account",
    "fileSlug": "Account-Login",
    "endpoint": "/api/v1/turbo-b/w8/account/login-logs",
    "filters": [
      {
        "name": "userCode",
        "label": "Tài khoản"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "total",
        "label": "Tổng bản ghi"
      }
    ]
  },
  {
    "title": "Đặt lại Mật khẩu Tài khoản",
    "provenance": "port 1:1 Reset.cshtml",
    "folder": "Account",
    "fileSlug": "Account-Reset",
    "endpoint": "/api/v1/turbo-b/w5/password-resets",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "resetCode",
        "label": "Mã đặt lại MK"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "userCode",
        "label": "Tài khoản"
      },
      {
        "key": "status",
        "label": "Trạng thái"
      },
      {
        "key": "createdDTimeUTC",
        "label": "Created DTime UTC"
      },
      {
        "key": "expiresDTimeUTC",
        "label": "Expires DTime UTC"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "email",
        "label": "Email"
      }
    ]
  },
  {
    "title": "Tra cứu Quận/Huyện theo Giải pháp",
    "provenance": "port 1:1 LoadMst_DistrictInSolution.cshtml",
    "folder": "AdminBase",
    "fileSlug": "AdminBase-LoadMst_DistrictInSolution",
    "endpoint": "/api/v1/districts",
    "filters": [
      {
        "name": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "districtCode",
        "label": "Mã Quận/Huyện"
      },
      {
        "key": "districtName",
        "label": "Tên Quận / Huyện"
      },
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Tra cứu Cơ quan Thuế theo Giải pháp",
    "provenance": "port 1:1 LoadMst_GovTaxIDInSolution.cshtml",
    "folder": "AdminBase",
    "fileSlug": "AdminBase-LoadMst_GovTaxIDInSolution",
    "endpoint": "/api/v1/turbo-b/w8/admin-base/gov-tax-ids",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa CQT"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "key": "districtCode",
        "label": "Mã Quận/Huyện"
      },
      {
        "key": "govTaxName",
        "label": "Tên cơ quan thuế"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "govTaxID",
        "label": "Mã cơ quan thuế"
      },
      {
        "key": "level",
        "label": "Level"
      },
      {
        "key": "govTaxIDParent",
        "label": "Gov Tax IDParent"
      },
      {
        "key": "address",
        "label": "Address"
      }
    ]
  },
  {
    "title": "Mẫu Email Đặt hàng Thành công",
    "provenance": "port 1:1 DatHangThanhCong.cshtml",
    "folder": "EmailContent",
    "fileSlug": "EmailContent-DatHangThanhCong",
    "endpoint": "/api/v1/email-content/dat-hang-thanh-cong",
    "filters": [
      {
        "name": "orderNo",
        "label": "Số đơn hàng"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderSRNoSys",
        "label": "Số ĐH hệ thống"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / KH"
      },
      {
        "key": "orgName",
        "label": "Org Name"
      },
      {
        "key": "contactName",
        "label": "Người liên hệ"
      },
      {
        "key": "totalValOrderApprAfterDiffer",
        "label": "Total Val Order Appr After Differ"
      },
      {
        "key": "address",
        "label": "Address"
      }
    ]
  },
  {
    "title": "Cấu hình CTE - KDE Sự kiện Truy xuất",
    "provenance": "port 1:1 BindDataCTE_KDE.cshtml",
    "folder": "Event_Event",
    "fileSlug": "Event_Event-BindDataCTE_KDE",
    "endpoint": "/api/v1/cte-kdes",
    "filters": [
      {
        "name": "cteCode",
        "label": "Mã CTE"
      },
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "cteCode",
        "label": "Mã CTE"
      },
      {
        "key": "kdeCode",
        "label": "Mã KDE"
      },
      {
        "key": "kdeDesc",
        "label": "Mô tả KDE"
      },
      {
        "key": "tplNWType",
        "label": "Loại mạng"
      },
      {
        "key": "mkde_DataType",
        "label": "Mkde Data Type"
      },
      {
        "key": "flagOSOrgView",
        "label": "Flag OSOrg View"
      },
      {
        "key": "flagKey",
        "label": "Khóa chính"
      },
      {
        "key": "mkde_FlagList",
        "label": "Mkde Flag List"
      }
    ]
  },
  {
    "title": "Sự kiện Truy xuất Nguồn gốc · BindDataEvent_Event",
    "provenance": "port 1:1 BindDataEvent_Event.cshtml",
    "folder": "Event_Event",
    "fileSlug": "Event_Event-BindDataEvent_Event",
    "endpoint": "/api/v1/events",
    "filters": [
      {
        "name": "eventNo",
        "label": "Số sự kiện"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "eventNo",
        "label": "Mã sự kiện"
      },
      {
        "key": "cteCode",
        "label": "Mã CTE"
      },
      {
        "key": "tplVECode",
        "label": "Mẫu hiển thị"
      },
      {
        "key": "uiStyleCode",
        "label": "Ui Style Code"
      },
      {
        "key": "glnOrgCode",
        "label": "Gln Org Code"
      },
      {
        "key": "glnOrgName",
        "label": "Gln Org Name"
      },
      {
        "key": "kdeDesc",
        "label": "Mô tả KDE"
      },
      {
        "key": "cteDesc",
        "label": "Mô tả sự kiện"
      }
    ]
  },
  {
    "title": "Sự kiện Truy xuất Nguồn gốc · Event_Event_Info",
    "provenance": "port 1:1 Event_Event_Info.cshtml",
    "folder": "Event_Event",
    "fileSlug": "Event_Event-Event_Event_Info",
    "endpoint": "/api/v1/events",
    "filters": [
      {
        "name": "eventNo",
        "label": "Số sự kiện"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "eventNo",
        "label": "Mã sự kiện"
      },
      {
        "key": "cteCode",
        "label": "Mã CTE"
      },
      {
        "key": "tplVECode",
        "label": "Mẫu hiển thị"
      },
      {
        "key": "uiStyleCode",
        "label": "Ui Style Code"
      },
      {
        "key": "glnOrgCode",
        "label": "Gln Org Code"
      },
      {
        "key": "glnOrgName",
        "label": "Gln Org Name"
      },
      {
        "key": "kdeDesc",
        "label": "Mô tả KDE"
      },
      {
        "key": "cteDesc",
        "label": "Mô tả sự kiện"
      }
    ]
  },
  {
    "title": "Sự kiện Truy xuất Nguồn gốc · Script",
    "provenance": "port 1:1 Script.cshtml",
    "folder": "Event_Event",
    "fileSlug": "Event_Event-Script",
    "endpoint": "/api/v1/events",
    "filters": [
      {
        "name": "eventNo",
        "label": "Số sự kiện"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "eventNo",
        "label": "Mã sự kiện"
      },
      {
        "key": "cteCode",
        "label": "Mã CTE"
      },
      {
        "key": "tplVECode",
        "label": "Mẫu hiển thị"
      },
      {
        "key": "uiStyleCode",
        "label": "Ui Style Code"
      },
      {
        "key": "glnOrgCode",
        "label": "Gln Org Code"
      },
      {
        "key": "glnOrgName",
        "label": "Gln Org Name"
      },
      {
        "key": "kdeDesc",
        "label": "Mô tả KDE"
      },
      {
        "key": "cteDesc",
        "label": "Mô tả sự kiện"
      }
    ]
  },
  {
    "title": "Thông tin Hệ thống & Thống kê Tổng quan",
    "provenance": "port 1:1 About.cshtml",
    "folder": "Home",
    "fileSlug": "Home-About",
    "endpoint": "/api/v1/turbo-b/w4/dashboard-about",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "totalAmontAfterVAT",
        "label": "Total Amont After VAT"
      },
      {
        "key": "totalQtyInvoice",
        "label": "Total Qty Invoice"
      },
      {
        "key": "totalQty",
        "label": "Tổng SL"
      },
      {
        "key": "totalQtyIssued",
        "label": "Đã phát hành"
      },
      {
        "key": "totalQtyUsed",
        "label": "Đã sử dụng"
      },
      {
        "key": "qtyRemain",
        "label": "Còn lại"
      },
      {
        "key": "reportType",
        "label": "Report Type"
      }
    ]
  },
  {
    "title": "Liên hệ & Yêu cầu Hỗ trợ",
    "provenance": "port 1:1 Contact.cshtml",
    "folder": "Home",
    "fileSlug": "Home-Contact",
    "endpoint": "/api/v1/turbo-b/w4/contact-inquiries",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": "/api/v1/turbo-b/w4/contact-inquiries",
    "createFields": [
      {
        "name": "fullName",
        "label": "Họ tên",
        "defaultVal": ""
      },
      {
        "name": "email",
        "label": "Email",
        "defaultVal": ""
      },
      {
        "name": "phone",
        "label": "SĐT",
        "defaultVal": ""
      },
      {
        "name": "content",
        "label": "Nội dung",
        "defaultVal": ""
      }
    ],
    "columns": [
      {
        "key": "inquiryCode",
        "label": "Mã yêu cầu"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "fullName",
        "label": "Họ tên"
      },
      {
        "key": "subject",
        "label": "Tiêu đề"
      },
      {
        "key": "status",
        "label": "Trạng thái"
      },
      {
        "key": "createdDTimeUTC",
        "label": "Created DTime UTC"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "email",
        "label": "Email"
      }
    ]
  },
  {
    "title": "Quản lý Bản quyền & Hạn mức Hóa đơn/Tem",
    "provenance": "port 1:1 License.cshtml",
    "folder": "Home",
    "fileSlug": "Home-License",
    "endpoint": "/api/v1/turbo-b/w6/license",
    "filters": [
      {
        "name": "mst",
        "label": "Mã số thuế"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "totalQty",
        "label": "Tổng SL"
      },
      {
        "key": "totalQtyIssued",
        "label": "Đã phát hành"
      },
      {
        "key": "totalQtyUsed",
        "label": "Đã sử dụng"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Nhập Dữ liệu Lỗi & Mapping · ImportErrorData",
    "provenance": "port 1:1 ImportErrorData.cshtml",
    "folder": "Import",
    "fileSlug": "Import-ImportErrorData",
    "endpoint": "/api/v1/import-error-data",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_SUIENo",
        "label": "Mã lô Import lỗi"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "importDTime",
        "label": "Import DTime"
      },
      {
        "key": "logLUDTime",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      }
    ]
  },
  {
    "title": "Ánh xạ Cột Dữ liệu Import",
    "provenance": "port 1:1 MappingInfoData.cshtml",
    "folder": "Import",
    "fileSlug": "Import-MappingInfoData",
    "endpoint": "/api/v1/mapping-info-data",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_SUINo",
        "label": "Mã lô Mapping"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "importDTime",
        "label": "Import DTime"
      },
      {
        "key": "logLUDTime",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      }
    ]
  },
  {
    "title": "Nhập Dữ liệu Lỗi & Mapping · Scripts_ImportErrorData",
    "provenance": "port 1:1 Scripts_ImportErrorData.cshtml",
    "folder": "Import",
    "fileSlug": "Import-Scripts_ImportErrorData",
    "endpoint": "/api/v1/import-error-data",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_SUIENo",
        "label": "Mã lô Import lỗi"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "importDTime",
        "label": "Import DTime"
      },
      {
        "key": "logLUDTime",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      }
    ]
  },
  {
    "title": "Kiểm tra Quy tắc Ánh xạ Import",
    "provenance": "port 1:1 Scripts_MappingInfoData.cshtml",
    "folder": "Import",
    "fileSlug": "Import-Scripts_MappingInfoData",
    "endpoint": "/api/v1/mapping-info-data/template-spec",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "table",
        "label": "Table"
      },
      {
        "key": "requiredHeader",
        "label": "Required Header"
      },
      {
        "key": "displayHeader",
        "label": "Display Header"
      },
      {
        "key": "prefixLength",
        "label": "Prefix Length"
      }
    ]
  },
  {
    "title": "Đặc tả Mẫu Tệp Tải lên Import",
    "provenance": "port 1:1 Scripts_UploadFile_Common.cshtml",
    "folder": "Import",
    "fileSlug": "Import-Scripts_UploadFile_Common",
    "endpoint": "/api/v1/import-error-data/template-spec",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "table",
        "label": "Table"
      },
      {
        "key": "requiredHeader",
        "label": "Required Header"
      },
      {
        "key": "displayHeader",
        "label": "Display Header"
      },
      {
        "key": "prefixLength",
        "label": "Prefix Length"
      }
    ]
  },
  {
    "title": "Phiếu Xuất Bán Website · BindDataInvF_FrmOut_GetViewWebsite",
    "provenance": "port 1:1 BindDataInvF_FrmOut_GetViewWebsite.cshtml",
    "folder": "InvF_FrmOut_GetViewWebsite",
    "fileSlug": "InvF_FrmOut_GetViewWebsite-BindDataInvF_FrmOut_GetViewWebsite",
    "endpoint": "/api/v1/frm-out-website",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_FONo",
        "label": "Số phiếu Web"
      },
      {
        "key": "qrCodeVersion",
        "label": "Qr Code Version"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "marketAreaCode",
        "label": "Mã vùng TT"
      },
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "qrCode",
        "label": "Mã QR"
      },
      {
        "key": "iffod_ProductCodeUser",
        "label": "Iffod Product Code User"
      },
      {
        "key": "iffod_UnitCode",
        "label": "Iffod Unit Code"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho Thương mại · BindDataInvF_InvOut",
    "provenance": "port 1:1 BindDataInvF_InvOut.cshtml",
    "folder": "InvF_InvOut",
    "fileSlug": "InvF_InvOut-BindDataInvF_InvOut",
    "endpoint": "/api/v1/inv-outs",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      },
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "plateNo",
        "label": "Plate No"
      },
      {
        "key": "customerCodeSys",
        "label": "Mã hệ thống KH"
      },
      {
        "key": "marketAreaCode",
        "label": "Mã vùng TT"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "invOutTypeName",
        "label": "Tên loại xuất"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho Thương mại · InvF_InvOut_Info",
    "provenance": "port 1:1 InvF_InvOut_Info.cshtml",
    "folder": "InvF_InvOut",
    "fileSlug": "InvF_InvOut-InvF_InvOut_Info",
    "endpoint": "/api/v1/inv-outs",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      },
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "plateNo",
        "label": "Plate No"
      },
      {
        "key": "customerCodeSys",
        "label": "Mã hệ thống KH"
      },
      {
        "key": "marketAreaCode",
        "label": "Mã vùng TT"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "invOutTypeName",
        "label": "Tên loại xuất"
      }
    ]
  },
  {
    "title": "Danh mục Vùng Thị trường Xuất kho",
    "provenance": "port 1:1 LoadMst_MarketArea.cshtml",
    "folder": "InvF_InvOut",
    "fileSlug": "InvF_InvOut-LoadMst_MarketArea",
    "endpoint": "/api/v1/market-areas",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "marketAreaCode",
        "label": "Mã vùng TT"
      },
      {
        "key": "marketAreaName",
        "label": "Tên vùng thị trường"
      },
      {
        "key": "marketAreaDesc",
        "label": "Market Area Desc"
      },
      {
        "key": "marketAreaType",
        "label": "Loại địa bàn"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Chi tiết Hàng hóa Phiếu Xuất (InvF_InvOut)",
    "provenance": "port 1:1 Templates.cshtml",
    "folder": "InvF_InvOut",
    "fileSlug": "InvF_InvOut-Templates",
    "endpoint": "/api/v1/invf-invout-dtls",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "unitCodeParent",
        "label": "Unit Code Parent"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "qtyConvert",
        "label": "Qty Convert"
      }
    ]
  },
  {
    "title": "Phiếu Nhập kho Thành phẩm · ImportExcel",
    "provenance": "port 1:1 ImportExcel.cshtml",
    "folder": "InvF_InventoryInFG",
    "fileSlug": "InvF_InventoryInFG-ImportExcel",
    "endpoint": "/api/v1/inventory-in-fg",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvInFGNo",
        "label": "Phiếu nhập TP"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "formInType",
        "label": "Form In Type"
      },
      {
        "key": "invInType",
        "label": "Loại nhập kho"
      },
      {
        "key": "pmType",
        "label": "Pm Type"
      },
      {
        "key": "iF_InvInFGStatus",
        "label": "I F Inv In FGStatus"
      }
    ]
  },
  {
    "title": "Quản lý Serial Nhập kho Thành phẩm",
    "provenance": "port 1:1 ShowPopupSerial.cshtml",
    "folder": "InvF_InventoryInFG",
    "fileSlug": "InvF_InventoryInFG-ShowPopupSerial",
    "endpoint": "/api/v1/inventory-in-fg-serials",
    "filters": [
      {
        "name": "ifInvInFGNo",
        "label": "Số phiếu nhập TP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvInFGNo",
        "label": "Phiếu nhập TP"
      },
      {
        "key": "partCode",
        "label": "Mã linh kiện / TP"
      },
      {
        "key": "serialNo",
        "label": "Số Serial"
      },
      {
        "key": "barcodeUrl",
        "label": "Barcode Url"
      },
      {
        "key": "mp_PartName",
        "label": "Mp Part Name"
      },
      {
        "key": "iF_InvInFGISStatus",
        "label": "I F Inv In FGISStatus"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Phiếu Nhập kho · BindDataInvF_InventoryIn",
    "provenance": "port 1:1 BindDataInvF_InventoryIn.cshtml",
    "folder": "InvF_InventoryIn",
    "fileSlug": "InvF_InventoryIn-BindDataInvF_InventoryIn",
    "endpoint": "/api/v1/inventory-in",
    "filters": [
      {
        "name": "ifInvInNo",
        "label": "Số phiếu nhập"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvInNo",
        "label": "Số phiếu nhập"
      },
      {
        "key": "invCodeIn",
        "label": "Kho nhập"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "areaCode",
        "label": "Mã khu vực"
      },
      {
        "key": "mct_CustomerCode",
        "label": "Mct Customer Code"
      },
      {
        "key": "mct_CustomerCodeSys",
        "label": "Mct Customer Code Sys"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      }
    ]
  },
  {
    "title": "Phiếu Nhập kho · Info_InvF_InventoryIn",
    "provenance": "port 1:1 Info_InvF_InventoryIn.cshtml",
    "folder": "InvF_InventoryIn",
    "fileSlug": "InvF_InventoryIn-Info_InvF_InventoryIn",
    "endpoint": "/api/v1/inventory-in",
    "filters": [
      {
        "name": "ifInvInNo",
        "label": "Số phiếu nhập"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvInNo",
        "label": "Số phiếu nhập"
      },
      {
        "key": "invCodeIn",
        "label": "Kho nhập"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "areaCode",
        "label": "Mã khu vực"
      },
      {
        "key": "mct_CustomerCode",
        "label": "Mct Customer Code"
      },
      {
        "key": "mct_CustomerCodeSys",
        "label": "Mct Customer Code Sys"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      }
    ]
  },
  {
    "title": "Chi tiết Hàng hóa Phiếu Nhập kho",
    "provenance": "port 1:1 Load_Table_InvF_InventoryInDtl.cshtml",
    "folder": "InvF_InventoryIn",
    "fileSlug": "InvF_InventoryIn-Load_Table_InvF_InventoryInDtl",
    "endpoint": "/api/v1/inventory-in-dtl",
    "filters": [
      {
        "name": "ifInvInNo",
        "label": "Số phiếu nhập"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvInNo",
        "label": "Số phiếu nhập"
      },
      {
        "key": "invCodeIn",
        "label": "Kho nhập"
      },
      {
        "key": "invCodeInActual",
        "label": "Inv Code In Actual"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeRoot",
        "label": "Mã SP gốc"
      },
      {
        "key": "productCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "userProductCode",
        "label": "User Product Code"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      }
    ]
  },
  {
    "title": "Danh sách Serial Nhập kho",
    "provenance": "port 1:1 Load_Table_InvF_InventoryInInstSerial.cshtml",
    "folder": "InvF_InventoryIn",
    "fileSlug": "InvF_InventoryIn-Load_Table_InvF_InventoryInInstSerial",
    "endpoint": "/api/v1/inventory-in-serials",
    "filters": [
      {
        "name": "ifInvInNo",
        "label": "Số phiếu nhập"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvInNo",
        "label": "Số phiếu nhập"
      },
      {
        "key": "invCodeIn",
        "label": "Kho nhập"
      },
      {
        "key": "invCodeInActual",
        "label": "Inv Code In Actual"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "serialNo",
        "label": "Số Serial"
      },
      {
        "key": "lotNo",
        "label": "Số lô SX"
      },
      {
        "key": "boxNo",
        "label": "Số thùng (Box)"
      },
      {
        "key": "mp_ProductCode",
        "label": "Mã SP"
      }
    ]
  },
  {
    "title": "Phiếu Nhập kho · Scripts",
    "provenance": "port 1:1 Scripts.cshtml",
    "folder": "InvF_InventoryIn",
    "fileSlug": "InvF_InventoryIn-Scripts",
    "endpoint": "/api/v1/inventory-in",
    "filters": [
      {
        "name": "ifInvInNo",
        "label": "Số phiếu nhập"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvInNo",
        "label": "Số phiếu nhập"
      },
      {
        "key": "invCodeIn",
        "label": "Kho nhập"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "areaCode",
        "label": "Mã khu vực"
      },
      {
        "key": "mct_CustomerCode",
        "label": "Mct Customer Code"
      },
      {
        "key": "mct_CustomerCodeSys",
        "label": "Mct Customer Code Sys"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      }
    ]
  },
  {
    "title": "Phiếu Nhập kho · Template",
    "provenance": "port 1:1 Template.cshtml",
    "folder": "InvF_InventoryIn",
    "fileSlug": "InvF_InventoryIn-Template",
    "endpoint": "/api/v1/inventory-in",
    "filters": [
      {
        "name": "ifInvInNo",
        "label": "Số phiếu nhập"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvInNo",
        "label": "Số phiếu nhập"
      },
      {
        "key": "invCodeIn",
        "label": "Kho nhập"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "areaCode",
        "label": "Mã khu vực"
      },
      {
        "key": "mct_CustomerCode",
        "label": "Mct Customer Code"
      },
      {
        "key": "mct_CustomerCodeSys",
        "label": "Mct Customer Code Sys"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      }
    ]
  },
  {
    "title": "Phiếu Nhập kho · Template_Scripts",
    "provenance": "port 1:1 Template_Scripts.cshtml",
    "folder": "InvF_InventoryIn",
    "fileSlug": "InvF_InventoryIn-Template_Scripts",
    "endpoint": "/api/v1/inventory-in",
    "filters": [
      {
        "name": "ifInvInNo",
        "label": "Số phiếu nhập"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvInNo",
        "label": "Số phiếu nhập"
      },
      {
        "key": "invCodeIn",
        "label": "Kho nhập"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "areaCode",
        "label": "Mã khu vực"
      },
      {
        "key": "mct_CustomerCode",
        "label": "Mct Customer Code"
      },
      {
        "key": "mct_CustomerCodeSys",
        "label": "Mct Customer Code Sys"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      }
    ]
  },
  {
    "title": "Duyệt Xuất kho Thành phẩm · Approve",
    "provenance": "port 1:1 Approve.cshtml",
    "folder": "InvF_InventoryOutFG",
    "fileSlug": "InvF_InventoryOutFG-Approve",
    "endpoint": "/api/v1/inventory-out-fg",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutFGNo",
        "label": "Phiếu xuất TP"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "plateNo",
        "label": "Plate No"
      },
      {
        "key": "moocNo",
        "label": "Mooc No"
      },
      {
        "key": "driverPhoneNo",
        "label": "Driver Phone No"
      },
      {
        "key": "agentCode",
        "label": "Mã NPP/ĐL"
      },
      {
        "key": "driverName",
        "label": "Driver Name"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho & Xuất chéo ĐL · BindDataInFInventoryOut",
    "provenance": "port 1:1 BindDataInFInventoryOut.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-BindDataInFInventoryOut",
    "endpoint": "/api/v1/inventory-out",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOut",
        "label": "Kho xuất"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho & Xuất chéo ĐL · ComboAppr",
    "provenance": "port 1:1 ComboAppr.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-ComboAppr",
    "endpoint": "/api/v1/inventory-out",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOut",
        "label": "Kho xuất"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      }
    ]
  },
  {
    "title": "Xuất kho Chéo & Ghép Thùng (ExportCross)",
    "provenance": "port 1:1 ExportCross.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-ExportCross",
    "endpoint": "/api/v1/export-cross-covers",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOutActual",
        "label": "Kho xuất thực tế"
      },
      {
        "key": "productCodeRoot",
        "label": "Mã SP gốc"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "mp_root_ProductCodeBase",
        "label": "Mp root Product Code Base"
      },
      {
        "key": "mp_root_ProductCodeUser",
        "label": "Mp root Product Code User"
      },
      {
        "key": "listInvCodeOutActual",
        "label": "List Inv Code Out Actual"
      },
      {
        "key": "upOutDesc",
        "label": "Up Out Desc"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho & Xuất chéo ĐL · Info_InvF_InventoryOut",
    "provenance": "port 1:1 Info_InvF_InventoryOut.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-Info_InvF_InventoryOut",
    "endpoint": "/api/v1/inventory-out",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOut",
        "label": "Kho xuất"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      }
    ]
  },
  {
    "title": "Phân bổ Số lô Xuất kho",
    "provenance": "port 1:1 Lo.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-Lo",
    "endpoint": "/api/v1/inv-out-lots",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOutActual",
        "label": "Kho xuất thực tế"
      },
      {
        "key": "productCodeRoot",
        "label": "Mã SP gốc"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productLotNo",
        "label": "Số lô hàng"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "qtyInv",
        "label": "Qty Inv"
      },
      {
        "key": "valConvert",
        "label": "Val Convert"
      }
    ]
  },
  {
    "title": "Bảng Chi tiết Xuất kho",
    "provenance": "port 1:1 Load_Table_InvF_InventoryOutDtl.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-Load_Table_InvF_InventoryOutDtl",
    "endpoint": "/api/v1/inventory-out-dtl",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOutActual",
        "label": "Kho xuất thực tế"
      },
      {
        "key": "productCodeRoot",
        "label": "Mã SP gốc"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_ProductCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "mii_InvCode",
        "label": "Mã kho"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho & Xuất chéo ĐL · Load_Table_InvF_InventoryOutDtlExportCross",
    "provenance": "port 1:1 Load_Table_InvF_InventoryOutDtlExportCross.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-Load_Table_InvF_InventoryOutDtlExportCross",
    "endpoint": "/api/v1/inventory-out",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOut",
        "label": "Kho xuất"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      }
    ]
  },
  {
    "title": "Hồ sơ & Chứng từ Đính kèm Xuất kho",
    "provenance": "port 1:1 ShowPopupProFile.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-ShowPopupProFile",
    "endpoint": "/api/v1/inv-out-profiles",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "attachFileName",
        "label": "Attach File Name"
      },
      {
        "key": "attachFileDesc",
        "label": "Attach File Desc"
      },
      {
        "key": "flagIsFilePath",
        "label": "Flag Is File Path"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "idx",
        "label": "Idx"
      },
      {
        "key": "attachFilePath",
        "label": "Attach File Path"
      }
    ]
  },
  {
    "title": "Tra cứu Tồn kho Thực tế khi Xuất",
    "provenance": "port 1:1 ShowTonKho.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-ShowTonKho",
    "endpoint": "/api/v1/inventory-balances",
    "filters": [
      {
        "name": "invCode",
        "label": "Mã kho"
      },
      {
        "name": "productCode",
        "label": "Mã sản phẩm"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "mp_ProductCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_ProductCodeRoot",
        "label": "Mp Product Code Root"
      },
      {
        "key": "mp_UnitCode",
        "label": "ĐVT"
      },
      {
        "key": "mp_ProductName",
        "label": "Tên sản phẩm"
      },
      {
        "key": "mp_ProductNameEN",
        "label": "Mp Product Name EN"
      }
    ]
  },
  {
    "title": "Tab Tem Xác thực QR Xuất kho",
    "provenance": "port 1:1 TabXacThuc.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-TabXacThuc",
    "endpoint": "/api/v1/inv-out-qrs",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "iF_InvInNo",
        "label": "Số phiếu nhập"
      },
      {
        "key": "qrCode",
        "label": "Mã QR"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "boxNo",
        "label": "Số thùng (Box)"
      },
      {
        "key": "canNo",
        "label": "Số kiện (Can)"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_ProductName",
        "label": "Tên sản phẩm"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho & Xuất chéo ĐL · TemplateExportCross",
    "provenance": "port 1:1 TemplateExportCross.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-TemplateExportCross",
    "endpoint": "/api/v1/inventory-out",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOut",
        "label": "Kho xuất"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho & Xuất chéo ĐL · Template_ScriptsExportCross",
    "provenance": "port 1:1 Template_ScriptsExportCross.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-Template_ScriptsExportCross",
    "endpoint": "/api/v1/inventory-out",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOut",
        "label": "Kho xuất"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      }
    ]
  },
  {
    "title": "Danh sách Hàng hóa Xác thực QR Xuất kho",
    "provenance": "port 1:1 lstHangHoaXacThuc.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-lstHangHoaXacThuc",
    "endpoint": "/api/v1/inventory-out-qrs",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "iF_InvInNo",
        "label": "Số phiếu nhập"
      },
      {
        "key": "qrCode",
        "label": "Mã QR"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "boxNo",
        "label": "Số thùng (Box)"
      },
      {
        "key": "canNo",
        "label": "Số kiện (Can)"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_ProductName",
        "label": "Tên sản phẩm"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho & Xuất chéo ĐL · lstInvF_InventoryOutDtlExportCross",
    "provenance": "port 1:1 lstInvF_InventoryOutDtlExportCross.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-lstInvF_InventoryOutDtlExportCross",
    "endpoint": "/api/v1/inventory-out",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOut",
        "label": "Kho xuất"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      }
    ]
  },
  {
    "title": "Phiếu Xuất kho & Xuất chéo ĐL · showOptionProductInOrder",
    "provenance": "port 1:1 showOptionProductInOrder.cshtml",
    "folder": "InvF_InventoryOut",
    "fileSlug": "InvF_InventoryOut-showOptionProductInOrder",
    "endpoint": "/api/v1/inventory-out",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu xuất"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOut",
        "label": "Kho xuất"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      }
    ]
  },
  {
    "title": "Kho Mã bí mật Phủ cào · RecordCount",
    "provenance": "port 1:1 RecordCount.cshtml",
    "folder": "Inv_InventorySecret",
    "fileSlug": "Inv_InventorySecret-RecordCount",
    "endpoint": "/api/v1/inv-secrets?recordcount=50",
    "filters": [
      {
        "name": "q",
        "label": "Serial / Mã bí mật"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "serialNo",
        "label": "Số Serial"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "genTimesNo",
        "label": "Đợt sinh tem"
      },
      {
        "key": "secretNo",
        "label": "Mã bí mật (PIN)"
      },
      {
        "key": "qR_SerialNo",
        "label": "Serial QR"
      },
      {
        "key": "flagMap",
        "label": "Flag Map"
      },
      {
        "key": "flagUsed",
        "label": "Flag Used"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Kiểm tra Vùng Quét Tem Xác thực · BindDataCheckAreaByProductID",
    "provenance": "port 1:1 BindDataCheckAreaByProductID.cshtml",
    "folder": "Inv_InventoryVerifiedID",
    "fileSlug": "Inv_InventoryVerifiedID-BindDataCheckAreaByProductID",
    "endpoint": "/api/v1/inventory-verified-id/check-area",
    "filters": [
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "idNo",
        "label": "Mã ID tem"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "allocatedAreaCode",
        "label": "Allocated Area Code"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / KH"
      },
      {
        "key": "allocatedAreaName",
        "label": "Allocated Area Name"
      },
      {
        "key": "actualAreaName",
        "label": "Actual Area Name"
      }
    ]
  },
  {
    "title": "Kiểm tra Vùng Quét Tem Xác thực · CheckAreaByProductID",
    "provenance": "port 1:1 CheckAreaByProductID.cshtml",
    "folder": "Inv_InventoryVerifiedID",
    "fileSlug": "Inv_InventoryVerifiedID-CheckAreaByProductID",
    "endpoint": "/api/v1/inventory-verified-id/check-area",
    "filters": [
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "idNo",
        "label": "Mã ID tem"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "allocatedAreaCode",
        "label": "Allocated Area Code"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / KH"
      },
      {
        "key": "allocatedAreaName",
        "label": "Allocated Area Name"
      },
      {
        "key": "actualAreaName",
        "label": "Actual Area Name"
      }
    ]
  },
  {
    "title": "Kích hoạt Bảo hành theo Khu vực · LoadAreaByCustomer",
    "provenance": "port 1:1 LoadAreaByCustomer.cshtml",
    "folder": "Inv_InventoryVerifiedID_ActivateByTBH",
    "fileSlug": "Inv_InventoryVerifiedID_ActivateByTBH-LoadAreaByCustomer",
    "endpoint": "/api/v1/areas",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "hlevelTitle",
        "label": "Tên hiển thị phân cấp"
      },
      {
        "key": "item.areaCode",
        "label": "Mã khu vực"
      },
      {
        "key": "item.areaCodeUser",
        "label": "Area Code User"
      },
      {
        "key": "item.areaCodeParent",
        "label": "Area Code Parent"
      },
      {
        "key": "item.areaBUCode",
        "label": "Area BUCode"
      },
      {
        "key": "item.areaName",
        "label": "Tên khu vực"
      },
      {
        "key": "item.areaDesc",
        "label": "Mô tả khu vực"
      },
      {
        "key": "item.flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Nhóm Mẫu Hóa đơn · Import",
    "provenance": "port 1:1 Import.cshtml",
    "folder": "InvoiceTempGroup",
    "fileSlug": "InvoiceTempGroup-Import",
    "endpoint": "/api/v1/turbo-b/w3/invoice-temp-groups",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceTGroupCode",
        "label": "Mã nhóm mẫu HĐ"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "invoiceTGroupName",
        "label": "Tên nhóm mẫu HĐ"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "spec_Prd_Type",
        "label": "Spec Prd Type"
      },
      {
        "key": "ttType",
        "label": "Tt Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Nhóm Mẫu Hóa đơn · ShowAllInvoiceTempGroup",
    "provenance": "port 1:1 ShowAllInvoiceTempGroup.cshtml",
    "folder": "InvoiceTempGroup",
    "fileSlug": "InvoiceTempGroup-ShowAllInvoiceTempGroup",
    "endpoint": "/api/v1/turbo-b/w3/invoice-temp-groups",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceTGroupCode",
        "label": "Mã nhóm mẫu HĐ"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "invoiceTGroupName",
        "label": "Tên nhóm mẫu HĐ"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "spec_Prd_Type",
        "label": "Spec Prd Type"
      },
      {
        "key": "ttType",
        "label": "Tt Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Nhóm Mẫu Hóa đơn · Update",
    "provenance": "port 1:1 Update.cshtml",
    "folder": "InvoiceTempGroup",
    "fileSlug": "InvoiceTempGroup-Update",
    "endpoint": "/api/v1/turbo-b/w3/invoice-temp-groups",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceTGroupCode",
        "label": "Mã nhóm mẫu HĐ"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "invoiceTGroupName",
        "label": "Tên nhóm mẫu HĐ"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "spec_Prd_Type",
        "label": "Spec Prd Type"
      },
      {
        "key": "ttType",
        "label": "Tt Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Nhóm Mẫu Hóa đơn · ViewCreate",
    "provenance": "port 1:1 ViewCreate.cshtml",
    "folder": "InvoiceTempGroup",
    "fileSlug": "InvoiceTempGroup-ViewCreate",
    "endpoint": "/api/v1/turbo-b/w3/invoice-temp-groups",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceTGroupCode",
        "label": "Mã nhóm mẫu HĐ"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "invoiceTGroupName",
        "label": "Tên nhóm mẫu HĐ"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "spec_Prd_Type",
        "label": "Spec Prd Type"
      },
      {
        "key": "ttType",
        "label": "Tt Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Nhóm Mẫu Hóa đơn · ViewUpdate",
    "provenance": "port 1:1 ViewUpdate.cshtml",
    "folder": "InvoiceTempGroup",
    "fileSlug": "InvoiceTempGroup-ViewUpdate",
    "endpoint": "/api/v1/turbo-b/w3/invoice-temp-groups",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceTGroupCode",
        "label": "Mã nhóm mẫu HĐ"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "invoiceTGroupName",
        "label": "Tên nhóm mẫu HĐ"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "spec_Prd_Type",
        "label": "Spec Prd Type"
      },
      {
        "key": "ttType",
        "label": "Tt Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Import Hóa đơn Từ Excel · LoadTableInvoice_ImportExcel",
    "provenance": "port 1:1 LoadTableInvoice_ImportExcel.cshtml",
    "folder": "Invoice_ImportExcel",
    "fileSlug": "Invoice_ImportExcel-LoadTableInvoice_ImportExcel",
    "endpoint": "/api/v1/turbo-b/w11/import-excel",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceCode",
        "label": "Mã HĐ hệ thống"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "specCode",
        "label": "Spec Code"
      },
      {
        "key": "customerNNTName",
        "label": "Tên khách hàng"
      },
      {
        "key": "specName",
        "label": "Spec Name"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "unitPrice",
        "label": "Unit Price"
      }
    ]
  },
  {
    "title": "Hóa đơn Giá trị Gia tăng (1VAT)",
    "provenance": "port 1:1 1VAT.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-1VAT",
    "endpoint": "/api/v1/turbo-b/w4/invoices-1vat",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceCode",
        "label": "Mã HĐ hệ thống"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "sourceInvoiceCode",
        "label": "Source Invoice Code"
      },
      {
        "key": "paymentMethodCode",
        "label": "Hình thức TT"
      },
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "tInvoiceCode",
        "label": "Mã mẫu HĐ"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      }
    ]
  },
  {
    "title": "Thêm & Tra cứu Khách hàng Xuất hóa đơn",
    "provenance": "port 1:1 AddCustomerNNT.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-AddCustomerNNT",
    "endpoint": "/api/v1/turbo-b/w6/customers-nnt",
    "filters": [
      {
        "name": "name",
        "label": "Tên khách hàng"
      },
      {
        "name": "customerMst",
        "label": "MST"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "accNo",
        "label": "Acc No"
      },
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "key": "districtCode",
        "label": "Mã Quận/Huyện"
      },
      {
        "key": "customerNNTName",
        "label": "Tên khách hàng"
      },
      {
        "key": "contactName",
        "label": "Người liên hệ"
      },
      {
        "key": "bankName",
        "label": "Bank Name"
      }
    ]
  },
  {
    "title": "Quản lý Hóa đơn Điện tử · CopyAndCreate",
    "provenance": "port 1:1 CopyAndCreate.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-CopyAndCreate",
    "endpoint": "/api/v1/turbo-b/w11/invoices",
    "filters": [
      {
        "name": "InvoiceNo",
        "label": "Số hóa đơn"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceCode",
        "label": "Mã HĐ hệ thống"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      },
      {
        "key": "sourceInvoiceCode",
        "label": "Source Invoice Code"
      },
      {
        "key": "paymentMethodCode",
        "label": "Hình thức TT"
      },
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "tInvoiceCode",
        "label": "Mã mẫu HĐ"
      }
    ]
  },
  {
    "title": "Quản lý Hóa đơn Điện tử · Detail",
    "provenance": "port 1:1 Detail.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-Detail",
    "endpoint": "/api/v1/turbo-b/w11/invoices",
    "filters": [
      {
        "name": "InvoiceNo",
        "label": "Số hóa đơn"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceCode",
        "label": "Mã HĐ hệ thống"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      },
      {
        "key": "sourceInvoiceCode",
        "label": "Source Invoice Code"
      },
      {
        "key": "paymentMethodCode",
        "label": "Hình thức TT"
      },
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "tInvoiceCode",
        "label": "Mã mẫu HĐ"
      }
    ]
  },
  {
    "title": "Quản lý Hóa đơn Đầu vào / Đối chiếu",
    "provenance": "port 1:1 InvoiceOut.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-InvoiceOut",
    "endpoint": "/api/v1/turbo-b/w5/invoice-inputs",
    "filters": [
      {
        "name": "mst",
        "label": "MST"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceCode",
        "label": "Mã HĐ hệ thống"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      },
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "paymentMethodCode",
        "label": "Hình thức TT"
      },
      {
        "key": "currencyCode",
        "label": "Tiền tệ"
      },
      {
        "key": "customerNNTName",
        "label": "Tên khách hàng"
      }
    ]
  },
  {
    "title": "Tra cứu Quận/Huyện Hóa đơn",
    "provenance": "port 1:1 LoadDistrict.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-LoadDistrict",
    "endpoint": "/api/v1/w13/lookups/districts",
    "filters": [
      {
        "name": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "districtCode",
        "label": "Mã Quận/Huyện"
      },
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "key": "districtName",
        "label": "Tên Quận/Huyện"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Danh sách Mẫu Số & Ký hiệu Hóa đơn",
    "provenance": "port 1:1 LoadMauHD.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-LoadMauHD",
    "endpoint": "/api/v1/turbo-b/w8/invoice/mau-hd",
    "filters": [
      {
        "name": "mst",
        "label": "MST"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "tInvoiceCode",
        "label": "Mã mẫu HĐ"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "invoiceTGroupCode",
        "label": "Mã nhóm mẫu HĐ"
      },
      {
        "key": "tInvoiceName",
        "label": "Tên mẫu HĐ"
      },
      {
        "key": "sign",
        "label": "Ký hiệu"
      },
      {
        "key": "invoiceType",
        "label": "Loại hóa đơn"
      },
      {
        "key": "itg_VATType",
        "label": "Itg VATType"
      }
    ]
  },
  {
    "title": "Tra cứu Mã Định danh Sản phẩm (ProductID)",
    "provenance": "port 1:1 LoadProductID.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-LoadProductID",
    "endpoint": "/api/v1/turbo-b/w7/product-ids",
    "filters": [
      {
        "name": "productId",
        "label": "Mã ProductID"
      },
      {
        "name": "specCode",
        "label": "Mã Spec"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "specCode",
        "label": "Spec Code"
      },
      {
        "key": "prdCustomFieldCode",
        "label": "Prd Custom Field Code"
      },
      {
        "key": "lotNo",
        "label": "Số lô SX"
      },
      {
        "key": "secretNo",
        "label": "Mã bí mật (PIN)"
      },
      {
        "key": "networkProductIDCode",
        "label": "Network Product IDCode"
      },
      {
        "key": "ms_SpecCode",
        "label": "Ms Spec Code"
      },
      {
        "key": "ppidc_PrdCustomFieldCode",
        "label": "Ppidc Prd Custom Field Code"
      },
      {
        "key": "mm_ModelCode",
        "label": "Mm Model Code"
      }
    ]
  },
  {
    "title": "Tra cứu Tỉnh/TP Hóa đơn",
    "provenance": "port 1:1 LoadProvince.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-LoadProvince",
    "endpoint": "/api/v1/w13/lookups/provinces",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "key": "provinceName",
        "label": "Tên Tỉnh/TP"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Bảng Hàng hóa Dịch vụ Hóa đơn",
    "provenance": "port 1:1 LoadTableHangHoa.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-LoadTableHangHoa",
    "endpoint": "/api/v1/turbo-b/w8/invoice/table-hang-hoa",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "vatRateCode",
        "label": "Thuế suất VAT"
      },
      {
        "key": "vatDesc",
        "label": "Vat Desc"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "vatRate",
        "label": "Vat Rate"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Quản lý Hóa đơn Điện tử · NVAT",
    "provenance": "port 1:1 NVAT.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-NVAT",
    "endpoint": "/api/v1/turbo-b/w11/invoices",
    "filters": [
      {
        "name": "InvoiceNo",
        "label": "Số hóa đơn"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceCode",
        "label": "Mã HĐ hệ thống"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      },
      {
        "key": "sourceInvoiceCode",
        "label": "Source Invoice Code"
      },
      {
        "key": "paymentMethodCode",
        "label": "Hình thức TT"
      },
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "tInvoiceCode",
        "label": "Mã mẫu HĐ"
      }
    ]
  },
  {
    "title": "Quản lý Hóa đơn Điện tử · Search",
    "provenance": "port 1:1 Search.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-Search",
    "endpoint": "/api/v1/turbo-b/w11/invoices",
    "filters": [
      {
        "name": "InvoiceNo",
        "label": "Số hóa đơn"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceCode",
        "label": "Mã HĐ hệ thống"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      },
      {
        "key": "sourceInvoiceCode",
        "label": "Source Invoice Code"
      },
      {
        "key": "paymentMethodCode",
        "label": "Hình thức TT"
      },
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "tInvoiceCode",
        "label": "Mã mẫu HĐ"
      }
    ]
  },
  {
    "title": "Tìm kiếm Khách hàng NNT",
    "provenance": "port 1:1 SearchCustomer.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-SearchCustomer",
    "endpoint": "/api/v1/turbo-b/w6/customers-nnt",
    "filters": [
      {
        "name": "name",
        "label": "Tên khách hàng"
      },
      {
        "name": "customerMst",
        "label": "MST"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "accNo",
        "label": "Acc No"
      },
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "key": "districtCode",
        "label": "Mã Quận/Huyện"
      },
      {
        "key": "customerNNTName",
        "label": "Tên khách hàng"
      },
      {
        "key": "contactName",
        "label": "Người liên hệ"
      },
      {
        "key": "bankName",
        "label": "Bank Name"
      }
    ]
  },
  {
    "title": "Quản lý Hóa đơn Điện tử · ViewInvoice",
    "provenance": "port 1:1 ViewInvoice.cshtml",
    "folder": "Invoice_Invoice",
    "fileSlug": "Invoice_Invoice-ViewInvoice",
    "endpoint": "/api/v1/turbo-b/w11/invoices",
    "filters": [
      {
        "name": "InvoiceNo",
        "label": "Số hóa đơn"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceCode",
        "label": "Mã HĐ hệ thống"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "invoiceNo",
        "label": "Số hóa đơn"
      },
      {
        "key": "sourceInvoiceCode",
        "label": "Source Invoice Code"
      },
      {
        "key": "paymentMethodCode",
        "label": "Hình thức TT"
      },
      {
        "key": "customerNNTCode",
        "label": "Mã KH NNT"
      },
      {
        "key": "tInvoiceCode",
        "label": "Mã mẫu HĐ"
      }
    ]
  },
  {
    "title": "Trình Thiết kế Mẫu Hóa đơn ReportBro",
    "provenance": "port 1:1 CreateReportbro.cshtml",
    "folder": "Invoice_TempInvoice",
    "fileSlug": "Invoice_TempInvoice-CreateReportbro",
    "endpoint": "/api/v1/turbo-b/w11/temp-invoices",
    "filters": [
      {
        "name": "tInvoiceName",
        "label": "Tên mẫu"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "tInvoiceCode",
        "label": "Mã mẫu HĐ"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "paymentMethodCode",
        "label": "Hình thức TT"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "startInvoiceNo",
        "label": "Start Invoice No"
      },
      {
        "key": "endInvoiceNo",
        "label": "End Invoice No"
      },
      {
        "key": "lastInvoiceNo",
        "label": "Last Invoice No"
      },
      {
        "key": "tInvoiceName",
        "label": "Tên mẫu HĐ"
      }
    ]
  },
  {
    "title": "Chọn Nhóm Mẫu Hóa đơn Phát hành",
    "provenance": "port 1:1 InvoiceTemGroup_Selected.cshtml",
    "folder": "Invoice_TempInvoice",
    "fileSlug": "Invoice_TempInvoice-InvoiceTemGroup_Selected",
    "endpoint": "/api/v1/turbo-b/w8/temp-groups",
    "filters": [
      {
        "name": "vatType",
        "label": "Loại VAT"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceTGroupCode",
        "label": "Mã nhóm mẫu HĐ"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "invoiceTGroupName",
        "label": "Tên nhóm mẫu HĐ"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "spec_Prd_Type",
        "label": "Spec Prd Type"
      },
      {
        "key": "ttType",
        "label": "Tt Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Danh mục Loại Hóa đơn",
    "provenance": "port 1:1 LoadInvoiceType.cshtml",
    "folder": "Invoice_TempInvoice",
    "fileSlug": "Invoice_TempInvoice-LoadInvoiceType",
    "endpoint": "/api/v1/turbo-b/w8/invoice-types",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceTypeName",
        "label": "Tên loại HĐ"
      },
      {
        "key": "invoiceType",
        "label": "Loại hóa đơn"
      },
      {
        "key": "ttType",
        "label": "Tt Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Loại Hóa đơn theo Thông tư (TT78 / TT32)",
    "provenance": "port 1:1 LoadInvoiceTypeByTTType.cshtml",
    "folder": "Invoice_TempInvoice",
    "fileSlug": "Invoice_TempInvoice-LoadInvoiceTypeByTTType",
    "endpoint": "/api/v1/turbo-b/w7/temp-invoice/by-tttype",
    "filters": [
      {
        "name": "ttType",
        "label": "Thông tư"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invoiceNNTTypeCode",
        "label": "Invoice NNTType Code"
      },
      {
        "key": "desc",
        "label": "Desc"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Gói Bản quyền & Thanh toán · ShowPopupLicense",
    "provenance": "port 1:1 ShowPopupLicense.cshtml",
    "folder": "License",
    "fileSlug": "License-ShowPopupLicense",
    "endpoint": "/api/v1/w13/license/packages",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "name",
        "label": "Tên hàng hóa"
      },
      {
        "key": "description",
        "label": "Mô tả"
      },
      {
        "key": "price",
        "label": "Đơn giá"
      },
      {
        "key": "licenseType",
        "label": "License Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "subscription",
        "label": "Chu kỳ"
      }
    ]
  },
  {
    "title": "Gói Bản quyền & Thanh toán · VnPayReturnLiceseAdd",
    "provenance": "port 1:1 VnPayReturnLiceseAdd.cshtml",
    "folder": "License",
    "fileSlug": "License-VnPayReturnLiceseAdd",
    "endpoint": "/api/v1/w13/license/packages",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "name",
        "label": "Tên hàng hóa"
      },
      {
        "key": "description",
        "label": "Mô tả"
      },
      {
        "key": "price",
        "label": "Đơn giá"
      },
      {
        "key": "licenseType",
        "label": "License Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "subscription",
        "label": "Chu kỳ"
      }
    ]
  },
  {
    "title": "Lookup Khu vực (Mst_Area)",
    "provenance": "port 1:1 LoadMst_Area.cshtml",
    "folder": "LoadDataCustomer",
    "fileSlug": "LoadDataCustomer-LoadMst_Area",
    "endpoint": "/api/v1/areas",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "hlevelTitle",
        "label": "Tên hiển thị phân cấp"
      },
      {
        "key": "item.areaCode",
        "label": "Mã khu vực"
      },
      {
        "key": "item.areaCodeUser",
        "label": "Area Code User"
      },
      {
        "key": "item.areaCodeParent",
        "label": "Area Code Parent"
      },
      {
        "key": "item.areaBUCode",
        "label": "Area BUCode"
      },
      {
        "key": "item.areaName",
        "label": "Tên khu vực"
      },
      {
        "key": "item.areaDesc",
        "label": "Mô tả khu vực"
      },
      {
        "key": "item.flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Lookup Khách hàng (Mst_Customer)",
    "provenance": "port 1:1 LoadMst_Customer.cshtml",
    "folder": "LoadDataCustomer",
    "fileSlug": "LoadDataCustomer-LoadMst_Customer",
    "endpoint": "/api/v1/customers",
    "filters": [
      {
        "name": "customerName",
        "label": "Tên KH"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / khách hàng"
      },
      {
        "key": "customerType",
        "label": "Loại KH"
      },
      {
        "key": "customerMobilePhone",
        "label": "Di động"
      },
      {
        "key": "customerEmail",
        "label": "Email"
      },
      {
        "key": "provinceCode",
        "label": "Tỉnh/TP"
      },
      {
        "key": "areaCode",
        "label": "Khu vực"
      },
      {
        "key": "mst",
        "label": "MST"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Lookup Nhóm KH (Mst_CustomerGroup)",
    "provenance": "port 1:1 LoadMst_CustomerGroup.cshtml",
    "folder": "LoadDataCustomer",
    "fileSlug": "LoadDataCustomer-LoadMst_CustomerGroup",
    "endpoint": "/api/v1/customer-groups",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "hlevelTitle",
        "label": "Tên hiển thị phân cấp"
      },
      {
        "key": "item.customerGrpCode",
        "label": "Mã nhóm KH"
      },
      {
        "key": "item.customerGrpCodeParent",
        "label": "Customer Grp Code Parent"
      },
      {
        "key": "item.customerGrpBUCode",
        "label": "Customer Grp BUCode"
      },
      {
        "key": "item.customerGrpName",
        "label": "Tên nhóm KH"
      },
      {
        "key": "item.customerGrpDesc",
        "label": "Mô tả nhóm KH"
      },
      {
        "key": "item.flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "item.logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Lookup Nguồn KH (Mst_CustomerSource)",
    "provenance": "port 1:1 LoadMst_CustomerSource.cshtml",
    "folder": "LoadDataCustomer",
    "fileSlug": "LoadDataCustomer-LoadMst_CustomerSource",
    "endpoint": "/api/v1/customer-sources",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "hlevelTitle",
        "label": "Tên hiển thị phân cấp"
      },
      {
        "key": "item.customerSourceCode",
        "label": "Mã nguồn KH"
      },
      {
        "key": "item.customerSourceCodeParent",
        "label": "Customer Source Code Parent"
      },
      {
        "key": "item.customerSourceBUCode",
        "label": "Customer Source BUCode"
      },
      {
        "key": "item.customerSourceName",
        "label": "Tên nguồn KH"
      },
      {
        "key": "item.customerSourceDesc",
        "label": "Customer Source Desc"
      },
      {
        "key": "item.flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "item.logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Lookup Loại Giấy tờ (Mst_GovIDType)",
    "provenance": "port 1:1 LoadMst_GovIDType.cshtml",
    "folder": "LoadDataCustomer",
    "fileSlug": "LoadDataCustomer-LoadMst_GovIDType",
    "endpoint": "/api/v1/gov-id-types",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "govIDType",
        "label": "Mã loại giấy tờ"
      },
      {
        "key": "govIDTypeName",
        "label": "Tên loại giấy tờ"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Lookup Tỉnh/TP (Mst_Province)",
    "provenance": "port 1:1 LoadMst_Province.cshtml",
    "folder": "LoadDataCustomer",
    "fileSlug": "LoadDataCustomer-LoadMst_Province",
    "endpoint": "/api/v1/provinces",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "key": "provinceName",
        "label": "Tên Tỉnh / Thành phố"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Lookup Quận/Huyện (Mst_District)",
    "provenance": "port 1:1 LoadMst_District.cshtml",
    "folder": "LoadData",
    "fileSlug": "LoadData-LoadMst_District",
    "endpoint": "/api/v1/districts",
    "filters": [
      {
        "name": "provinceCode",
        "label": "Mã Tỉnh"
      },
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "districtCode",
        "label": "Mã Quận/Huyện"
      },
      {
        "key": "districtName",
        "label": "Tên Quận / Huyện"
      },
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Lookup Cơ quan Thuế (Mst_GovTaxID)",
    "provenance": "port 1:1 LoadMst_GovTaxID.cshtml",
    "folder": "LoadData",
    "fileSlug": "LoadData-LoadMst_GovTaxID",
    "endpoint": "/api/v1/turbo-b/w7/gov-tax-ids",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "govTaxID",
        "label": "Mã CQT"
      },
      {
        "key": "govTaxName",
        "label": "Tên Cơ quan Thuế"
      },
      {
        "key": "govTaxIDParent",
        "label": "CQT cấp trên"
      },
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh"
      },
      {
        "key": "level",
        "label": "Cấp"
      },
      {
        "key": "contactPhone",
        "label": "Điện thoại"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Lookup Doanh nghiệp (Mst_NNT)",
    "provenance": "port 1:1 LoadMst_NNT.cshtml",
    "folder": "LoadData",
    "fileSlug": "LoadData-LoadMst_NNT",
    "endpoint": "/api/v1/w13/lookups/nnts",
    "filters": [
      {
        "name": "mst",
        "label": "MST"
      },
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "mstbuCode",
        "label": "Mstbu Code"
      },
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh/TP"
      },
      {
        "key": "districtCode",
        "label": "Mã Quận/Huyện"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "businessRegNo",
        "label": "Business Reg No"
      },
      {
        "key": "presentIDNo",
        "label": "Present IDNo"
      },
      {
        "key": "packageCode",
        "label": "Package Code"
      }
    ]
  },
  {
    "title": "Lookup Phường/Xã (Mst_Ward)",
    "provenance": "port 1:1 LoadMst_Ward.cshtml",
    "folder": "LoadData",
    "fileSlug": "LoadData-LoadMst_Ward",
    "endpoint": "/api/v1/wards",
    "filters": [
      {
        "name": "districtCode",
        "label": "Mã Huyện"
      },
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "wardCode",
        "label": "Mã Phường/Xã"
      },
      {
        "key": "wardName",
        "label": "Tên Phường / Xã"
      },
      {
        "key": "districtCode",
        "label": "Mã Huyện"
      },
      {
        "key": "provinceCode",
        "label": "Mã Tỉnh"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Phân quyền Thông báo Người dùng · BindDataMap_UserInNotifyType",
    "provenance": "port 1:1 BindDataMap_UserInNotifyType.cshtml",
    "folder": "Map_UserInNotifyType",
    "fileSlug": "Map_UserInNotifyType-BindDataMap_UserInNotifyType",
    "endpoint": "/api/v1/user-notify-types",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "userCode",
        "label": "Tài khoản"
      },
      {
        "key": "notifyType",
        "label": "Notify Type"
      },
      {
        "key": "flagNotify",
        "label": "Flag Notify"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Popup Chọn Combo Sản phẩm",
    "provenance": "port 1:1 Combo.cshtml",
    "folder": "ModalCommon",
    "fileSlug": "ModalCommon-Combo",
    "endpoint": "/api/v1/modal/combo",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "productCodeParent",
        "label": "Product Code Parent"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_UnitCode",
        "label": "ĐVT"
      },
      {
        "key": "invCodeMax",
        "label": "Inv Code Max"
      },
      {
        "key": "mp_ProductName",
        "label": "Tên sản phẩm"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "qtyInCombo",
        "label": "Qty In Combo"
      }
    ]
  },
  {
    "title": "Popup Tìm kiếm Khách hàng / Đại lý",
    "provenance": "port 1:1 GetCustomerSearch.cshtml",
    "folder": "ModalCommon",
    "fileSlug": "ModalCommon-GetCustomerSearch",
    "endpoint": "/api/v1/modal/customers",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "customerCodeSys",
        "label": "Mã hệ thống KH"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / KH"
      },
      {
        "key": "contactName",
        "label": "Người liên hệ"
      },
      {
        "key": "customerAddress",
        "label": "Địa chỉ KH"
      },
      {
        "key": "contactPhone",
        "label": "ĐT liên hệ"
      }
    ]
  },
  {
    "title": "Popup Tìm kiếm Phiếu Xuất kho",
    "provenance": "port 1:1 GetInvOutSearch.cshtml",
    "folder": "ModalCommon",
    "fileSlug": "ModalCommon-GetInvOutSearch",
    "endpoint": "/api/v1/inventory-out",
    "filters": [
      {
        "name": "ifInvOutNo",
        "label": "Số phiếu"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_InvOutNo",
        "label": "Số phiếu xuất"
      },
      {
        "key": "invCodeOut",
        "label": "Kho xuất"
      },
      {
        "key": "iF_InvAudNo",
        "label": "I F Inv Aud No"
      },
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      }
    ]
  },
  {
    "title": "Popup Tìm kiếm Loại Xuất kho",
    "provenance": "port 1:1 GetInvOutTypeSearch.cshtml",
    "folder": "ModalCommon",
    "fileSlug": "ModalCommon-GetInvOutTypeSearch",
    "endpoint": "/api/v1/inv-out-types",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invOutTypeName",
        "label": "Tên loại xuất"
      },
      {
        "key": "invOutType",
        "label": "Loại xuất kho"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "flagStatistic",
        "label": "Flag Statistic"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Popup Tìm kiếm Hàng hóa",
    "provenance": "port 1:1 GetProductSearch.cshtml",
    "folder": "ModalCommon",
    "fileSlug": "ModalCommon-GetProductSearch",
    "endpoint": "/api/v1/modal/products",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "productCodeRoot",
        "label": "Mã SP gốc"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "valConvert",
        "label": "Val Convert"
      },
      {
        "key": "flagLot",
        "label": "Flag Lot"
      }
    ]
  },
  {
    "title": "Popup Chọn Số Serial Tồn kho",
    "provenance": "port 1:1 Serial.cshtml",
    "folder": "ModalCommon",
    "fileSlug": "ModalCommon-Serial",
    "endpoint": "/api/v1/turbo-b/w8/balance-serials",
    "filters": [
      {
        "name": "serialNo",
        "label": "Số Serial"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "serialNo",
        "label": "Số Serial"
      },
      {
        "key": "productLotNo",
        "label": "Số lô hàng"
      },
      {
        "key": "refNo_Type",
        "label": "Ref No Type"
      },
      {
        "key": "blockStatus",
        "label": "Block Status"
      },
      {
        "key": "flagNG",
        "label": "Flag NG"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Popup Tồn kho Phân bổ",
    "provenance": "port 1:1 ShowTonKhoPhanBo.cshtml",
    "folder": "ModalCommon",
    "fileSlug": "ModalCommon-ShowTonKhoPhanBo",
    "endpoint": "/api/v1/inventory-balances",
    "filters": [
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "mp_ProductCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_ProductCodeRoot",
        "label": "Mp Product Code Root"
      },
      {
        "key": "mp_UnitCode",
        "label": "ĐVT"
      },
      {
        "key": "mp_ProductName",
        "label": "Tên sản phẩm"
      },
      {
        "key": "mp_ProductNameEN",
        "label": "Mp Product Name EN"
      }
    ]
  },
  {
    "title": "Danh mục Sự kiện CTE (Mst_CTE) · BindDataMst_CTE",
    "provenance": "port 1:1 BindDataMst_CTE.cshtml",
    "folder": "Mst_CTE",
    "fileSlug": "Mst_CTE-BindDataMst_CTE",
    "endpoint": "/api/v1/ctes",
    "filters": [
      {
        "name": "ctedesc",
        "label": "Mô tả CTE"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "cteCode",
        "label": "Mã CTE"
      },
      {
        "key": "cteDesc",
        "label": "Mô tả sự kiện"
      },
      {
        "key": "tplVECode",
        "label": "Mẫu hiển thị"
      },
      {
        "key": "tplNWType",
        "label": "Loại mạng"
      },
      {
        "key": "apIsLink",
        "label": "API Link"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh mục Sự kiện CTE (Mst_CTE) · Mst_CTE_Info",
    "provenance": "port 1:1 Mst_CTE_Info.cshtml",
    "folder": "Mst_CTE",
    "fileSlug": "Mst_CTE-Mst_CTE_Info",
    "endpoint": "/api/v1/ctes",
    "filters": [
      {
        "name": "ctedesc",
        "label": "Mô tả CTE"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "cteCode",
        "label": "Mã CTE"
      },
      {
        "key": "cteDesc",
        "label": "Mô tả sự kiện"
      },
      {
        "key": "tplVECode",
        "label": "Mẫu hiển thị"
      },
      {
        "key": "tplNWType",
        "label": "Loại mạng"
      },
      {
        "key": "apIsLink",
        "label": "API Link"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Ánh xạ CTE - KDE (Mst_CTE)",
    "provenance": "port 1:1 ShowPopupMappingCTE_KDE.cshtml",
    "folder": "Mst_CTE",
    "fileSlug": "Mst_CTE-ShowPopupMappingCTE_KDE",
    "endpoint": "/api/v1/cte-kdes",
    "filters": [
      {
        "name": "cteCode",
        "label": "Mã CTE"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "cteCode",
        "label": "Mã CTE"
      },
      {
        "key": "kdeCode",
        "label": "Mã KDE"
      },
      {
        "key": "kdeDesc",
        "label": "Mô tả KDE"
      },
      {
        "key": "tplNWType",
        "label": "Loại mạng"
      },
      {
        "key": "mkde_DataType",
        "label": "Mkde Data Type"
      },
      {
        "key": "flagOSOrgView",
        "label": "Flag OSOrg View"
      },
      {
        "key": "flagKey",
        "label": "Khóa chính"
      },
      {
        "key": "mkde_FlagList",
        "label": "Mkde Flag List"
      }
    ]
  },
  {
    "title": "Nhóm Cấu hình Thập phân (Mst_ColumnConfigGroup) · BindDataMst_ColumnConfigGroup",
    "provenance": "port 1:1 BindDataMst_ColumnConfigGroup.cshtml",
    "folder": "Mst_ColumnConfigGroup",
    "fileSlug": "Mst_ColumnConfigGroup-BindDataMst_ColumnConfigGroup",
    "endpoint": "/api/v1/turbo-b/column-config-groups",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "columnConfigGrpCode",
        "label": "Mã nhóm cấu hình"
      },
      {
        "key": "columnGrpName",
        "label": "Tên nhóm cấu hình"
      },
      {
        "key": "columnGrpFormat",
        "label": "Số thập phân"
      },
      {
        "key": "columnGrpDesc",
        "label": "Mô tả"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Thông tin Bổ sung & Trường động Khách hàng",
    "provenance": "port 1:1 AdditionalInformation.cshtml",
    "folder": "Mst_Customer",
    "fileSlug": "Mst_Customer-AdditionalInformation",
    "endpoint": "/api/v1/turbo-b/customer-dynamic-fields",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "code",
        "label": "Mã SP"
      },
      {
        "key": "title",
        "label": "Tiêu đề"
      },
      {
        "key": "defaultValue",
        "label": "Default Value"
      },
      {
        "key": "dataType",
        "label": "Kiểu dữ liệu"
      },
      {
        "key": "controlType",
        "label": "Control Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "detail",
        "label": "Detail"
      }
    ]
  },
  {
    "title": "Danh mục Đại lý & Khách hàng (Mst_Customer) · BindDataMst_Customer",
    "provenance": "port 1:1 BindDataMst_Customer.cshtml",
    "folder": "Mst_Customer",
    "fileSlug": "Mst_Customer-BindDataMst_Customer",
    "endpoint": "/api/v1/customers",
    "filters": [
      {
        "name": "customerName",
        "label": "Tên KH"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / khách hàng"
      },
      {
        "key": "customerType",
        "label": "Loại KH"
      },
      {
        "key": "customerMobilePhone",
        "label": "Di động"
      },
      {
        "key": "customerEmail",
        "label": "Email"
      },
      {
        "key": "provinceCode",
        "label": "Tỉnh/TP"
      },
      {
        "key": "areaCode",
        "label": "Khu vực"
      },
      {
        "key": "mst",
        "label": "MST"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh mục Đại lý & Khách hàng (Mst_Customer) · MainInformation",
    "provenance": "port 1:1 MainInformation.cshtml",
    "folder": "Mst_Customer",
    "fileSlug": "Mst_Customer-MainInformation",
    "endpoint": "/api/v1/customers",
    "filters": [
      {
        "name": "customerName",
        "label": "Tên KH"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / khách hàng"
      },
      {
        "key": "customerType",
        "label": "Loại KH"
      },
      {
        "key": "customerMobilePhone",
        "label": "Di động"
      },
      {
        "key": "customerEmail",
        "label": "Email"
      },
      {
        "key": "provinceCode",
        "label": "Tỉnh/TP"
      },
      {
        "key": "areaCode",
        "label": "Khu vực"
      },
      {
        "key": "mst",
        "label": "MST"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh mục Đại lý & Khách hàng (Mst_Customer) · Modals",
    "provenance": "port 1:1 Modals.cshtml",
    "folder": "Mst_Customer",
    "fileSlug": "Mst_Customer-Modals",
    "endpoint": "/api/v1/customers",
    "filters": [
      {
        "name": "customerName",
        "label": "Tên KH"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "customerCode",
        "label": "Mã KH / ĐL"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / khách hàng"
      },
      {
        "key": "customerType",
        "label": "Loại KH"
      },
      {
        "key": "customerMobilePhone",
        "label": "Di động"
      },
      {
        "key": "customerEmail",
        "label": "Email"
      },
      {
        "key": "provinceCode",
        "label": "Tỉnh/TP"
      },
      {
        "key": "areaCode",
        "label": "Khu vực"
      },
      {
        "key": "mst",
        "label": "MST"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Loại Nhập kho (Mst_InvInType) · BindDataMst_InvInType",
    "provenance": "port 1:1 BindDataMst_InvInType.cshtml",
    "folder": "Mst_InvInType",
    "fileSlug": "Mst_InvInType-BindDataMst_InvInType",
    "endpoint": "/api/v1/turbo-b/inv-in-types",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invInType",
        "label": "Mã loại nhập"
      },
      {
        "key": "invInTypeName",
        "label": "Tên loại nhập kho"
      },
      {
        "key": "flagStatistic",
        "label": "Thống kê"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Loại Xuất kho (Mst_InvOutType) · BindDataMst_InvOutType",
    "provenance": "port 1:1 BindDataMst_InvOutType.cshtml",
    "folder": "Mst_InvOutType",
    "fileSlug": "Mst_InvOutType-BindDataMst_InvOutType",
    "endpoint": "/api/v1/turbo-b/inv-out-types",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invOutType",
        "label": "Mã loại xuất"
      },
      {
        "key": "invOutTypeName",
        "label": "Tên loại xuất kho"
      },
      {
        "key": "flagStatistic",
        "label": "Thống kê"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Cấp Kho hàng (Mst_InventoryLevelType) · BindDataMst_InventoryLevelType",
    "provenance": "port 1:1 BindDataMst_InventoryLevelType.cshtml",
    "folder": "Mst_InventoryLevelType",
    "fileSlug": "Mst_InventoryLevelType-BindDataMst_InventoryLevelType",
    "endpoint": "/api/v1/turbo-b/w2/inv-level-types",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invLevelType",
        "label": "Mã cấp kho"
      },
      {
        "key": "invLevelTypeName",
        "label": "Tên cấp kho"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Loại Kho hàng (Mst_InventoryType) · BindDataMst_InventoryType",
    "provenance": "port 1:1 BindDataMst_InventoryType.cshtml",
    "folder": "Mst_InventoryType",
    "fileSlug": "Mst_InventoryType-BindDataMst_InventoryType",
    "endpoint": "/api/v1/turbo-b/w2/inv-types",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invType",
        "label": "Mã loại kho"
      },
      {
        "key": "invTypeName",
        "label": "Tên loại kho"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Danh mục Kho hàng (Mst_Inventory) · BindDataMst_Inventory",
    "provenance": "port 1:1 BindDataMst_Inventory.cshtml",
    "folder": "Mst_Inventory",
    "fileSlug": "Mst_Inventory-BindDataMst_Inventory",
    "endpoint": "/api/v1/inventories",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "invName",
        "label": "Tên kho"
      },
      {
        "key": "invType",
        "label": "Loại kho"
      },
      {
        "key": "invLevelType",
        "label": "Cấp kho"
      },
      {
        "key": "invAddress",
        "label": "Địa chỉ"
      },
      {
        "key": "invContactName",
        "label": "Thủ kho"
      },
      {
        "key": "invContactPhone",
        "label": "Điện thoại"
      },
      {
        "key": "flagIn_Out",
        "label": "N/X"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Trường Dữ liệu KDE (Mst_KDE) · BindDataMst_KDE",
    "provenance": "port 1:1 BindDataMst_KDE.cshtml",
    "folder": "Mst_KDE",
    "fileSlug": "Mst_KDE-BindDataMst_KDE",
    "endpoint": "/api/v1/kdes",
    "filters": [
      {
        "name": "kdedesc",
        "label": "Mô tả KDE"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "kdeCode",
        "label": "Mã KDE"
      },
      {
        "key": "kdeDesc",
        "label": "Mô tả KDE"
      },
      {
        "key": "dataType",
        "label": "Kiểu dữ liệu"
      },
      {
        "key": "refNoList",
        "label": "Nguồn tham chiếu"
      },
      {
        "key": "flagList",
        "label": "Danh sách"
      },
      {
        "key": "flagQuery",
        "label": "Truy vấn"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Trường Dữ liệu KDE (Mst_KDE) · Mst_KDE_Info",
    "provenance": "port 1:1 Mst_KDE_Info.cshtml",
    "folder": "Mst_KDE",
    "fileSlug": "Mst_KDE-Mst_KDE_Info",
    "endpoint": "/api/v1/kdes",
    "filters": [
      {
        "name": "kdedesc",
        "label": "Mô tả KDE"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "kdeCode",
        "label": "Mã KDE"
      },
      {
        "key": "kdeDesc",
        "label": "Mô tả KDE"
      },
      {
        "key": "dataType",
        "label": "Kiểu dữ liệu"
      },
      {
        "key": "refNoList",
        "label": "Nguồn tham chiếu"
      },
      {
        "key": "flagList",
        "label": "Danh sách"
      },
      {
        "key": "flagQuery",
        "label": "Truy vấn"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Chọn Sản phẩm Tích điểm",
    "provenance": "port 1:1 LoadDataMst_Product.cshtml",
    "folder": "Mst_LoyaltyProgram",
    "fileSlug": "Mst_LoyaltyProgram-LoadDataMst_Product",
    "endpoint": "/api/v1/loyalty-programs/products",
    "filters": [
      {
        "name": "productcodePU",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "code",
        "label": "Mã SP"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "brandCode",
        "label": "Thương hiệu"
      },
      {
        "key": "productGrpCode",
        "label": "Nhóm SP"
      },
      {
        "key": "productBarCode",
        "label": "Product Bar Code"
      },
      {
        "key": "productCodeNetwork",
        "label": "Product Code Network"
      },
      {
        "key": "productCodeBase",
        "label": "Mã SP cơ sở"
      }
    ]
  },
  {
    "title": "Chi tiết Sản phẩm & Điểm Thưởng",
    "provenance": "port 1:1 LoadTable_Mst_LoyaltyProgramDtl.cshtml",
    "folder": "Mst_LoyaltyProgram",
    "fileSlug": "Mst_LoyaltyProgram-LoadTable_Mst_LoyaltyProgramDtl",
    "endpoint": "/api/v1/loyalty-program-dtls",
    "filters": [
      {
        "name": "programNoSys",
        "label": "Mã CT"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "programNoSys",
        "label": "Mã HT tích điểm"
      },
      {
        "key": "productGrpCode",
        "label": "Nhóm SP"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "md_ProductCodeUser",
        "label": "Md Product Code User"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "md_ProductName",
        "label": "Md Product Name"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "valPoint",
        "label": "Val Point"
      }
    ]
  },
  {
    "title": "Chương trình Tích điểm (Mst_LoyaltyProgram) · Mst_LoyaltyProgramInfo",
    "provenance": "port 1:1 Mst_LoyaltyProgramInfo.cshtml",
    "folder": "Mst_LoyaltyProgram",
    "fileSlug": "Mst_LoyaltyProgram-Mst_LoyaltyProgramInfo",
    "endpoint": "/api/v1/master/loyalty-programs",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "programNo",
        "label": "Mã chương trình"
      },
      {
        "key": "programName",
        "label": "Tên chương trình"
      },
      {
        "key": "effDateProgramStart",
        "label": "CT từ ngày"
      },
      {
        "key": "effDateProgramEnd",
        "label": "CT đến ngày"
      },
      {
        "key": "effDatePointStart",
        "label": "Đổi điểm từ"
      },
      {
        "key": "effDatePointEnd",
        "label": "Đổi điểm đến"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Tìm kiếm Sản phẩm cho CT Tích điểm",
    "provenance": "port 1:1 ShowPopupSearchProduct.cshtml",
    "folder": "Mst_LoyaltyProgram",
    "fileSlug": "Mst_LoyaltyProgram-ShowPopupSearchProduct",
    "endpoint": "/api/v1/loyalty-programs/products",
    "filters": [
      {
        "name": "productcodePU",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "code",
        "label": "Mã SP"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "brandCode",
        "label": "Thương hiệu"
      },
      {
        "key": "productGrpCode",
        "label": "Nhóm SP"
      },
      {
        "key": "productBarCode",
        "label": "Product Bar Code"
      },
      {
        "key": "productCodeNetwork",
        "label": "Product Code Network"
      },
      {
        "key": "productCodeBase",
        "label": "Mã SP cơ sở"
      }
    ]
  },
  {
    "title": "Người nộp thuế / Doanh nghiệp (Mst_NNT) · CKS",
    "provenance": "port 1:1 CKS.cshtml",
    "folder": "Mst_NNT",
    "fileSlug": "Mst_NNT-CKS",
    "endpoint": "/api/v1/mst-nnt",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "nntFullName",
        "label": "Tên doanh nghiệp"
      },
      {
        "key": "nntAddress",
        "label": "Địa chỉ"
      },
      {
        "key": "provinceCode",
        "label": "Tỉnh/TP"
      },
      {
        "key": "nntMobile",
        "label": "ĐT di động"
      },
      {
        "key": "contactEmail",
        "label": "Email liên hệ"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Người nộp thuế / Doanh nghiệp (Mst_NNT) · ListNNT",
    "provenance": "port 1:1 ListNNT.cshtml",
    "folder": "Mst_NNT",
    "fileSlug": "Mst_NNT-ListNNT",
    "endpoint": "/api/v1/mst-nnt",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "nntFullName",
        "label": "Tên doanh nghiệp"
      },
      {
        "key": "nntAddress",
        "label": "Địa chỉ"
      },
      {
        "key": "provinceCode",
        "label": "Tỉnh/TP"
      },
      {
        "key": "nntMobile",
        "label": "ĐT di động"
      },
      {
        "key": "contactEmail",
        "label": "Email liên hệ"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Người nộp thuế / Doanh nghiệp (Mst_NNT) · StopService",
    "provenance": "port 1:1 StopService.cshtml",
    "folder": "Mst_NNT",
    "fileSlug": "Mst_NNT-StopService",
    "endpoint": "/api/v1/mst-nnt",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "nntFullName",
        "label": "Tên doanh nghiệp"
      },
      {
        "key": "nntAddress",
        "label": "Địa chỉ"
      },
      {
        "key": "provinceCode",
        "label": "Tỉnh/TP"
      },
      {
        "key": "nntMobile",
        "label": "ĐT di động"
      },
      {
        "key": "contactEmail",
        "label": "Email liên hệ"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Người nộp thuế / Doanh nghiệp (Mst_NNT) · UpdateidnAdmin",
    "provenance": "port 1:1 UpdateidnAdmin.cshtml",
    "folder": "Mst_NNT",
    "fileSlug": "Mst_NNT-UpdateidnAdmin",
    "endpoint": "/api/v1/mst-nnt",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "nntFullName",
        "label": "Tên doanh nghiệp"
      },
      {
        "key": "nntAddress",
        "label": "Địa chỉ"
      },
      {
        "key": "provinceCode",
        "label": "Tỉnh/TP"
      },
      {
        "key": "nntMobile",
        "label": "ĐT di động"
      },
      {
        "key": "contactEmail",
        "label": "Email liên hệ"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh mục Hàng hóa & Sản phẩm (Mst_Product) · BindDataMst_Product",
    "provenance": "port 1:1 BindDataMst_Product.cshtml",
    "folder": "Mst_Product",
    "fileSlug": "Mst_Product-BindDataMst_Product",
    "endpoint": "/api/v1/products",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "code",
        "label": "Mã SP"
      },
      {
        "key": "name",
        "label": "Tên hàng hóa"
      },
      {
        "key": "productType",
        "label": "Loại SP"
      },
      {
        "key": "productGrpCode",
        "label": "Nhóm SP"
      },
      {
        "key": "brandCode",
        "label": "Thương hiệu"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "upBuy",
        "label": "Giá mua"
      },
      {
        "key": "upSell",
        "label": "Giá bán"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Đơn đặt hàng PO (Ord_Ord_OrderPO)",
    "provenance": "port 1:1 BindDataOrd_Ord_OrderPO.cshtml",
    "folder": "Mst_Product",
    "fileSlug": "Mst_Product-BindDataOrd_Ord_OrderPO",
    "endpoint": "/api/v1/order-pos",
    "filters": [
      {
        "name": "orderPONo",
        "label": "Số PO"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderPONo",
        "label": "Số ĐH PO"
      },
      {
        "key": "areaCode",
        "label": "Mã khu vực"
      },
      {
        "key": "dealerCode",
        "label": "Dealer Code"
      },
      {
        "key": "areaName",
        "label": "Khu vực"
      },
      {
        "key": "mdls_DealerSubName",
        "label": "Mdls Dealer Sub Name"
      },
      {
        "key": "totalValOrdActual",
        "label": "Total Val Ord Actual"
      },
      {
        "key": "totalValDiscountActual",
        "label": "Total Val Discount Actual"
      },
      {
        "key": "totalPriceAfterDiscount",
        "label": "Total Price After Discount"
      }
    ]
  },
  {
    "title": "Định mức Thành phần BOM",
    "provenance": "port 1:1 GetBOM.cshtml",
    "folder": "Mst_Product",
    "fileSlug": "Mst_Product-GetBOM",
    "endpoint": "/api/v1/prd-boms",
    "filters": [
      {
        "name": "productCodeParent",
        "label": "Mã SP cha"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeParent",
        "label": "Product Code Parent"
      },
      {
        "key": "mp_ProductCode",
        "label": "Mã SP"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_UnitCode",
        "label": "ĐVT"
      },
      {
        "key": "mp_ProductName",
        "label": "Tên sản phẩm"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh mục Hàng hóa & Sản phẩm (Mst_Product) · LoadData",
    "provenance": "port 1:1 LoadData.cshtml",
    "folder": "Mst_Product",
    "fileSlug": "Mst_Product-LoadData",
    "endpoint": "/api/v1/products",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "code",
        "label": "Mã SP"
      },
      {
        "key": "name",
        "label": "Tên hàng hóa"
      },
      {
        "key": "productType",
        "label": "Loại SP"
      },
      {
        "key": "productGrpCode",
        "label": "Nhóm SP"
      },
      {
        "key": "brandCode",
        "label": "Thương hiệu"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "upBuy",
        "label": "Giá mua"
      },
      {
        "key": "upSell",
        "label": "Giá bán"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh mục Hàng hóa & Sản phẩm (Mst_Product) · ProductInformation",
    "provenance": "port 1:1 ProductInformation.cshtml",
    "folder": "Mst_Product",
    "fileSlug": "Mst_Product-ProductInformation",
    "endpoint": "/api/v1/products",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "code",
        "label": "Mã SP"
      },
      {
        "key": "name",
        "label": "Tên hàng hóa"
      },
      {
        "key": "productType",
        "label": "Loại SP"
      },
      {
        "key": "productGrpCode",
        "label": "Nhóm SP"
      },
      {
        "key": "brandCode",
        "label": "Thương hiệu"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "upBuy",
        "label": "Giá mua"
      },
      {
        "key": "upSell",
        "label": "Giá bán"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh mục Hàng hóa & Sản phẩm (Mst_Product) · ProductInformation_Update",
    "provenance": "port 1:1 ProductInformation_Update.cshtml",
    "folder": "Mst_Product",
    "fileSlug": "Mst_Product-ProductInformation_Update",
    "endpoint": "/api/v1/products",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "code",
        "label": "Mã SP"
      },
      {
        "key": "name",
        "label": "Tên hàng hóa"
      },
      {
        "key": "productType",
        "label": "Loại SP"
      },
      {
        "key": "productGrpCode",
        "label": "Nhóm SP"
      },
      {
        "key": "brandCode",
        "label": "Thương hiệu"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "upBuy",
        "label": "Giá mua"
      },
      {
        "key": "upSell",
        "label": "Giá bán"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Thành phần & Nguyên liệu Sản phẩm",
    "provenance": "port 1:1 ProductIngredient.cshtml",
    "folder": "Mst_Product",
    "fileSlug": "Mst_Product-ProductIngredient",
    "endpoint": "/api/v1/product-ingredients",
    "filters": [
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeParent",
        "label": "Product Code Parent"
      },
      {
        "key": "mp_ProductCode",
        "label": "Mã SP"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_UnitCode",
        "label": "ĐVT"
      },
      {
        "key": "mp_ProductName",
        "label": "Tên sản phẩm"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh mục Hàng hóa & Sản phẩm (Mst_Product) · ProductOtherInformation",
    "provenance": "port 1:1 ProductOtherInformation.cshtml",
    "folder": "Mst_Product",
    "fileSlug": "Mst_Product-ProductOtherInformation",
    "endpoint": "/api/v1/products",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "code",
        "label": "Mã SP"
      },
      {
        "key": "name",
        "label": "Tên hàng hóa"
      },
      {
        "key": "productType",
        "label": "Loại SP"
      },
      {
        "key": "productGrpCode",
        "label": "Nhóm SP"
      },
      {
        "key": "brandCode",
        "label": "Thương hiệu"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "upBuy",
        "label": "Giá mua"
      },
      {
        "key": "upSell",
        "label": "Giá bán"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Tìm kiếm Sản phẩm Nâng cao",
    "provenance": "port 1:1 SearchProduct.cshtml",
    "folder": "Mst_Product",
    "fileSlug": "Mst_Product-SearchProduct",
    "endpoint": "/api/v1/turbo-b/w8/products/search",
    "filters": [
      {
        "name": "prdId",
        "label": "Mã / Tên SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "code",
        "label": "Mã SP"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "productGrpCode",
        "label": "Nhóm SP"
      },
      {
        "key": "brandCode",
        "label": "Thương hiệu"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "name",
        "label": "Tên hàng hóa"
      },
      {
        "key": "productType",
        "label": "Loại SP"
      }
    ]
  },
  {
    "title": "Loại Tổ chức Mẫu (Mst_TemplateNWType) · BindDataMst_TemplateNWType",
    "provenance": "port 1:1 BindDataMst_TemplateNWType.cshtml",
    "folder": "Mst_TemplateNWType",
    "fileSlug": "Mst_TemplateNWType-BindDataMst_TemplateNWType",
    "endpoint": "/api/v1/turbo-b/template-nw-types",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "tplNWType",
        "label": "Mã TplNWType"
      },
      {
        "key": "tplNWTDesc",
        "label": "Mô tả loại tổ chức"
      },
      {
        "key": "tplNWTStatus",
        "label": "Trạng thái mẫu"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      }
    ]
  },
  {
    "title": "Mẫu Hiển thị Sự kiện (Mst_TplViewEvent) · BindData_Mst_TplViewEvent",
    "provenance": "port 1:1 BindData_Mst_TplViewEvent.cshtml",
    "folder": "Mst_TplViewEvent",
    "fileSlug": "Mst_TplViewEvent-BindData_Mst_TplViewEvent",
    "endpoint": "/api/v1/tpl-view-events",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "tplVECode",
        "label": "Mã template"
      },
      {
        "key": "tplVEDesc",
        "label": "Mô tả template"
      },
      {
        "key": "cteCode",
        "label": "Mã CTE"
      },
      {
        "key": "flagBG",
        "label": "Chế độ nền"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      }
    ]
  },
  {
    "title": "Mẫu Hiển thị Sự kiện (Mst_TplViewEvent) · Mst_TplViewEvent_Info",
    "provenance": "port 1:1 Mst_TplViewEvent_Info.cshtml",
    "folder": "Mst_TplViewEvent",
    "fileSlug": "Mst_TplViewEvent-Mst_TplViewEvent_Info",
    "endpoint": "/api/v1/tpl-view-events",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "tplVECode",
        "label": "Mã template"
      },
      {
        "key": "tplVEDesc",
        "label": "Mô tả template"
      },
      {
        "key": "cteCode",
        "label": "Mã CTE"
      },
      {
        "key": "flagBG",
        "label": "Chế độ nền"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      }
    ]
  },
  {
    "title": "Đơn vị tính Chuẩn (Mst_Unit) · Mst_Unit_Info",
    "provenance": "port 1:1 Mst_Unit_Info.cshtml",
    "folder": "Mst_Unit",
    "fileSlug": "Mst_Unit-Mst_Unit_Info",
    "endpoint": "/api/v1/turbo-b/w2/units",
    "filters": [
      {
        "name": "unitname",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "unitCode",
        "label": "Mã ĐVT hệ thống"
      },
      {
        "key": "unitCodeUser",
        "label": "Mã hiển thị"
      },
      {
        "key": "unitName",
        "label": "Tên đơn vị tính"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Phân quyền Người dùng - Kho (Mst_UserMapInventory) · BindData_Mst_UserMapInventory",
    "provenance": "port 1:1 BindData_Mst_UserMapInventory.cshtml",
    "folder": "Mst_UserMapInventory",
    "fileSlug": "Mst_UserMapInventory-BindData_Mst_UserMapInventory",
    "endpoint": "/api/v1/master/user-map-inventory",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "userCode",
        "label": "Mã người dùng"
      },
      {
        "key": "remark",
        "label": "Ghi chú phân quyền"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Phân quyền Người dùng - Kho (Mst_UserMapInventory) · GetUserMapInventory",
    "provenance": "port 1:1 GetUserMapInventory.cshtml",
    "folder": "Mst_UserMapInventory",
    "fileSlug": "Mst_UserMapInventory-GetUserMapInventory",
    "endpoint": "/api/v1/master/user-map-inventory",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "userCode",
        "label": "Mã người dùng"
      },
      {
        "key": "remark",
        "label": "Ghi chú phân quyền"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "logLUBy",
        "label": "Người cập nhật"
      }
    ]
  },
  {
    "title": "Cài đặt Thông báo Hệ thống · Setting",
    "provenance": "port 1:1 Setting.cshtml",
    "folder": "Notification",
    "fileSlug": "Notification-Setting",
    "endpoint": "/api/v1/turbo-b/w7/notification/setting",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "userCode",
        "label": "Tài khoản"
      },
      {
        "key": "solutionCode",
        "label": "Solution Code"
      },
      {
        "key": "typeCode",
        "label": "Type Code"
      },
      {
        "key": "solutionName",
        "label": "Solution Name"
      },
      {
        "key": "description",
        "label": "Mô tả"
      },
      {
        "key": "networkId",
        "label": "Network Id"
      },
      {
        "key": "enable",
        "label": "Enable"
      }
    ]
  },
  {
    "title": "Đơn đặt hàng Tem Đại lý · BindData_Ord_OrderTemp",
    "provenance": "port 1:1 BindData_Ord_OrderTemp.cshtml",
    "folder": "Ord_OrderTemp",
    "fileSlug": "Ord_OrderTemp-BindData_Ord_OrderTemp",
    "endpoint": "/api/v1/order-temps",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderSRNoSys",
        "label": "Số ĐH hệ thống"
      },
      {
        "key": "userCodeSM",
        "label": "User Code SM"
      },
      {
        "key": "customerCodeSysUserSM",
        "label": "Customer Code Sys User SM"
      },
      {
        "key": "customerCodeUserSM",
        "label": "Customer Code User SM"
      },
      {
        "key": "userCodeCreate",
        "label": "User Code Create"
      },
      {
        "key": "customerCodeSysUserCreate",
        "label": "Customer Code Sys User Create"
      },
      {
        "key": "customerCodeUserCreate",
        "label": "Customer Code User Create"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      }
    ]
  },
  {
    "title": "Đơn đặt hàng Tem Đại lý · BindData_SearchTemp",
    "provenance": "port 1:1 BindData_SearchTemp.cshtml",
    "folder": "Ord_OrderTemp",
    "fileSlug": "Ord_OrderTemp-BindData_SearchTemp",
    "endpoint": "/api/v1/order-temps",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderSRNoSys",
        "label": "Số ĐH hệ thống"
      },
      {
        "key": "userCodeSM",
        "label": "User Code SM"
      },
      {
        "key": "customerCodeSysUserSM",
        "label": "Customer Code Sys User SM"
      },
      {
        "key": "customerCodeUserSM",
        "label": "Customer Code User SM"
      },
      {
        "key": "userCodeCreate",
        "label": "User Code Create"
      },
      {
        "key": "customerCodeSysUserCreate",
        "label": "Customer Code Sys User Create"
      },
      {
        "key": "customerCodeUserCreate",
        "label": "Customer Code User Create"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      }
    ]
  },
  {
    "title": "Sản phẩm Thuộc Khuyến mãi",
    "provenance": "port 1:1 LoadProductOfPromotion.cshtml",
    "folder": "Ord_OrderTemp",
    "fileSlug": "Ord_OrderTemp-LoadProductOfPromotion",
    "endpoint": "/api/v1/promotion-products",
    "filters": [
      {
        "name": "prmCodeSys",
        "label": "Mã CT KM"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "prmCodeSys",
        "label": "Prm Code Sys"
      },
      {
        "key": "prmCode",
        "label": "Prm Code"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "vatRateCode",
        "label": "Thuế suất VAT"
      },
      {
        "key": "refCode",
        "label": "Ref Code"
      },
      {
        "key": "currencyCode",
        "label": "Tiền tệ"
      }
    ]
  },
  {
    "title": "Chương trình Khuyến mãi Áp dụng",
    "provenance": "port 1:1 LoadPromotion.cshtml",
    "folder": "Ord_OrderTemp",
    "fileSlug": "Ord_OrderTemp-LoadPromotion",
    "endpoint": "/api/v1/order-temp/load-promotion",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "promotion.prmCodeSys",
        "label": "Prm Code Sys"
      },
      {
        "key": "promotion.customerCodeSys",
        "label": "Mã hệ thống KH"
      },
      {
        "key": "promotion.prmCode",
        "label": "Mã KM"
      },
      {
        "key": "promotion.flagAllUserCode",
        "label": "Flag All User Code"
      },
      {
        "key": "promotion.prmName",
        "label": "Tên chương trình KM"
      },
      {
        "key": "promotion.mprmmt_PRMMainTypeName",
        "label": "Mprmmt PRMMain Type Name"
      },
      {
        "key": "promotion.mprmpt_PRMPrmTypeName",
        "label": "Mprmpt PRMPrm Type Name"
      },
      {
        "key": "promotion.budgetVal",
        "label": "Budget Val"
      }
    ]
  },
  {
    "title": "Chi tiết Đơn hàng Đặt tem",
    "provenance": "port 1:1 ShowPopupDetailTemp.cshtml",
    "folder": "Ord_OrderTemp",
    "fileSlug": "Ord_OrderTemp-ShowPopupDetailTemp",
    "endpoint": "/api/v1/order-temp-dtls",
    "filters": [
      {
        "name": "orderSRNoSys",
        "label": "Số ĐH"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderSRNoSys",
        "label": "Số ĐH hệ thống"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "vatRateCode",
        "label": "Thuế suất VAT"
      },
      {
        "key": "currencyCode",
        "label": "Tiền tệ"
      },
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "productCodeEtem",
        "label": "Product Code Etem"
      },
      {
        "key": "productionLotNo",
        "label": "Production Lot No"
      }
    ]
  },
  {
    "title": "Chọn Sản phẩm Khuyến mãi",
    "provenance": "port 1:1 ShowPopupSelectPromotionProduct.cshtml",
    "folder": "Ord_OrderTemp",
    "fileSlug": "Ord_OrderTemp-ShowPopupSelectPromotionProduct",
    "endpoint": "/api/v1/promotion-products",
    "filters": [
      {
        "name": "prmCodeSys",
        "label": "Mã CT KM"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "prmCodeSys",
        "label": "Prm Code Sys"
      },
      {
        "key": "prmCode",
        "label": "Prm Code"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "vatRateCode",
        "label": "Thuế suất VAT"
      },
      {
        "key": "refCode",
        "label": "Ref Code"
      },
      {
        "key": "currencyCode",
        "label": "Tiền tệ"
      }
    ]
  },
  {
    "title": "Đơn đặt hàng Tem Đại lý · Tab_InfoOrderTemp",
    "provenance": "port 1:1 Tab_InfoOrderTemp.cshtml",
    "folder": "Ord_OrderTemp",
    "fileSlug": "Ord_OrderTemp-Tab_InfoOrderTemp",
    "endpoint": "/api/v1/order-temps",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderSRNoSys",
        "label": "Số ĐH hệ thống"
      },
      {
        "key": "userCodeSM",
        "label": "User Code SM"
      },
      {
        "key": "customerCodeSysUserSM",
        "label": "Customer Code Sys User SM"
      },
      {
        "key": "customerCodeUserSM",
        "label": "Customer Code User SM"
      },
      {
        "key": "userCodeCreate",
        "label": "User Code Create"
      },
      {
        "key": "customerCodeSysUserCreate",
        "label": "Customer Code Sys User Create"
      },
      {
        "key": "customerCodeUserCreate",
        "label": "Customer Code User Create"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      }
    ]
  },
  {
    "title": "Lệnh Thanh toán Đơn hàng Tem",
    "provenance": "port 1:1 Tab_ThanhToan.cshtml",
    "folder": "Ord_OrderTemp",
    "fileSlug": "Ord_OrderTemp-Tab_ThanhToan",
    "endpoint": "/api/v1/payment-orders",
    "filters": [
      {
        "name": "orderNoSys",
        "label": "Số ĐH"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "pmtOrdNoSys",
        "label": "Số phiếu thu/chi"
      },
      {
        "key": "customerCodeSysUser",
        "label": "Customer Code Sys User"
      },
      {
        "key": "customerCodeUser",
        "label": "Customer Code User"
      },
      {
        "key": "pmtPayGateOSCode",
        "label": "Pmt Pay Gate OSCode"
      },
      {
        "key": "orderNoSys",
        "label": "Order No Sys"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "userCodeOwner",
        "label": "User Code Owner"
      },
      {
        "key": "currencyCode",
        "label": "Tiền tệ"
      }
    ]
  },
  {
    "title": "Đơn đặt hàng Tem Đại lý · Template_Ord_OrderTemp",
    "provenance": "port 1:1 Template_Ord_OrderTemp.cshtml",
    "folder": "Ord_OrderTemp",
    "fileSlug": "Ord_OrderTemp-Template_Ord_OrderTemp",
    "endpoint": "/api/v1/order-temps",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderSRNoSys",
        "label": "Số ĐH hệ thống"
      },
      {
        "key": "userCodeSM",
        "label": "User Code SM"
      },
      {
        "key": "customerCodeSysUserSM",
        "label": "Customer Code Sys User SM"
      },
      {
        "key": "customerCodeUserSM",
        "label": "Customer Code User SM"
      },
      {
        "key": "userCodeCreate",
        "label": "User Code Create"
      },
      {
        "key": "customerCodeSysUserCreate",
        "label": "Customer Code Sys User Create"
      },
      {
        "key": "customerCodeUserCreate",
        "label": "Customer Code User Create"
      },
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · Active",
    "provenance": "port 1:1 Active.cshtml",
    "folder": "Register",
    "fileSlug": "Register-Active",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · ActiveAccount",
    "provenance": "port 1:1 ActiveAccount.cshtml",
    "folder": "Register",
    "fileSlug": "Register-ActiveAccount",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Chọn Mua Gói Dịch vụ",
    "provenance": "port 1:1 BuyPackage.cshtml",
    "folder": "Register",
    "fileSlug": "Register-BuyPackage",
    "endpoint": "/api/v1/turbo-b/w3/packages",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "name",
        "label": "Tên hàng hóa"
      },
      {
        "key": "description",
        "label": "Mô tả"
      },
      {
        "key": "price",
        "label": "Đơn giá"
      },
      {
        "key": "licenseType",
        "label": "License Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      },
      {
        "key": "subscription",
        "label": "Chu kỳ"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · CreateNetwork",
    "provenance": "port 1:1 CreateNetwork.cshtml",
    "folder": "Register",
    "fileSlug": "Register-CreateNetwork",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · CreateNetworkNoCreateOrg",
    "provenance": "port 1:1 CreateNetworkNoCreateOrg.cshtml",
    "folder": "Register",
    "fileSlug": "Register-CreateNetworkNoCreateOrg",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · CreateOld",
    "provenance": "port 1:1 CreateOld.cshtml",
    "folder": "Register",
    "fileSlug": "Register-CreateOld",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · CustomerX201VAT",
    "provenance": "port 1:1 CustomerX201VAT.cshtml",
    "folder": "Register",
    "fileSlug": "Register-CustomerX201VAT",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · ForgetPassword",
    "provenance": "port 1:1 ForgetPassword.cshtml",
    "folder": "Register",
    "fileSlug": "Register-ForgetPassword",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Sinh Mã QRCode Trực tuyến",
    "provenance": "port 1:1 GenerateQRCode.cshtml",
    "folder": "Register",
    "fileSlug": "Register-GenerateQRCode",
    "endpoint": "/api/v1/turbo-b/w5/qr-codes",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "refCode",
        "label": "Ref Code"
      },
      {
        "key": "refType",
        "label": "Ref Type"
      },
      {
        "key": "createdDTimeUTC",
        "label": "Created DTime UTC"
      },
      {
        "key": "qrContent",
        "label": "Nội dung QR"
      },
      {
        "key": "createdBy",
        "label": "Created By"
      }
    ]
  },
  {
    "title": "Mẫu Hóa đơn 1VAT",
    "provenance": "port 1:1 Mau1VAT.cshtml",
    "folder": "Register",
    "fileSlug": "Register-Mau1VAT",
    "endpoint": "/api/v1/w13/invoice-templates",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "presetCode",
        "label": "Mã mẫu chuẩn"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "presetName",
        "label": "Tên mẫu hóa đơn"
      },
      {
        "key": "layoutDescription",
        "label": "Layout Description"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "signPattern",
        "label": "Ký hiệu mẫu"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Mẫu Hóa đơn Cơ bản",
    "provenance": "port 1:1 MauBasic.cshtml",
    "folder": "Register",
    "fileSlug": "Register-MauBasic",
    "endpoint": "/api/v1/w13/invoice-templates",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "presetCode",
        "label": "Mã mẫu chuẩn"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "presetName",
        "label": "Tên mẫu hóa đơn"
      },
      {
        "key": "layoutDescription",
        "label": "Layout Description"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "signPattern",
        "label": "Ký hiệu mẫu"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Mẫu Hóa đơn Khách hàng X20",
    "provenance": "port 1:1 MauKHX20.cshtml",
    "folder": "Register",
    "fileSlug": "Register-MauKHX20",
    "endpoint": "/api/v1/w13/invoice-templates",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "presetCode",
        "label": "Mã mẫu chuẩn"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "presetName",
        "label": "Tên mẫu hóa đơn"
      },
      {
        "key": "layoutDescription",
        "label": "Layout Description"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "signPattern",
        "label": "Ký hiệu mẫu"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Mẫu Hóa đơn Nhiều Thuế suất (NVAT)",
    "provenance": "port 1:1 MauNVAT.cshtml",
    "folder": "Register",
    "fileSlug": "Register-MauNVAT",
    "endpoint": "/api/v1/w13/invoice-templates",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "presetCode",
        "label": "Mã mẫu chuẩn"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "presetName",
        "label": "Tên mẫu hóa đơn"
      },
      {
        "key": "layoutDescription",
        "label": "Layout Description"
      },
      {
        "key": "vatType",
        "label": "Nhóm VAT"
      },
      {
        "key": "signPattern",
        "label": "Ký hiệu mẫu"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "logLUDTimeUTC",
        "label": "Cập nhật cuối"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · ResetPassword",
    "provenance": "port 1:1 ResetPassword.cshtml",
    "folder": "Register",
    "fileSlug": "Register-ResetPassword",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Gửi Email Thông báo Hóa đơn",
    "provenance": "port 1:1 SendMail.cshtml",
    "folder": "Register",
    "fileSlug": "Register-SendMail",
    "endpoint": "/api/v1/w13/email-templates",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "templateCode",
        "label": "Mã mẫu"
      },
      {
        "key": "title",
        "label": "Tiêu đề"
      },
      {
        "key": "description",
        "label": "Mô tả"
      },
      {
        "key": "sourceView",
        "label": "Source View"
      }
    ]
  },
  {
    "title": "Mẫu Email Kích hoạt Tài khoản",
    "provenance": "port 1:1 SendMailActive.cshtml",
    "folder": "Register",
    "fileSlug": "Register-SendMailActive",
    "endpoint": "/api/v1/w13/email-templates/logs",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "templateCode",
        "label": "Mã mẫu"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      },
      {
        "key": "recipientName",
        "label": "Recipient Name"
      },
      {
        "key": "subject",
        "label": "Tiêu đề"
      },
      {
        "key": "status",
        "label": "Trạng thái"
      },
      {
        "key": "sentDTimeUTC",
        "label": "Sent DTime UTC"
      },
      {
        "key": "recipientEmail",
        "label": "Email nhận"
      }
    ]
  },
  {
    "title": "Mẫu Email Thông báo Xóa Hóa đơn",
    "provenance": "port 1:1 SendMailIsDelete.cshtml",
    "folder": "Register",
    "fileSlug": "Register-SendMailIsDelete",
    "endpoint": "/api/v1/w13/email-templates/logs",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "templateCode",
        "label": "Mã mẫu"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      },
      {
        "key": "recipientName",
        "label": "Recipient Name"
      },
      {
        "key": "subject",
        "label": "Tiêu đề"
      },
      {
        "key": "status",
        "label": "Trạng thái"
      },
      {
        "key": "sentDTimeUTC",
        "label": "Sent DTime UTC"
      },
      {
        "key": "recipientEmail",
        "label": "Email nhận"
      }
    ]
  },
  {
    "title": "Mẫu Email Xác nhận Đăng ký",
    "provenance": "port 1:1 SendMailRegister.cshtml",
    "folder": "Register",
    "fileSlug": "Register-SendMailRegister",
    "endpoint": "/api/v1/w13/email-templates/logs",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "templateCode",
        "label": "Mã mẫu"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "refNo",
        "label": "Ref No"
      },
      {
        "key": "recipientName",
        "label": "Recipient Name"
      },
      {
        "key": "subject",
        "label": "Tiêu đề"
      },
      {
        "key": "status",
        "label": "Trạng thái"
      },
      {
        "key": "sentDTimeUTC",
        "label": "Sent DTime UTC"
      },
      {
        "key": "recipientEmail",
        "label": "Email nhận"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · ShowPopupGenNetwork",
    "provenance": "port 1:1 ShowPopupGenNetwork.cshtml",
    "folder": "Register",
    "fileSlug": "Register-ShowPopupGenNetwork",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · ViewInvoice1VAT",
    "provenance": "port 1:1 ViewInvoice1VAT.cshtml",
    "folder": "Register",
    "fileSlug": "Register-ViewInvoice1VAT",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · ViewInvoiceMultiPage",
    "provenance": "port 1:1 ViewInvoiceMultiPage.cshtml",
    "folder": "Register",
    "fileSlug": "Register-ViewInvoiceMultiPage",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Đăng ký Tổ chức & Gói Dịch vụ · VnPayReturn",
    "provenance": "port 1:1 VnPayReturn.cshtml",
    "folder": "Register",
    "fileSlug": "Register-VnPayReturn",
    "endpoint": "/api/v1/register/orders",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "orderNo",
        "label": "Số đơn hàng"
      },
      {
        "key": "paymentCode",
        "label": "Payment Code"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "packageId",
        "label": "Mã gói"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "discountCode",
        "label": "Discount Code"
      },
      {
        "key": "packageName",
        "label": "Tên gói bản quyền"
      },
      {
        "key": "paymentStatusDesc",
        "label": "Payment Status Desc"
      }
    ]
  },
  {
    "title": "Báo cáo Bảng kê Hóa đơn Đầu ra (01)",
    "provenance": "port 1:1 RptSv_Rpt_InvoiceSummary_01.cshtml",
    "folder": "Report",
    "fileSlug": "Report-RptSv_Rpt_InvoiceSummary_01",
    "endpoint": "/api/v1/turbo-b/w6/reports/invoice-summary-01",
    "filters": [
      {
        "name": "mst",
        "label": "MST"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "startInvoiceNo",
        "label": "Start Invoice No"
      },
      {
        "key": "endInvoiceNo",
        "label": "End Invoice No"
      },
      {
        "key": "nntFullName",
        "label": "Tên doanh nghiệp (NNT)"
      },
      {
        "key": "totalIssued",
        "label": "Total Issued"
      },
      {
        "key": "invoiceTotal",
        "label": "Invoice Total"
      },
      {
        "key": "totalUsed",
        "label": "Total Used"
      }
    ]
  },
  {
    "title": "Báo cáo Tình hình Sử dụng Hóa đơn (BC26)",
    "provenance": "port 1:1 Rpt_InvoiceInvoice_ResultUsed.cshtml",
    "folder": "Report",
    "fileSlug": "Report-Rpt_InvoiceInvoice_ResultUsed",
    "endpoint": "/api/v1/turbo-b/w6/reports/result-used",
    "filters": [
      {
        "name": "mst",
        "label": "MST"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "tInvoiceCode",
        "label": "Mã mẫu HĐ"
      },
      {
        "key": "formNo",
        "label": "Mẫu số HĐ"
      },
      {
        "key": "invoiceTypeName",
        "label": "Tên loại HĐ"
      },
      {
        "key": "k2_Total",
        "label": "K2 Total"
      },
      {
        "key": "k2_TotalUsed",
        "label": "K2 Total Used"
      },
      {
        "key": "k2_TotalDel",
        "label": "K2 Total Del"
      },
      {
        "key": "invoiceType",
        "label": "Loại hóa đơn"
      }
    ]
  },
  {
    "title": "Báo cáo Tồn kho Tổng hợp",
    "provenance": "port 1:1 BindDataRptInv_InventoryBalance.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-BindDataRptInv_InventoryBalance",
    "endpoint": "/api/v1/reports/rpt-inv-balance",
    "filters": [
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "productCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "listInvCode",
        "label": "List Inv Code"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "valConvert",
        "label": "Val Convert"
      },
      {
        "key": "qtyTotalOK",
        "label": "Tổng tồn OK"
      }
    ]
  },
  {
    "title": "Bảng kê Tồn kho Chi tiết",
    "provenance": "port 1:1 BindDataRpt_Inv_InventoryBalance.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-BindDataRpt_Inv_InventoryBalance",
    "endpoint": "/api/v1/turbo-b/reports/inventory-balance",
    "filters": [
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "mp_ProductCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "mp_ProductCodeRoot",
        "label": "Mp Product Code Root"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_UnitCode",
        "label": "ĐVT"
      },
      {
        "key": "listInvCode",
        "label": "List Inv Code"
      },
      {
        "key": "mp_ProductName",
        "label": "Tên sản phẩm"
      },
      {
        "key": "mp_ProductNameEN",
        "label": "Mp Product Name EN"
      }
    ]
  },
  {
    "title": "Báo cáo Sản xuất & Tem hỏng theo Ngày",
    "provenance": "port 1:1 BindDataRpt_ProductionAndBroken_DAY.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-BindDataRpt_ProductionAndBroken_DAY",
    "endpoint": "/api/v1/turbo-b/reports/production-broken?rptType=DAY",
    "filters": [
      {
        "name": "workShopCode",
        "label": "Xưởng"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "reportDate",
        "label": "Ngày báo cáo"
      }
    ]
  },
  {
    "title": "Báo cáo Sản xuất & Tem hỏng theo Tháng",
    "provenance": "port 1:1 BindDataRpt_ProductionAndBroken_MONTH.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-BindDataRpt_ProductionAndBroken_MONTH",
    "endpoint": "/api/v1/turbo-b/reports/production-broken?rptType=MONTH",
    "filters": [
      {
        "name": "workShopCode",
        "label": "Xưởng"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "toTalQtyProduction",
        "label": "Tổng SL SX"
      },
      {
        "key": "toTalQtyBrokenPrd",
        "label": "Hỏng khi SX"
      },
      {
        "key": "toTalQtyBrokenNK",
        "label": "Hỏng nhập kho"
      },
      {
        "key": "toTalQtyBrokenInv",
        "label": "To Tal Qty Broken Inv"
      },
      {
        "key": "reportDate",
        "label": "Ngày báo cáo"
      }
    ]
  },
  {
    "title": "Báo cáo Sản xuất & Tem hỏng theo Năm",
    "provenance": "port 1:1 BindDataRpt_ProductionAndBroken_YEAR.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-BindDataRpt_ProductionAndBroken_YEAR",
    "endpoint": "/api/v1/turbo-b/w2/reports/production-broken-year",
    "filters": [
      {
        "name": "workshopcode",
        "label": "Xưởng"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "toTalQtyProduction",
        "label": "Tổng SL SX"
      },
      {
        "key": "toTalQtyBrokenPrd",
        "label": "Hỏng khi SX"
      },
      {
        "key": "toTalQtyBrokenNK",
        "label": "Hỏng nhập kho"
      },
      {
        "key": "toTalQtyBrokenInv",
        "label": "To Tal Qty Broken Inv"
      },
      {
        "key": "reportDate",
        "label": "Ngày báo cáo"
      }
    ]
  },
  {
    "title": "Báo cáo Tổng hợp Nhập Thành phẩm",
    "provenance": "port 1:1 RptInvF_InventoryInFGSum.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-RptInvF_InventoryInFGSum",
    "endpoint": "/api/v1/turbo-b/w7/reports/inv-in-fg-sum",
    "filters": [
      {
        "name": "partCode",
        "label": "Mã TP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "partCode",
        "label": "Mã linh kiện / TP"
      },
      {
        "key": "partName",
        "label": "Tên thành phẩm"
      },
      {
        "key": "totalQtyIn",
        "label": "Tổng SL nhập"
      },
      {
        "key": "apprDTimeUTC",
        "label": "Ngày duyệt"
      }
    ]
  },
  {
    "title": "Báo cáo Tổng hợp Xuất Thành phẩm",
    "provenance": "port 1:1 RptInvF_InventoryOutFGSum.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-RptInvF_InventoryOutFGSum",
    "endpoint": "/api/v1/turbo-b/w7/reports/inv-out-fg-sum",
    "filters": [
      {
        "name": "partCode",
        "label": "Mã TP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "dlCode",
        "label": "Mã đại lý"
      },
      {
        "key": "agentCode",
        "label": "Mã NPP/ĐL"
      },
      {
        "key": "partCode",
        "label": "Mã linh kiện / TP"
      },
      {
        "key": "agentName",
        "label": "Tên đại lý"
      },
      {
        "key": "partName",
        "label": "Tên thành phẩm"
      },
      {
        "key": "totalQtyOut",
        "label": "Tổng SL xuất"
      },
      {
        "key": "apprDTimeUTC",
        "label": "Ngày duyệt"
      }
    ]
  },
  {
    "title": "Báo cáo Tồn kho theo Serial",
    "provenance": "port 1:1 RptInv_BalanceSerial.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-RptInv_BalanceSerial",
    "endpoint": "/api/v1/turbo-b/w2/reports/balance-serial",
    "filters": [
      {
        "name": "partcode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "partCode",
        "label": "Mã linh kiện / TP"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "partName",
        "label": "Tên thành phẩm"
      },
      {
        "key": "qtyTotalOK",
        "label": "Tổng tồn OK"
      },
      {
        "key": "qtyBlockOK",
        "label": "SL đang giữ"
      },
      {
        "key": "qtyAvailOK",
        "label": "Tồn khả dụng"
      },
      {
        "key": "qtyTotalNG",
        "label": "Qty Total NG"
      }
    ]
  },
  {
    "title": "Báo cáo Tồn kho Tổng hợp (RptInv)",
    "provenance": "port 1:1 RptInv_InventoryBalance.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-RptInv_InventoryBalance",
    "endpoint": "/api/v1/reports/rpt-inv-balance",
    "filters": [
      {
        "name": "invCodes",
        "label": "Mã kho"
      },
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "productCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "listInvCode",
        "label": "List Inv Code"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "valConvert",
        "label": "Val Convert"
      },
      {
        "key": "qtyTotalOK",
        "label": "Tổng tồn OK"
      }
    ]
  },
  {
    "title": "Báo cáo Nhập - Xuất - Tồn theo Tháng",
    "provenance": "port 1:1 RptInv_InventoryBalanceMonth.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-RptInv_InventoryBalanceMonth",
    "endpoint": "/api/v1/turbo-b/w2/reports/inventory-balance-month",
    "filters": [
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "partCode",
        "label": "Mã linh kiện / TP"
      },
      {
        "key": "partName",
        "label": "Tên thành phẩm"
      },
      {
        "key": "partTypeName",
        "label": "Part Type Name"
      },
      {
        "key": "totalQtyInvBegin",
        "label": "Total Qty Inv Begin"
      },
      {
        "key": "totalQtyIn",
        "label": "Tổng SL nhập"
      },
      {
        "key": "totalQtyOut",
        "label": "Tổng SL xuất"
      },
      {
        "key": "totalQtyInvEnd",
        "label": "Total Qty Inv End"
      }
    ]
  },
  {
    "title": "Báo cáo Nhập xuất Tem Xác thực (Đơn vị)",
    "provenance": "port 1:1 RptInv_VerifiedIDInOut_ByPeriod.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-RptInv_VerifiedIDInOut_ByPeriod",
    "endpoint": "/api/v1/reports/verified-id-inout-by-period",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / KH"
      },
      {
        "key": "areaName",
        "label": "Khu vực"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "qtyInit",
        "label": "SL phát hành"
      },
      {
        "key": "qtyVerified",
        "label": "Qty Verified"
      },
      {
        "key": "qtyRemain",
        "label": "Còn lại"
      }
    ]
  },
  {
    "title": "Báo cáo Tổng hợp Tem lỗi Import",
    "provenance": "port 1:1 Rpt_Import_Error.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-Rpt_Import_Error",
    "endpoint": "/api/v1/turbo-b/w7/reports/import-error",
    "filters": [
      {
        "name": "maDotSx",
        "label": "Mã đợt SX"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "iF_SUIENo",
        "label": "Mã lô Import lỗi"
      },
      {
        "key": "qty",
        "label": "Số lượng"
      },
      {
        "key": "totalIDNo_User",
        "label": "Total IDNo User"
      },
      {
        "key": "importDTimeUTC",
        "label": "Import DTime UTC"
      },
      {
        "key": "remark",
        "label": "Ghi chú"
      }
    ]
  },
  {
    "title": "Báo cáo Vòng đời Tem xác thực",
    "provenance": "port 1:1 Rpt_InvIVID_LifeCircleIDNoByPeriod.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-Rpt_InvIVID_LifeCircleIDNoByPeriod",
    "endpoint": "/api/v1/turbo-b/w2/reports/life-circle-id",
    "filters": [
      {
        "name": "invcode",
        "label": "Mã kho"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "invName",
        "label": "Tên kho hàng"
      },
      {
        "key": "qtyVerifiedID",
        "label": "SL ID xác thực"
      },
      {
        "key": "qtySales",
        "label": "SL bán"
      },
      {
        "key": "qtySearch",
        "label": "Qty Search"
      },
      {
        "key": "qtyWarranty",
        "label": "Qty Warranty"
      },
      {
        "key": "periodMonth",
        "label": "Tháng kỳ BC"
      },
      {
        "key": "deltaVerifiedID",
        "label": "Delta Verified ID"
      }
    ]
  },
  {
    "title": "Báo cáo Tồn kho (Rpt_Inv_InventoryBalance)",
    "provenance": "port 1:1 Rpt_Inv_InventoryBalance.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-Rpt_Inv_InventoryBalance",
    "endpoint": "/api/v1/reports/rpt-inv-balance",
    "filters": [
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "productCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "listInvCode",
        "label": "List Inv Code"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "valConvert",
        "label": "Val Convert"
      },
      {
        "key": "qtyTotalOK",
        "label": "Tổng tồn OK"
      }
    ]
  },
  {
    "title": "Báo cáo Nhập xuất Tem Xác thực theo Kỳ",
    "provenance": "port 1:1 Rpt_Inv_VerifiedIDInOut_ByPeriod.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-Rpt_Inv_VerifiedIDInOut_ByPeriod",
    "endpoint": "/api/v1/turbo-b/w2/reports/verified-id-inout",
    "filters": [
      {
        "name": "factory",
        "label": "Xưởng"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / KH"
      },
      {
        "key": "areaName",
        "label": "Khu vực"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "qtyInit",
        "label": "SL phát hành"
      },
      {
        "key": "qtyVerified",
        "label": "Qty Verified"
      },
      {
        "key": "qtyRemain",
        "label": "Còn lại"
      },
      {
        "key": "createDTime",
        "label": "Ngày tạo"
      }
    ]
  },
  {
    "title": "Báo cáo Tem Nghi ngờ Quét Lấn Vùng",
    "provenance": "port 1:1 Rpt_Inv_VerifiedIDInOut_DoubtByPeriod.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-Rpt_Inv_VerifiedIDInOut_DoubtByPeriod",
    "endpoint": "/api/v1/turbo-b/w2/reports/verified-id-inout-doubt",
    "filters": [
      {
        "name": "factory",
        "label": "Xưởng"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "refNoSys",
        "label": "Ref No Sys"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / KH"
      },
      {
        "key": "areaName",
        "label": "Khu vực"
      },
      {
        "key": "qtySaves",
        "label": "SL lưu"
      },
      {
        "key": "qtyPlan",
        "label": "SL kế hoạch"
      },
      {
        "key": "qtyVerified",
        "label": "Qty Verified"
      },
      {
        "key": "qtyRemain",
        "label": "Còn lại"
      }
    ]
  },
  {
    "title": "Báo cáo Ghép Tem vào Thùng / Hộp",
    "provenance": "port 1:1 Rpt_Map_IDInBox_ByPeriod.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-Rpt_Map_IDInBox_ByPeriod",
    "endpoint": "/api/v1/turbo-b/w2/reports/map-id-in-box",
    "filters": [
      {
        "name": "factory",
        "label": "Xưởng"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "boxNo",
        "label": "Số thùng (Box)"
      },
      {
        "key": "qtyPlan",
        "label": "SL kế hoạch"
      },
      {
        "key": "qtyBlock",
        "label": "SL đóng block"
      },
      {
        "key": "qtyRemain",
        "label": "Còn lại"
      },
      {
        "key": "createDTime",
        "label": "Ngày tạo"
      },
      {
        "key": "factory",
        "label": "Nhà máy / Xưởng"
      }
    ]
  },
  {
    "title": "Báo cáo Sản lượng Sản xuất & Tem hỏng",
    "provenance": "port 1:1 Rpt_ProductionAndBroken.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-Rpt_ProductionAndBroken",
    "endpoint": "/api/v1/turbo-b/w8/reports/production-broken",
    "filters": [
      {
        "name": "workShopCode",
        "label": "Xưởng"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "workShopCode",
        "label": "Phân xưởng"
      },
      {
        "key": "shiftCode",
        "label": "Ca SX"
      },
      {
        "key": "toTalQtyProduction",
        "label": "Tổng SL SX"
      },
      {
        "key": "toTalQtyBrokenPrd",
        "label": "Hỏng khi SX"
      },
      {
        "key": "toTalQtyBrokenNK",
        "label": "Hỏng nhập kho"
      },
      {
        "key": "toTalQtyBrokenInv",
        "label": "To Tal Qty Broken Inv"
      },
      {
        "key": "rptType",
        "label": "Loại BC"
      },
      {
        "key": "reportDate",
        "label": "Ngày báo cáo"
      }
    ]
  },
  {
    "title": "Báo cáo Đối chiếu Tem Kích hoạt & Doanh số",
    "provenance": "port 1:1 Rpt_VerifiedIDAndSales_ByPeriod.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-Rpt_VerifiedIDAndSales_ByPeriod",
    "endpoint": "/api/v1/turbo-b/w2/reports/verified-id-sales",
    "filters": [
      {
        "name": "factory",
        "label": "Xưởng"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "qtyProduced",
        "label": "SL sản xuất"
      },
      {
        "key": "qtySales",
        "label": "SL bán"
      },
      {
        "key": "reportDate",
        "label": "Ngày báo cáo"
      },
      {
        "key": "factory",
        "label": "Nhà máy / Xưởng"
      }
    ]
  },
  {
    "title": "Tồn kho Theo Lô Sản xuất",
    "provenance": "port 1:1 ShowPopupTonKhoLot.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-ShowPopupTonKhoLot",
    "endpoint": "/api/v1/turbo-b/w3/ton-kho-lots",
    "filters": [
      {
        "name": "productCode",
        "label": "Mã SP"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "productLotNo",
        "label": "Số lô hàng"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "productCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "productCodeRoot",
        "label": "Mã SP gốc"
      },
      {
        "key": "productCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "unitCode",
        "label": "ĐVT"
      },
      {
        "key": "productName",
        "label": "Tên hàng hóa"
      }
    ]
  },
  {
    "title": "Popup Tồn kho Tem theo Lô",
    "provenance": "port 1:1 Show_PopupTonKhoLot.cshtml",
    "folder": "Reports",
    "fileSlug": "Reports-Show_PopupTonKhoLot",
    "endpoint": "/api/v1/reports/tonkho-lot",
    "filters": [
      {
        "name": "productcode",
        "label": "Mã SP"
      },
      {
        "name": "lotNo",
        "label": "Số lô"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "invCode",
        "label": "Mã kho"
      },
      {
        "key": "invLocalCode",
        "label": "Inv Local Code"
      },
      {
        "key": "lotNo",
        "label": "Số lô SX"
      },
      {
        "key": "mp_ProductCode",
        "label": "Mã SP"
      },
      {
        "key": "mp_ProductCodeBase",
        "label": "Mã SP cơ sở"
      },
      {
        "key": "mp_ProductCodeUser",
        "label": "Mã SP hiển thị"
      },
      {
        "key": "mp_UnitCode",
        "label": "ĐVT"
      }
    ]
  },
  {
    "title": "Báo cáo Đổi điểm Đại lý · BindDataRptSvND_ExchangePoint",
    "provenance": "port 1:1 BindDataRptSvND_ExchangePoint.cshtml",
    "folder": "RptSvND_ExchangePoint",
    "fileSlug": "RptSvND_ExchangePoint-BindDataRptSvND_ExchangePoint",
    "endpoint": "/api/v1/exchange-points",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "exchangeNo",
        "label": "Mã đổi quà"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "customerName",
        "label": "Tên đại lý / KH"
      },
      {
        "key": "nntFullName",
        "label": "Tên doanh nghiệp (NNT)"
      },
      {
        "key": "valUsedPoint",
        "label": "Val Used Point"
      },
      {
        "key": "contentType",
        "label": "Content Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "createDTimeUTC",
        "label": "Ngày tạo (UTC)"
      }
    ]
  },
  {
    "title": "Báo cáo Tích điểm Tiêu dùng · BindDataStorePoint",
    "provenance": "port 1:1 BindDataStorePoint.cshtml",
    "folder": "RptSvND_StorePoint",
    "fileSlug": "RptSvND_StorePoint-BindDataStorePoint",
    "endpoint": "/api/v1/store-points",
    "filters": [
      {
        "name": "phoneNumber",
        "label": "Số ĐT"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "programNoSys",
        "label": "Mã HT tích điểm"
      },
      {
        "key": "programNo",
        "label": "Mã CT tích điểm"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "warrantyNo",
        "label": "Warranty No"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "nntFullName",
        "label": "Tên doanh nghiệp (NNT)"
      },
      {
        "key": "totalValPoint",
        "label": "Tổng điểm"
      },
      {
        "key": "totalValPointUsed",
        "label": "Total Val Point Used"
      }
    ]
  },
  {
    "title": "Báo cáo Tích điểm Tiêu dùng · ShowpopupStorePoint",
    "provenance": "port 1:1 ShowpopupStorePoint.cshtml",
    "folder": "RptSvND_StorePoint",
    "fileSlug": "RptSvND_StorePoint-ShowpopupStorePoint",
    "endpoint": "/api/v1/store-points",
    "filters": [
      {
        "name": "phoneNumber",
        "label": "Số ĐT"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "programNoSys",
        "label": "Mã HT tích điểm"
      },
      {
        "key": "programNo",
        "label": "Mã CT tích điểm"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "warrantyNo",
        "label": "Warranty No"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "nntFullName",
        "label": "Tên doanh nghiệp (NNT)"
      },
      {
        "key": "totalValPoint",
        "label": "Tổng điểm"
      },
      {
        "key": "totalValPointUsed",
        "label": "Total Val Point Used"
      }
    ]
  },
  {
    "title": "Gán Function vào Menu (Sys_Access)",
    "provenance": "port 1:1 GetFunction.cshtml",
    "folder": "Sys_Access",
    "fileSlug": "Sys_Access-GetFunction",
    "endpoint": "/api/v1/turbo-b/w5/sys-access/functions",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "objectCode",
        "label": "Mã chức năng"
      },
      {
        "key": "serviceCode",
        "label": "Service Code"
      },
      {
        "key": "objectName",
        "label": "Tên chức năng"
      },
      {
        "key": "objectType",
        "label": "Object Type"
      },
      {
        "key": "flagExecModal",
        "label": "Flag Exec Modal"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Chi tiết Quyền truy cập Chức năng",
    "provenance": "port 1:1 ShowDetailData.cshtml",
    "folder": "Sys_Access",
    "fileSlug": "Sys_Access-ShowDetailData",
    "endpoint": "/api/v1/master/sys-access",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "groupCode",
        "label": "Mã nhóm"
      },
      {
        "key": "objectCode",
        "label": "Object Code"
      },
      {
        "key": "so_ObjectName",
        "label": "Tên chức năng"
      },
      {
        "key": "so_ObjectType",
        "label": "Loại"
      },
      {
        "key": "so_ServiceCode",
        "label": "Dịch vụ"
      },
      {
        "key": "so_FlagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh sách Đối tượng Phân quyền Nhóm",
    "provenance": "port 1:1 GetSysObject.cshtml",
    "folder": "Sys_Group",
    "fileSlug": "Sys_Group-GetSysObject",
    "endpoint": "/api/v1/turbo-b/w5/sys-groups/GRP_ADMIN/objects",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "objectCode",
        "label": "Mã chức năng"
      },
      {
        "key": "objectName",
        "label": "Tên chức năng"
      },
      {
        "key": "objectType",
        "label": "Object Type"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Danh sách Người dùng Thuộc Nhóm",
    "provenance": "port 1:1 GetSysUser.cshtml",
    "folder": "Sys_Group",
    "fileSlug": "Sys_Group-GetSysUser",
    "endpoint": "/api/v1/turbo-b/w5/sys-groups/GRP_ADMIN/users",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "userCode",
        "label": "Tài khoản"
      },
      {
        "key": "mst",
        "label": "Mã số thuế"
      },
      {
        "key": "userName",
        "label": "Họ tên"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      },
      {
        "key": "eMail",
        "label": "Email"
      }
    ]
  },
  {
    "title": "Người dùng Hệ thống (Sys_User) · ChangePassword",
    "provenance": "port 1:1 ChangePassword.cshtml",
    "folder": "Sys_User",
    "fileSlug": "Sys_User-ChangePassword",
    "endpoint": "/api/v1/turbo-b/w11/sys-users",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "userCode",
        "label": "Mã người dùng"
      },
      {
        "key": "userName",
        "label": "Họ tên"
      },
      {
        "key": "eMail",
        "label": "Email"
      },
      {
        "key": "phoneNo",
        "label": "Điện thoại"
      },
      {
        "key": "mst",
        "label": "Mã đơn vị"
      },
      {
        "key": "position",
        "label": "Chức vụ"
      },
      {
        "key": "flagSysAdmin",
        "label": "QT HT"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Người dùng Hệ thống (Sys_User) · ShowPopupChangePassword",
    "provenance": "port 1:1 ShowPopupChangePassword.cshtml",
    "folder": "Sys_User",
    "fileSlug": "Sys_User-ShowPopupChangePassword",
    "endpoint": "/api/v1/turbo-b/w11/sys-users",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "userCode",
        "label": "Mã người dùng"
      },
      {
        "key": "userName",
        "label": "Họ tên"
      },
      {
        "key": "eMail",
        "label": "Email"
      },
      {
        "key": "phoneNo",
        "label": "Điện thoại"
      },
      {
        "key": "mst",
        "label": "Mã đơn vị"
      },
      {
        "key": "position",
        "label": "Chức vụ"
      },
      {
        "key": "flagSysAdmin",
        "label": "QT HT"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Người dùng Hệ thống (Sys_User) · ShowPopupChangePasswordCheckOld",
    "provenance": "port 1:1 ShowPopupChangePasswordCheckOld.cshtml",
    "folder": "Sys_User",
    "fileSlug": "Sys_User-ShowPopupChangePasswordCheckOld",
    "endpoint": "/api/v1/turbo-b/w11/sys-users",
    "filters": [
      {
        "name": "keyword",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "userCode",
        "label": "Mã người dùng"
      },
      {
        "key": "userName",
        "label": "Họ tên"
      },
      {
        "key": "eMail",
        "label": "Email"
      },
      {
        "key": "phoneNo",
        "label": "Điện thoại"
      },
      {
        "key": "mst",
        "label": "Mã đơn vị"
      },
      {
        "key": "position",
        "label": "Chức vụ"
      },
      {
        "key": "flagSysAdmin",
        "label": "QT HT"
      },
      {
        "key": "flagActive",
        "label": "Trạng thái"
      }
    ]
  },
  {
    "title": "Mẫu Tem In QR / Chống giả · BindData_Temp_PrintTemp",
    "provenance": "port 1:1 BindData_Temp_PrintTemp.cshtml",
    "folder": "Temp_PrintTemp",
    "fileSlug": "Temp_PrintTemp-BindData_Temp_PrintTemp",
    "endpoint": "/api/v1/print-temps",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "printTempCodeUser",
        "label": "Print Temp Code User"
      },
      {
        "key": "lqRefNo",
        "label": "Lq Ref No"
      },
      {
        "key": "lqRefNoSys",
        "label": "Lq Ref No Sys"
      },
      {
        "key": "printTempBUCode",
        "label": "Print Temp BUCode"
      },
      {
        "key": "printTempDesc",
        "label": "Mô tả mẫu tem"
      },
      {
        "key": "nntName",
        "label": "Tên đơn vị"
      },
      {
        "key": "mptt_PrintTempTypeName",
        "label": "Mptt Print Temp Type Name"
      }
    ]
  },
  {
    "title": "Tạo Mẫu Tem In (Temp_PrintTemp BK)",
    "provenance": "port 1:1 Create_BK.cshtml",
    "folder": "Temp_PrintTemp",
    "fileSlug": "Temp_PrintTemp-Create_BK",
    "endpoint": "/api/v1/w13/print-temps-bk",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "printTempCodeUser",
        "label": "Print Temp Code User"
      },
      {
        "key": "lqRefNo",
        "label": "Lq Ref No"
      },
      {
        "key": "lqRefNoSys",
        "label": "Lq Ref No Sys"
      },
      {
        "key": "printTempBUCode",
        "label": "Print Temp BUCode"
      },
      {
        "key": "printTempDesc",
        "label": "Mô tả mẫu tem"
      },
      {
        "key": "nntName",
        "label": "Tên đơn vị"
      },
      {
        "key": "mptt_PrintTempTypeName",
        "label": "Mptt Print Temp Type Name"
      }
    ]
  },
  {
    "title": "Chi tiết Mẫu Tem In (Temp_PrintTemp BK)",
    "provenance": "port 1:1 Detail_BK.cshtml",
    "folder": "Temp_PrintTemp",
    "fileSlug": "Temp_PrintTemp-Detail_BK",
    "endpoint": "/api/v1/w13/print-temps-bk",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "printTempCodeUser",
        "label": "Print Temp Code User"
      },
      {
        "key": "lqRefNo",
        "label": "Lq Ref No"
      },
      {
        "key": "lqRefNoSys",
        "label": "Lq Ref No Sys"
      },
      {
        "key": "printTempBUCode",
        "label": "Print Temp BUCode"
      },
      {
        "key": "printTempDesc",
        "label": "Mô tả mẫu tem"
      },
      {
        "key": "nntName",
        "label": "Tên đơn vị"
      },
      {
        "key": "mptt_PrintTempTypeName",
        "label": "Mptt Print Temp Type Name"
      }
    ]
  },
  {
    "title": "Quản lý Mẫu Tem In (Temp_PrintTemp BK)",
    "provenance": "port 1:1 Index_BK.cshtml",
    "folder": "Temp_PrintTemp",
    "fileSlug": "Temp_PrintTemp-Index_BK",
    "endpoint": "/api/v1/w13/print-temps-bk",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "printTempCodeUser",
        "label": "Print Temp Code User"
      },
      {
        "key": "lqRefNo",
        "label": "Lq Ref No"
      },
      {
        "key": "lqRefNoSys",
        "label": "Lq Ref No Sys"
      },
      {
        "key": "printTempBUCode",
        "label": "Print Temp BUCode"
      },
      {
        "key": "printTempDesc",
        "label": "Mô tả mẫu tem"
      },
      {
        "key": "nntName",
        "label": "Tên đơn vị"
      },
      {
        "key": "mptt_PrintTempTypeName",
        "label": "Mptt Print Temp Type Name"
      }
    ]
  },
  {
    "title": "Mẫu Tem In QR / Chống giả · Tab_InfoTemp",
    "provenance": "port 1:1 Tab_InfoTemp.cshtml",
    "folder": "Temp_PrintTemp",
    "fileSlug": "Temp_PrintTemp-Tab_InfoTemp",
    "endpoint": "/api/v1/print-temps",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "printTempCodeUser",
        "label": "Print Temp Code User"
      },
      {
        "key": "lqRefNo",
        "label": "Lq Ref No"
      },
      {
        "key": "lqRefNoSys",
        "label": "Lq Ref No Sys"
      },
      {
        "key": "printTempBUCode",
        "label": "Print Temp BUCode"
      },
      {
        "key": "printTempDesc",
        "label": "Mô tả mẫu tem"
      },
      {
        "key": "nntName",
        "label": "Tên đơn vị"
      },
      {
        "key": "mptt_PrintTempTypeName",
        "label": "Mptt Print Temp Type Name"
      }
    ]
  },
  {
    "title": "Mẫu Tem In QR / Chống giả · Tab_SelectTemp",
    "provenance": "port 1:1 Tab_SelectTemp.cshtml",
    "folder": "Temp_PrintTemp",
    "fileSlug": "Temp_PrintTemp-Tab_SelectTemp",
    "endpoint": "/api/v1/print-temps",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "printTempCodeUser",
        "label": "Print Temp Code User"
      },
      {
        "key": "lqRefNo",
        "label": "Lq Ref No"
      },
      {
        "key": "lqRefNoSys",
        "label": "Lq Ref No Sys"
      },
      {
        "key": "printTempBUCode",
        "label": "Print Temp BUCode"
      },
      {
        "key": "printTempDesc",
        "label": "Mô tả mẫu tem"
      },
      {
        "key": "nntName",
        "label": "Tên đơn vị"
      },
      {
        "key": "mptt_PrintTempTypeName",
        "label": "Mptt Print Temp Type Name"
      }
    ]
  },
  {
    "title": "Cập nhật Mẫu Tem In (Temp_PrintTemp BK)",
    "provenance": "port 1:1 Update_BK.cshtml",
    "folder": "Temp_PrintTemp",
    "fileSlug": "Temp_PrintTemp-Update_BK",
    "endpoint": "/api/v1/w13/print-temps-bk",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "printTempCodeUser",
        "label": "Print Temp Code User"
      },
      {
        "key": "lqRefNo",
        "label": "Lq Ref No"
      },
      {
        "key": "lqRefNoSys",
        "label": "Lq Ref No Sys"
      },
      {
        "key": "printTempBUCode",
        "label": "Print Temp BUCode"
      },
      {
        "key": "printTempDesc",
        "label": "Mô tả mẫu tem"
      },
      {
        "key": "nntName",
        "label": "Tên đơn vị"
      },
      {
        "key": "mptt_PrintTempTypeName",
        "label": "Mptt Print Temp Type Name"
      }
    ]
  },
  {
    "title": "Bảo vệ Thương hiệu & Đợt Sinh tem · BindDataTem",
    "provenance": "port 1:1 BindDataTem.cshtml",
    "folder": "TrademarkProtection",
    "fileSlug": "TrademarkProtection-BindDataTem",
    "endpoint": "/api/v1/trademark-protection/gen-times",
    "filters": [
      {
        "name": "q",
        "label": "Từ khóa"
      }
    ],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "genTimesNo",
        "label": "Đợt sinh tem"
      },
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "productCode",
        "label": "Mã SP"
      },
      {
        "key": "printOrdNo",
        "label": "Print Ord No"
      },
      {
        "key": "productionLotNo",
        "label": "Production Lot No"
      },
      {
        "key": "shiftInCode",
        "label": "Shift In Code"
      },
      {
        "key": "orderSRNoSys",
        "label": "Số ĐH hệ thống"
      },
      {
        "key": "nntName",
        "label": "Tên đơn vị"
      }
    ]
  },
  {
    "title": "Tra cứu Loại Tem Bảo vệ Thương hiệu",
    "provenance": "port 1:1 FindtempType.cshtml",
    "folder": "TrademarkProtection",
    "fileSlug": "TrademarkProtection-FindtempType",
    "endpoint": "/api/v1/trademark-protection/find-temp-type",
    "filters": [],
    "createEndpoint": null,
    "createFields": [],
    "columns": [
      {
        "key": "printTempCode",
        "label": "Mã mẫu tem"
      },
      {
        "key": "printTempCodeUser",
        "label": "Print Temp Code User"
      },
      {
        "key": "lqRefNo",
        "label": "Lq Ref No"
      },
      {
        "key": "lqRefNoSys",
        "label": "Lq Ref No Sys"
      },
      {
        "key": "printTempBUCode",
        "label": "Print Temp BUCode"
      },
      {
        "key": "printTempDesc",
        "label": "Mô tả mẫu tem"
      },
      {
        "key": "nntName",
        "label": "Tên đơn vị"
      },
      {
        "key": "mptt_PrintTempTypeName",
        "label": "Mptt Print Temp Type Name"
      }
    ]
  }
];
export const SCREENS_CATALOG_213 = SCREENS_CATALOG_209;
