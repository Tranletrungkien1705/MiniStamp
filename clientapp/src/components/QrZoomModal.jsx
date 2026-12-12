import React, { useEffect, useRef, useState } from 'react'
import { api } from '../api'

/**
 * Hộp thoại phóng to mã QR độ tương phản cao (360×360px + vùng đệm trắng quiet-zone)
 * giúp camera điện thoại quét trực tiếp trên màn hình cực nhanh.
 */
export default function QrZoomModal({ item, onClose }) {
  const [copied, setCopied] = useState(false)
  const [downloading, setDownloading] = useState(false)
  const downOnBackdrop = useRef(false)

  useEffect(() => {
    if (!item) return undefined
    const onKey = (e) => {
      if (e.key === 'Escape') {
        e.preventDefault()
        e.stopPropagation()
        onClose?.()
      }
    }
    window.addEventListener('keydown', onKey, true)
    return () => window.removeEventListener('keydown', onKey, true)
  }, [item, onClose])

  if (!item) return null

  const rawCode = String(item.qrCode || item.label || '').trim()
  const isAbsoluteUrl = /^https?:\/\//i.test(rawCode)
  const verifyUrl = item.verifyUrl || (isAbsoluteUrl
    ? rawCode
    : `${window.location.origin}/#/public-verify?code=${encodeURIComponent(rawCode)}`)
  const scanTestHref = `/#/public-verify?code=${encodeURIComponent(item.codeForVerify || rawCode)}`
  const qrSvgUrl = api.stampQrSvgUrl(rawCode, 10)
  const safeFileBase = String(item.label || rawCode).replace(/[^a-zA-Z0-9_-]+/g, '_').slice(0, 48) || 'qr'

  const copyLink = async () => {
    try {
      if (navigator.clipboard?.writeText) {
        await navigator.clipboard.writeText(verifyUrl)
      } else {
        const ta = document.createElement('textarea')
        ta.value = verifyUrl
        ta.style.position = 'fixed'
        ta.style.opacity = '0'
        document.body.appendChild(ta)
        ta.select()
        document.execCommand('copy')
        ta.remove()
      }
      setCopied(true)
      window.setTimeout(() => setCopied(false), 2200)
    } catch { /* ignore */ }
  }

  const downloadSvg = async () => {
    setDownloading(true)
    try {
      const res = await fetch(qrSvgUrl, { credentials: 'same-origin' })
      if (!res.ok) throw new Error(`HTTP ${res.status}`)
      const blob = await res.blob()
      const url = URL.createObjectURL(blob)
      const a = document.createElement('a')
      a.href = url
      a.download = `QR_${safeFileBase}.svg`
      document.body.appendChild(a)
      a.click()
      a.remove()
      window.setTimeout(() => URL.revokeObjectURL(url), 1000)
    } catch { /* ignore */ }
    finally { setDownloading(false) }
  }

  const statusTone = item.statusTone || (item.status === 1 || item.status === 'ACTIVATED' ? 'success' : item.status === 2 || item.status === 'NG' ? 'danger' : 'primary')

  return (
    <div
      className="qr-lightbox-bg no-print"
      role="dialog"
      aria-modal="true"
      aria-label={`Phóng to mã QR ${item.label || rawCode}`}
      onMouseDown={e => { downOnBackdrop.current = e.target === e.currentTarget }}
      onClick={e => {
        if (downOnBackdrop.current && e.target === e.currentTarget) onClose?.()
        downOnBackdrop.current = false
      }}
    >
      <div className="qr-lightbox-card" onMouseDown={e => e.stopPropagation()} onClick={e => e.stopPropagation()}>
        <div className="qr-lightbox-head">
          <div>
            <h2>Phóng to mã QR xác thực</h2>
            <div className="muted">Đưa camera điện thoại cách màn hình 15–25cm để quét trực tiếp</div>
          </div>
          <button type="button" className="btn gray sm" onClick={onClose}>Đóng (ESC)</button>
        </div>

        <div className="qr-lightbox-body">
          <div className="qr-quiet-zone">
            <img
              src={qrSvgUrl}
              alt={`Mã QR ${item.label || rawCode}`}
              width={360}
              height={360}
            />
          </div>

          <div className="qr-meta-pills">
            <span className="qr-meta-pill">
              <span>{item.codeKind || 'Mã QR'}:</span>
              <strong className="mono">{item.label || rawCode}</strong>
            </span>
            {item.pin && (
              <span className="qr-meta-pill">
                <span>PIN:</span>
                <strong className="mono">{item.pin}</strong>
              </span>
            )}
            {item.product && (
              <span className="qr-meta-pill">
                <span>Sản phẩm:</span>
                <strong>{item.product}</strong>
              </span>
            )}
            {item.batchCode && (
              <span className="qr-meta-pill">
                <span>Lô SX:</span>
                <strong className="mono">{item.batchCode}</strong>
              </span>
            )}
            {item.expiryDate && (
              <span className="qr-meta-pill">
                <span>HSD:</span>
                <strong className="mono">{item.expiryDate}</strong>
              </span>
            )}
            {item.statusText && (
              <span className={`badge ${statusTone}`}>{item.statusText}</span>
            )}
          </div>

          <div className="qr-verify-url-box">
            <div style={{ fontSize: 11, fontWeight: 700, textTransform: 'uppercase', letterSpacing: '0.04em', marginBottom: 3 }}>
              Link xác thực chính hãng
            </div>
            <div className="mono">{verifyUrl}</div>
          </div>
        </div>

        <div className="qr-lightbox-actions">
          <button type="button" className="btn sm" onClick={copyLink}>
            {copied ? '✓ Đã sao chép link!' : 'Sao chép link xác thực'}
          </button>
          <button type="button" className="btn ghost sm" disabled={downloading} onClick={downloadSvg}>
            {downloading ? 'Đang tải...' : 'Tải QR (.svg)'}
          </button>
          <a className="btn ghost sm" href={scanTestHref} target="_blank" rel="noreferrer">
            Mở trang quét thử
          </a>
          <button type="button" className="btn gray sm" onClick={onClose}>
            Đóng (ESC)
          </button>
        </div>
      </div>
    </div>
  )
}
