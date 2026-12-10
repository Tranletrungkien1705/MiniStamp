import React, { useEffect, useState } from 'react'

const TIP = 'Nhấp đúp để xem chi tiết'

// Bảng đã có onClick mở chi tiết (class "clickable") giữ nguyên; các hàng còn lại mở hộp chi tiết chung.
// shortcut: chi tiết lấy từ chữ hiển thị trong ô bảng (chỉ xem), nâng cấp thành form sửa riêng khi có API sửa cho bảng đó.
export default function RowDetailHost() {
  const [detail, setDetail] = useState(null)

  useEffect(() => {
    const rowOf = (e) => {
      const tr = e.target.closest?.('tbody tr')
      return tr && !tr.closest('.row-detail-modal') ? tr : null
    }
    const onOver = (e) => {
      const tr = rowOf(e)
      if (tr && !tr.title && !tr.querySelector('td[colspan]')) tr.title = TIP
    }
    const onDbl = (e) => {
      const tr = rowOf(e)
      if (!tr || tr.classList.contains('clickable') || tr.querySelector('td[colspan]')) return
      if (e.target.closest('button,input,select,textarea,a')) return
      const table = tr.closest('table')
      const heads = [...(table?.querySelectorAll('thead th') || [])].map(th => th.textContent.trim())
      const fields = [...tr.children].map((td, i) => ({ k: heads[i] || `Cột ${i + 1}`, v: td.textContent.trim() }))
        .filter(f => f.v)
      if (fields.length) setDetail(fields)
    }
    document.addEventListener('mouseover', onOver)
    document.addEventListener('dblclick', onDbl)
    return () => { document.removeEventListener('mouseover', onOver); document.removeEventListener('dblclick', onDbl) }
  }, [])

  if (!detail) return null
  return (
    <div className="modal-bg top" onMouseDown={() => setDetail(null)}>
      <div className="modal row-detail-modal" role="dialog" aria-label="Chi tiết" onMouseDown={e => e.stopPropagation()}>
        <div className="modal-head">
          <h2>Chi tiết bản ghi</h2>
          <button type="button" className="btn" onClick={() => setDetail(null)}>Đóng</button>
        </div>
        <div className="modal-body">
          <table><tbody>
            {detail.map((f, i) => <tr key={i}><th style={{ width: '38%', textAlign: 'left' }}>{f.k}</th><td>{f.v}</td></tr>)}
          </tbody></table>
        </div>
      </div>
    </div>
  )
}
