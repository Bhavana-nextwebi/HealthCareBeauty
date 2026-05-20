<%@ Page Language="C#" AutoEventWireup="true" CodeFile="cc-payment-now.aspx.cs" Inherits="cc_payment_now" %>

<!DOCTYPE html>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="language" content="en" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="googlebot" content="index,follow" />
    <meta name="bingbot" content="index,follow" />
      
    <meta name="expires" content="never" />
    <meta name="coverage" content="Worldwide" />

    <meta name="revisit-after" content="Daily" />

    <meta name="robots" content="ALL" />

    <meta name="distribution" content="global" />

    <meta name="p:domain_verify" content="c5bcaffca3ec2737f976266238d2ab0d" />
    <link rel="icon" href="images/favicon.png" type="image/x-icon" />
    <link rel="shortcut icon" type="image/x-icon" href="images/favicon.png" />

    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <link href='https://fonts.googleapis.com/css?family=Great Vibes' rel='stylesheet' />
    <link href="/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="/css/plugins.min.css" />
    <link rel="stylesheet" type="text/css" href="/css/style.min.css" />
    <link rel="stylesheet" type="text/css" href="/css/templete.min.css" />
    <link class="skin" rel="stylesheet" type="text/css" href="/css/skin/skin-1.css" />
    <link rel="stylesheet" type="text/css" href="/plugins/revolution/revolution/css/layers.css" />
    <link rel="stylesheet" type="text/css" href="/plugins/revolution/revolution/css/settings.css" />
    <link rel="stylesheet" type="text/css" href="/plugins/revolution/revolution/css/navigation.css" />
    <link href="/css/flip/index.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="/css/star-rating-svg.css" />
    <link href="/css/lsb.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="/css/jquery-ui.css" />
    <meta name="google-site-verification" content="-KJS4wyALRnchx6N7DxH48brHYuIdUAxQmH5DmSEG5Y" />
    <link href="/css/accordion.min.css" rel="stylesheet" />

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />

    <%--<script src="/js/bootstrap.min.js"></script--%>

    <!-- Global site tag (gtag.js) - Google Analytics -->
    <script async src="https://www.googletagmanager.com/gtag/js?id=UA-205981283-1"></script>
    <script>
        window.dataLayer = window.dataLayer || [];
        function gtag() { dataLayer.push(arguments); }
        gtag('js', new Date());
        gtag('config', 'UA-205981283-1');
    </script>

    <!-- Google Tag Manager -->
    <script>(function (w, d, s, l, i) {
            w[l] = w[l] || []; w[l].push({
                'gtm.start':
                    new Date().getTime(), event: 'gtm.js'
            }); var f = d.getElementsByTagName(s)[0],
                j = d.createElement(s), dl = l != 'dataLayer' ? '&l=' + l : ''; j.async = true; j.src =
                    'https://www.googletagmanager.com/gtm.js?id=' + i + dl; f.parentNode.insertBefore(j, f);
        })(window, document, 'script', 'dataLayer', 'GTM-522NQFP');</script>
    <!-- End Google Tag Manager -->

    <%--<script src="js/navAccordion.js"></script>
    
     <script>
         jQuery(document).ready(function () {
             //Accordion Nav
             jQuery('.mainNav').navAccordion({
                 expandButtonText: '<i class="fa fa-plus"></i>',  //Text inside of buttons can be HTML
                 collapseButtonText: '<i class="fa fa-minus"></i>'
             },
                 function () {
                     console.log('Callback')
                 });
         });
     </script>--%>



    <style>
        .tobbar_icons {
            background-color: #000 !important;
            color: #fff !important;
            padding: 5px 0px 5px 0px !important;
        }

            .tobbar_icons .fa {
                font-size: 18px;
            }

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



        .shopping-bag {
            right: 74px !important;
        }

        .sub-menu-brand {
            /*            right: 220px !important;
*/ right: 328px !important;
            left: unset !important;
            margin-right: -220%;
            margin-left: 0px;
        }

        .header-nav .nav > li .mega-menu.sub-menu {
            left: 288px;
        }

        .sub-menu-brand li {
            width: 20% !important;
        }

        .modal.newpop-up .modal-header {
            max-width: 55%;
        }

        .header-nav .nav > li .mega-menu.sub-menu {
            box-shadow: 0 0 40px rgb(0 0 0 / 20%) !important;
            left: 288px;
        }

        /*.top-banner-sec {
            background: <%=strBackgroundColor %>;
            background: linear-gradient(to right, <%=strBackgroundColor%> 8%, <%=strGradient%> 18%, <%=strAnimationColo%> 33%);
            color: <%=strTxtColor%>;
        }*/
        .top-banner-sec {
            background: #fbe4c2;
            color: #332f34;
        }


        @media only screen and (min-width: 320px) and (max-width: 767px) {
            .modal.newpop-up .modal-body {
                padding: 25px;
                margin: 0px !important;
                max-width: 100%;
            }

            .site-header.center .logo-header img {
                width: 100% !important;
                margin-left: -5px;
            }
        }
    </style>

    <%--<script src="/js/jquery-1.12.0.min.js"></script>--%>


    <script src="https://cdn.useinfluence.co/static/influence-analytics.js?trackingId=INF-1n6vypkgdzya0f" async></script>
    <style>
        .ui-menu.ui-widget.ui-widget-content.ui-autocomplete.ui-front {
            z-index: 99999;
        }

        .ui-menu-item .ui-state-active:hover {
            background: #fff;
            color: #333;
            border: none !important;
        }

        #ntheader {
            height: auto;
        }

        .p {
            color: #000 !important;
        }

        .SearchBoxImage {
            height: 50px !important;
            width: auto !important;
        }

        .ui-state-active {
            border-radius: unset !important;
            background: unset !important;
            color: #000 !important;
        }

        .ftr-img1 {
            margin-right: 15px;
        }

        .ftrimgs img {
            width: 100px;
        }

        .ftrimgs {
            margin-bottom: 20px;
            margin-top: -10px;
        }

        .imgssl {
            width: 180px;
        }
    </style>
    <!-- Facebook Pixel Code -->


    <!-- End Facebook Pixel Code -->

    <style>
        .payNowWrap {
            padding: 25px;
            background: #f7f7f7;
            border-radius: 10px;
            margin: 50px 0;
        }

            .payNowWrap ul {
                list-style: none;
            }

                .payNowWrap ul li {
                    display: flex;
                    align-items: center;
                    margin-bottom: 20px;
                }

                    .payNowWrap ul li .title {
                        margin-right: 10px;
                        font-weight: 600;
                        color: #000;
                    }

                    .payNowWrap ul li .inputDiv input {
                        padding: 5px;
                        line-height: unset;
                        height: unset;
                        background: #f7f7f7;
                        border: unset;
                    }

        .tp-login-btn {
            border-radius: 5px;
        }

        .payNowWrap ul li .title {
            width: 25%;
        }
        .payNowWrap ul li .inputDiv input{
            max-width:100%;
        }

        @media only screen and (min-width:320px) and (max-width:767px) {
            .payNowWrap ul li .title {
                width: 40%;
                font-size:12px;
            }

            .payNowWrap ul li .inputDiv {
                width: 60%;
                font-size:12px;

            }
        }

        @media only screen and (min-width:768px) and (max-width:991px) {
            .payNowWrap ul li .title {
                width: 40%;
            }

            .payNowWrap ul li .inputDiv {
                width: 60%;
            }
        }

        @media only screen and (min-width:992px) and (max-width:1200px) {
            .payNowWrap ul li .title {
                width: 35%;
            }

            .payNowWrap ul li .inputDiv {
                width: 65%;
            }
        }
    </style>
    <script>

        window.onload = function () {
            var d = new Date().getTime();
            document.getElementById("tid").value = d;
        };
</script>
</head>

