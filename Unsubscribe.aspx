<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Unsubscribe.aspx.cs" Inherits="popup1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <link rel="icon" href="img/fav.png" type="image/x-icon" />
    <link rel="shortcut icon" type="image/x-icon" href="img/fav.png" />
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <title>Healthcarebeauty</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" type="text/css" href="css/plugins.min.css">
    <link rel="stylesheet" type="text/css" href="css/style.min.css">
    <link rel="stylesheet" type="text/css" href="css/templete.min.scss">
    <link class="skin" rel="stylesheet" type="text/css" href="css/skin/skin-1.css">
    <link rel="stylesheet" type="text/css" href="plugins/revolution/revolution/css/layers.css">
    <link rel="stylesheet" type="text/css" href="plugins/revolution/revolution/css/settings.css">
    <link rel="stylesheet" type="text/css" href="plugins/revolution/revolution/css/navigation.css">
    <link rel="stylesheet" type="text/css" href="css/jquery-ui.css" />
    <link href="css/flip/index.css" rel="stylesheet" />
    <!-- Global site tag (gtag.js) - Google Analytics -->
<script async src="https://www.googletagmanager.com/gtag/js?id=UA-143344594-1"></script>
<script>
 window.dataLayer = window.dataLayer || [];
 function gtag(){dataLayer.push(arguments);}
 gtag('js', new Date());

 gtag('config', 'UA-143344594-1');
</script>
    <style>
        .footer-white .footer-bottom {
            background-color: transparent;
        }

        .footer-bottom.bg-primary .ineer {
            border-top: 1px dotted;
            padding-top: 28px;
        }

        .text-black {
            border-top: none
        }

        .text-light p, li > a, li > strong {
            color: #fff;
        }

        .pright {
              float: right;
    margin-left: -12vh;
    margin-top: -19vh;
        }
        .site-button{
                position: absolute;
                bottom: 5%;
                right: 5%;
        }
        .modal-img img
        {
            width:100%;

        }
    </style>
    <script>

        document.onkeypress = function (event) {
            event = (event || window.event);
            if (event.keyCode == 123) {
                //alert('No F-12');
                return false;
            }
        }
        document.onmousedown = function (event) {
            event = (event || window.event);
            if (event.keyCode == 123) {
                //alert('No F-keys');
                return false;
            }
        }
        document.onkeydown = function (event) {
            event = (event || window.event);
            if (event.keyCode == 123) {
                //alert('No F-keys');
                return false;
            }
        }
        /////////////////////end///////////////////////


        //Disable right click script
        //visit http://www.rainbow.arch.scriptmania.com/scripts/
        var message = "Sorry, right-click has been disabled";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
            (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
        //
        function disableCtrlKeyCombination(e) {
            //list all CTRL + key combinations you want to disable
            var forbiddenKeys = new Array('a', 'n', 'c', 'x', 'v', 'j', 'U', 'u', 'w', 'S', 's', 'A');
            var key;
            var isCtrl;
            if (window.event) {
                key = window.event.keyCode;     //IE
                if (window.event.ctrlKey)
                    isCtrl = true;
                else
                    isCtrl = false;
            }
            else {
                key = e.which;     //firefox
                if (e.ctrlKey)
                    isCtrl = true;
                else
                    isCtrl = false;
            }
            //if ctrl is pressed check if other key is in forbidenKeys array
            if (isCtrl) {
                for (i = 0; i < forbiddenKeys.length; i++) {
                    //case-insensitive comparation
                    if (forbiddenKeys[i].toLowerCase() == String.fromCharCode(key).toLowerCase()) {
                        //   alert('Key combination CTRL + ' + String.fromCharCode(key) + ' has been disabled.');
                        return false;
                    }
                }
            }
            return true;
        }



        function clickIE4() {
            if (event.button == 2) {
                alert(message);
                return false;
            }
        }

        function clickNS4(e) {
            if (document.layers || document.getElementById && !document.all) {
                if (e.which == 2 || e.which == 3) {
                    alert(message);
                    return false;
                }
            }
        }

        if (document.layers) {
            document.captureEvents(Event.MOUSEDOWN);
            document.onmousedown = clickNS4;
        }
        else if (document.all && !document.getElementById) {
            document.onmousedown = clickIE4;
        }

        document.oncontextmenu = new Function("return false")
        document.ondragstart = function () { return false };
        document.onselectstart = function () { return false };

    </script>
</head>
    <body>
 <div class="section-full content-inner shop-account">
        <div class="container">
        <div class="row">
            <div class="col-md-12">
                    <h3 style="text-align:center;margin-top:10%;"><%=strStatus %></h3>     
            </div>
        </div>
    </div>
</div>
</body>
    </html>

