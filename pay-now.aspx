<%@ Page Language="C#" AutoEventWireup="true" CodeFile="pay-now.aspx.cs" Inherits="pay_now" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="p:domain_verify" content="c5bcaffca3ec2737f976266238d2ab0d" />
    <link rel="icon" href="images/favicon.jpg" type="image/x-icon" />
    <link rel="shortcut icon" type="image/x-icon" href="images/favicon.png" />
    <title>Buy Skin whitening Creams, Soaps, Injections & Pills In India</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link href='https://fonts.googleapis.com/css?family=Great Vibes' rel='stylesheet'>
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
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
    <link href="css/bootstrap.min.css" rel="stylesheet">
    <link href="/css/accordion.min.css" rel="stylesheet" />
    <script src="js/jquery-1.11.1.min.js"></script>
    <script src="js/bootstrap.min.js" defer></script>
    <%--    <script src="js/bootstrap.min.js"></script>--%>
    <!-- Global site tag (gtag.js) - Google Analytics -->
    <%--<script async src="https://www.googletagmanager.com/gtag/js?id=UA-159547541-1"></script>
    <script>
        window.dataLayer = window.dataLayer || [];
        function gtag() { dataLayer.push(arguments); }
        gtag('js', new Date());

        gtag('config', 'UA-159547541-1');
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
            right: 220px !important;
            left: unset !important;
            margin-right: -220%;
            margin-left: 0px;
        }

            .sub-menu-brand li {
                width: 20% !important;
            }

        .header-nav {
            margin-top: 0px;
        }

            .header-nav .nav > li .mega-menu {
                left: 200px;
            }

        .modal-content {
            border-radius: 6px;
        }

        .w-85 {
            width: 96%;
        }
        /* .site-header.center .logo-header img{
                margin-top: 15px;
        }*/
        @media only screen and (min-width:320px) and (max-width:767px) {
            .signin-5.signin-home {
                top: 83px !important;
            }

            .close.close1 {
                top: 32px;
            }

            .signin-5 {
                position: fixed !important;
            }
             .w-85 {
            width: 100%;
        }
        }
    </style>

    <script src="https://code.jquery.com/jquery-2.2.4.min.js"></script>
    <style>
        .divback {
            background-color: #fff;
            height: 400px;
            text-align: center;
            box-shadow: 0 2px 4px 0 rgba(0, 0, 0, 0.23), 1px 1px 0 0 hsla(0, 0%, 100%, 0.2) inset;
        }

        .paybleamt {
            font-size: 16px;
            font-weight: bold;
            padding-top: 30px;
            padding-bottom: 30px;
        }

        #rzp-button1 {
            text-align: center;
            width: 185px;
            border: 1px solid #5a4322;
            padding: 10px;
            box-shadow: 0 2px 4px 0 rgba(0, 0, 0, 0.23), 1px 1px 0 0 hsla(0, 0%, 100%, 0.2) inset;
            border-radius: 4px;
            background: #5a4322;
            color: #fff;
        }

        body {
            background-color: #c5d3d1;
        }

        .logoo {
            padding-top: 20px;
            height: 100px;
        }
    </style>
