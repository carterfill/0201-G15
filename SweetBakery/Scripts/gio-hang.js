(function () {
    'use strict';

    var hangDoi = Promise.resolve();
    var henGioThongBao;

    function hienThongBao(noiDung, thanhCong) {
        var khung = document.getElementById('thong-bao-gio-hang');
        if (!khung) return;

        window.clearTimeout(henGioThongBao);
        khung.textContent = '';
        var thongBao = document.createElement('div');
        thongBao.className = 'toast-item toast-show' + (thanhCong ? ' toast-thanh-cong' : '');
        thongBao.textContent = (thanhCong ? '✓ ' : '⚠ ') + noiDung;
        khung.appendChild(thongBao);
        henGioThongBao = window.setTimeout(function () {
            khung.textContent = '';
        }, 5000);
    }

    document.addEventListener('submit', function (event) {
        var form = event.target;
        if (!form.matches('.form-them-gio')) return;

        var nutGui = event.submitter;
        if (nutGui && nutGui.name === 'muaNgay' && nutGui.value === 'true') return;

        event.preventDefault();
        if (form.dataset.dangThem === 'true') return;

        var duLieu = new FormData(form);
        var cacNut = Array.prototype.slice.call(form.querySelectorAll('button[type="submit"]:not(:disabled)'));
        form.dataset.dangThem = 'true';
        form.setAttribute('aria-busy', 'true');
        cacNut.forEach(function (nut) { nut.disabled = true; });

        hangDoi = hangDoi.then(function () {
            return fetch(form.action, {
                method: 'POST',
                credentials: 'same-origin',
                headers: { 'X-Requested-With': 'XMLHttpRequest', 'Accept': 'application/json' },
                body: duLieu
            });
        }).then(function (response) {
            if (!response.ok) throw new Error('KhongTheThemGio');
            return response.json();
        }).then(function (ketQua) {
            var soDem = document.getElementById('so-luong-gio-hang');
            if (soDem && typeof ketQua.soLuongGioHang === 'number') {
                soDem.textContent = ketQua.soLuongGioHang;
            }
            hienThongBao(ketQua.thongBao, ketQua.thanhCong);
        }).catch(function () {
            hienThongBao('Chưa thể xác nhận đã thêm sản phẩm. Vui lòng kiểm tra giỏ hàng trước khi thử lại.', false);
        }).then(function () {
            delete form.dataset.dangThem;
            form.removeAttribute('aria-busy');
            cacNut.forEach(function (nut) { nut.disabled = false; });
        });
    });
}());
