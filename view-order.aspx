<%@ Page Language="C#" AutoEventWireup="true" CodeFile="view-order.aspx.cs" Inherits="view_order" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <!-- Favicons Icon -->
    <link rel="shortcut icon" href="images/favicon.png" type="image/x-icon" />
    <link rel="apple-touch-icon" href="images/favicon.png">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <title>Healthcarebeauty</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link href="https://fonts.googleapis.com/css?family=Montserrat:100,200,300,400,500,600,700,800,900|Open+Sans:300,400,600,700,800|Oswald:300,400,700|Roboto:100,300,400,500,700,900" rel="stylesheet">
    <link rel="stylesheet" href="https://use.fontawesome.com/releases/v5.3.1/css/all.css">
    <link rel="stylesheet" href="plugins/bootstrap/css/bootstrap.min.css">
    <link rel="stylesheet" href="css/style.min.css">
</head>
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
<script src="js/jquery-1.12.0.min.js"></script>
<script src="js/MyCustom1.js"></script>
<script>
    $(document).ready(function () {
        $("#Button1").click(function () {
            $("#Button1").css("display", "none");
            window.print();
            $("#Button1").css("display", "block");
        });
    });
</script>
<style>
    .col-md-push-1 {
        left: 8.33333333%;
    }

    .vieworder {
        margin: 20px 0;
        font-size: 13px;
        background-color: #ffffff;
        box-shadow: 0 0 10px rgba(0, 0, 0, 0.2);
        display: inline-block;
        padding: 20px;
        width: 100%;
    }

    .p-a0, dl, ol, ol li, ul, ul li {
        padding: 0;
    }

    .col-md-10 {
        width: 83.33333333%;
    }

    .vieworder p {
        line-height: 20px;
    }

    .vieworder .col-md-6 table th {
        border: medium none;
        padding: 3px 5px;
        text-align: right;
    }

    .vieworder .col-md-6 table td {
        border: medium none;
        padding: 3px 0 3px 5px;
        text-align: left;
    }

    .m-a0 {
        margin: 0;
    }

    .text-right {
        text-align: right;
    }

    .col-md-6 {
        width: 50%;
        float: left;
    }

    .clear {
        clear: both;
    }

    .m-b0 {
        margin-bottom: 0 !important;
    }

    .right {
        float: right;
        text-align: right;
    }

    .table {
        width: 100%;
        max-width: 100%;
        margin-bottom: 20px;
    }

    tr {
        display: table-row;
        vertical-align: inherit;
        border-color: inherit;
    }

    .col-md-12 {
        width: 100%;
    }

    .center {
        text-align: center;
    }

    .m-t10 {
        margin-top: 10px;
    }

    .vieworder .col-md-12 .table tbody th {
        background-color: #eceff8;
        color: #191717;
        font-weight: 600;
        padding: 5px;
    }
</style>
<body>
    <form id="form1" runat="server">
        <div class="page-wraper">
            <div class="container">
                <div class="row">
                    <div class="col-md-10 col-md-push-1">
                        <div class="vieworder">
                            <div class="col-md-6 p-a0">
                                <img style="max-width: 50% !important;" src="/images/blogimgs/healthcarebeauty-logo.png">
                                <p class="m-b0">

                                    <b>Healthcarebeauty</b><br />
                                    Website: https://www.healthcarebeauty.in<br />
                                    E-Mail : order@healthcarebeauty.in<br />
                                    Mobile : +91 8960443238
                                     
                                </p>
                            </div>
                            <div class="col-md-6 p-a0">
                                <table style="width: 200px;" class="table right">
                                    <tbody>
                                        <tr>
                                            <th>Order Date:</th>
                                            <td><%=strDate %></td>
                                        </tr>
                                        <tr>
                                            <th>Order Time:</th>
                                            <td><%=strtime %></td>
                                        </tr>
                                        <tr>
                                            <th>Payment Method:</th>
                                            <td>Online</td>
                                        </tr>
                                        <tr>
                                            <th>Order Status:</th>
                                            <td><%=strPayStatus %></td>
                                        </tr>
                                    </tbody>
                                </table>
                                <div class="clear"></div>
                                <p class="text-right m-a0">
                                    <b>Name: </b><%=strName %><br>
                                    <b>E-Mail: </b><%=StrEmail %><br>
                                    <b>Contact No: </b><%=strContact %>
                                </p>
                            </div>
                            <div class="col-md-12 p-a0">
                                <table class="table table-bordered m-t10">
                                    <tbody>
                                        <tr>
                                            <th>Item</th>
                                            <th>Weight</th>
                                            <th>Quantity</th>
                                            <th>Price</th>
                                            <th>Total</th>
                                        </tr>
                                        <%=strPackage %>
                                        <tr>
                                            <td align="right" colspan="4"><b>Sub-Total:</b></td>
                                            <td>&#8377;<%=strsubtot %></td>
                                        </tr>
                                        <tr>
                                            <td align="right" colspan="4"><b>Discount:</b></td>
                                            <td>&#8377;<%=strDis %></td>
                                        </tr>
                                        <%--<%=strTax %>--%>
                                        <tr>
                                            <td align="right" colspan="4"><b>Shipping Amount:</b></td>
                                            <td>&#8377;<%=strshpamt %></td>
                                        </tr>
                                        <tr>
                                            <td align="right" colspan="4"><b>Total:</b></td>
                                            <td>&#8377;<%=strTotalAmt %></td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="col-md-12 center">
                                <asp:Button ID="Button1" Style="width: 100px;" class="btn btn-primary" runat="server" Text="Print" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <script type="text/javascript" src="//s7.addthis.com/js/300/addthis_widget.js#pubid=ra-5b62ce227a231034"></script>
    </form>
</body>
</html>