<body id="bg">
    <%--<script>!function (p, n, o) { if (!(o = n.getElementById("brz-external-popup"))) return (o = n.createElement("script")).async = 1, o.id = "brz-external-popup", o.src = "https://s3.amazonaws.com/brizy.cloud/popups/popup.js", o.onload = e, void n.body.appendChild(o); function e(n, e) { p.brzExternalPopup ? p.brzExternalPopup("https://pomegranate4015742.brizy.site") : (n = o.onload, o.onload = function () { n(), p.brzExternalPopup("https://pomegranate4015742.brizy.site") }) } e() }(window, document);</script>--%>

    <!-- Google Tag Manager (noscript) -->
    <noscript>
        <iframe src="https://www.googletagmanager.com/ns.html?id=GTM-522NQFP"
            height="0" width="0" style="display: none; visibility: hidden"></iframe>
    </noscript>
    <!-- End Google Tag Manager (noscript) -->

    <div class="top-banner-sec" id="myDiv" runat="server">
        <div class="container-fluid">
            <div class="row">
                <div class="col-md-12">
                    <div class="inner text-center">
                        <p><%=strOfferText %> : <span id="demo"></span></p>
                    </div>
                    <div class="close-sec">
                        <a onclick="document.getElementById('myDiv').style.display='none'" role="button" class="close">x</a>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--<div class="top-banner-sec" id="myDiv" runat="server">
                <div class="container-fluid">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="inner text-center">
                    <p><%=strOfferText %> : <span id="demo"></span></p>
                            </div>
                        <div class="close-sec">
                        <a onclick="document.getElementById('myDiv').style.display='none'"  role="button" class="close">x</a>
                        </div>
                            </div>
                    </div>
                </div>
            </div>--%>
    <div class="page-wraper">

        <header class="site-header header center mo-left main-mp-menu" style="background: #fff">
            <div class="sticky-header main-bar-wraper navbar-expand-lg" style="">
                <%--<div class="main-bar clearfix ">--%>
                <div>
                    <div class="site-header header mo-left dark1 main-mstrpage" style="background: #fff!important">
                        <div class="sticky-header main-bar-wraper navbar-expand-lg">
                            <div class="main-bar clearfix ">
                                <div class="container-fluid clearfix w-85">
                                    <div class="row">
                                        <div class="mob-view col-md-12">
                                            <div class="license-sec text-center">
                                                <div class="fsssi-logo-sec">
                                                    <img src="/images/fssai-logo.png" alt="fssai" />
                                                </div>
                                                <p class="mb-0"><strong>License Number:</strong> 21223009000196</p>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-5 plr-5">
                                            <div class="d-flex logo-psec">
                                                <div class="logo-header mostion">
                                                    <a href="/" class="dez-page">
                                                        <%--                                                        <img src="/images/healthcare-logo.png" alt="HealthCareBeauty">--%>
                                                        <img src="/images/blogimgs/healthcarebeauty-logo.png" alt="Healthcarebeauty" />
                                                    </a>
                                                </div>
                                                <div class="desk-view d-flex align-items-center">
                                                    <div class="fsssi-logo-sec">
                                                        <img src="/images/fssai-logo.png" alt="fssai" />
                                                    </div>
                                                    <div class="license-sec">
                                                        <p>
                                                            <strong>License Number:</strong><br />
                                                            21223009000196
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-md-3 col-7 mob-headbtns hidden-lg hidden-md hidden-sm">

                                            <%--<a class="white-color" href="/contact-us.aspx">
                                                    <div class="quick-enquiry ptb15">Quick Enquiry </div>
                                                </a>--%>
                                            <div class="d-flex align-items-center justify-content-end mob-iso-logos">
                                                <div class="iso-logo">
                                                    <img src="/images/iso.png" alt="iso" />
                                                </div>
                                                <div class="iso-logo iso-logo-1">
                                                    <img src="/images/iso-9001.png" alt="iso" />
                                                </div>
                                              <%--  <a href="https://play.google.com/store/apps/details?id=com.nextwebi.healthcarebeauty" class="mob-app" target="_blank">
                                                    <i class="ti-mobile"></i>Get App
                                                </a>--%>
                                            </div>
                                        </div>
                                        <div class="col-md-8">
                                            <div class="right-div">
                                                <div class="row">
                                                    <div class="col-md-5 col-sm-6">
                                                        <div class="header-info new-tel-sec">

                                                            <ul>
                                                                <li>
                                                                    <img src="/images/blogimgs/phone-2-new.png" alt="Alternate Text" class="img-responsive" /></li>
                                                                <li><a href="tel:+918960443238">+91 8960443238 </a>
                                                                    <br />
                                                                    <span class="cal">WhatsApp & Call (24x7)</span>
                                                                </li>
                                                            </ul>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-7 col-sm-6">
                                                        <div class="row">
                                                            <div class="only-mob-menu col-2 hidden-lg">
                                                                <%--  <button class="navbar-toggler collapsed navicon justify-content-end" type="button" data-toggle="collapse" data-target="#navbarNavDropdown1" aria-controls="navbarNavDropdown1" aria-expanded="false" aria-label="Toggle navigation">
                                                                        <span></span>
                                                                        <span></span>
                                                                        <span></span>
                                                                    </button>--%>
                                                                <div class="menu-icon-new" onclick="document.getElementById('id06').style.display='block'">
                                                                    <img src="/images/menu-icon.png" alt="Alternate Text" class="img-responsive" />
                                                                </div>
                                                            </div>
                                                            <div class="col-md-7 hidden-xs pr-0">
                                                                <div class="row">
                                                                    <div class="col-lg-8">
                                                                        <%--   <a href="/contact-us.aspx">
                                                                        <div class="quick-enquiry ptb15">Quick Enquiry </div>
                                                                    </a>--%>
                                                                        <div class="d-flex align-items-center justify-content-center">
                                                                            <div class="iso-logo">
                                                                                <img src="/images/iso.png" alt="Alternate Text" />
                                                                            </div>
                                                                            <div class="iso-logo iso-logo-1">
                                                                                <img src="/images/iso-9001.png" alt="Alternate Text" />
                                                                            </div>
                                                                        </div>


                                                                    </div>
                                                                   <%-- <div class="col-lg-4 pl-0 pr-0">
                                                                        <a href="https://play.google.com/store/apps/details?id=com.nextwebi.healthcarebeauty" class="mob-app" target="_blank">
                                                                            <i class="ti-mobile"></i>Get App
                                                                        </a>
                                                                    </div>--%>
                                                                </div>
                                                                <!-- nav toggle button -->

                                                            </div>


                                                            <div class="col-md-5 col-10 pl-0">
                                                                <div class="header-icons">
                                                                    <ul>

                                                                        <li onclick="document.getElementById('id01').style.display='block'">
                                                                            <div class="search-btn">
                                                                                <img src="/images/search.png" alt="Search" />
                                                                            </div>
                                                                        </li>
                                                                        <li>
                                                                            <div class="cart-btn">
                                                                                <a style="color: #193829!important; font-size: 20px; letter-spacing: -1px" href="/cart.aspx">
                                                                                    <img src="/images/shopping-cart.png" alt="Shopping Cart" />
                                                                                    (<span class="cartqty1" style="color: #193829;">0</span>)</a>
                                                                            </div>
                                                                        </li>
                                                                    </ul>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="header-nav navbar-collapse desk-menu collapse justify-content-end" id="navbarNavDropdown" style="background: #000000">

                        <ul class="nav navbar-nav">
                            <li class="active"><a href="javascript:void();">Categories <i class="fa fa-chevron-down"></i></a>
                                <ul class="mega-menu sub-menu">
                                    <%=strTags %>
                                    <%--<li>
                                            <p><a href='#' class='dez-page'>Weight Gain Products</a></p>
                                            <p><a href="#" class="dez-page">Weight Loss Products</a></p>
                                            <p><a href="#" class="dez-page">Anti Ageing products</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Soap</a></p>
                                        </li>
                                        <li>

                                            <p><a href="#" class="dez-page">Skin Whitening Glutathione Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Vitamin C Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Ascorbic Acid Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Alpha T Acid Pills</a></p>

                                        </li>
                                        <li>
                                            <p><a href="#" class="dez-page">Skin Whitening Glutathione Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Vitamin C Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Ascorbic Acid Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Alpha T Acid Pills</a></p>

                                        </li>
                                        <li>

                                            <p><a href="#" class="dez-page">Skin Whitening Glutathione Injection</a></p>
                                            <p><a href="#" class="dez-page">Anti Aging Injection</a></p>
                                            <p><a href="#" class="dez-page">Anti oxidant Injections</a></p>

                                        </li>--%>
                                </ul>
                            </li>
                            <li><a href="/Skin-Whitening-Products">Skin Whitening Products <i class="fa fa-chevron-down"></i></a>
                                <%=strSkinCare %>
                            </li>
                            <li><a href="/weight-management">Weight Management <i class="fa fa-chevron-down"></i></a>
                                <%=strHealthCare %>
                            </li>
                            <li id="displaywell" runat="server"><a href="/wellness-products">Wellness Products <i class="fa fa-chevron-down"></i></a>
                                <%=strWellness %>
                            </li>
                            <%--  <li><a href="/Supplements">Supplements <i class="fa fa-chevron-down"></i></a>
                                    <%=strSupplements %>
                                </li>--%>
                            <li><a href="/Injections">Injections <i class="fa fa-chevron-down"></i></a>
                                <%=strInjections %>
                            </li>
                            <%-- <li><a href="javascript:void();">By Brands <i class="fa fa-chevron-down"></i></a>
                                    <%=strByBrands %>
                                </li>--%>
                            <li class=""><a href="javascript:void();">By Brands <i class="fa fa-chevron-down"></i></a>
                                <ul class="mega-menu sub-menu sub-menu-brand">
                                    <%=strByBrands %>
                                    <%--<li>
                                            <p><a href='#' class='dez-page'>Weight Gain Products</a></p>
                                            <p><a href="#" class="dez-page">Weight Loss Products</a></p>
                                            <p><a href="#" class="dez-page">Anti Ageing products</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Soap</a></p>
                                        </li>
                                        <li>

                                            <p><a href="#" class="dez-page">Skin Whitening Glutathione Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Vitamin C Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Ascorbic Acid Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Alpha T Acid Pills</a></p>

                                        </li>
                                        <li>
                                            <p><a href="#" class="dez-page">Skin Whitening Glutathione Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Vitamin C Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Ascorbic Acid Pills</a></p>
                                            <p><a href="#" class="dez-page">Skin Whitening Alpha T Acid Pills</a></p>

                                        </li>
                                        <li>

                                            <p><a href="#" class="dez-page">Skin Whitening Glutathione Injection</a></p>
                                            <p><a href="#" class="dez-page">Anti Aging Injection</a></p>
                                            <p><a href="#" class="dez-page">Anti oxidant Injections</a></p>

                                        </li>--%>
                                </ul>
                            </li>
                        </ul>
                    </div>

                    <div class="clearfix"></div>


                    <div id="id06" class="modal modal1">
                        <div class="modal-content1 animate" id="sign-in-5">
                            <div class="container-fluid">
                                <div class="imgcontainer">
                                    <span class="close close1 closeData" title="Close">&times;</span>

                                </div>
                                <div class="col-md-3 signin-5 new-signin-5 home-1" style="height: 100%">

                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="dlab-tabs product-description tabs-site-button">
                                                <ul class="nav nav-tabs ">
                                                    <li><a data-toggle="tab" href="#new-11" class="active">Categories</a></li>
                                                    <li><a data-toggle="tab" href="#new-22">Brands</a></li>

                                                </ul>

                                                <div class="tab-content">
                                                    <div id="new-11" class="tab-pane active">
                                                        <div class="row">
                                                            <div class="accordion no-gap" id="accordion-new-0">
                                                                <div class="panel">
                                                                    <div class="acod-head">
                                                                        <h6 class="acod-title">
                                                                            <a href="#" data-toggle="collapse" data-target="#faq-new-58" class="collapsed" aria-expanded="false">Categories</a> </h6>
                                                                    </div>
                                                                    <div id="faq-new-58" class="acod-body collapse" data-parent="#accordion-new-0" style="">
                                                                        <div class="acod-content">

                                                                            <ul class="mega-menu sub-menu ex4">
                                                                                <%=strTags %>
                                                                            </ul>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="panel">
                                                                    <div class="acod-head">
                                                                        <h6 class="acod-title">
                                                                            <a href="#" data-toggle="collapse" data-target="#faq-new-59" class="collapsed" aria-expanded="false">Skin Whitening Products</a> </h6>
                                                                    </div>
                                                                    <div id="faq-new-59" class="acod-body collapse" data-parent="#accordion-new-0" style="">
                                                                        <div class="acod-content">
                                                                            <ul class="mega-menu sub-menu">
                                                                                <li>
                                                                                    <p><%=strSkinCare %></p>
                                                                                </li>
                                                                            </ul>

                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="panel">
                                                                    <div class="acod-head">
                                                                        <h6 class="acod-title">
                                                                            <a href="#" data-toggle="collapse" data-target="#faq-new-60" class="collapsed" aria-expanded="false">Weight Management</a> </h6>
                                                                    </div>
                                                                    <div id="faq-new-60" class="acod-body collapse" data-parent="#accordion-new-0" style="">
                                                                        <div class="acod-content">
                                                                            <ul class="mega-menu sub-menu">
                                                                                <li>
                                                                                    <p><%=strHealthCare %></p>
                                                                                </li>
                                                                            </ul>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="panel" id="displaywellmobile" runat="server">
                                                                    <div class="acod-head">
                                                                        <h6 class="acod-title">
                                                                            <a href="#" data-toggle="collapse" data-target="#faq-new-61" class="collapsed" aria-expanded="false">Wellness Products</a> </h6>
                                                                    </div>
                                                                    <div id="faq-new-61" class="acod-body collapse" data-parent="#accordion-new-0" style="">
                                                                        <div class="acod-content">
                                                                            <ul class="mega-menu sub-menu">
                                                                                <li>
                                                                                    <p><%=strWellness %></p>
                                                                                </li>
                                                                            </ul>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="panel">
                                                                    <div class="acod-head">
                                                                        <h6 class="acod-title">
                                                                            <a href="#" data-toggle="collapse" data-target="#faq-new-62" class="collapsed" aria-expanded="false">Injections</a> </h6>
                                                                    </div>
                                                                    <div id="faq-new-62" class="acod-body collapse" data-parent="#accordion-new-0" style="">
                                                                        <div class="acod-content">
                                                                            <ul class="mega-menu sub-menu">
                                                                                <li>
                                                                                    <p><%=strInjections %></p>
                                                                                </li>
                                                                            </ul>
                                                                        </div>
                                                                    </div>
                                                                </div>


                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div id="new-22" class="tab-pane">
                                                        <div class="row">
                                                            <ul class="mega-menu sub-menu sub-menu-brand ex3">
                                                                <%--<li><a><%=strByBrands %></a></li>--%>
                                                                <%=strByBrands %>
                                                            </ul>
                                                        </div>
                                                    </div>



                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>


                            </div>

                        </div>

                    </div>
                    <!-- main nav -->
                    <%--<div class="header-nav navbar-collapse mobile-menu collapse justify-content-end" id="navbarNavDropdown1" style="background: #2b2a2a">
                            <div class="row " style="display: -webkit-box !important;">
                                                <div class="col-md-12">
                                                    <div class="dlab-tabs product-description tabs-site-button">
                                                        <ul class="nav nav-tabs ">
                                                            <li><a data-toggle="tab" href="#11d" class="active">Categories</a></li>
                                                            <li><a data-toggle="tab" href="#22w">Brands</a></li>
                                                           </ul>

                                                        <div class="tab-content">
                                                            <div id="11d" class="tab-pane active">
                                                                <div class="row ex4">
                                                                    <div class="accordion no-gap" id="accordion-new">
                                                                            <div class="panel"> 
                                                                                <div class="acod-head">
                                                                                    <h6 class="acod-title">
                                                                                        <a href="#" data-toggle="collapse" data-target="#faq-new-1" class="collapsed" aria-expanded="false">Categories</a> </h6>
                                                                                </div>
                                                                                <div id="faq-new-1" class="acod-body collapse" data-parent="#accordion-new" style="">
                                                                                    <div class="acod-content">
                                                                  
                                                                                        <ul class="mega-menu sub-menu">
                                        <%=strTags %>
                                        
                                    </ul>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                        <div class="panel"> 
                                                                            <div class="acod-head">
                                                                                    <h6 class="acod-title">
                                                                                        <a href="#" data-toggle="collapse" data-target="#faq-new-2" class="collapsed" aria-expanded="false">Skin Whitening Products</a> </h6>
                                                                                </div>
                                                                                <div id="faq-new-2" class="acod-body collapse" data-parent="#accordion-new" style="">
                                                                                    <div class="acod-content">
                                                                                           <ul class="mega-menu sub-menu">
                                        <li>
                                                                                       <p> <%=strSkinCare %></p>
                                            </li>
                                                                                               </ul>

                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                        <div class="panel"> 
                                                                            <div class="acod-head">
                                                                                    <h6 class="acod-title">
                                                                                        <a href="#" data-toggle="collapse" data-target="#faq-new-3" class="collapsed" aria-expanded="false">Health Care Products</a> </h6>
                                                                                </div>
                                                                                <div id="faq-new-3" class="acod-body collapse" data-parent="#accordion-new" style="">
                                                                                    <div class="acod-content">
                                                                                                  <ul class="mega-menu sub-menu">
                                        <li>
                                                                                        <p><%=strHealthCare %></p>
                                            </li>
                                                                                                      </ul>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                        <div class="panel">
                                                                            <div class="acod-head">
                                                                                    <h6 class="acod-title">
                                                                                        <a href="#" data-toggle="collapse" data-target="#faq-new-4" class="collapsed" aria-expanded="false">Supplements</a> </h6>
                                                                                </div>
                                                                                <div id="faq-new-4" class="acod-body collapse" data-parent="#accordion-new" style="">
                                                                                    <div class="acod-content">
                                                                                         <ul class="mega-menu sub-menu">
                                                                                            <li>
                                                                                        <p><%=strSupplements %></p>
                                                                                                 </li>
                                                                                                      </ul>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                        <div class="panel"> 
                                                                            <div class="acod-head">
                                                                                    <h6 class="acod-title">
                                                                                        <a href="#" data-toggle="collapse" data-target="#faq-new-5" class="collapsed" aria-expanded="false">Injections</a> </h6>
                                                                                </div>
                                                                                <div id="faq-new-5" class="acod-body collapse" data-parent="#accordion-new" style="">
                                                                                    <div class="acod-content">
                                                                                        <ul class="mega-menu sub-menu">
                                                                                            <li>
                                                                                        <p><%=strInjections %></p>
                                                                                                </li>
                                                                                                      </ul>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                      
                                                                            
                                                                        </div>
                                                                </div>
                                                            </div>
                                                            <div id="22w" class="tab-pane">
                                                                <div class="row ex3">
                                                                    <div class="col-md-8">
                                                                        <div class="accordion alpha-sec no-gap" id="accordion1" >
                                                                                      <ul class="mega-menu sub-menu sub-menu-brand ex3">
                                       <li> <p><%=strByBrands %></p></li>
                                      
                                    </ul>


                                                                         
                                                                           
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            


                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                            <%--<ul class="nav navbar-nav">
                                <li class="active"><a href="javascript:void();">Categories <i class="fa fa-chevron-down"></i></a>
                                    <ul class="mega-menu sub-menu">
                                        <%=strTags %>
                                       
                                    </ul>
                                </li>
                                <li><a href="/Skin-Whitening-Products">Skin Whitening Products <i class="fa fa-chevron-down"></i></a>
                                    <%=strSkinCare %>
                                </li>
                                <li><a href="/Health-Care-Products">Health Care Products <i class="fa fa-chevron-down"></i></a>
                                    <%=strHealthCare %>
                                </li>
                                <li><a href="/Supplements">Supplements <i class="fa fa-chevron-down"></i></a>
                                    <%=strSupplements %>
                                </li>
                                <li><a href="/Injections">Injections <i class="fa fa-chevron-down"></i></a>
                                    <%=strInjections %>
                                </li>
                           
                                <li class=""><a href="javascript:void();">By Brands <i class="fa fa-chevron-down"></i></a>
                                    <ul class="mega-menu sub-menu sub-menu-brand">
                                        <%=strByBrands %>
                                      
                                    </ul>
                                </li>
                            </ul>
                        </div>--%>
                </div>
            </div>
        </header>


        <div class="alert-success" id="success-alert" style="position: fixed; z-index: 999999999; width: 100%; top: 0; display: none">
            <button type="button" class="close" data-dismiss="alert">x</button>
            <p id="Successmessage" style="padding: 10px; text-align: center; margin-bottom: 0px"><strong>Success! </strong>Product added to your cart successfully.</p>
        </div>
        <div class="container mt-100" style="margin-top: 50px;">
            <form method="post" name="customerData" action="paymentrequest.aspx">

                <div class="container">
                    <div class="widget-content widget-content-area">

                        <div class="row justify-content-center">
                            <div class="col-lg-6">
                                <div class="payNowWrap">
                                    <h3 class="mb-3">Order Details </h3>
                                    <ul>
                                        <li style="display: none;">
                                            <div class="title">
                                                Tid :
                                            </div>
                                            <div class="inputDiv">
                                                <input readonly="readonly" type="text" name="tid" id="tid" value="" />
                                            </div>
                                        </li>
                                        <li style="display: none;">
                                            <div class="title">
                                                Merchant Id	:
                                            </div>
                                            <div class="inputDiv">
                                                <input type="text" readonly="readonly" name="merchant_id" value="<%=StrMarchentId %>" />
                                            </div>
                                        </li>
                                        <li style="display: none;">
                                            <div class="title">
                                                Order Id :
                                            </div>
                                            <div class="inputDiv">
                                                <input type="text" readonly="readonly" name="order_id" value="<%=StrOrderId %>" />
                                            </div>
                                        </li>
                                        <li>
                                            <div class="title">
                                                Amount &#8377;  :
                                            </div>
                                            <div class="inputDiv">
                                                <input type="text" readonly="readonly" name="amount" value="<%=StrAmount %>" />
                                            </div>
                                        </li>


                                        <li>
                                            <div class="title">
                                                Currency :
                                            </div>
                                            <div class="inputDiv">
                                                <input type="text" readonly="readonly" name="currency" value="INR" />
                                            </div>
                                        </li>
                                        <li style="display: none;">
                                            <div class="title">
                                                Redirect URL	
                                            </div>
                                            <div class="inputDiv">
                                                <input type="text" readonly="readonly" name="redirect_url" value="/paymentresponse.aspx" />

                                            </div>
                                        </li>
                                        <li style="display: none;">
                                            <div class="title">
                                                Cancel URL	
                                            </div>
                                            <div class="inputDiv">
                                                <input type="text" readonly="readonly" name="redirect_url" value="/paymentresponse.aspx" />

                                            </div>

                                        </li>
                                        <li style="display: none;">
                                            <div class="title">
                                                Language
                                            </div>
                                            <div class="inputDiv">
                                                <input type="text" readonly="readonly" name="language" value="EN" />

                                            </div>

                                        </li>
                                        <%=StrBillingAddress %>
                                    </ul>
                                    <ul style="display: none;"><%=StrShippinginfo %></ul>
                                    <div class="text-end">
                                        <input type="submit" class="site-button" value="Pay Now">
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="table-responsive mb-4 mt-4" style="display: none;">


                            <%--  <table class="hideinfo">
                           

                      
                              <tr> <td>Shipping Name	:</td><td> <input type='text' name='delivery_name' value='Chaplin' /></td></tr>
        <tr><td>Shipping Address	:</td> <td><input type='text' name='delivery_address' value='room no.701 near bus stand' /></td></tr>
        <tr><td>shipping City	:</td><td> <input type='text' name='delivery_city' value='Hyderabad' /></td> </tr>
        <tr> <td>shipping State	:</td><td>  <input type='text' name='delivery_state' value='Andhra' /></td> </tr>
        <tr> <td>shipping Zip	:</td> <td><input type='text' name='delivery_zip' value='425001' /></td></tr>
        <tr> <td>shipping Country	:</td><td> <input type='text' name='delivery_country' value='India' /></td></tr>
        <tr> <td>Shipping Tel	:</td><td> <input type='text' name='delivery_tel' value='9896226054' /></td> </tr>
                            
                             <tr>
            <td>Merchant Param1	:</td>
            <td>
                <input type="text" name="merchant_param1" value="additional Info." /></td>
        </tr>
        <tr>
            <td>Merchant Param2	:</td>
            <td>
                <input type="text" name="merchant_param2" value="additional Info." /></td>
        </tr>
        <tr>
            <td>Merchant Param3	:</td>
            <td>
                <input type="text" name="merchant_param3" value="additional Info." /></td>
        </tr>
        <tr>
            <td>Merchant Param4	:</td>
            <td>
                <input type="text" name="merchant_param4" value="additional Info." /></td>
        </tr>
        <tr>
            <td>Merchant Param5	:</td>
            <td>
                <input type="text" name="merchant_param5" value="additional Info." /></td>
        </tr>

                            <tr>
                                <td colspan="2">Payment information:</td>
                            </tr>
                            <tr>
                                <td>Payment Option: </td>
                                <td>
                                    <input class="payOption" type="radio" name="payment_option" value="OPTCRDC">Credit Card
	         	  	
                <input class="payOption" type="radio" name="payment_option" value="OPTDBCRD">Debit Card 
                <br />
                                    <input class="payOption" type="radio" name="payment_option" value="OPTNBK">Net Banking 
	         	  	
                <input class="payOption" type="radio" name="payment_option" value="OPTCASHC">Cash Card
                <br />
                                    <input class="payOption" type="radio" name="payment_option" value="OPTMOBP">Mobile Payments
	         	  	
                <input class="payOption" type="radio" name="payment_option" value="OPTEMI">EMI
	         	  	
                <input class="payOption" type="radio" name="payment_option" value="OPTWLT">Wallet
	         	   </td>
                            </tr>

                            <!-- EMI section start -->

                            <tr>
                                <td colspan="2">
                                    <div id="emi_div" style="display: none">
                                        <table border="1" width="100%">
                                            <tr>
                                                <td colspan="2">EMI Section </td>
                                            </tr>
                                            <tr>
                                                <td>Emi plan id: </td>
                                                <td>
                                                    <input readonly="readonly" type="text" id="emi_plan_id" name="emi_plan_id" value="" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Emi tenure id: </td>
                                                <td>
                                                    <input readonly="readonly" type="text" id="emi_tenure_id" name="emi_tenure_id" value="" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Pay Through</td>
                                                <td>
                                                    <select name="emi_banks" id="emi_banks">
                                                    </select>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <div id="emi_duration" class="span12">
                                                        <span class="span12 content-text emiDetails">EMI Duration</span>
                                                        <table id="emi_tbl" cellpadding="0" cellspacing="0" border="1">
                                                        </table>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td id="processing_fee" colspan="2"></td>
                                            </tr>
                                        </table>
                                    </div>
                                </td>
                            </tr>
                            <!-- EMI section end -->


                            <tr>
                                <td>Card Type: </td>
                                <td>
                                    <input type="text" id="card_type" name="card_type" value="" readonly="readonly" /></td>
                            </tr>

                            <tr>
                                <td>Card Name: </td>
                                <td>
                                    <select name="card_name" id="card_name">
                                        <option value="">Select Card Name</option>
                                    </select>
                                </td>
                            </tr>

                            <tr>
                                <td>Data Accepted At </td>
                                <td>
                                    <input type="text" id="data_accept" name="data_accept" readonly="readonly" /></td>
                            </tr>

                            <tr>
                                <td>Card Number: </td>
                                <td>
                                    <input type="text" id="card_number" name="card_number" value="" />e.g. 4111111111111111 </td>
                            </tr>
                            <tr>
                                <td>Expiry Month: </td>
                                <td>
                                    <input type="text" name="expiry_month" value="" />e.g. 07 </td>
                            </tr>
                            <tr>
                                <td>Expiry Year: </td>
                                <td>
                                    <input type="text" name="expiry_year" value="" />e.g. 2027</td>
                            </tr>
                            <tr>
                                <td>CVV Number:</td>
                                <td>
                                    <input type="text" name="cvv_number" value="" />e.g. 328</td>
                            </tr>
                            <tr>
                                <td>Issuing Bank:</td>
                                <td>
                                    <input type="text" name="issuing_bank" value="" />e.g. State Bank Of India</td>
                            </tr>
                            <tr>
                                <td>Mobile Number:</td>
                                <td>
                                    <input type="text" name="mobile_number" value="" />e.g. 9770707070</td>
                            </tr>
                            <tr>
                                <td>MMID:</td>
                                <td>
                                    <input type="text" name="mm_id" value="" />e.g. 1234567</td>
                            </tr>
                            <tr>
                                <td>OTP:</td>
                                <td>
                                    <input type="text" name="otp" value="" />e.g. 123456</td>
                            </tr>
                            <tr>
                                <td>Promotions:</td>
                                <td>
                                    <select name="promo_code" id="promo_code">
                                        <option value="">All Promotions &amp; Offers</option>
                                    </select>
                                </td>
                            </tr>


                        </table>--%>
                        </div>
                    </div>

                </div>

            </form>
        </div>




        <footer class="text-uppercase footer-gray">
            <div class="footer-top bg-primary footer-bg" style="padding-top: 85px; background: #000 !important">
                <div class="container">
                    <div class="inner text-light">
                        <%--                            <div data-wow-delay="0.5s" class="container wow fadeIn" style="visibility: visible; animation-delay: 0.5s; animation-name: fadeIn;">--%>
                        <div>

                            <div class="row">
                                <div class="col-xl-3 col-lg-3 col-xs-12">
                                    <div class="widget widget_getintuch new-ftr-sec">

                                        <%--<a href="Default.aspx" class="text-center">
                                                <center><img src="/images/healthcare-logo.png" alt="Healthcare Beauty" class="img-responsive">  </center>
                                            </a>--%>

                                        <div class="text-center ssl-img">

                                            <img src="/images/ftr/ssl.png" alt="Alternate Text" class="img-responsive" />

                                        </div>
                                        <div class="first-ftr-img">
                                            <img src="/images/blogimgs/FSSAI_logo.png" alt="Alternate Text" class="img-responsive" />
                                        </div>

                                        <div class="second-ftr-img">
                                            <%-- <p>Quality Certification of Trading of Cosmetics and Pharmaceuticals Products </p>--%>
                                            <div class="iso-logo-sec">
                                                <img src="/images/iso.png" alt="Alternate Text" class="img-responsive" />
                                                <img src="/images/iso-9001.png" alt="Alternate Text" class="img-responsive" />

                                            </div>
                                        </div>
                                        <div class="payment-accept text-center">
                                            <%--<div>
                                                    <img src="images/ftr/payment-1.png" alt="payment" class="img-responsive">
                                                    <img src="images/ftr/payment-2.png" alt="payment" class="img-responsive">

                                                    <img src="images/ftr/payment-4.png" alt="payment" class="img-responsive">
                                                </div>--%>
                                            <img src="/images/blogimgs/newpaymentgateway.jpg" alt="Alternate Text" class="img-responsive" />
                                        </div>
                                    </div>


                                </div>
                                <div class="col-xl-3 col-lg-4 col-md-12 col-sm-12 footer-col-4">
                                    <div class="widget widget_getintuch">
                                        <h6 class="m-b30 text-white ">Contact us</h6>
                                        <ul>
                                            <%--<li><i class="ti-location-pin"></i><strong>address</strong>
                                                    #31, 1st floor, Chelekere Village<br />
                                                    Kalyan Nagar Near Croma Showroom, Bengaluru - 560043
                                                </li>--%>
                                            <%--<li><i class="ti-location-pin"></i><strong>address</strong>
                                                    Chelekere Village<br />
                                                    Kalyan Nagar Near Croma Showroom, Bengaluru - 560043
                                                </li>--%>
                                            <li>
                                                <i class="ti-location-pin"></i><strong>Our Authorised Dealer Network:</strong>
                                                <a>Mumbai</a>,

                                                    <a>Karnataka</a>, <a>Tamilnadu</a>, <a>Kerala</a>, <a>Maharashtra</a>, <a>Goa</a>, <a>Delhi NCR</a>, <a>West Bengal</a>, <a>Madhya Pradesh</a>.
                                            </li>
                                            <li><i class="ti-location-pin"></i><strong>Office</strong>
                                                <%--New Delhi & Mumbai --%>Bengaluru (Bangalore)
                                            </li>
                                            <li><i class="ti-mobile"></i><strong>Phone</strong><a href="tel:+918960443238" style="color: #fff;">+91 8960443238</a>
                                                <br />
                                                <a href="tel:+918904240871" style="color: #fff;">+91 8904240871</a></li>
                                            <li><i class="fa fa-whatsapp" aria-hidden="true"></i><strong>WhatsApp</strong> <a href="https://wa.me/+918960443238" target="_blank">+91 8960443238</a>
                                                <br />
                                                <a href="https://wa.me/+918904240871" target="_blank">+91 8904240871</a>
                                            </li>
                                            <%--                                                <li><i class="ti-email"></i><strong>Email</strong><a href="mailto:enquiry@healthcarebeauty.in" style="color: #fff;">enquiry@healthcarebeauty.in</a></li>--%>
                                            <li><i class="ti-email"></i><strong>Email</strong>
                                                <a href="mailto:order@healthcarebeauty.in" style="color: #fff;">order@healthcarebeauty.in</a>
                                                <br />
                                                <a href="mailto:info@healthcarebeauty.in" style="color: #fff;">info@healthcarebeauty.in</a>
                                            </li>
                                            <li class="d-none"><i class="ti-skype"></i><strong>Skype</strong><a href="skype:itsshashi001_1?call" style="color: #fff;">itsshashi001_1</a></li>

                                        </ul>
                                    </div>
                                </div>

                                <div class="col-xl-2 col-lg-2">
                                    <div class="widget widget_services border-0">
                                        <h6 class="m-b30 text-white">INFO </h6>
                                        <ul>
                                            <li><a href="/">Home </a></li>
                                            <li><a href="/about-us.aspx">About Us </a></li>
                                            <li><a href="/blogs.aspx">Blogs</a></li>
                                            <li><a href="/contact-us.aspx">Contact Us</a></li>
                                            <li><a href="/FAQ.aspx">FAQ's</a></li>
                                            <li><a href="#">Career</a></li>
                                            <li><a href="/terms-and-conditions.aspx">Terms & Condition</a></li>
                                            <li><a href="/privacy-policy.aspx">Privacy Policy</a></li>
                                            <li><a href="/sitemap.aspx">Sitemap</a></li>
                                            <li><a href="/return-and-refund-policy.aspx">Return & Refund Policy</a></li>
                                            <li><a href="/shipping-policy.aspx">Shipping Policy</a></li>
                                        </ul>
                                    </div>
                                </div>


                                <div class="col-xl-4 col-lg-4">
                                    <h6 class="m-b30 text-white ">TOP CATEGORIES</h6>
                                    <div>
                                        <p>
                                            SKIN WHITENING PRODUCTS : 
                                      <a href="/Skin-Whitening-Products/Skin-Whitening-Creams">Skin Whitening Creams</a> | 
                                    <a href="/Skin-Whitening-Products/Skin-Whitening-Soaps">Skin Whitening Soaps</a> | 
                                    <a href="/Skin-Whitening-Products/Skin-Whitening-Capsules">Skin Whitening Capsules</a>
                                        </p>
                                    </div>
                                    <div>
                                        <p>
                                            Weight Management: 
                                    <a href="/Weight-Management/Weight-Gain-Capsules">Weight Gain Capsules</a> | 
                                    <a href="/Weight-Management/Weight-Loss-Capsules">Weight Loss</a>
                                        </p>
                                    </div>
                                    <%-- <div>
                                            <p>
                                                 <a href="/Supplements">SUPPLEMENTS : </a>
                                     <a href="/Supplements/Workout-Supplements">Workout Supplements</a>
                                            </p>
                                        </div>--%>
                                    <div>
                                        <p>
                                            INJECTIONS : 
                                      <a href="/Injections/skin-Whitening-Injection">Skin Whitening Injections</a>
                                        </p>
                                    </div>

                                    <div>
                                        <div class="android-app">
                                            <h3><i class="ti-mobile"></i>Get Android App</h3>
                                            <a href="https://play.google.com/store/apps/details?id=com.nextwebi.healthcarebeauty" target="_blank">
                                                <img src="/images/google_play.png" alt="Google play img" /></a>
                                        </div>
                                        <%--                        <p style="font-size: 20px; line-height: 30px; border: 1px solid; padding: 5px 20px">
                                                Cosmetics, Derma & Health Care Products Expert

                                                <br />
                                                Shashi Kumar
                                            </p>--%>
                          <%--              <p style="font-size: 20px; line-height: 30px; border: 1px solid; padding: 5px 20px; font-weight: 600;">
                                            <a href="/covid-19-awareness" target="_blank">Covid-19 Awareness</a>
                                        </p>--%>
                                    </div>
                                    <div class="all-india">Free Delivery all over india</div>
                                    <div class="social-links mt-4">
                                        <ul class="list-inline m-a0 social-mlinks">
                                            <li><a href="https://www.facebook.com/BestHealthCareBeauty/" target="_blank" rel="noopener noreferrer" class="site-button facebook "><i class="fa fa-facebook"></i></a></li>
                                            <li><a href="https://api.whatsapp.com/send?phone=918960443238" target="_blank" rel="noopener noreferrer" class="site-button whatsapp"><i class="fa fa-whatsapp"></i></a></li>
                                            <li><a href="https://www.instagram.com/healthcarebeauty.in/" target="_blank" rel="noopener noreferrer" class="site-button instagram  "><i class="fa fa-instagram"></i></a></li>
                                            <%--                                <li><a href="https://in.pinterest.com/Healthcarebeautyofficial/" class="site-button linkedin"><i class="fa fa-pinterest"></i></a></li>--%>
                                            <li><a href="https://www.youtube.com/channel/UCaIRwaMVoXmP57emLUnJNQg" rel="noopener noreferrer" class="site-button youtube"><i class="fa fa-youtube"></i></a></li>
                                            <%--  <li><a href="#" class="site-button twitter"><i class="fa fa-twitter"></i></a></li>
                                <li><a href="#" class="site-button googleplus"><i class="fa fa-google-plus"></i></a></li>
                                                
                                            --%>
                                        </ul>
                                    </div>
                                </div>



                                <%--<div class="col-xl-2">
                                        <h6 class="m-b30 text-white ">ALL BRANDS</h6>
                                        <marquee class="brandmarque" direction = "up"><%=strBrandsFooter %>
 

