(() => {
    const zone = document.querySelector('.upload-target');
    const input = zone.querySelector('input');
    const label = zone.querySelector('strong');
    const error = document.getElementById('file-error');
    const prompt = label.textContent;
    const choose = zone.querySelector('.choose-file');

    function update(files) {
        const file = files[0];
        let message = '';
        if (files.length !== 1) message = 'Vui lòng chọn một tệp PDF.';
        else if (!/\.pdf$/i.test(file.name)) message = 'Chỉ chấp nhận tệp PDF.';
        else if (!file.size || file.size > 10 * 1024 * 1024)
            message = 'Tệp phải có nội dung và không vượt quá 10 MB.';
        if (message) input.value = '';
        else if (files !== input.files) input.files = files;
        error.textContent = message;
        input.setAttribute('aria-invalid', String(!!message));
        label.textContent = message ? prompt : file.name;
        choose.textContent = message ? 'Chọn tệp PDF' : 'Đổi tệp';
    }

    input.addEventListener('change', () => update(input.files));
    input.addEventListener('invalid', (e) => {
        e.preventDefault();
        update(input.files);
        input.focus();
    });
    zone.addEventListener('dragover', (e) => {
        e.preventDefault();
        zone.classList.add('over');
    });
    zone.addEventListener('dragleave', () => zone.classList.remove('over'));
    zone.addEventListener('drop', (e) => {
        e.preventDefault();
        zone.classList.remove('over');
        update(e.dataTransfer.files);
    });
    const copy = document.querySelector('[data-copy]');
    copy?.addEventListener('click', async () => {
        try {
            await navigator.clipboard.writeText(copy.dataset.copy);
            copy.textContent = 'Đã sao chép';
        } catch {
            copy.textContent = 'Không sao chép được. Hãy chọn mã và sao chép thủ công.';
        }
    });
    document.getElementById('ketQuaTraCuuSection')?.scrollIntoView({ block: 'start' });
})();
