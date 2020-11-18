$('#sample .uk-card').hover(function () {
    $(this).find('.overlay').addClass('active');
}, function () {
    $(this).find('.overlay').removeClass('active');
});
particlesJS.load('particles', '/js/particles.json', function () {
    console.log('Hossein Babaei Peresents');
});
UIkit.util.on('#sample', 'inview', function () {
    particlesJS.load('particles2', '/js/particles2.json', function () {
        console.log('callback - particles2.js config loaded');
    });
});
$(document).ready(function () {
    $('#to-top').click(function () {
        $('html, body').animate({
            scrollTop: 0
        }, 2000);
        return false;
    });
    new TypeIt('#hb-write .text', {
        speed: 70,
        waitUntilVisible: true,
        lifeLike: true,
        loop: true
    })
        .type('طراحی وب سایت')
        .pause(1900)
        .delete(7)
        .pause(300)
        .type('وب سایت خبری')
        .pause(1900)
        .delete(12)
        .pause(300)
        .type('وب سایت شخصی')
        .pause(1900)
        .delete(12)
        .pause(300)
        .type('وب سایت شرکتی')
        .pause(1900)
        .delete(13)
        .pause(300)
        .type('فروشگاه آنلاین')
        .pause(1900)
        .delete(20)
        .pause(500)
        .type('بهینه سازی وب سایت')
        .pause(1900)
        .delete(18)
        .pause(500)
        .type('مشاوره تخصصی')
        .pause(3000)
        .go();
});