</marquee>
                                        
                                    </div>--%>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix">&nbsp;</div>
            </div>

        </footer>



        <!-- footer bottom part -->
        <div class="footer-bottom bg-none" style="background-color: #222323 !important;">
            <div class="container ineer">
                <div class="row">
                    <div class="col-lg-6"><span style="float: left">Copyright &copy; 2016-<%=DateTime.Now.Year %> Healthcarebeauty. All Rights Reserved.</span> </div>


                    <div class="col-lg-6 col-md-6 col-sm-6 text-center text-md-right">
                        <div class="widget-link ">
                            <ul>
                                <li>Website Designed by<a href="https://www.nextwebi.com/" style="color: #e78a03 !important;" target="_blank"> Nextwebi</a></li>
                                <%--<li style="color: #000;">Graphics Designed by<a href="http://godstudio.co.in/" style="color: #e78a03 !important;" target="_blank"> godstudio</a></li>--%>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </div>


        <div class="footer-contact hidden-lg hidden-md hidden-sm">
            <ul>
                <li><a href="https://api.whatsapp.com/send?phone=918904240871;text=Hi%20HealthCareBeauty,%20I%20am%20looking%20for%20your%20services.Please%20contact%20me." rel="noopener noreferrer">Whatsapp</a></li>
                <%--                    <li><a href="/contact-us.aspx" id="callModal2" class="mn-has-sub">Quick Enquiry</a></li>--%>
                <li><a href="tel:+918904240871" class="mn-has-sub">Call now</a></li>

            </ul>
        </div>
        <button class="scroltop fa fa-chevron-up"></button>
        <div class="modal fade" id="largeModal" tabindex="-1" role="dialog" aria-labelledby="largeModal" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-body teammodal">
                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                        <div class="row">
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div id="id01" class="modal modal1 new-modal">

        <div class="modal-content modal-content1 animate" id="sign-in">
            <div class="container-fluid">
                <div class="imgcontainer">
                    <span onclick="document.getElementById('id01').style.display='none'" class="close close1" title="Close">&times;</span>
                </div>
                <div class="col-md-3"></div>
                <div class="col-md-4 signin" style="background: #fff; height: 100%">

                    <!-- Validation -->


                    <input type="text" id="searchTxt" class="form-control1 calendar-icon1" placeholder="Type your search here" autocomplete="off" />


                </div>
            </div>

        </div>
    </div>

    <%--  <div class="modal newpop-up main-mp-popup" id="myModal-new-1">
            <div class="modal-header">
                <a class="close" data-dismiss="modal">×</a>
               
            </div>
            <div class="modal-body">
                <div class="container">
                    <div class="row align-items-center popupbrd">
                        <div class="col-md-6">
                            <img src="/images/blogimgs/popup-img-4.png" alt="Alternate Text" class="img-responsive" />
                        </div>
                        <div class="col-md-6">
                            <div class="question-form">
                                <div class="question-text">
                                    <h3>Request a call back</h3>
                                    <hr class="new-hr-1" />
                                    <p>
                                        Share your contact details, our team will call you back and help you with product details.
                                    </p>
                                </div>
                                <div class="question-input">
                                    <div class="form-group">
                                        <div class="contect_form1">
                                            <span class="fa fa-user"></span>
                                            <span class="wpcf7-form-control-wrap user-name">
                                                <input type="text" name="user-name" value="" size="40" class="wpcf7-form-control wpcf7-text wpcf7-validates-as-required" aria-required="true" aria-invalid="false" placeholder="Your Name*" required="">
                                            </span>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <div class="contect_form1">
                                            <span class="fa fa-phone"></span>
                                            <span class="wpcf7-form-control-wrap user-mobile">
                                                <input pattern="(6|7|8|9)\d{9}" type="tel" name="user-mobile" value="" size="40" class="wpcf7-form-control wpcf7-text wpcf7-tel wpcf7-validates-as-required wpcf7-validates-as-tel" aria-required="true" aria-invalid="false" placeholder="Mobile*" required="">
                                            </span>
                                        </div>
                                    </div>

                                    <div class="form-group">
                                        <div class="contect_btn">
                                            <input type="submit" value="Submit" class="wpcf7-form-control wpcf7-submit" required="">
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
           
        </div>
      
        <script>
            $(window).load(function () {
                setTimeout(function () {
                    $('#myModal-new-1').modal('show');
                }, 8000);
            });
        </script>--%>


    <%--   
