(() => {
    const get = (id) => document.getElementById(id);
    const normalize = (str) =>
        str
            .toLowerCase()
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd')
            .trim();
    const rows = Array.from(document.querySelectorAll('.records tbody tr'), (row) => ({
        row,
        text: normalize(row.dataset.query),
        unit: row.querySelector('.unit')?.textContent,
    }));
    let page = 0;

    function render() {
        const query = normalize(get('query').value);
        const unit = get('unit')?.value;
        const size = Number(get('size').value);
        const start = page * size;
        let count = 0;
        for (const { row, text, unit: issuer } of rows) {
            const match =
                text.includes(query) &&
                (!unit || unit === issuer) &&
                ['year', 'status'].every((key) => !get(key).value || get(key).value === row.dataset[key]);
            row.hidden = !match || count < start || count >= start + size;
            if (match) count++;
        }
        get('empty').hidden = count > 0;
        get('range').textContent = count
            ? start + 1 + '–' + Math.min(start + size, count) + ' / ' + count
            : '0 kết quả';
        get('prev').disabled = page === 0;
        get('next').disabled = start + size >= count;
    }

    document.querySelector('.records').addEventListener('input', () => {
        page = 0;
        render();
    });
    get('reset').onclick = () => {
        document.querySelectorAll('.filters input, .filters select').forEach((el) => (el.value = ''));
        page = 0;
        render();
    };
    get('prev').onclick = () => {
        page--;
        render();
    };
    get('next').onclick = () => {
        page++;
        render();
    };
    render();
})();
