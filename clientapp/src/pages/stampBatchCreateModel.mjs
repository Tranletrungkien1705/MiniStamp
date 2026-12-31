// Pure helpers for the existing batch-create form; no request or credential storage here.
export const BATCH_PENDING_KEY = 'ministamp.batch-create.pending.v1'
const MARKER = 'pending'
export const REVIEW_TTL = 60000
const positiveInt = (v, max) => typeof v === 'number' && Number.isInteger(v) && v > 0 && v <= max
const parseIntExact = (v, max) => /^[1-9][0-9]*$/.test(String(v)) && positiveInt(Number(v), max) ? Number(v) : null
const exactDay = v => {
  if (typeof v !== 'string' || !/^\d{4}-\d{2}-\d{2}$/.test(v) || v.startsWith('0000')) return false
  const d = new Date(v + 'T00:00:00Z')
  return Number.isFinite(d.valueOf()) && d.toISOString().slice(0, 10) === v
}
export function batchDraft(form, picked) {
  const productId = parseIntExact(form.productId, 2147483647)
  const quantity = parseIntExact(form.quantity, 5000)
  if (!productId || !picked || picked.id !== productId || typeof picked.name !== 'string' || !picked.name.trim() || form.productName !== picked.name)
    return { error: 'Hãy chọn đúng sản phẩm trong danh sách, không nhập ID thay cho việc chọn.' }
  if (!quantity) return { error: 'Số lượng phải là số nguyên từ 1 đến 5.000 tem.' }
  if (!exactDay(form.mfgDate)) return { error: 'Hãy chọn ngày sản xuất hợp lệ.' }
  if (typeof form.lotNo !== 'string') return { error: 'Số lô chưa hợp lệ.' }
  return { productName: picked.name, productCode: picked.code, payload: { productId, lotNo: form.lotNo.trim(), mfgDate: form.mfgDate, quantity } }
}
export function sameBatchDraft(a, b) {
  return !!a?.payload && !!b?.payload && a.productName === b.productName && a.productCode === b.productCode &&
    Object.keys(a.payload).every(k => a.payload[k] === b.payload[k])
}
export const batchOwner = location => JSON.stringify([location.pathname, location.search, location.hash])
export const reviewCurrent = (review, draft, owner, wall = Date.now(), mono = performance.now()) =>
  !!review && review.owner === owner && sameBatchDraft(review.draft, draft) &&
  wall >= review.wall && mono >= review.mono && wall - review.wall < REVIEW_TTL && mono - review.mono < REVIEW_TTL
export function batchAckId(value) {
  return value && typeof value === 'object' && !Array.isArray(value) &&
    Object.keys(value).join(',') === 'id' && positiveInt(value.id, 2147483647) ? value.id : null
}
// Non-secret tab marker. Storage unavailable is also a hold; no time-based clearing or replay.
export function hasBatchHold(storage) {
  try { return storage.getItem(BATCH_PENDING_KEY) !== null } catch { return true }
}
export function claimBatchAttempt(storage) {
  try {
    if (hasBatchHold(storage)) return false
    storage.setItem(BATCH_PENDING_KEY, MARKER)
    return storage.getItem(BATCH_PENDING_KEY) === MARKER
  } catch { return false }
}
export function clearAcknowledgedBatch(storage) {
  try {
    if (storage.getItem(BATCH_PENDING_KEY) !== MARKER) return false
    storage.removeItem(BATCH_PENDING_KEY)
    return storage.getItem(BATCH_PENDING_KEY) === null
  } catch { return false }
}
// This only offers same-input metadata for manual review, never an operation receipt.
export function batchMetadataCandidates(value, payload) {
  if (!Array.isArray(value) || !payload || value.length > 50000) return null
  const ids = new Set(), matches = []
  const dateTime = s => typeof s === 'string' && /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(?:\.\d{1,7})?(?:Z|[+-]\d{2}:\d{2})?$/.test(s) && exactDay(s.slice(0, 10)) && Number.isFinite(Date.parse(s))
  for (const row of value) {
    if (!row || typeof row !== 'object' || !positiveInt(row.id, 2147483647) || ids.has(row.id) ||
        !positiveInt(row.productId, 2147483647) || typeof row.code !== 'string' ||
        typeof row.lotNo !== 'string' || !dateTime(row.mfgDate) || !positiveInt(row.quantity, 5000) ||
        !dateTime(row.createdAt)) return null
    ids.add(row.id)
    if (row.productId === payload.productId && row.lotNo === payload.lotNo &&
        row.mfgDate.slice(0, 10) === payload.mfgDate && row.quantity === payload.quantity)
      matches.push({ id: row.id, code: row.code, createdAt: row.createdAt })
  }
  return { total: matches.length, rows: matches.slice(0, 20) }
}