<script src="/js/jquery-1.10.2.min.js"></script>--%>
    <%-- <script src="js/navAccordion.js"></script>
    
     <script>
         jQuery(document).ready(function () {
             //Accordion Nav
             jQuery('.mainNav').navAccordion({
                 expandButtonText: '<i class="fa fa-plus"></i>',  //Text inside of buttons can be HTML
                 collapseButtonText: '<i class="fa fa-minus"></i>'
             },
                 function () {
                     console.log('Callback')
                 });
         });
     </script>--%>
    <%--   timer js starts here--%>
    <script>
        // Set the date we're counting down to
        var countDownDate = new Date("<%=eDate%>").getTime();

        // Update the count down every 1 second
        var x = setInterval(function () {
            // Get today's date and time
            var now = new Date().getTime();

            // Find the distance between now and the count down date
            var distance = countDownDate - now;

            // Time calculations for days, hours, minutes and seconds
            var days = Math.floor(distance / (1000 * 60 * 60 * 24));
            var hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
            var minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
            var seconds = Math.floor((distance % (1000 * 60)) / 1000);

            // Output the result in an element with id="demo"
            document.getElementById("demo").innerHTML = days + "d " + hours + "h "
                + minutes + "m " + seconds + "s ";

            // If the count down is over, write some text 
            if (distance < 0) {
                clearInterval(x);
                document.getElementById("demo").innerHTML = "EXPIRED";
            }
        }, 1000);
    </script>
    <%--    timer js ends here--%>





    <script src="https://code.jquery.com/jquery-2.2.4.min.js"></script>

    <%--social media plugin script

        <script src="//code.jquery.com/jquery-1.11.0.min.js"></script>

    <script type="text/javascript" src="https://cdn.jsdelivr.net/jquery.jssocials/1.4.0/jssocials.min.js"></script>

    <script type="text/javascript">
        $("#share").jsSocials({
            showLabel: false,
            showCount: false,
            shares: ["facebook", "whatsapp", "pinterest", "googleplus", "twitter"]
        });
    </script>
        social media plugin script--%>

    <script>
        $('.menu-icon-new').click(function () {
            $('body').css('overflow', 'hidden');
        });
    </script>

    <script src="/js/jquery-ui.js"></script>
    <script src="/js/MyCustom.js"></script>

    <script src="/js/lsb.js"></script>
    <script>
        $(window).load(function () {
            $.fn.lightspeedBox();
        });

    </script>
    <script>

        $(document).ready(function () {
            var submitIcon = $('.searchbox-icon');
            var inputBox = $('.searchbox-input');
            var searchBox = $('.searchbox');
            var isOpen = false;
            submitIcon.click(function () {
                if (isOpen == false) {
                    searchBox.addClass('searchbox-open');
                    inputBox.focus();
                    isOpen = true;
                } else {
                    searchBox.removeClass('searchbox-open');
                    inputBox.focusout();
                    isOpen = false;
                }
            });
            submitIcon.mouseup(function () {
                return false;
            });
            searchBox.mouseup(function () {
                return false;
            });
            $(document).mouseup(function () {
                if (isOpen == true) {
                    $('.searchbox-icon').css('display', 'block');
                    submitIcon.click();
                }
            });
        });
        function buttonUp() {
            var inputVal = $('.searchbox-input').val();
            inputVal = $.trim(inputVal).length;
            if (inputVal !== 0) {
                $('.searchbox-icon').css('display', 'none');
            } else {
                $('.searchbox-input').val('');
                $('.searchbox-icon').css('display', 'block');
            }
        }
        jQuery(document).ready(function () {



            'use strict';
            dz_rev_slider_1();



            $("#card").flip({

                axis: 'x',
                trigger: 'hover',
                reverse: true
            });
        });	/*ready*/
    </script>

    <script>
        $(document).ready(function () {
            console.log("document ready!");

            var $sticky = $('.sticky1');
            var $stickyrStopper = $('.sticky-stopper');
            if (!!$sticky.offset()) {

                var generalSidebarHeight = $sticky.innerHeight();
                var stickyTop = $sticky.offset().top;
                var stickOffset = 0;
                var stickyStopperPosition = $stickyrStopper.offset().top;
                var stopPoint = stickyStopperPosition - generalSidebarHeight - stickOffset;
                var diff = stopPoint + stickOffset;

                $(window).scroll(function () {
                    var windowTop = $(window).scrollTop();

                    if (stopPoint < windowTop) {
                        $sticky.css({ position: 'absolute', top: diff });
                    } else if (stickyTop < windowTop + stickOffset) {
                        $sticky.css({ position: 'fixed', top: stickOffset });
                    } else {
                        $sticky.css({ position: 'absolute', top: 'initial' });
                    }
                });

            }
        });
    </script>
    <script type="text/javascript">
        var modal = document.getElementById('id01');
        var modal1 = document.getElementById('id02');
        window.onclick = function (event) {
            if (event.target == modal1 || event.target == modal) {
                modal1.style.display = "none";
                modal.style.display = "none";
            }
        }
    </script>
    <script src="/js/jquery.flip.min.js"></script>
    <script src="/plugins/wow/wow.js"></script>
    <script src="/plugins/bootstrap/js/popper.min.js"></script>
    <script src="/plugins/bootstrap/js/bootstrap.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {

            //$('.nav-tabs').scrollingTabs();
        });
    </script>
    <script src="/plugins/bootstrap-select/bootstrap-select.min.js"></script>
    <script src="/plugins/bootstrap-touchspin/jquery.bootstrap-touchspin.js"></script>
    <script src="/plugins/magnific-popup/magnific-popup.js"></script>
    <script src="/plugins/counter/waypoints-min.js"></script>
    <script src="/plugins/counter/counterup.min.js"></script>
    <script src="/plugins/imagesloaded/imagesloaded.js"></script>
    <script src="/plugins/masonry/masonry-3.1.4.js"></script>
    <script src="/plugins/masonry/masonry.filter.js"></script>
    <script src="/plugins/owl-carousel/owl.carousel.js"></script>
    <script>
        $('.owl-carousel').owlCarousel({
            loop: true,
            margin: 10,
            nav: true,
            navText: [
                "<i class='fa fa-caret-left'></i>",
                "<i class='fa fa-caret-right'></i>"
            ],
            autoplay: true,
            autoplayHoverPause: true,
            responsive: {
                0: {
                    items: 1
                },
                600: {
                    items: 3
                },
                1000: {
                    items: 4
                }
            }
        })
    </script>
    <script>
        $(document).ready(function () {
            // Add smooth scrolling to all links
            //$("a").on('click', function (event) {

            //    // Make sure this.hash has a value before overriding default behavior
            //    if (this.hash !== "") {
            //        // Prevent default anchor click behavior
            //        event.preventDefault();

            //        // Store hash
            //        var hash = this.hash;

            //        // Using jQuery's animate() method to add smooth page scroll
            //        // The optional number (800) specifies the number of milliseconds it takes to scroll to the specified area
            //        $('html, body').animate({
            //            scrollTop: $(hash).offset().top
            //        }, 800, function () {

            //            // Add hash (#) to URL when done scrolling (default click behavior)
            //            window.location.hash = hash;
            //        });
            //    } // End if
            //});
        });
    </script>
    <script src="/plugins/rangeslider/rangeslider.js"></script>
    <script src="/js/custom.js"></script>
    <script src="/js/dz.carousel.js"></script>

    <script src="/js/dz.ajax.js"></script>
    <script src="/plugins/revolution/revolution/js/jquery.themepunch.tools.min.js"></script>
    <script src="/plugins/revolution/revolution/js/jquery.themepunch.revolution.min.js"></script>
    <script src="/plugins/revolution/revolution/js/extensions/revolution.extension.actions.min.js"></script>
    <script src="/plugins/revolution/revolution/js/extensions/revolution.extension.carousel.min.js"></script>
    <script src="/plugins/revolution/revolution/js/extensions/revolution.extension.kenburn.min.js"></script>
    <script src="/plugins/revolution/revolution/js/extensions/revolution.extension.layeranimation.min.js"></script>
    <script src="/plugins/revolution/revolution/js/extensions/revolution.extension.migration.min.js"></script>
    <script src="/plugins/revolution/revolution/js/extensions/revolution.extension.navigation.min.js"></script>
    <script src="/plugins/revolution/revolution/js/extensions/revolution.extension.parallax.min.js"></script>
    <script src="/plugins/revolution/revolution/js/extensions/revolution.extension.slideanims.min.js"></script>
    <script src="/plugins/revolution/revolution/js/extensions/revolution.extension.video.min.js"></script>
    <script src="/js/rev.slider.js"></script>
    <script>
        window.onpaint = handleAltImages();

        $(document.body).ready(function () {



            $("a").each(function () {
                var ele = $(this);
                var attr = ele.attr("href");
                if (typeof attr === 'undefined' || attr === false) {
                } else {
                    ele.attr("href", attr.toLowerCase());
                }
            });

        });

        $(function () {
            var projects = function (request, response) {
                var url = '<%= ResolveUrl("~/Backend.asmx/AutoComplete") %>';
                $.ajax({
                    type: 'POST',
                    url: url,
                    data: "{type:'Tl', para:'" + $("#searchTxt").val() + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    success: function (data) {
                        response(data.d);
                    },
                    error: function (error) {
                        alert('error; ' + eval(error));
                    }

                });
            };
            $("#searchTxt").autocomplete({
                minLength: 0,
                source: projects,
                focus: function (event, ui) {
                    $("#searchTxt").val(ui.item.label);
                    return false;
                },
                select: function (event, ui) {
                    window.location = ui.item.surl;
                    return false;
                }
            })
                .autocomplete("instance")._renderItem = function (ul, item) {
                    return $("<li>")
                        .append("<a><div class='li-style'><div class='left-img'><img style='width:46px;height:46px;border:1px solid#999;'  alt='Image' src='/" + item.imgurl + "'/></div><div class='right-text'>" + item.label + "</div></div><div class='clearfix'>&nbsp;</div></div></a>")
                        .appendTo(ul);
                };
        });
        $('.closeData').click(function () {

            var x = document.getElementById('bg');
            x.style.overflow = 'visible';
            var y = document.getElementById('id06');
            y.style.display = 'none';

        });

        function handleAltImages() {
            $("img").each(function () {
                var ele = $(this);
                var attr = ele.attr('alt');
                if (typeof attr === 'undefined' || attr === false || attr === "") {


                    var pathArray = ele.attr("src").split("/");
                    var fileName = pathArray[pathArray.length - 1];
                    ele.attr("alt", fileName);
                }

            });
        }
    </script>





</body>
</html>

