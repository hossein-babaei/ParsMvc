$('#save-form #Text').keyup(function () { $('#char-count span').text($(this).val().length); });
function getComments(id) {
    preloader();
    $.get('/home/get-comments', { 'id': id }, function (r) {
        setTimeout(function () { $('#comments').html(r); }, 500)
    }, 'html').then(function () {
        preloader();
    });
}
function commentAction(tag, id) {
    preloader();
    var type = 1;
    if ($(tag).hasClass('comment-dislike')) { type = 0; }
    $.post('/home/comment-action', { 'id': id, 'type': type }, function (r) {
        if (r.status == 'success') {
            var numberTag = $(tag).find('.comment-score-number');
            numberTag.text(parseInt(numberTag.text()) + 1);
        }
        UIkit.notification({ message: '' + r.msg + '', status: '' + r.status + '', pos: 'bottom-left', timeout: 8000 });
    }, 'json').then(function () {
        preloader();
    });
}
function replay(id, blogId) {
    preloader();
    $.get('/home/replay-comment', { 'id': id, 'blogId': blogId }, function (r) {
        $('#replay-modal').html(r);
    }, 'html').then(function () {
        preloader();
        UIkit.modal('#replay-modal').show();
        $('#replay-form').data('validator', null);
        $.validator.unobtrusive.parse($('#replay-form'));
        $('#replay-form #Text').keyup(function () { $('#char-count2 span').text($(this).val().length); });
    });
}
function submitReplay() {
    var form = $('#replay-form');
    if (form.valid() == true) {
        form.submit();
    }
}
function copyToClipboard() {
    var input = document.getElementById('share-url-input');
    input.select();
    document.execCommand('copy');
    UIkit.notification.closeAll();
    UIkit.notification({ message: 'کپی شد', status: 'success', pos: 'bottom-left', timeout: 2000 });
}