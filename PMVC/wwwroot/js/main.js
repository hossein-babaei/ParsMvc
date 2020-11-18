particlesJS.load('particles', '/js/head-config.json', function () {
    console.log('Hossein Babaei Peresents');
});
$(document).ready(function () {
    $('#to-top').click(function () {
        $('html, body').animate({
            scrollTop: 0
        }, 1500);
        return false;
    });
});
function preloader() {
    $('#preloader').fadeToggle();
}