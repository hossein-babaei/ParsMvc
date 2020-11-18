$(document).ready(function () {
    cardHover();

    new TypeIt('#hb-write', {
        speed: 110,
        waitUntilVisible: true,
        lifeLike: true,
        loop: true
    })
        .type('پارس ام وی سی')
        .pause(2200)
        .delete(13)
        .pause(500)
        .type('متخصص C#')
        .pause(2200)
        .delete(2)
        .pause(500)
        .type('ASP.NET')
        .pause(2200)
        .delete(7)
        .pause(500)
        .type('طراحی وب سایت')
        .pause(2200)
        .delete(7)
        .pause(500)
        .type('فروشگاه آنلاین')
        .pause(2200)
        .delete(20)
        .pause(500)
        .type('بهینه سازی وب سایت')
        .pause(2200)
        .delete(18)
        .pause(500)
        .go();
});
function loadMore(p) {
    $('#preloader').fadeIn();
    $.post('/home/samples', { 'page': p }, function (r) {
        $('#pagination').remove();
        $('#sample').append(r);
    }, 'html').then(function () {
        cardHover();
        $('#preloader').fadeOut();
    });
}
function cardHover() {
    $('#sample .uk-card').hover(function () {
        $(this).find('.overlay').addClass('active');
    }, function () {
        $(this).find('.overlay').removeClass('active');
    });
}