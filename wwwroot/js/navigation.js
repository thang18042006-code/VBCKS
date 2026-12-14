(() => {
    const navigation = document.getElementById('navigation');
    const trigger = document.querySelector('.nav-trigger');
    const toggle = document.querySelector('.rail-toggle');
    const active = Array.from(navigation.querySelectorAll('a')).find((a) => a.pathname === location.pathname);
    if (active) active.setAttribute('aria-current', 'page');
    navigation.addEventListener('show.bs.offcanvas', () => trigger.setAttribute('aria-expanded', 'true'));
    navigation.addEventListener('hide.bs.offcanvas', () => trigger.setAttribute('aria-expanded', 'false'));
    toggle?.addEventListener('click', () => {
        const collapsed = document.body.classList.toggle('rail-hidden');
        toggle.setAttribute('aria-expanded', String(!collapsed));
    });

    // Add labels only to simple lists with one header per column.
    document.querySelectorAll('.workspace .table-responsive table').forEach((table) => {
        if (table.tHead?.rows.length !== 1 || !table.tBodies.length) return;
        const headers = Array.from(table.tHead.rows[0].cells, (cell) => cell.innerText.trim().split('\n')[0]);
        const rows = Array.from(table.tBodies[0].rows);
        if (
            rows.some(
                (row) => row.cells.length !== headers.length && row.cells[0]?.colSpan !== headers.length,
            )
        )
            return;
        table.classList.add('stack-list');
        rows.forEach((row) =>
            Array.from(row.cells).forEach((cell, index) => {
                if (cell.colSpan === 1) cell.dataset.heading = headers[index];
            }),
        );
    });
})();
