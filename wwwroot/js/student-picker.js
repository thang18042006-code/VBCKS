(() => {
    const el = id => document.getElementById(id);
    const role = el('role'), picker = el('maNguoiNhan'), field = el('studentField');
    let originalName = el('hoTen').value, originalEmail = el('email').value;
    let inOwnerMode = false;
    function update() {
        const owner = role.value === 'ChuVanBang';
        const staff = role.value === 'NhanVien';
        if (!inOwnerMode) {
            originalName = el('hoTen').value;
            originalEmail = el('email').value;
        }
        inOwnerMode = owner;
        field.hidden = !owner;
        picker.required = owner;
        picker.disabled = !owner;
        el('unitField').hidden = !staff;
        el('maDonVi').disabled = !staff;
        el('maDonVi').required = staff;
        if (el('checkedStudent')) {
            el('checkedStudent').checked = false;
            el('checkedStudent').required = owner;
        }
        const option = picker.selectedOptions[0];
        el('hoTen').readOnly = el('email').readOnly = owner;
        el('hoTen').value = owner ? option?.dataset.name || originalName : originalName;
        el('email').value = owner && field.dataset.editing === 'no' ? option?.dataset.email || '' : originalEmail;
        el('studentHint').textContent = option?.dataset.email ? 'Email trong hồ sơ: ' + option.dataset.email : 'Các trường được lấy từ hồ sơ tốt nghiệp.';
    }
    role.addEventListener('change', update);
    picker.addEventListener('change', update);
    update();
})();
