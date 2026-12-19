// YÖNETİM PANELİ ortak JavaScript'i: mobil menü + SignalR canlı bağlantısı.
(function () {
    // Mobilde menü düğmesi kenar menüyü açıp kapatır
    $("#admBurger").on("click", function () { $("body").toggleClass("menu-open"); });
    $(document).on("click", function (e) {
        if ($("body").hasClass("menu-open") && !$(e.target).closest("#admSide, #admBurger").length) $("body").removeClass("menu-open");
    });

    // SIGNALR: sunucudaki /hub/kayit adresine kalıcı bağlantı kurar.
    // withAutomaticReconnect: bağlantı koparsa kendiliğinden yeniden dener.
    var durum = $("#canliDurum");
    function durumYaz(acik, metin) { durum.toggleClass("on", acik).find("span").text(metin); }

    var baglanti = new signalR.HubConnectionBuilder().withUrl("/hub/kayit").withAutomaticReconnect().build();

    // Sunucu "YeniKayit" gönderince: bildirim kutusu çıkar ve sayfalara haber verilir
    baglanti.on("YeniKayit", function (k) {
        var kutu = $("<div class='toast-c'></div>")
            .append("<div><b>Yeni kayıt</b><div>" + $("<i>").text(k.ogrenci).html() + " → " + $("<i>").text(k.kurs).html() + "</div><small>" + k.tarih + "</small></div>");
        $("#toasts").append(kutu);
        setTimeout(function () { kutu.fadeOut(300, function () { kutu.remove(); }); }, 6000);
        $(document).trigger("yenikayit", [k]); // Panel ve Kayıtlar sayfaları bu olayı dinler
    });

    baglanti.onreconnecting(function () { durumYaz(false, "Yeniden bağlanıyor…"); });
    baglanti.onreconnected(function () { durumYaz(true, "Canlı"); });
    baglanti.onclose(function () { durumYaz(false, "Bağlantı yok"); });
    baglanti.start().then(function () { durumYaz(true, "Canlı"); }).catch(function () { durumYaz(false, "Bağlantı yok"); });
})();
