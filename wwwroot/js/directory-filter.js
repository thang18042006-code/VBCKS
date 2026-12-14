(() => {
    const normal = text => text.toLowerCase().normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '').replace(/đ/g, 'd').trim();
    for (const select of document.querySelectorAll('select[name="maDonVi" i], #maNguoiNhan')) {
        if (select.options.length < 50 || (select.disabled && !select.closest('[hidden]'))) continue;
        const student = select.name === 'maNguoiNhan';
        const search = document.createElement('input');
        search.type = 'search';
        search.className = 'form-control mb-2';
        search.autocomplete = 'off';
        search.placeholder = student ? 'Lọc theo họ tên, MSSV hoặc mã trường' : 'Lọc theo tên hoặc mã đơn vị';
        search.setAttribute('aria-label', search.placeholder);
        const hint = document.createElement('small');
        hint.className = 'form-text d-block';
        hint.setAttribute('role', 'status');
        select.before(search);
        select.after(hint);
        const options = Array.from(select.options).filter(o => o.value)
            .map(o => ({ option: o, text: normal(o.text + ' ' + (o.dataset.macode || '')) }));
        function filter() {
            const terms = normal(search.value).split(/\s+/);
            let matches = 0;
            for (const { option, text } of options) {
                const found = terms.every(term => text.includes(term));
                if (found) matches++;
                // Giữ lựa chọn hiện có cho đến khi người dùng chủ động chọn mục khác.
                const hidden = !found && !option.selected;
                if (hidden !== option.hidden) option.hidden = hidden;
            }
            hint.textContent = search.value.trim() ? matches + ' kết quả. Chọn trong danh sách bên trên.' : '';
        }
        search.addEventListener('input', filter);
        search.addEventListener('keydown', event => {
            if (event.key === 'Enter') {
                event.preventDefault();
                select.focus();
            }
        });
        select.addEventListener('change', () => {
            search.value = '';
            filter();
        });
    }
})();
