(function () {
  function extractRows(data) {
    if (!data) return [];
    if (Array.isArray(data)) {
      return data.map(r => (r && r.item && typeof r.item === 'object' && !Array.isArray(r.item))
        ? { ...r.item, hLevel: r.hLevel, hlevelTitle: r.hlevelTitle }
        : r);
    }
    if (typeof data === 'object') {
      const candidate = data.items || data.Items || data.data || data.Data || data.rows || data.Rows
        || data.results || data.accesses || data.menus || data.groups || data.files || data.packages
        || data.presets || data.details || data.nntTypes;
      if (Array.isArray(candidate)) return extractRows(candidate);
      return [data];
    }
    return [];
  }

  function showFlash(ok, text) {
    const el = document.getElementById('ms-flash');
    if (!el) return;
    el.className = 'ms-flash ' + (ok ? 'ok' : 'err');
    el.textContent = text;
  }

  async function downloadBinary(url, payload, fallbackName) {
    const res = await fetch(url, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });
    if (!res.ok) throw new Error('Lỗi xuất tệp HTTP ' + res.status);
    const blob = await res.blob();
    const a = document.createElement('a');
    a.href = URL.createObjectURL(blob);
    a.download = fallbackName;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(() => URL.revokeObjectURL(a.href), 1500);
  }

  window.initMiniStampScreen = function (cfg) {
    let allRows = [];
    let page = 1;
    const pageSize = 15;

    const thead = document.getElementById('ms-thead');
    const tbody = document.getElementById('ms-tbody');
    const countEl = document.getElementById('ms-count');
    const pagerEl = document.getElementById('ms-pager');
    const filtersEl = document.getElementById('ms-filters');
    const modalBg = document.getElementById('ms-modal-bg');
    const modalForm = document.getElementById('ms-modal-form');

    function getCols() {
      if (cfg.columns && cfg.columns.length > 0) return cfg.columns;
      if (allRows.length > 0) {
        return Object.keys(allRows[0])
          .filter(k => allRows[0][k] === null || typeof allRows[0][k] !== 'object')
          .filter(k => !['orgId', 'orgID', 'networkID', 'id'].includes(k))
          .slice(0, 8)
          .map(k => ({ key: k, label: k }));
      }
      return [{ key: 'info', label: 'Thông tin' }];
    }

    function getVal(row, key) {
      if (!row || !key) return '';
      if (row[key] !== undefined) return row[key];
      const low = key.toLowerCase();
      for (const k of Object.keys(row)) {
        if (k.toLowerCase() === low) return row[k];
      }
      return '';
    }

    function renderTable() {
      const cols = getCols();
      thead.innerHTML = '<tr>' + cols.map(c => '<th>' + c.label + '</th>').join('') + '<th>Chi tiết</th></tr>';
      const total = allRows.length;
      const pages = Math.max(1, Math.ceil(total / pageSize));
      if (page > pages) page = pages;
      const slice = allRows.slice((page - 1) * pageSize, page * pageSize);
      if (slice.length === 0) {
        tbody.innerHTML = '<tr><td colspan="' + (cols.length + 1) + '" class="ms-muted" style="text-align:center;padding:18px;">Không có dữ liệu khớp điều kiện lọc.</td></tr>';
      } else {
        tbody.innerHTML = slice.map((r, i) => {
          const cells = cols.map(c => {
            const v = getVal(r, c.key);
            return '<td>' + (v === null || v === undefined || v === '' ? '—' : String(v).replace(/</g, '&lt;')) + '</td>';
          }).join('');
          return '<tr>' + cells + '<td><button type="button" class="ms-btn ghost xs" data-idx="' + ((page - 1) * pageSize + i) + '">Xem</button></td></tr>';
        }).join('');
      }
      if (countEl) countEl.textContent = 'Tổng ' + total + ' bản ghi · Endpoint: ' + cfg.endpoint;
      if (pagerEl) {
        pagerEl.innerHTML = '<span>Trang <b>' + page + '/' + pages + '</b></span>'
          + '<div class="ms-actions"><button type="button" class="ms-btn ghost xs" id="ms-prev" ' + (page <= 1 ? 'disabled' : '') + '>← Trước</button>'
          + '<button type="button" class="ms-btn ghost xs" id="ms-next" ' + (page >= pages ? 'disabled' : '') + '>Sau →</button></div>';
        const prev = document.getElementById('ms-prev');
        const next = document.getElementById('ms-next');
        if (prev) prev.onclick = () => { if (page > 1) { page--; renderTable(); } };
        if (next) next.onclick = () => { if (page < pages) { page++; renderTable(); } };
      }
      tbody.querySelectorAll('button[data-idx]').forEach(btn => {
        btn.onclick = () => {
          const r = allRows[Number(btn.getAttribute('data-idx'))];
          if (!r) return;
          document.getElementById('ms-detail-pre').textContent = JSON.stringify(r, null, 2);
          document.getElementById('ms-detail-bg').classList.add('open');
        };
      });
    }

    async function load() {
      try {
        const sp = new URLSearchParams();
        if (filtersEl) {
          filtersEl.querySelectorAll('input,select').forEach(inp => {
            if (inp.value && inp.value.trim() !== '') sp.set(inp.name, inp.value.trim());
          });
        }
        const sep = cfg.endpoint.includes('?') ? '&' : '?';
        const url = sp.toString() ? cfg.endpoint + sep + sp.toString() : cfg.endpoint;
        const res = await fetch(url, { credentials: 'same-origin' });
        const text = await res.text();
        let data = null;
        try { data = text ? JSON.parse(text) : null; } catch { data = [{ raw: text }]; }
        if (!res.ok) throw new Error((data && (data.error || data.title)) || ('HTTP ' + res.status));
        allRows = extractRows(data);
        page = 1;
        renderTable();
      } catch (err) {
        showFlash(false, 'Lỗi tải dữ liệu: ' + err.message);
      }
    }

    if (filtersEl && cfg.filters) {
      filtersEl.innerHTML = cfg.filters.map(f =>
        '<div class="ms-f"><label>' + f.label + '</label><input name="' + f.name + '" placeholder="' + (f.placeholder || '') + '" /></div>'
      ).join('') + '<button type="button" class="ms-btn" id="ms-btn-search">Tìm kiếm</button>'
        + '<button type="button" class="ms-btn ghost" id="ms-btn-reset">Làm mới</button>';
      document.getElementById('ms-btn-search').onclick = load;
      document.getElementById('ms-btn-reset').onclick = () => {
        filtersEl.querySelectorAll('input').forEach(i => i.value = '');
        load();
      };
    }

    document.getElementById('ms-btn-reload').onclick = load;

    document.getElementById('ms-btn-xlsx').onclick = async () => {
      const cols = getCols();
      if (allRows.length === 0) return showFlash(false, 'Không có dữ liệu để xuất Excel.');
      try {
        await downloadBinary('/api/v1/export/table.xlsx', {
          title: cfg.title,
          subtitle: cfg.provenance + ' · ' + allRows.length + ' bản ghi',
          fileName: cfg.fileSlug + '.xlsx',
          headers: cols.map(c => c.label),
          rows: allRows.map(r => cols.map(c => {
            const v = getVal(r, c.key);
            return v === null || v === undefined ? '' : String(v);
          }))
        }, cfg.fileSlug + '.xlsx');
        showFlash(true, 'Đã xuất tệp Excel (.xlsx) thành công.');
      } catch (e) { showFlash(false, e.message); }
    };

    document.getElementById('ms-btn-pdf').onclick = async () => {
      const cols = getCols();
      if (allRows.length === 0) return showFlash(false, 'Không có dữ liệu để xuất PDF.');
      try {
        await downloadBinary('/api/v1/export/table.pdf', {
          title: cfg.title,
          subtitle: cfg.provenance + ' · ' + allRows.length + ' bản ghi',
          fileName: cfg.fileSlug + '.pdf',
          headers: cols.map(c => c.label),
          rows: allRows.slice(0, 200).map(r => cols.map(c => {
            const v = getVal(r, c.key);
            return v === null || v === undefined ? '' : String(v);
          }))
        }, cfg.fileSlug + '.pdf');
        showFlash(true, 'Đã xuất tệp PDF thành công.');
      } catch (e) { showFlash(false, e.message); }
    };

    const btnCreate = document.getElementById('ms-btn-create');
    if (cfg.createEndpoint && cfg.createFields && cfg.createFields.length > 0 && btnCreate) {
      btnCreate.style.display = 'inline-flex';
      btnCreate.onclick = () => {
        modalForm.innerHTML = '<div class="ms-form-grid">' + cfg.createFields.map(f =>
          '<div class="ms-f"><label>' + f.label + '</label><input name="' + f.name + '" value="' + (f.defaultVal || '') + '" /></div>'
        ).join('') + '</div>';
        modalBg.classList.add('open');
      };
      document.getElementById('ms-modal-submit').onclick = async () => {
        const body = {};
        modalForm.querySelectorAll('input').forEach(i => {
          if (i.value !== '') body[i.name] = i.value;
        });
        try {
          const res = await fetch(cfg.createEndpoint, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(body)
          });
          const txt = await res.text();
          let data = null; try { data = txt ? JSON.parse(txt) : null; } catch { }
          if (!res.ok) throw new Error((data && data.error) || ('HTTP ' + res.status));
          modalBg.classList.remove('open');
          showFlash(true, 'Đã lưu dữ liệu thành công!');
          load();
        } catch (e) { showFlash(false, 'Lỗi lưu dữ liệu: ' + e.message); }
      };
    }

    document.getElementById('ms-modal-close').onclick = () => modalBg.classList.remove('open');
    document.getElementById('ms-detail-close').onclick = () => document.getElementById('ms-detail-bg').classList.remove('open');

    load();
  };
})();
