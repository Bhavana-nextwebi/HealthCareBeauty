<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="~/Password-Reset.aspx.cs" Inherits="privacy_policy" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <link rel="icon" href="img/fav.png" type="image/x-icon" />
    <link rel="shortcut icon" type="image/x-icon" href="img/fav.png" />
    <title>Healthcarebeauty</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <link href='https://fonts.googleapis.com/css?family=Great Vibes' rel='stylesheet'>
    <link rel="stylesheet" type="text/css" href="css/plugins.min.css">
    <link rel="stylesheet" type="text/css" href="css/style.min.css">
    <link rel="stylesheet" type="text/css" href="css/templete.min.css">
    <link class="skin" rel="stylesheet" type="text/css" href="css/skin/skin-1.css">
    <link rel="stylesheet" type="text/css" href="plugins/revolution/revolution/css/layers.css">
    <link rel="stylesheet" type="text/css" href="plugins/revolution/revolution/css/settings.css">
    <link rel="stylesheet" type="text/css" href="plugins/revolution/revolution/css/navigation.css">
    <link href="css/flip/index.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="css/star-rating-svg.css">
    <link href="css/lsb.css" rel="stylesheet" />
    <link href="admin/vendor/bootstrap-datepicker/dist/css/bootstrap-datepicker.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="css/jquery-ui.css" />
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
    <style>
        .footer-white .footer-bottom {
            background-color: transparent;
        }

        .footer-bottom.bg-primary .ineer {
            border-top: 1px dotted;
            padding-top: 28px;
        }


        .footer-bg {
            background: url(../images/footer-bg1.jpg);
            background-position: center;
            background-repeat: no-repeat
        }

        .text-light p, li > a, li > strong {
            color: #fff;
        }
    </style>

    <script src="https://code.jquery.com/jquery-2.2.4.min.js"></script>
    <!-- Global site tag (gtag.js) - Google Analytics -->
    <script async src="https://www.googletagmanager.com/gtag/js?id=UA-143344594-1"></script>
    <script>
        window.dataLayer = window.dataLayer || [];
        function gtag() { dataLayer.push(arguments); }
        gtag('js', new Date());

        gtag('config', 'UA-143344594-1');
