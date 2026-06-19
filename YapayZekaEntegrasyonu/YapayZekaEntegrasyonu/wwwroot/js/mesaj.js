$(document).ready(function () {

    $('.status-toggle-btn').off('click').on('click', function (e) {
        e.preventDefault();
        var btn = $(this);
        var itemId = btn.attr('data-id');

        $.ajax({
            type: 'POST',
            url: "/Mesaj/DurumDegistir", 
            data: { id: parseInt(itemId) },
            success: function (response) {
                if (response.success) {
                    btn.removeClass('btn-danger btn-success');

                    if (response.isRead === true) {
                        btn.addClass('btn-success');
                        btn.html('<i class="bi bi-envelope-open-fill me-1"></i> Okundu');
                    } else {
                        btn.addClass('btn-danger');
                        btn.html('<i class="bi bi-envelope-fill me-1"></i> Okunmadı');
                    }
                }
            }
        });
    });

    $(document).on('click', '.mesaj-ac-btn', function (e) {
        var btn = $(e.target).closest('.mesaj-ac-btn');

        var adSoyad = btn.attr('data-adsoyad');
        var konu = btn.attr('data-konu');
        var email = btn.attr('data-email');
        var detay = btn.attr('data-detay');
        var kategori = btn.attr('data-kategori');
        var oncelik = btn.attr('data-oncelik');

        if (!kategori || kategori.trim() === "") kategori = "Genel Soru";
        if (!oncelik || oncelik.trim() === "") oncelik = "Low";

        $('#modalAdSoyad').text(adSoyad);
        $('#modalEmail').text(email);
        $('#modalKonu').text(konu);
        $('#modalDetay').text(detay);
        $('#modalKategoriBadge').text(kategori);

        var pBadge = $('#modalOncelikBadge');
        pBadge.removeClass('bg-danger bg-warning text-dark bg-info text-white');

        if (oncelik === "High") {
            pBadge.text("Yüksek Öncelik").addClass('bg-danger text-white');
        } else if (oncelik === "Medium") {
            pBadge.text("Orta Öncelik").addClass('bg-warning text-dark');
        } else {
            pBadge.text("Düşük Öncelik").addClass('bg-success text-white');
        }
    });
});