</head>
<body id="bg">
    <div class="page-wraper">
        <%--<header class="site-header header center mo-left" style="background: #fff">
            <div class="sticky-header main-bar-wraper navbar-expand-lg" style="">
                <div class="main-bar clearfix ">
                    <div class="site-header header mo-left dark1" style="background: #fff!important">
                        <div class="sticky-header main-bar-wraper navbar-expand-lg">
                            <div class="main-bar clearfix ">
                                <div class="container-fluid clearfix w-85">
                                    <div class="row">
                                        <div class="col-md-3 col-6">
                                            <div class="logo-header mostion">
                                                <a href="https://www.healthcarebeauty.in/" class="dez-page">
                                                    <img src="/images/healthcare-logo.png"  >
                                                </a>
                                            </div>
                                        </div>

                                        <div class="col-md-3 col-6 hidden-lg hidden-md hidden-sm">

                                            <a class="white-color" href="contact-us.aspx">
                                                <div class="quick-enquiry ptb15">Quick Enquiry </div>
                                            </a>
                                        </div>
                                        <div class="col-md-9">
                                            <div class="right-div">
                                                <div class="row">
                                                    <div class="col-md-7 col-sm-7">
                                                        <div class="header-info">
                                                            <ul>
                                                                <li><i class="fa fa-phone"></i><a href="tel:+918960443238 ">+91 8960443238 </a></li>
                                                                <li><i class="fa fa-envelope"></i><a href="mailto:enquiry@healthcarebeauty.in">enquiry@healthcarebeauty.in</a> </li>
                                                            </ul>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-5 col-sm-5">
                                                        <div class="row">
                                                            <div class="col-lg-2">
                                                                <button class="navbar-toggler collapsed navicon justify-content-end" type="button" data-toggle="collapse" data-target="#navbarNavDropdown" aria-controls="navbarNavDropdown" aria-expanded="false" aria-label="Toggle navigation">
                                                                    <span></span>
                                                                    <span></span>
                                                                    <span></span>
                                                                </button>
                                                            </div>
                                                            <div class="col-md-5 hidden-xs pr-0">
                                                                <a href="contact-us.aspx">
                                                                    <div class="quick-enquiry ptb15">Quick Enquiry </div>
                                                                </a>

                                                                <!-- nav toggle button -->

                                                            </div>


                                                            <div class="col-md-5 pl-0">
                                                                <div class="header-icons">
                                                                    <ul>

                                                                        <li onclick="document.getElementById('id01').style.display='block'">
                                                                            <div class="search-btn">
                                                                                <img src="images/search.png" width="20" />
                                                                            </div>
                                                                        </li>
                                                                        <li>
                                                                            <div class="cart-btn">
                                                                                <a style="color: #193829!important; font-size: 20px; letter-spacing: -1px" href="cart.aspx">
                                                                                    <img src="images/shopping-cart.png" width="20" />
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



                    <!-- main nav -->
                    <div class="header-nav navbar-collapse collapse justify-content-end" id="navbarNavDropdown" style="background: #2b2a2a">

                        <ul class="nav navbar-nav">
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
                    </div>
                </div>
            </div>
        </header>--%>

        <header class="site-header header center mo-left new-nav" style="background: #fff;">
            <div class="main-1">

                <div class="sticky-header main-bar-wraper navbar-expand-lg">

                    <%--<div class="main-bar clearfix ">--%>
                    <div>
                        <div class="site-header header mo-left dark1" style="background: #fff!important">
                            <div class="sticky-header main-bar-wraper navbar-expand-lg">
                                <div class="main-bar clearfix ">
                                    <div class="container-fluid clearfix w-85">
                                        <div class="row">
                                            <div class="mob-view col-md-12">
                                                <div class="license-sec text-center">
                                                    <div class="fsssi-logo-sec">
                                                        <img src="/images/fssai-logo.png" alt="Alternate Text" />
                                                    </div>
                                                    <p class="mb-0"><strong>License Number:</strong> 21223009000196</p>
                                                </div>
                                            </div>
                                            <div class="col-md-4 col-5 plr-5">
                                                <div class="d-flex logo-psec">
                                                    <div class="logo-header mostion">
                                                        <a href="https://www.healthcarebeauty.in/" class="dez-page">
                                                            <%--                                                        <img src="/images/healthcare-logo.png"  >--%>
                                                            <img src="/images/blogimgs/healthcarebeauty-logo.png" alt="Healthcare Beauty" />
                                                        </a>
                                                    </div>
                                                    <div class="desk-view d-flex align-items-center">
                                                        <div class="fsssi-logo-sec">
                                                            <img src="/images/fssai-logo.png" alt="Alternate Text" />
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

                                               <div class="d-flex align-items-center justify-content-center mob-iso-logos">
                                                    <div class="iso-logo">
                                                        <img src="/images/iso.png" alt="Alternate Text" />
                                                    </div>
                                                    <div class="iso-logo iso-logo-1">
                                                        <img src="/images/iso-9001.png" alt="Alternate Text" />
                                                    </div>
                                                  <%--  <a href="https://play.google.com/store/apps/details?id=com.nextwebi.healthcarebeauty" class="mob-app" target="_blank">
                                                        <i class="ti-mobile"></i>Get App
                                                    </a>--%>
                                                </div>
                                            </div>
                                            <div class="col-md-8">
                                                <div class="right-div">
                                                    <div class="row">
                                                        <div class="col-md-6 col-sm-7">
                                                            <div class="header-info new-tel-sec">
                                                              
                                                                <ul>
                                                                  
                                                                    <li>
                                                                        <img src="/images/blogimgs/phone-2-new.png" alt="Alternate Text" class="img-responsive" /></li>
                                                                    <li><a href="tel:+918960443238">+91 8960443238 </a>
                                                                        <br />
                                                                        <span class="cal">WhatsApp & Call (24x7)</span>
                                                                    </li>
                                                                </ul>
                                                                <%--<ul class="new-icons">
                                                                    <li><i class="fa fa-phone"></i> </li>
                                                                    <li><i class="fa fa-whatsapp" aria-hidden="true"></i></li>
                                                                 </ul>
                                                                <ul class="new-phone-sec">
                                                                    <li><a href="tel:+918960443238 ">+91 8960443238 </a></li>
                                                                </ul>--%>
                                                            </div>
                                                        </div>

                                                        <div class="col-md-6 col-sm-5">
                                                            <div class="row">
                                                                <div class="only-mob-menu col-2">
                                                                   
                                                                    <div class="menu-icon-new" onclick="document.getElementById('id-05').style.display='block'">
                                                                        <img src="/images/menu-icon.png" alt="Alternate Text" class="img-responsive" />
                                                                    </div>
                                                                </div>
               <div class="col-md-7 hidden-xs pr-0">
                                                                    <div class="row">
                                                                        <div class="col-lg-8">
                                                                            <%--<a href="contact-us.aspx">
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
                                                                      <%--  <div class="col-lg-4 pl-0 pr-0">
                                                                            <a href="https://play.google.com/store/apps/details?id=com.nextwebi.healthcarebeauty" class="mob-app" target="_blank">
                                                                                <i class="ti-mobile"></i>&nbsp;Get App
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
                                                                                    <img src="images/search.png" alt="search" />
                                                                                </div>
                                                                            </li>
                                                                            <li>
                                                                                <div class="cart-btn">
                                                                                    <a style="color: #193829!important; font-size: 20px; letter-spacing: -1px" href="cart.aspx">
                                                                                        <img src="images/shopping-cart.png" alt="Shopping Cart" />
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



                        <!-- main nav -->
                        <div class="header-nav navbar-collapse collapse justify-content-end" id="navbarNavDropdown" style="background: #000000">

                            <ul class="nav navbar-nav">
                                <li class="active"><a href="javascript:void();">Categories <i class="fa fa-chevron-down"></i></a>
                                    <ul class="mega-menu sub-menu">
                                        <%=strTags %>
                                    </ul>
                                </li>
                                <li><a href="/Skin-Whitening-Products">Skin Whitening Products <i class="fa fa-chevron-down"></i></a>
                                    <%=strSkinCare %>
                                </li>
                               <li><a href="/weight-management">Weight Management <i class="fa fa-chevron-down"></i></a>
                                    <%=strHealthCare %>
                                </li>
                                 <li Id="displaywell" runat="server"><a href="/wellness-products">Wellness Products <i class="fa fa-chevron-down"></i></a>
                                    <%=strWellness %>
                                </li>
                              <%--  <li><a href="/Supplements">Supplements <i class="fa fa-chevron-down"></i></a>
                                    <%=strSupplements %>
                                </li>--%>
                                <li><a href="/Injections">Injections <i class="fa fa-chevron-down"></i></a>
                                    <%=strInjections %>
                                </li>
                                <li class=""><a href="javascript:void();">By Brands <i class="fa fa-chevron-down"></i></a>
                                    <ul class="mega-menu sub-menu sub-menu-brand">
                                        <%=strByBrands %>
                                    </ul>
                                </li>
                            </ul>
                        </div>
                        <div class="clearfix"></div>





                        <div id="id-05" class="modal modal1">
                            <div class="modal-content1 animate" id="sign-in-5">
                                <div class="container-fluid">
                                    <div class="imgcontainer">
                                        <%--                                    <span onclick="document.getElementById('id05').style.display='none'" class="close close1" title="Close">&times;</span> --%>

                                        <span class="close close1 closeData" title="Close">&times;</span>


                                    </div>
                                    <div class="col-md-3 signin-5 signin-home" style="height: 100%">

                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="dlab-tabs product-description tabs-site-button">
                                                    <ul class="nav nav-tabs ">
                                                        <li><a data-toggle="tab" href="#new-1" class="active">Categories</a></li>
                                                        <li><a data-toggle="tab" href="#new-2">Brands</a></li>

                                                    </ul>

                                                    <div class="tab-content">
                                                        <div id="new-1" class="tab-pane active">
                                                            <div class="row">

                                                                <nav class="mainNav">
                                                                    <ul>
                                                                        <li><a>Categories</a>

                                                                            <ul class="sub-menu ex5">
                                                                                <%=strTags %>
                                                                            </ul>
                                                                            <%--<ul class="sub-menu ex5">
                                                                                    <li>
                                                                                        <p><a href="/Category/Skin-Whitening-Night-Cream" class="dez-page">Skin Whitening Night Cream</a></p>
                                                                                        <p><a href="/Category/Skin-Whitening-Glutathione-Injection" class="dez-page">Skin Whitening Glutathione Injection</a></p>
                                                                                        <p><a href="/Category/Anti-oxidant-Injections" class="dez-page">Anti oxidant Injections</a></p>
                                                                                        <p><a href="/Category/Anti-Aging-Injection" class="dez-page">Anti Aging Injection</a></p>
                                                                                        <p><a href="/Category/Skin-Whitening-Alpha-T-Acid-Pills" class="dez-page">Skin Whitening Alpha T Acid Pills</a></p>
                                                                                        <p><a href="/Category/Skin-Whitening-Ascorbic-Acid-Pills" class="dez-page">Skin Whitening Ascorbic Acid Pills</a></p>
                                                                                        <p><a href="/Category/Skin-Whitening-Vitamin-C-Pills" class="dez-page">Skin Whitening Vitamin C Pills</a></p>


                                                                                        <p><a href="/Category/Skin-Whitening-Glutathione-Pills" class="dez-page">Skin Whitening Glutathione Pills</a></p>
                                                                                        <p><a href="/Category/Anti-Ageing-products" class="dez-page">Anti Ageing products</a></p>
                                                                                        <p><a href="/Category/Skin-Whitening-Soap" class="dez-page">Skin Whitening Soap</a></p>
                                                                                        <p><a href="/Category/Weight-Loss-Products" class="dez-page">Weight Loss Products</a></p>
                                                                                        <p><a href="/Category/Weight-Gain-Products" class="dez-page">Weight Gain Products</a></p>
                                                                                        <p><a href="/Category/Vitamin-C-Injection" class="dez-page">Vitamin C Injection</a></p>
                                                                                        <p><a href="/Category/Collagen-Injection" class="dez-page">Collagen Injection</a></p>


                                                                                        <p><a href="/Category/Placenta-Extract-" class="dez-page">Placenta Extract </a></p>
                                                                                        <p><a href="/Category/Therapy-Injection" class="dez-page">Therapy Injection</a></p>
                                                                                        <p><a href="/Category/Weight-Loss-Injection" class="dez-page">Weight Loss Injection</a></p>
                                                                                        <p><a href="/Category/Thioctic-Acid-" class="dez-page">Thioctic Acid </a></p>
                                                                                        <p><a href="/Category/Luthione-Glutathione-" class="dez-page">Luthione Glutathione </a></p>
                                                                                        <p><a href="/Category/Workout-Supplements" class="dez-page">Workout Supplements</a></p>
                                                                                        <p><a href="/Category/Vitamin-C-Capsule" class="dez-page">Vitamin C Capsule</a></p>


                                                                                        <p><a href="/Category/Glutathione-Capsule" class="dez-page">Glutathione Capsule</a></p>
                                                                                        <p><a href="/Category/Glutathione-Softgels" class="dez-page">Glutathione Softgels</a></p>
                                                                                        <p><a href="/Category/Skin-Whitening-Capsule" class="dez-page">Skin Whitening Capsule</a></p>
                                                                                        <p><a href="/Category/Skin-Whitening-Pills" class="dez-page">Skin Whitening Pills</a></p>
                                                                                    </li>


                                                                                </ul>--%>
                                                                        </li>

                                                                        <li><a>Skin Whitening Products</a>
                                                                            <%=strSkinCare %>
                                                                                
                                                                        </li>

                                                                        <li><a>Weight Management</a>
                                                                            <%=strHealthCare %>
                                                                            <%--<ul class="sub-menu">
                                                                                    <li>
                                                                                        <p><a href="/Health-Care-Products/Weight-Gain-Capsules" class="dez-page">Weight Gain Capsules</a></p>
                                                                                        <p><a href="/Health-Care-Products/Weight-Loss-Capsules" class="dez-page">Weight Loss Capsules</a></p>
                                                                                    </li>

                                                                                </ul>--%>
                                                                        </li>
                                                                       
                                                                       

                                                                        <li><a>Injections</a>
                                                                            <%=strInjections %>
                                                                            <%--<ul class="sub-menu left">
                                                                                    <li>
                                                                                        <p><a href="/Injections/Skin-Whitening-Injection" class="dez-page">Skin Whitening Injection</a></p>

                                                                                    </li>
                                                                                </ul>--%>
                                                                        </li>
                                                                    </ul>
                                                                </nav>


                                                            </div>
                                                        </div>
                                                        <div id="new-2" class="tab-pane">
                                                            <div class="row">
                                                                <ul class="mega-menu sub-menu sub-menu-brand ex3">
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



                    </div>
                </div>

            </div>


        </header>


        <div class="alert-success" id="success-alert" style="position: fixed; z-index: 999999999; width: 100%; top: 0; display: none">
            <button type="button" class="close" data-dismiss="alert">x</button>
            <p id="Successmessage" style="padding: 10px; text-align: center; margin-bottom: 0px"><strong>Success! </strong>Product added to your cart successfully.</p>
        </div>

        <div class="page-content bg-grey">
            <div class="section-full content-inner" style="background: #f5f5f5;">
                <!-- Product -->
                <div class="container">
                    <div>
                        <div class="shop-form row p-t30 ">
                            <div class="col-lg-8 col-md-12 col-sm-12 m-b30">
                                <div class="checkout-heading">
                                    <div class="">
                                        Pay Now
                                    </div>

                                </div>
                                <div class="checkout-details" style="width: 100%">
                                    <div class="checkout-details-in price-details">


                                        <div class="row w100">
                                            <div class="col-lg-3 col-md-3">
                                                <p>
                                                    Price
                                                

                                                </p>
                                            </div>
                                            <div class="col-md-3 col-md-3">
                                                <p>
                                                    <i class='fa fa-inr'></i>
                                                    <%=strSubtotal %>
                                                </p>
                                            </div>

                                        </div>
                                        <div class="clearfix"></div>
                                        <div class="row w100">
                                            <div class="col-lg-3 col-md-3">
                                                <p>Delivery Charges</p>
                                            </div>
                                            <div class="col-md-3 col-md-3">
                                                <p>
                                                    <i class='fa fa-inr'></i>
                                                    <%=strShipping %>
                                                </p>
                                            </div>
                                        </div>

                                        <div class="row w100">
                                            <div class="col-lg-3 col-md-3">
                                                <p>Coupon Discount</p>
                                            </div>
                                            <div class="col-md-3 col-md-3">
                                                <p>
                                                    <i class='fa fa-inr'></i>
                                                    <%=strDiscount %>
                                                </p>
                                            </div>
                                        </div>
                                        <div class="row w100">
                                            <div class="col-lg-3 col-md-3">
                                                <p>Total Amount</p>
                                            </div>
                                            <div class="col-md-3 col-md-3">
                                                <p>
                                                    <i class='fa fa-inr'></i>
                                                    <%=strFinalPrice %>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="checkout-details-in amount-payable">
                                        <div class="row w100">
                                            <div class="col-lg-12">
                                                <div class="row w100">
                                                    <div class="col-lg-3">
                                                        <p>Amount Payable</p>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <p>
                                                            <i class='fa fa-inr'></i>
                                                            <%=paybleAmount %>
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="checkout-details-in amount-payable">
                                        <div class="row w100">
                                            <div class="col-lg-12">
                                                <div class="row w100">

                                                    <div class="col-lg-12 col-md-12">
                                                        <%--<form action="payment_status.aspx" method="post">
                                                            <input type="hidden" value="<%=Request.QueryString["o"]%>" name="orderIdd" />
                                                            <input type="hidden" value="<%=buyerAmount %>" name="buyerAmount" />
                                                            <input type="hidden" value="" id="razorpay_payment_id" name="razorpay_payment_id" />
                                                            <input type="hidden" value="" name="razorpay_order_id" id="razorpay_order_id" />
                                                            <input type="hidden" value="" name="razorpay_signature" id="razorpay_signature" />
                                                            <input type="submit" id="btnSubmit" style="display:none;"  />

                                                            <button id="rzp-button1">Pay</button>
                                                            <script src="https://checkout.razorpay.com/v1/checkout.js"></script>
                                                            <script>
                                                                var options = {
                                                                    "key": "rzp_live_fdLBVg2qORT29J", // Enter the Key ID generated from the Dashboard
                                                                    "amount": "<%=buyerAmount %>", // Amount is in currency subunits. Default currency is INR. Hence, 50000 refers to 50000 paise
                                                                    "currency": "INR",
                                                                    "name": "HealthCareBeauty",
                                                                    "description": "HealthCareBeauty Order",
                                                                    "image": "https://www.healthcarebeauty.in/images/blogimgs/healthcarebeauty-logo.png",
                                                                    "order_id": "<%=orderIdd%>", //This is a sample Order ID. Pass the `id` obtained in the response of Step 1
                                                                    "handler": function (response) {

                                                                        document.getElementById('razorpay_payment_id').value = response.razorpay_payment_id;
                                                                        document.getElementById('razorpay_order_id').value = response.razorpay_order_id;
                                                                        document.getElementById('razorpay_signature').value = response.razorpay_signature;
                                                                        document.getElementById('btnSubmit').click(); 
                                                                    },
                                                                    "prefill": {
                                                                        "name": "<%=buyerName%>",
                                                                        "email": "<%=buyerEmail%>",
                                                                        "contact": "<%=BuyerMobile%>"
                                                                    },
                                                                    "notes": {
                                                                        "address": "Healthcare Beauty"
                                                                    },
                                                                    "theme": {
                                                                        "color": "#3399cc"
                                                                    }
                                                                };
                                                                var rzp1 = new Razorpay(options);
                                                                rzp1.on('payment.failed', function (response) {
                                                                    //alert(response.error.code);
                                                                    //alert(response.error.description);
                                                                    //alert(response.error.source);
                                                                    //alert(response.error.step);
                                                                    //alert(response.error.reason);
                                                                    //alert(response.error.metadata.order_id);
                                                                    //alert(response.error.metadata.payment_id);
                                                                });
                                                                document.getElementById('rzp-button1').onclick = function (e) {
                                                                    rzp1.open();
                                                                    e.preventDefault();
                                                                }
                                                            </script>
                                                            <script src="js/jquery-1.12.0.min.js"></script>
                                                            <script>
                                                                $(document).ready(function () {
                                                                    $("#rzp-button1").click();
                                                                });
                                                            </script>
                                                        </form>--%>
                                                        <form action="payment_status.aspx" method="post">
                                                            <input type="hidden" value="<%=Request.QueryString["o"]%>" name="orderIdd" />
                                                            <input type="hidden" value="<%=buyerAmount %>" name="buyerAmount" />
                                                            <script
                                                                src="https://checkout.razorpay.com/v1/checkout.js"
                                                                data-key="rzp_live_fdLBVg2qORT29J"
                                                                data-amount="<%=buyerAmount %>"
                                                                data-name="Healthcarebeauty"
                                                                data-description="Healthcarebeauty Order"
                                                                data-order_id="<%=orderIdd%>"
                                                                data-image="https://www.healthcarebeauty.in/images/favicon.png"
                                                                data-prefill.name="<%=buyerName%>"
                                                                data-prefill.email="<%=buyerEmail%>"
                                                                data-prefill.contact="<%=BuyerMobile%>"
                                                                data-theme.color="#F37254"></script>
                                                            <input type="hidden" value="Hidden Element" id="btnSubmit" name="hidden" />
                                                            <script src="js/jquery-1.12.0.min.js"></script>
                                                            <script>
                                                                $(document).ready(function () {
                                                                    $(".razorpay-payment-button").click();
                                                                });
                                                            </script>
                                                        </form>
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










        <footer class="text-uppercase footer-gray">
            <div class="footer-top bg-primary footer-bg" style="padding-top: 40px; background: #000 !important">
                <div class="container">
                    <div class="inner text-light">
                        <div>
                            <div class="row">
                                <div class="col-xl-3 col-lg-3 col-xs-12">
                                    <div class="widget widget_getintuch new-ftr-sec">



                                        <div class="text-center ssl-img">

                                            <img src="/images/ftr/ssl.png" alt="Alternate Text" class="img-responsive" />

                                        </div>
                                        <div class="first-ftr-img">
                                            <img src="/images/blogimgs/FSSAI_logo.png" alt="Alternate Text" class="img-responsive" />
                                        </div>
                                        <div class="second-ftr-img">
                                                <%--<p>Quality Certification of Trading of Cosmetics and Pharmaceuticals Products </p>--%>
                                                <div class="iso-logo-sec">
                                                    <img src="/images/iso.png" alt="Alternate Text" class="img-responsive"/>
                                                    <img src="/images/iso-9001.png" alt="Alternate Text" class="img-responsive" />
                                               
                                                    </div>
                                            </div>
                                        <div class="payment-accept text-center">

                                            <img src="/images/blogimgs/newpaymentgateway.jpg" alt="Alternate Text" class="img-responsive" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-xl-3 col-lg-4 col-md-12 col-sm-12 footer-col-4 ">
                                    <div class="widget widget_getintuch">
                                        <h6 class="m-b30 text-white ">Contact us</h6>
                                        <ul>

                                            <li>
                                                <i class="ti-location-pin"></i><strong>Our Authorised Dealer Network:</strong>
                                                <a>Mumbai</a>,

                                                    <a>Karnataka</a>, <a>Tamilnadu</a>, <a>Kerala</a>, <a>Maharashtra</a>, <a>Goa</a>, <a>Delhi NCR</a>, <a>West Bengal</a>, <a>Madhya Pradesh</a>.
                                            </li>
                                            <li><i class="ti-location-pin"></i><strong>Branch Offices</strong>
                                                New Delhi & Mumbai 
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

                                <div class="col-xl-2 col-lg-5">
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
                                        </ul>
                                    </div>
                                </div>


                                <div class="col-xl-4">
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
                                            SUPPLEMENTS : 
                                     <a href="Supplements/Workout-Supplements">Workout Supplements</a>
                                        </p>
                                    </div>--%>
                                    <div>
                                        <p>
                                            INJECTIONS : 
                                     <a href="Injections/skin-Whitening-Injection">Skin Whitening Injections</a>
                                        </p>
                                    </div>

                                    <div>

                               <%--         <p style="font-size: 20px; line-height: 30px; border: 1px solid; padding: 5px 20px; font-weight: 600;">
                                            <a href="/covid-19-awareness" target="_blank">Covid-19 Awareness</a>
                                        </p>--%>
                                    </div>
                                    <div class="all-india">Free Delivery all over in india</div>

                                    <div class="social-links mt-4">
                                        <ul class="list-inline m-a0 social-mlinks">
                                            <li><a href="https://www.facebook.com/BestHealthCareBeauty/" target="_blank" rel="noopener noreferrer" class="site-button facebook "><i class="fa fa-facebook"></i></a></li>
                                            <li><a href="https://api.whatsapp.com/send?phone=918960443238" target="_blank" rel="noopener noreferrer" class="site-button whatsapp"><i class="fa fa-whatsapp"></i></a></li>
                                            <li><a href="https://www.instagram.com/healthcarebeauty.in/" target="_blank" rel="noopener noreferrer" class="site-button instagram  "><i class="fa fa-instagram"></i></a></li>
                                            <li><a href="https://www.youtube.com/channel/UCaIRwaMVoXmP57emLUnJNQg" rel="noopener noreferrer" class="site-button youtube"><i class="fa fa-youtube"></i></a></li>
                                        </ul>
                                    </div>
                                </div>




                            </div>


                        </div>
                    </div>
                </div>
            </div>

        </footer>
        <div class="footer-bottom bg-none" style="background-color: #353839 !important;">
            <div class="container ineer">
                <div class="row">
                    <div class="col-lg-6"><span style="float: left">Copyright &copy; 2020-2021 HealthCareBeauty. All Rights Reserved.</span> </div>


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
                <li><a href="tel:+918904240871" class="mn-has-sub">Call now</a></li>


            </ul>
        </div>


        <button class="scroltop fa fa-chevron-up"></button>
        <div class="modal fade" id="largeModal" tabindex="-1" role="dialog" aria-labelledby="largeModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-body teammodal">
                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                        <div class="row">
                            <div class="col-md-3 pr-0">
                                <img   src="img/pic1.jpg">
                                <p style="line-height: 17px; margin-top: 10px;">
                                    David Matin<br>
                                    <small>Student</small>
                                </p>
                            </div>
                            <div class="col-md-9">
                                <p>Lorem ipsum dolor sit amet, consectetur adipiscing elit. Curabitur pellentesque neque eget diam posuere porta. Quisque ut nulla at nunc vehicula lacinia. Proin adipiscing porta tellus, ut feugiat nibh adipiscing sit amet. In eu justo a felis faucibus ornare vel id metus. Vestibulum ante ipsum primis in faucibus.</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="id01" class="modal modal1">

            <div class="modal-content modal-content1 animate" action="" id="sign-in">
                <div class="container-fluid">
                    <div class="imgcontainer">
                        <span onclick="document.getElementById('id01').style.display='none'" class="close close1" title="Close">&times;</span>
                    </div>
                    <div class="col-md-3"></div>
                    <div class="col-md-4 signin" style="background: #fff; height: 100%">

                        <!-- Validation -->


                        <input type="text" id="searchTxt" class="form-control1 calendar-icon1" placeholder="Type your search here" />


                    </div>
                </div>

            </div>
        </div>
    </div>
    <script src="js/jquery-1.12.0.min.js"></script>
    <script src="js/navAccordion.js"></script>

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
    </script>
    <script>
        $('.menu-icon-new').click(function () {
            $('body').css('overflow', 'hidden');
        });
        $('.closeData').click(function () {

            var x = document.getElementById('bg');
            x.style.overflow = 'visible';
            var y = document.getElementById('id-05');
            y.style.display = 'none';

        });
    </script>


    <script src="js/jquery-ui.js"></script>
    <script src="js/MyCustom.js"></script>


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
    <script>
        window.onpaint = handleAltImages();

        $(document.body).ready(function () {

            $("img").each(function () {
                var ele = $(this);
                var attr = ele.attr('alt');
                if (typeof attr === 'undefined' || attr === false || attr === "") {
                    var pathArray = ele.attr("src").split("/");
                    var fileName = pathArray[pathArray.length - 1];
                    ele.attr("alt", fileName);
                }

            });
            $("a").each(function () {
                var ele = $(this);
                var attr = ele.attr("href");
                if (typeof attr === 'undefined' || attr === false) {
                } else {
                    ele.attr("href", attr.toLowerCase());
                }
            });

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