</script>
</head>
<body id="bg">
    <form id="form1" runat="server">
        <div class="page-wraper">
            <header class="site-header header center mo-left">
                <div class="sticky-header main-bar-wraper navbar-expand-lg">
                    <div class="main-bar clearfix ">
                        <div class="top-bar bg-primary text-white">
                            <div class="container" style="position: relative">
                                <div class="row">
                                    <div class="col-lg-4 hidden-xs">

                                        <%--<div class="header-left">
                                            <ul>
                                                <li>Free shipping over 500 and above within India</li>
                                            </ul>
                                        </div>--%>
                                    </div>
                                    <div class="col-md-2 hidden-xs"></div>
                                    <div class="col-lg-6">
                                        <div class="search">
                                            <div class="searchbox">
                                                <input type="search" placeholder="Type your search here" name="search" class="searchbox-input text-white" onkeyup="buttonUp();" id="searchTxt">
                                                <input type="submit" class="searchbox-submit">
                                                <span class="searchbox-icon" style="display: block !important"><i class="fa fa-search"></i></span>
                                            </div>
                                        </div>
                                        <div class="user-info">
                                            <div class="shopping-bag ">
                                                <ul>


                                                    <li runat="server" class="login-text" id="bflog"><%--<a class="login-btn" href="login.aspx" data-toggle="tooltip" data-placement="right" title="Click to Login">--%>
                                                        <a class="login-btn" href="login.aspx">
                                                            <div class="tooltip"><i class="fa fa-user"></i></div>
                                                        </a>
                                                        <div class="clearfix"></div>
                                                    </li>
                                                    <li>
                                                        <div class="dropdown">
                                                            <%--<a href="cart.aspx"><button class="dropbtn"><i class="fa fa-shopping-bag"></i>(<span id="cartqty">0</span>)</button></a>--%>
                                                            <a href="cart.aspx" class="mobile-text-white"><i class="fa fa-shopping-bag"></i>(<span id="cartqty">0</span>)</a>
                                                            <div class="dropdown-content" style="display: none;">
                                                                <div class="cart-heading">
                                                                    <span class="pull-left">My Cart (<span id="cartqty1"></span>)</span><span class="pull-right"><a href="cart.aspx"> View Cart</a></span><div class="clearfix">&nbsp;</div>
                                                                </div>
                                                                <div class="cart-desc" id="items">
                                                                    <div class="row">
                                                                        <div class="col-md-4">
                                                                            <img src="images/face-mask/2.jpg" class="img-responsive" />
                                                                        </div>
                                                                        <div class="col-md-6">
                                                                            <p><a href="products.aspx">2 in 1 Mud Mask Reflect</a></p>
                                                                        </div>
                                                                        <div class="col-md-2">
                                                                            <p><span><i class="fa fa-remove"></i></span></p>
                                                                        </div>
                                                                    </div>
                                                                    <hr />
                                                                    <div class="row">
                                                                        <div class="col-md-4">
                                                                            <img src="images/face-mask/9.jpg" class="img-responsive" />
                                                                        </div>
                                                                        <div class="col-md-6">
                                                                            <p><a href="products.aspx">2 in 1 Mud Mask Reflect TB</a></p>
                                                                        </div>
                                                                        <div class="col-md-2">
                                                                            <p><span><i class="fa fa-remove"></i></span></p>
                                                                        </div>
                                                                    </div>
                                                                    <div class="clearfix">&nbsp;</div>
                                                                </div>
                                                                <div class="cart-footer">
                                                                    <div class="cart-total">
                                                                        CART TOTAL
                                                                    <span style="display: none" class="priceInINR">548</span>
                                                                        <span class="webprice">
                                                                            <meta content="INR" itemprop="priceCurrency">
                                                                            <meta content="548.00" itemprop="price">
                                                                            <span class="WebRupee">₹&nbsp;</span><span id="price"></span></span>
                                                                    </div>
                                                                    <div id="cart-button">
                                                                        <a href="checkout.aspx" class="cart-proceed">PROCEED TO CHECKOUT</a>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </li>

                                                    <li runat="server" id="Log" class="">
                                                        <div class="dropdown">
                                                            <span class="dropbtn Account_Info" data-toggle="tooltip" data-placement="right" title="Hello, <%=strname %>"><i class="fa fa-user"></i></span>
                                                            <%--    <div class="arrow"></div>--%>
                                                            <div class="dropdown-content" style="width: 200px!important;">

                                                                <ul class="sub-menu left My-Account">
                                                                    <li><a href="my-account.aspx">My Account</a></li>
                                                                    <li><a href="my-orders.aspx">My Orders</a></li>
                                                                    <li>
                                                                        <asp:LinkButton runat="server" ID="lnklogout" OnClick="lnklogout_Click">Sign Out</asp:LinkButton></li>
                                                                </ul>

                                                            </div>
                                                        </div>
                                                    </li>
                                                </ul>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="container header-color-part clearfix" style="position: relative">
                            <!-- website logo -->
                            <div class="logo-header mostion">
                                <a href="/" class="dez-page">
                                    <img src="img/logo-new.png"  ></a>
                            </div>
                            <button type="button" class="navbar-toggler collapsed navicon justify-content-end" type="button" data-toggle="collapse" data-target="#navbarNavDropdown" aria-controls="navbarNavDropdown" aria-expanded="false" aria-label="Toggle navigation">
                                <span></span>
                                <span></span>
                                <span></span>
                            </button>
                            <div class="header-nav navbar-collapse collapse justify-content-between" id="navbarNavDropdown">
                                <ul class="nav navbar-nav">
                                    <li><a href="#">Concerns <i class="fa fa-chevron-down"></i></a>
                                        <ul class="mega-menu sub-menu">
                                            <li class="w50">
                                                <h3>Skin Concerns</h3>
                                                <p><a href="/concerns/Vata-Dosha-Discolored-and-Sun-Damaged-Skin" class="dez-page">Vata Dosha (Discolored and Sun Damaged Skin)</a></p>
                                                <p><a href="/concerns/Pitta-Dosha-Wrinkled-and-Aging-Skin" class="dez-page">Pitta Dosha (Wrinkled and Aging Skin)</a></p>
                                                <p><a href="/concerns/Dull-And-Greasy-Skin" class="dez-page">Kapha Dosha (Dull & Greasy Skin)</a></p>
                                                <p><a href="/concerns/Vata-Kapha-Dosha-Combination-Skin" class="dez-page">Vata - Kapha Dosha (Combination Skin)</a></p>
                                                <p><a href="/concerns/Kapha-Pitta-Dosha-Acne-And-Unclear-Skin" class="dez-page">Kapha - Pitta Dosha (Acne & Unclear Skin)</a></p>
                                                <p><a href="/concerns/Pitta-Vata-Dosha-Dry-And-Sensitive-Skin" class="dez-page">Pitta - Vata Dosha (Dry & Sensitive Skin)</a></p>
                                                <p><a href="/concerns/Vata-Pitta-Kapha-Samadosha-Normal-Skin" class="dez-page">Vata - Pitta - Kapha Samadosha (Normal Skin)</a></p>
                                                <%--<p><a href="/Combination-Skin" class="dez-page">Vata - Kapha Dosha (Combination Skin)</a></p>--%>
                                            </li>
                                            <li class="w50">
                                                <h3>Hair Concerns</h3>
                                                <p><a href="/concerns/Vata-Dosha-Dry-And-Frizzy-Hair" class="dez-page">Vata Dosha (Dry & Frizzy Hair)</a></p>
                                                <p><a href="/concerns/Pitta-Dosha-Greying-And-Aging-Hair" class="dez-page">Pitta Dosha (Greying & Aging Hair)</a></p>
                                                <p><a href="/concerns/Kapha-Dosha-Oily-And-Infected-Scalp" class="dez-page">Kapha Dosha (Oily & Infected Scalp)</a></p>
                                                <p><a href="/concerns/Pitta-Vata-Dosha-Damaged-And-Balding-Hair" class="dez-page">Pitta-Vata Dosha (Damaged & Balding Hair)</a></p>
                                                <p><a href="/concerns/Vata-Pitta-Kapha-Samadosha" class="dez-page">Vata - Pitta - Kapha Samadosha (Normal Hair)</a></p>
                                            </li>
                                        </ul>
                                    </li>
                                    <li class="hidden-xs"><a href="/Skin-Care">Skin Care <i class="fa fa-chevron-down"></i></a>
                                        <%=strCat %>
                                    </li>
                                    <li class="hidden-xs"><a href="/Hair-Care">Hair Care <i class="fa fa-chevron-down"></i></a>
                                        <%=strSCat %>
                                    </li>
                                    <li class="hidden-lg hidden-md hidden-sm visible-xs"><a href="#">Skin Care <i class="fa fa-chevron-down"></i></a>
                                        <%=strCat %>
                                    </li>
                                    <li class="hidden-lg hidden-md hidden-sm visible-xs"><a href="#">Hair Care <i class="fa fa-chevron-down"></i></a>
                                        <%=strSCat %>
                                    </li>
                                </ul>
                                <ul class="nav navbar-nav">
                                    <li class="hidden-xs"><a href="/Ayurvedic-Makeup">Ayurvedic Makeup <i class="fa fa-chevron-down"></i></a>
                                        <%=strCats %>
                                    </li>
                                    <li class="hidden-xs"><a href="/Mommy-And-Baby-Care">Mommy & Baby Care <i class="fa fa-chevron-down"></i></a>
                                        <%=strCats1 %>
                                    </li>
                                    <li class="hidden-xs"><a href="/Soaps">Soaps <i class="fa fa-chevron-down"></i></a>
                                        <%=strCats2 %>
                                    </li>

                                    <li class="hidden-lg hidden-md hidden-sm visible-xs"><a href="#">Ayurvedic Makeup <i class="fa fa-chevron-down"></i></a>
                                        <%=strCats %>
                                    </li>
                                    <li class="hidden-lg hidden-md hidden-sm visible-xs"><a href="#">Mommy & Baby Care <i class="fa fa-chevron-down"></i></a>
                                        <%=strCats1 %>
                                    </li>
                                    <li class="hidden-lg hidden-md hidden-sm visible-xs"><a href="#">Soaps <i class="fa fa-chevron-down"></i></a>
                                        <%=strCats2 %>
                                    </li>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>
            </header>
            <div class="section-full content-inner"
                <div class="container">
                     <div class="shop-form row">
                        <div class="col-lg-2 col-md-2 col-sm-6 m-b30">
                        </div>
                        <div class="col-lg-8 col-md-6 col-sm-6 m-b30">
                            <div class="checkout-heading">
                                <div class="row">
                                    <div class="col-md-8 col-sm-8 col-xs-8">Change Your Password</div>
                                </div>
                            </div>
                            <div class="checkout-details w100">
                                <div class="checkout-details-in add-new">
                                    <asp:Label runat="server" ID="Label1" Width="100%" Visible="false"></asp:Label>
                                    <div class="address">
                                        <div class="row">
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtPswd" CssClass="form-control" TextMode="Password" placeholder="Enter New Password" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator runat="server" ID="rfvtxtPswd" ControlToValidate="txtPswd" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="ch"></asp:RequiredFieldValidator>
                                            </div>
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtCPwd" CssClass="form-control" TextMode="Password" placeholder="Enter Confirm Password" runat="server"></asp:TextBox>
                                                <asp:CompareValidator  runat="server" ID="cftxtpwd" ControlToCompare="txtPswd" ControlToValidate="txtCPwd" ForeColor="Red" ErrorMessage="Password Didn't Match" ValidationGroup="ch"></asp:CompareValidator>
                                                <asp:RequiredFieldValidator runat="server" ID="rfvtxtCPwd" ControlToValidate="txtCPwd" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="ch"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-6">
                                                <asp:Button ID="btnChange" CssClass="checkout-btn" ValidationGroup="ch" runat="server" Text="Change" OnClick="btnChange_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="clearfix">&nbsp;</div>
                            <div class="clearfix">&nbsp;</div>
                        </div>
                        <div class="col-lg-2 col-md-2 col-sm-6 m-b30">
                        </div>
                    </div>
                </div>
                </div>
        </div>
    </form>
</body>
</html>
