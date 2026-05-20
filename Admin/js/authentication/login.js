$(document).ready(function () { 
    $("#toggle-password").click(function () {
        var x = $(".password").attr('type');
        if (x === "password") {
            $(".password").attr("type", "text");
        } else {
            $(".password").attr("type", "password");
        }
    });
});