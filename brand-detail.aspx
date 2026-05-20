<%@ Page Title="" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="brand-detail.aspx.cs" Inherits="product_detail_brnd" %>

<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>--%>
<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <asp:PlaceHolder ID="MetaPlaceHolder" runat="server"></asp:PlaceHolder>

    <script type="application/ld+json">
{
  "@context": "https://schema.org/", 
  "@type": "Product", 
  "name": "<%=strProductName %>",
  "image": "<%=strPImage %>",
  "description": "<%=Strmetadesc %>",
  "brand": "<%=StrBrand %>",
  "sku": "<%=strProductId %>",
  "offers": {
    "@type": "Offer",
    "url": "<%=Request.Url.ToString() %>",
    "priceCurrency": "INR",
    "price": "<%=strDiscount %>",
    "priceValidUntil": "2024-10-12",
    "availability": "https://schema.org/InStock",
    "itemCondition": "https://schema.org/NewCondition"
  },
  "aggregateRating": {
    "@type": "AggregateRating",
    "ratingValue": "4.8",
    "bestRating": "5",
    "worstRating": "3.5",
    "ratingCount": "<%=strRatingCount %>"
  },
  "review": {
    "@type": "Review",
    "name": "Rashi",
           "reviewRating": {
            "@type": "Rating",
            "ratingValue": "5"
           },
    "reviewBody": "Very effective <%=strProductName %>, I got very good result after using this. Thank you Healthcarebeauty.",
    "datePublished": "2020-02-03",
    "author": {"@type": "Person", "name": "Rashi"},
    "publisher": {"@type": "Organization", "name": "Shashi"}
  }
}
    </script>

    <script type='application/ld+json'>
{
"@context": "https://schema.org",
"@type": "BreadcrumbList",
"itemListElement": [{
  "@type": "ListItem",
  "position": 1,
  "name": "Home",
  "item": "https://www.healthcarebeauty.in"
},{
  "@type": "ListItem",
  "position": 2,
  "name": "<%=strBrandnCat %>",
  "item": "https://www.healthcarebeauty.in/<%=strBrandnSubCatUrl %>"
},{
  "@type": "ListItem",
  "position": 3,
  "name": "<%=strProductName %>",
  "item": "https://www.healthcarebeauty.in<%=Request.Url.PathAndQuery %>"
} ]
}
    </script>
      <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style>
        .mar-bm {
            margin-bottom: 10px;
            /*text-align: right;*/
            text-align: left;
        }

        ol.comment-list li.comment .comment-body:before, ol.comment-list li.comment .comment-body:after {
            border-style: none;
        }

        #1d {
            margin-top: 100px;
        }

        .rating {
            display: inline-block;
            /*width: 100%;*/
        }

        .review-list .text {
            clear: both;
        }

        .review-list {
            border: 1px solid #eeeeee;
            margin-bottom: 20px;
            overflow: auto;
            padding: 10px;
        }

        .rating_star {
            font-size: 0pt;
            width: 20px;
            height: 20px;
            margin: 0px;
            padding: 0px;
            cursor: pointer;
            display: block;
            background-repeat: no-repeat;
        }

        .rating_filled {
            background-image: url(/img/filled_star.png);
        }

        .rating_empty {
            background-image: url(/img/empty_star1.png);
        }

        .footer-contact.hidden-lg.hidden-md.hidden-sm {
            display: none !important;
        }

        @media only screen and (min-width:320px) and (max-width:767px) {
            .all-india {
                text-align: right;
            }
        }
    </style>
    <style>
        .btn-quantity.style-1 .input-group-btn-vertical button:first-child {
            top: 0px;
        }

        .btn-quantity.style-1 .input-group-btn-vertical button:last-child {
            top: 0px;
        }

        .btn-quantity.style-1 input {
            width: 100%
        }

        .btn-quantity.style-1 {
            width: 110px;
        }

        ul.nav.nav-tabs li a {
            height: 49px;
        }

        .is-fixed .main-bar {
            position: relative;
            box-shadow: none;
        }

        header {
            background: #fff !important
        }

        .is-fixed .top-bar {
            left: 0;
            position: fixed;
            top: 0;
            width: 100%;
            z-index: 999;
        }

        ul.left-slide.one1.navigation li {
            margin-bottom: 10px;
            width: 70px;
        }

        .sticky-top, .sticky-top > .side-bar {
            position: sticky;
            position: -webkit-sticky;
            top: 190px !important;
        }

        @media only screen and (min-width: 677px) {
            .hidden-xs {
                display: block;
            }
        }

        .pricetxt i {
            background-color: #e18151;
            border-radius: 2px;
            color: #ffffff;
            display: inline-block;
            font-size: 12px;
            font-style: normal;
            line-height: 12px;
            margin: 0 0 0 10px;
            padding: 6px 10px 5px;
            position: relative;
            top: -5px;
        }
    </style>
    <style>
        @media only screen and (min-width:320px) and (max-width:767px) {
            .wtsapp2 {
                display: none;
            }
        }
    </style>

    <script src="https://cdn.razorpay.com/widgets/affordability/affordability.js">
    </script>
    <script> 
        const key = "rzp_live_fdLBVg2qORT29J";
        const amount = <%=strDiscount %>;
        window.onload = function () {
            const widgetConfig = {
                "key": key,
                "amount": amount,
            };
            const rzpAffordabilitySuite = new RazorpayAffordabilitySuite(widgetConfig);
            rzpAffordabilitySuite.render();
        }
    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="sc1" runat="server"></asp:ScriptManager>
    <section class="m-t-90 pdetail">
        <div class="section-full content-inner bg-white" style="background: #FFF!important;">
            <div class="breadcrumb-part">
                <div class="container">
                    <div class="row">
                        <div class="col-md-12">
                            <ul>
                                <li><a href="https://www.healthcarebeauty.in">Home <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                                </span></a></li>
                                <li><a href="/<%=strBrandnCatUrl %>"><%=strBrandnCat %> <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                                </span></a></li>
                                <li><a href="/<%=strBrandnSubCatUrl %>"><%=strBrandnSubCat %> <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                                </span></a></li>
                                <li><%=strProductName %></li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container">
                <div class="row" >
                    <div class="col-lg-12 order-1 order-lg-2">

                        <div class="product-details-inner mt-5">
                            <div class="row" >
                                <div class="col-lg-6">
                                    <div class="row" >
                                        <div class="mob-head">
                                            <center>
                                        <h1 class="text-dark"><%=strProductName %></h1>
                                                 </center>
                                        </div>
                                        <%=strImg %>
                                        <%--<div class="col-md-3 hidden-xs">
                                        <div class="cart sticky-top">
                                            <ul class="left-slide  one1 navigation">
                                                <li class=" " id="mainNav">
                                                    <a href="#sectiona" class="active1">
                                                        <img src="/images/face-mask/9.jpg" /></a>
                                                </li>
                                                <li>
                                                    <a href="#sectiona1" class="">
                                                        <img src="/images/face-mask/1.jpg" /></a>
                                                </li>
                                                <li>
                                                    <a href="#sectiona2" class="">
                                                        <img src="/images/face-mask/10.jpg" /></a>
                                                </li>
                                                <li>
                                                    <a href="#sectiona3" class="">
                                                        <img src="/images/face-mask/2.jpg" /></a>
                                                </li>
                                                <li>
                                                    <a href="#sectiona4" class="">
                                                        <img src="/images/face-mask/5.jpg" /></a>
                                                </li>
                                                <li>
                                                    <a href="#sectiona5" class="">
                                                        <img src="/images/face-mask/12.jpg" /></a>
                                                </li>
                                            </ul>
                                        </div>
                                    </div>
                                    <div class="col-md-9 gallery">
                                        <ul class="left-slide navigation hidden-xs">
                                            <li id="sectiona" class="page-section">
                                                <a href="/images/face-mask/9.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/9.jpg"></a>
                                            </li>
                                            <li id="sectiona1" class="page-section">

                                                <a href="/images/face-mask/1.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/1.jpg" /></a>

                                            </li>
                                            <li id="sectiona2" class="page-section">

                                                <a href="/images/face-mask/10.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/10.jpg" /></a>

                                            </li>
                                            <li id="sectiona3" class="page-section">

                                                <a href="/images/face-mask/2.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/2.jpg" /></a>

                                            </li>
                                            <li id="sectiona4" class="page-section">

                                                <a href="/images/face-mask/5.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/5.jpg" /></a>

                                            </li>
                                            <li id="sectiona5" class="page-section">

                                                <a href="/images/face-mask/12.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/12.jpg" /></a>

                                            </li>
                                        </ul>
                                        <ul class="left-slide navigation hidden-md owl-carousel">
                                            <li class="page-section">
                                                <a href="/images/face-mask/9.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/9.jpg"></a>
                                            </li>
                                            <li class="page-section">

                                                <a href="/images/face-mask/1.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/1.jpg" /></a>

                                            </li>
                                            <li class="page-section">

                                                <a href="/images/face-mask/10.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/10.jpg" /></a>

                                            </li>
                                            <li class="page-section">

                                                <a href="/images/face-mask/2.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/2.jpg" /></a>

                                            </li>
                                            <li class="page-section">

                                                <a href="/images/face-mask/5.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/5.jpg" /></a>

                                            </li>
                                            <li class="page-section">

                                                <a href="/images/face-mask/12.jpg" class="lsb-preview draggable" data-lsb-group="header">
                                                    <img src="/images/face-mask/12.jpg" /></a>

                                            </li>
                                        </ul>
                                    </div>--%>
                                    </div>
                                </div>
                                <%-- <%=strProducts %>--%>
                                <div class="col-lg-6 col-md-6 new-pdsec">
                                    <div class="cart sticky-top">
                                        <div class="desk-head">
                                            <h1><%=strProductName %></h1>
                                        </div>
                                        <p class="m-b10"><%=strShortDesc %>.</p>
                                        <div class="dlab-divider bg-gray tb15"><i class="icon-dot c-square"></i></div>
                                        <div class='shop-item-tage'>
                                            <span style='color: forestgreen;'><%=strStock %></span> <span class="prd-id"><%=strProductCode %></span>
                                        </div>
                                        <div class="new-offer">
                                            <p><i class="fa fa-tag" aria-hidden="true"></i>&nbsp; <b>Offer :</b> Use Coupon code <span class="offer-code">GET100 </span>OFF while checkout and get additional 100 Rs discount, Applicable for Today Only.</p>
                                        </div>
                                        <div class="relative">
                                            <h4 class="m-tb10 pricetxt" style="color: #111"><del style="font-size: 18px; color: #6b6b6b;">Rs. <%=strActual %></del> Rs. <%=strDiscount %> <i><%=strPercentage %> Off</i></h4>
                                            <a href="#3h">
                                                <div class="shop-item-rating">
                                                    <span class="rating-bx">
                                                        <i class="fa fa-star"></i>
                                                        <i class="fa fa-star"></i>
                                                        <i class="fa fa-star"></i>
                                                        <i class="fa fa-star"></i>
                                                        <i class="fa fa-star-half-o"></i>
                                                    </span>
                                                    <span>4.5 Rating</span>
                                                </div>
                                            </a>
                                        </div>
                                        <%--  <div id="razorpay-affordability-widget"> </div>--%>
                                        <div class="shop-item-tage margint-25">
                                            <span>Tags : </span><%=strTags %>
                                            <%-- <a href="#">Face Mask,</a>
                                            <a href="#">Skin Care</a>--%>
                                        </div>

                                        <%--<div class='shop-item-tage'>
                                            <span>Product Weight : </span>
                                            <a class="product-weight"><%=strWeight %></a>
                                        </div>--%>
                                        <div class='shop-item-tage'>
                                            <span>Product Contain :</span>
                                            <asp:DropDownList ID="idPriceDrop" Width="200" Height="25px" OnSelectedIndexChanged="idPriceDrop_SelectedIndexChanged" AutoPostBack="true" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="dlab-divider bg-gray tb15"><i class="icon-dot c-square"></i></div>
                                        <div class="row" style="width: 100%">

                                            <div class="m-b30 col-lg-6 col-md-6 pincode-sec">
                                                <h6 style="color: green !important;">Free Door Delivery in All Over India</h6>
                                                <div class="zip-div row d-none">
                                                    <div class="col-lg-8">
                                                        <input name="pincode" type="text" id="pincode" placeholder="Delivery pincode" class="form-control">
                                                    </div>
                                                    <div class="col-lg-4">
                                                        <input type="submit" value="Check" class="site-button">
                                                    </div>
                                                    <div class="col-lg-12">
                                                        <span>Enter pincode to check delivery availability.</span>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="m-b30 col-lg-6 col-md-5">
                                                <h6>Select quantity</h6>
                                                <div class="">
                                                    <div class="col-md-6 col-lg-6 ">
                                                        <div class="quantity btn-quantity style-1">
                                                            <input id="PQ_<%=strPId %>" class="qty" type="text" value="1" />
                                                            <span class="input-group-btn-vertical newpplus">
                                                                <button type="button" class="btn btn-default bootstrap-touchspin-up pplus" id='PP_<%=strPId %>'><i class="ti-plus"></i></button>
                                                                <button type="button" class="btn btn-default bootstrap-touchspin-down pminus" id='PM_<%=strPId %>'><i class="ti-minus"></i></button>
                                                            </span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <%=strCart %>
                                        <div class="alt-prds" id="idAltProducts" runat="server">
                                            <a href="#11altProd" class="site-button radius-no">View Alternative Product</a>
                                        </div>
                                        <br />
                                        <%--   <div class="share-social">
                                            <span class="share-1"><b>Share this on:</b></span>
                                            <div id="share"></div>
                                             <div class="share-youtube">
                                                <a href="https://www.youtube.com/channel/UCaIRwaMVoXmP57emLUnJNQg" class="youtube"><i class="fa fa-youtube"></i></a>
                                            </div> 
                                        </div>--%>

                                        <div class="chat-whtaup">
                                            <div class="f-row center"><a class="mb-md askonwtsapp" href="https://api.whatsapp.com/send?phone=918904240871&text=Hi Admin i need this product <%=Request.Url.ToString() %>" target="_blank" rel="noopener noreferrer"><i class="fa fa-whatsapp margin-r-5"></i>&nbsp;<span>Order on whatsapp</span></a> </div>
                                        </div>
                                        <%--<button class="site-button radius-no cartitem" id='<%=strPId %>'><i class="ti-shopping-cart"></i>Add To Cart</button>--%>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <section class="new-icon-sec">
                <div class="container">
                    <div class="row">

                        <div class="col-md-2 col-sm-6 col-6 sec-isec">
                            <div class="row align-items-center d-flex">
                                <div class="col-md-4 icon-1">
                                    <img src="/images/icons/genuine-new-1.png" alt="Genuine" class="img-responsive">
                                    <%--                                <img src="/images/icons/100%genuine.png" alt="team" class="img-responsive">--%>
                                </div>
                                <div class="col-md-8">
                                    <%--                                    <p>100% Genuine Products</p>--%>
                                    <p>100% guarantee of Genuine Products</p>

                                </div>
                            </div>

                        </div>

                        <div class="col-md-2 col-sm-6 col-6 sec-isec">
                            <div class="row align-items-center d-flex">
                                <div class="col-md-4">
                                    <img src="/images/icons/fda-2.png" alt="FDA" class="img-responsive">
                                </div>
                                <div class="col-md-8">
                                    <p>FDA Approved</p>

                                </div>
                            </div>
                        </div>
                        <div class="col-md-2 col-sm-6 col-6 sec-isec">
                            <div class="row align-items-center d-flex">
                                <div class="col-md-4 icon-1">
                                    <img src="/images/icons/gmp-new-1.png" alt="GMP approved" class="img-responsive">
                                </div>
                                <div class="col-md-8">
                                    <p>GMP Approved</p>

                                </div>
                            </div>
                        </div>

                        <div class="col-md-2 col-sm-6 col-6 sec-isec">
                            <div class="row align-items-center d-flex">
                                <div class="col-md-4 icon-1">
                                    <img src="/images/icons/fssai.png" alt="GMP approved" class="img-responsive">
                                </div>
                                <div class="col-md-8">
                                    <p>FSSAI Approved</p>

                                </div>
                            </div>
                        </div>
                        <div class="col-md-2 col-sm-6 col-6 sec-isec">
                            <div class="row align-items-center d-flex">
                                <div class="col-md-4 icon-1">
                                    <img src="/images/icons/iso.png" alt="GMP approved" class="img-responsive">
                                </div>
                                <div class="col-md-8">
                                    <p>Quality Certification</p>

                                </div>
                            </div>
                        </div>
                        <div class="col-md-2 col-sm-6 col-6 sec-isec">
                            <div class="row align-items-center d-flex">
                                <div class="col-md-4">
                                    <img src="/images/icons/free-delivery-new.png" alt="free-delivery" class="img-responsive">
                                </div>
                                <div class="col-md-8">
                                    <p>Free Delivery All Over India</p>

                                </div>
                            </div>
                        </div>
                    </div>

                </div>
            </section>
            <section class="review-sec-1">
                <div class="container">
                    <div class="row" >
                        <div class="col-lg-12 order-1 order-lg-2">
                            <div class="product-details-reviews pt-98 pt-lg-90 pt-md-90 pt-sm-44 pb-0 ">
                                <div class="row" >
                                    <div class="col-lg-12">
                                        <div class="product-review-info">
                                            <div class="row" >
                                                <div class="col-md-12">
                                                    <div class="dlab-tabs product-description tabs-site-button">
                                                        <ul class="nav nav-tabs ">
                                                            <li><a data-toggle="tab" href="#1d" class="active"><i class="fa fa-newspaper-o" aria-hidden="true"></i>Product Description</a></li>
                                                            <li><a href="#4w"><i class="fa fa-certificate" aria-hidden="true"></i>How to Use</a></li>

                                                            <li><a href="#2w"><i class="fa fa-certificate" aria-hidden="true"></i>FAQ's</a></li>
                                                            <li><a href="#3h"><i class="fa fa-hourglass-half" aria-hidden="true"></i>Reviews</a></li>
                                                            <%--   <li><a data-toggle="tab" href="#4p"><i class="fa fa-product-hunt" aria-hidden="true"></i>Product Facts</a></li>
                                                            <li><a data-toggle="tab" href="#5q"><i class="fa fa-ravelry"></i>Quality Promise.</a></li>--%>
                                                        </ul>

                                                        <div class="tab-content">
                                                            <div id="1d" class="tab-pane active">
                                                                <%=strDesc %>
                                                            </div>
                                                            <%--   <div  class="tab-pane">
                                                            </div>
                                                            <div  class="tab-pane">
                                                            </div>--%>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="4w">
                                    <div class="col-md-12">
                                        <h2>How To Use</h2>
                                        <div class="accordion no-gap">
                                            <%=strHowToUse %>
                                            <%--<p>e lines.</p>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="2w">
                                    <div class="col-md-12">
                                        <h2>FAQs</h2>
                                        <div class="accordion no-gap" id="accordion1">
                                            <%=strFaq2 %>
                                            <%-- <%=strSubCatFAQ %>--%>
                                            <%-- <div class='panel'>
                                                                                <div class='acod-head'>
                                                                                    <h6 class='acod-title'>
                                                                                        <a href='#' data-toggle='collapse' data-target='#faq1' class='' aria-expanded='true'>1. Web design aorem apsum dolor sit amet?</a> </h6>
                                                                                </div>
                                                                                <div id='faq1' class='acod-body collapse show' data-parent='#accordion1' style=''>
                                                                                    <div class='acod-content'>Web design aorem apsum dolor sit amet, adipiscing elit, sed diam nibh euismod tincidunt ut laoreet dolore magna aliquam erat volutpat.</div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="panel">
                                                                                <div class="acod-head">
                                                                                    <h6 class="acod-title">
                                                                                        <a href="#" data-toggle="collapse" data-target="#faq2" class="collapsed" aria-expanded="false">2. Graphic design aorem apsum dolor ?</a> </h6>
                                                                                </div>
                                                                                <div id="faq2" class="acod-body collapse" data-parent="#accordion1" style="">
                                                                                    <div class="acod-content">Graphic design aorem apsum dolor sit amet, adipiscing elit, sed diam nibh euismod tincidunt ut laoreet dolore magna aliquam erat volutpat.</div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="panel">
                                                                                <div class="acod-head">
                                                                                    <h6 class="acod-title">
                                                                                        <a href="#" data-toggle="collapse" data-target="#faq3" class="collapsed" aria-expanded="false">3. Developement aorem apsum dolor sit amet ? </a></h6>
                                                                                </div>
                                                                                <div id="faq3" class="acod-body collapse" data-parent="#accordion1" style="">
                                                                                    <div class="acod-content">Developement aorem apsum dolor sit amet, adipiscing elit, sed diam nibh euismod tincidunt ut laoreet dolore magna aliquam erat volutpat.</div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="panel">
                                                                                <div class="acod-head">
                                                                                    <h6 class="acod-title">
                                                                                        <a href="#" data-toggle="collapse" data-target="#faq4" class="collapsed" aria-expanded="false">4. True Responsiveness consectetuer adipiscing ? </a></h6>
                                                                                </div>
                                                                                <div id="faq4" class="acod-body collapse" data-parent="#accordion1" style="">
                                                                                    <div class="acod-content">Developement aorem apsum dolor sit amet, adipiscing elit, sed diam nibh euismod tincidunt ut laoreet dolore magna aliquam erat volutpat.</div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="panel">
                                                                                <div class="acod-head">
                                                                                    <h6 class="acod-title">
                                                                                        <a href="#" data-toggle="collapse" data-target="#faq5" class="collapsed" aria-expanded="false">5. Claritas est etiam processus ?</a> </h6>
                                                                                </div>
                                                                                <div id="faq5" class="acod-body collapse" data-parent="#accordion1" style="">
                                                                                    <div class="acod-content">Developement aorem apsum dolor sit amet, adipiscing elit, sed diam nibh euismod tincidunt ut laoreet dolore magna aliquam erat volutpat.</div>
                                                                                </div>
                                                                            </div>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="3h">
                                    <div class="col-md-7">
                                        <div class="clear" id="comment-list">
                                            <div class="comments-area" id="comments">
                                                <h2 class="comments-title">Reviews (<%=strRevCount %>)</h2>
                                                <div class="clearfix m-b20">
                                                    <!-- comment list END -->
                                                    <ol class="comment-list">
                                                        <%=strRev %>
                                                        <%--<li class='comment'>
                                                                                            <div class='comment-body'>
                                                                                                <div class='comment-author vcard'>
                                                                                                    <img class='avatar photo' src='images/testimonials/pic1.jpg' alt=''>
                                                                                                    <cite class='fn'>Nandini</cite> <span class='says'>says:</span>
                                                                                                </div>
                                                                                                <div class='comment-meta'><a href='#'>October 6, 2015 at 7:15 am</a> </div>

                                                                                                <div class='ratings'>
                                                                                                    <div class='rating-box'>
                                                                                                        <div style='width: 70.000000%' class='rating'></div>
                                                                                                    </div>

                                                                                                </div>

                                                                                                <p>
                                                                                                    Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nam vitae neqnsectetur adipiscing elit. Nam viae neqnsectetur adipiscing elit.
                                                    Nam vitae neque vitae sapien malesuada aliquet.
                                                                                                </p>

                                                                                            </div> 
                                                                                        </li>
                                                                                        <li class="comment">
                                                                                            <div class="comment-body">
                                                                                                <div class="comment-author vcard">
                                                                                                    <img class="avatar photo" src="images/testimonials/pic1.jpg"  >
                                                                                                    <cite class="fn">Akhila</cite> <span class="says">says:</span>
                                                                                                </div>
                                                                                                <div class="comment-meta"><a href="#">October 6, 2015 at 7:15 am</a> </div>
                                                                                                <p>
                                                                                                    Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nam vitae neque vitae sapien malesuada aliquet. 
                                                    In viverra dictum justo in vehicula. Fusce et massa eu ante ornare molestie. Sed vestibulum sem felis, 
                                                    ac elementum ligula blandit ac.
                                                                                                </p>

                                                                                            </div>
                                                                                        </li>
                                                                                        <li class="comment">
                                                                                            <div class="comment-body">
                                                                                                <div class="comment-author vcard">
                                                                                                    <img class="avatar photo" src="images/testimonials/pic2.jpg"  >
                                                                                                    <cite class="fn">Name</cite> <span class="says">says:</span>
                                                                                                </div>
                                                                                                <div class="comment-meta"><a href="#">October 6, 2015 at 7:15 am</a> </div>
                                                                                                <p>
                                                                                                    Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nam vitae neque vitae sapien malesuada aliquet. 
                                                    In viverra dictum justo in vehicula. Fusce et massa eu ante ornare molestie. Sed vestibulum sem felis, 
                                                    ac elementum ligula blandit ac.
                                                                                                </p>
                                                                                            </div>
                                                                                        </li>
                                                                                        <li class="comment">
                                                                                            <div class="comment-body">
                                                                                                <div class="comment-author vcard">
                                                                                                    <img class="avatar photo" src="images/testimonials/pic3.jpg"  >
                                                                                                    <cite class="fn">User Name</cite> <span class="says">says:</span>
                                                                                                </div>
                                                                                                <div class="comment-meta"><a href="#">October 6, 2015 at 7:15 am</a> </div>
                                                                                                <p>
                                                                                                    Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nam vitae neque vitae sapien malesuada aliquet. 
                                                    In viverra dictum justo in vehicula. Fusce et massa eu ante ornare molestie. Sed vestibulum sem felis, 
                                                    ac elementum ligula blandit ac.
                                                                                                </p>

                                                                                            </div>
                                                                                        </li>--%>
                                                    </ol>

                                                </div>
                                            </div>
                                        </div>

                                        <div class="new-btn-1 site-button text-center view-btn">
                                            <center><a href="/review/<%=strPLink%>">View All Reviews</a></center>
                                        </div>

                                    </div>
                                    <%--    <%=strRev %>--%>
                                    <div class="col-md-5 ">
                                        <div id="reviews">
                                            <div class="review-sec">
                                                <div class="row" >
                                                    <div class="col-lg-12 col-md-12 col-sm-12">
                                                        <div id="review_form_wrapper">
                                                            <div id="review_form">
                                                                <div id="respond" class="comment-respond">
                                                                    <%--                                                                    <h3 class="comment-reply-title text-center" id="reply-title">Add a review</h3>--%>
                                                                    <h3 class="comment-reply-title text-center" id="reply-title">Write a Review or Ask a Question</h3>
                                                                    <hr class="review-hr" />
                                                                    <asp:UpdatePanel ID="Upd1" runat="server">
                                                                        <ContentTemplate>
                                                                            <div class="comment-form-author">
                                                                                <div class="row mar-bm" >
                                                                                    <div class="col-md-3">
                                                                                        <label>Name <span class="required">*</span></label>
                                                                                    </div>
                                                                                    <div class="col-md-8">
                                                                                        <asp:TextBox runat="server" size="30" class="form-control" ID="txtNameR"></asp:TextBox>
                                                                                        <asp:RequiredFieldValidator runat="server" ID="rfvtxtNameR" ValidationGroup="btnrate" ControlToValidate="txtNameR" ErrorMessage="Please Fill out this field" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="comment-form-email">
                                                                                <div class="row mar-bm" >
                                                                                    <div class="col-md-3">
                                                                                        <label>Email <span class="required">*</span></label>
                                                                                    </div>
                                                                                    <div class="col-md-8">
                                                                                        <asp:TextBox runat="server" ID="txtEmailR" class="form-control" size="30"></asp:TextBox>
                                                                                        <asp:RegularExpressionValidator runat="server" ID="revtxtEmailR" ControlToValidate="txtEmailR" Display="Dynamic" ForeColor="Red" ErrorMessage="Invalid Email address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                                                        <asp:RequiredFieldValidator runat="server" ID="rfvtxtEmailR" ValidationGroup="btnrate" ControlToValidate="txtEmailR" ErrorMessage="Please Fill out this field" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="comment-form-rating">
                                                                                <div class="row mar-bm" >
                                                                                    <div class="col-md-3">
                                                                                        <label>Rating</label>
                                                                                    </div>
                                                                                    <div class="col-md-8 text-left rating-star">
                                                                                        <i class="fa fa-star st1" aria-hidden="true" title="1" data-val="1" id="st1"></i>
                                                                                        <i class="fa fa-star st2" aria-hidden="true" title="2" data-val="2" id="st2"></i>
                                                                                        <i class="fa fa-star st3" aria-hidden="true" title="3" data-val="3" id="st3"></i>
                                                                                        <i class="fa fa-star st4" aria-hidden="true" title="4" data-val="4" id="st4"></i>
                                                                                        <i class="fa fa-star st5" aria-hidden="true" title="5" data-val="5" id="st5"></i>
                                                                                        <asp:TextBox ID="txtRating" CssClass="txtRating" Style="display: none;" runat="server" />

                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="comment-form-comment">
                                                                                <div class="row mar-bm" >
                                                                                    <div class="col-md-3">
                                                                                        <label>Review</label>
                                                                                    </div>
                                                                                    <div class="col-md-8">
                                                                                        <textarea runat="server" rows="5" cols="30" class="form-control" name="comment" id="txtrev"></textarea>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="form-submit">
                                                                                <div class="row">
                                                                                    <div class="col-md-3"></div>
                                                                                    <div class="col-md-8 text-right">
                                                                                        <asp:Button runat="server" ID="btnRev" Text="Submit" class="site-button" ValidationGroup="btnrate" OnClick="btnRev_Click" />
                                                                                        <asp:TextBox ID="txtpid" runat="server" Style="display: none !important;" ReadOnly="true"></asp:TextBox>
                                                                                    </div>

                                                                                    <div class="col-md-1"></div>
                                                                                </div>
                                                                            </div>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <br />
                                                <br />

                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="modal" id="enquirenow1">
                                <div class="modal-dialog modal-lg modal-dialog-centered">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        </div>
                                        <div class="modal-body">
                                            <!-- product details inner end -->
                                            <div class="product-details-inner">
                                                <div class="row">
                                                    <div class="col-lg-12 col-md-12">
                                                        <div class="product-details-des mt-sm-30">
                                                            <img src="/images/products/product1-big.jpg" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <!-- product details inner end -->
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix sticky-stopper"></div>

                </div>
            </section>


            <section class="question-sec" style="display: none">
                <div class="container">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="answer-sec">
                                <h3>Questions and Answers</h3>
                                <div class="question-inner">
                                    <div class="ques-sec">
                                        <h4>Q: it is woolen t shirt</h4>
                                        <h5>A: No. Its fpr summer.</h5>
                                        <h6>Name</h6>
                                        <div class="row inner-ques">
                                            <div class="col-md-4">

                                                <p>
                                                    <i class="fa fa-check-circle" aria-hidden="true"></i>Certified Buyer

                                                </p>
                                            </div>
                                            <div class="col-md-4"></div>
                                            <div class="col-md-4 text-right">
                                                <ul>
                                                    <li>
                                                        <i class="fa fa-thumbs-o-up" aria-hidden="true"></i>329

                                                    </li>
                                                    <li>
                                                        <i class="fa fa-thumbs-o-down" aria-hidden="true"></i>
                                                        29

                                                    </li>
                                                    <li><i class="fa fa-ellipsis-v" aria-hidden="true"></i>
                                                    </li>
                                                </ul>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="ques-sec">
                                        <h4>Q: it is woolen t shirt</h4>
                                        <h5>A: No. Its fpr summer.</h5>
                                        <h6>Name</h6>
                                        <div class="row inner-ques">
                                            <div class="col-md-4">

                                                <p>
                                                    <i class="fa fa-check-circle" aria-hidden="true"></i>Certified Buyer

                                                </p>
                                            </div>
                                            <div class="col-md-4"></div>
                                            <div class="col-md-4 text-right">
                                                <ul>
                                                    <li>
                                                        <i class="fa fa-thumbs-o-up" aria-hidden="true"></i>329

                                                    </li>
                                                    <li>
                                                        <i class="fa fa-thumbs-o-down" aria-hidden="true"></i>
                                                        29

                                                    </li>
                                                    <li><i class="fa fa-ellipsis-v" aria-hidden="true"></i>
                                                    </li>
                                                </ul>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="ques-sec">
                                        <h4>Q: it is woolen t shirt</h4>
                                        <h5>A: No. Its fpr summer.</h5>
                                        <h6>Name</h6>
                                        <div class="row inner-ques">
                                            <div class="col-md-4">

                                                <p>
                                                    <i class="fa fa-check-circle" aria-hidden="true"></i>Certified Buyer

                                                </p>
                                            </div>
                                            <div class="col-md-4"></div>
                                            <div class="col-md-4 text-right">
                                                <ul>
                                                    <li>
                                                        <i class="fa fa-thumbs-o-up" aria-hidden="true"></i>329

                                                    </li>
                                                    <li>
                                                        <i class="fa fa-thumbs-o-down" aria-hidden="true"></i>
                                                        29

                                                    </li>
                                                    <li><i class="fa fa-ellipsis-v" aria-hidden="true"></i>
                                                    </li>
                                                </ul>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12" style="display: none">
                            <div class="new-btn-1 site-button text-center view-btn">
                                <a href="#">View All Questions & Answers</a>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
            <section class="available" id="avilablepdt" runat="server">
                <div class="container" id="11altProd">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="answer-sec">
                                <h3>Relevant Products</h3>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="testimonial-two-dots owl-carousel owl-theme owl-dots-primary-full owl-btn-center-lr owl-btn-4 col-lg-12">
                            <%=strAlternativeProd %>
                        </div>
                        <%-- <div class='col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec'>
                            <div class='item-box item-box11 m-b10'>
                                <div class='item-img'>
                                    <a href='/shop/Active-White-L-Glutathione-Skin-Whitening-Cream'>
                                        <img src='/Img_Upload/5d09fca9-36b7-4f00-b760-1edbd08729e7_small.jpg' title='Active White L Glutathione Skin Whitening Cream | Healthcare Beauty' alt='Active White L Glutathione Skin Whitening Cream | Healthcare Beauty'>
                                        <img src='/Img_Upload/58ff0eb4-b068-4787-a27d-93361721a6ca_sm.jpg' alt='Active White L Glutathione Skin Whitening Cream | Healthcare Beauty' title='Active White L Glutathione Skin Whitening Cream | Healthcare Beauty' class='main-top'></a>
                                    <a href='/shop/Active-White-L-Glutathione-Skin-Whitening-Cream'>
                                        <div class='item-info-in'>
                                            <p class='m - b10'>Healthcarebeauty offers Active white skin whitening cream at Best prices. Active White Skin Whitening is a skincare product that works to remove skin problems.</p>
                                        </div>
                                    </a>
                                </div>

                                <div class='item-info item-info11 text-center text-black p-a10'>
                                    <h6 class='item-title font-weight-500'><a href='/shop/Active-White-L-Glutathione-Skin-Whitening-Cream'>Active White L Glutathione Skin Whitening Cream</a></h6>
                                    <ul class='item-review'><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star'></i><i class='fa fa-star-o'></i></ul>
                                    <h4 class='item-price'><del><i class='fa fa-inr'></i>3000</del> &nbsp;&nbsp;<span class='text-primary'><i class='fa fa-inr'></i> 1949</span></h4>
                                </div>




                                <div class='new-btn-sec'>
                                    <div>
                                        <div class='cart-btn-1 new-sec-1'>
                                            <p><a href='javascript:void(0);' class='cartitem' id='86'><i class='ti-shopping-cart'></i>Add to Cart</a></p>
                                        </div>

                                    </div>


                                </div>
                            </div>
                        </div>
                        <div class="col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec">
                            <div class="item-box item-box11 m-b10">
                                <div class="item-img">
                                    <a href="/shop/Advanced-Vita-Glow-Glutathione-Skin-Whitening-Night-Cream">
                                        <img src="/Img_Upload/4feddea1-e45b-4baf-91ab-286617cbcbcb_small.jpeg" title="Advanced Vita Glow Glutathione Skin Whitening Night Cream | Healthcare Beauty" alt="Advanced Vita Glow Glutathione Skin Whitening Night Cream | Healthcare Beauty">
                                        <img src="/Img_Upload/033083a5-2568-485c-8eb6-e4b37effb06e_sm.jpeg" alt="Advanced Vita Glow Glutathione Skin Whitening Night Cream | Healthcare Beauty" title="Advanced Vita Glow Glutathione Skin Whitening Night Cream | Healthcare Beauty" class="main-top"></a>
                                    <a href="/shop/Advanced-Vita-Glow-Glutathione-Skin-Whitening-Night-Cream">
                                        <div class="item-info-in">
                                            <p class="m - b10">Advanced Vita Glow cream gives positive results to the skin. Maintains healthy and radiant skin. Made from natural ingredients. No known side effects. Buy now.</p>
                                        </div>
                                    </a>
                                </div>

                                <div class="item-info item-info11 text-center text-black p-a10">
                                    <h6 class="item-title font-weight-500"><a href="/shop/Advanced-Vita-Glow-Glutathione-Skin-Whitening-Night-Cream">Advanced Vita Glow Glutathione Skin Whitening Night Cream</a></h6>
                                    <ul class="item-review"><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star-o"></i></ul>
                                    <h4 class="item-price"><del><i class="fa fa-inr"></i>3000</del> &nbsp;&nbsp;<span class="text-primary"><i class="fa fa-inr"></i> 2499</span></h4>
                                </div>




                                <div class="new-btn-sec">
                                    <div>
                                        <div class="cart-btn-1 new-sec-1">
                                            <p><a href="javascript:void(0);" class="cartitem" id="163"><i class="ti-shopping-cart"></i>Add to Cart</a></p>
                                        </div>

                                    </div>


                                </div>
                            </div>
                        </div>
                        <div class="col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec">
                            <div class="item-box item-box11 m-b10">
                                <div class="item-img">
                                    <a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-2-Bottle">
                                        <img src="/Img_Upload/1026743e-5dc7-4d16-90d1-19ba260aca0e_small.jpg" title="Fair N Pink Moisturiser Face Whitening Night Cream | Skin Whitening Cream |" alt="Fair N Pink Moisturiser Face Whitening Night Cream | Skin Whitening Cream |">
                                        <img src="/Img_Upload/26e0106b-b4bb-4c60-b56d-a52945ef24d2_sm.jpg" alt="Fair N Pink Moisturiser Face Whitening Night Cream | Skin Whitening Cream |" title="Fair N Pink Moisturiser Face Whitening Night Cream | Skin Whitening Cream |" class="main-top"></a>
                                    <a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-2-Bottle">
                                        <div class="item-info-in">
                                            <p class="m - b10">Fair N Pink Moisturiser Face Whitening Night Cream 2 Bottle. Face whitening cream for all skin types from the official Healthcare Beauty website. cash on delivery available..</p>
                                        </div>
                                    </a>
                                </div>

                                <div class="item-info item-info11 text-center text-black p-a10">
                                    <h6 class="item-title font-weight-500"><a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-2-Bottle">Fair N Pink Moisturiser Face Whitening Night Cream 2 Bottle</a></h6>
                                    <ul class="item-review"><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star-o"></i></ul>
                                    <h4 class="item-price"><del><i class="fa fa-inr"></i>5000</del> &nbsp;&nbsp;<span class="text-primary"><i class="fa fa-inr"></i> 3799</span></h4>
                                </div>




                                <div class="new-btn-sec">
                                    <div>
                                        <div class="cart-btn-1 new-sec-1">
                                            <p><a href="javascript:void(0);" class="cartitem" id="182"><i class="ti-shopping-cart"></i>Add to Cart</a></p>
                                        </div>

                                    </div>


                                </div>
                            </div>
                        </div>
                        <div class="col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec">
                            <div class="item-box item-box11 m-b10">
                                <div class="item-img">
                                    <a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-3-Bottle-Pack">
                                        <img src="/Img_Upload/24abf44a-0c70-40d7-b292-cb4a38035527_small.jpg" title="Fair n Pink Skin Whitening Cream" alt="Fair n Pink Skin Whitening Cream">
                                        <img src="/Img_Upload/1fdda9c3-1f43-4244-a367-5e9393204f42_sm.jpg" alt="Fair n Pink Skin Whitening Cream" title="Fair n Pink Skin Whitening Cream" class="main-top"></a>
                                    <a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-3-Bottle-Pack">
                                        <div class="item-info-in">
                                            <p class="m - b10">Fair n Pink Skin Whitening Cream makes your skin glowing, bright, radiant and smooth. It works in days to lighten skin tone, reduce dark spots. .</p>
                                        </div>
                                    </a>
                                </div>

                                <div class="item-info item-info11 text-center text-black p-a10">
                                    <h6 class="item-title font-weight-500"><a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-3-Bottle-Pack">Fair N Pink Moisturiser Face Whitening Night Cream 3 Bottle Pack</a></h6>
                                    <ul class="item-review"><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star-o"></i></ul>
                                    <h4 class="item-price"><del><i class="fa fa-inr"></i>7500</del> &nbsp;&nbsp;<span class="text-primary"><i class="fa fa-inr"></i> 5699</span></h4>
                                </div>




                                <div class="new-btn-sec">
                                    <div>
                                        <div class="cart-btn-1 new-sec-1">
                                            <p><a href="javascript:void(0);" class="cartitem" id="183"><i class="ti-shopping-cart"></i>Add to Cart</a></p>
                                        </div>

                                    </div>


                                </div>
                            </div>
                        </div>--%>
                    </div>
                </div>
            </section>
        </div>


        <div class="modal modal-new fade" id="myModal-22" role="dialog">
            <div class="modal-dialog">
                <!-- Modal content-->
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Notify Me</h4>
                    </div>
                    <div class="modal-body">
                        <div class="container">
                            <div class="row">
                                <div class="col-lg-12">
                                    <div class="form-group">
                                        <input type="text" id="fname" name="firstname" placeholder="Your name..">
                                    </div>
                                </div>
                                <div class="col-lg-12">
                                    <div class="form-group">
                                        <input type="number" id="mob" name="firstname" placeholder="Phone Number..">
                                    </div>
                                </div>
                                <div class="col-lg-12">
                                    <div class="text-right">
                                        <button type="submit" id="btnSubmit" class="ttm-btn ttm-btn-size-md ttm-btn-bgcolor-skincolor quick-enquiry" value="">
                                            Submit
                                        </button>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>
        <!-- Product END 
      <a class="bt-buy-now theme-btn" target="_blank" href="cart.aspx"><i class="ti-shopping-cart"></i><span>View Cart</span></a>-->
    </section>

    <div class="mobile-cart">
        <ul>
            <%=strMobCart %>
            <%-- <li><a class="radius-no paddcart"><i class="ti-shopping-cart"></i>&nbsp;Add To Cart</a></li>
            <li class="buy-now-btn"><a class="radius-no paddcart dpbuynow"><i class="fa fa-bolt"></i>&nbsp;Buy Now</a></li>
            <li><a class="radius-no"><i class="ti-shopping-cart"></i>&nbsp;Out Of Stock</a></li>--%>
        </ul>
    </div>
    <%-- <div class="mobile-cart mobout-of-stock">
        <ul>
            <li><a class="radius-no"><i class="ti-shopping-cart"></i>&nbsp;Out Of Stock</a></li>
        </ul>
    </div>--%>
    <div class="mob-cal-icon">
        <ul>
            <li class="cal-sec"><a href="tel:+918904240871">
                <img src="/images/phone.svg" /></a></li>
            <li class="wtsup-sec"><a href="https://api.whatsapp.com/send?phone=918904240871;text=Hi%20HealthCareBeauty,%20I%20am%20looking%20for%20your%20services.Please%20contact%20me." rel="noopener noreferrer">
                <img src="/images/whatsapp-1.png" /></a></li>
        </ul>
    </div>

    <script src="/js/jquery-1.11.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $("#btnSubmit").click(function (e) {
                e.preventDefault();
                var name = $("#fname").val();
                var num = $("#mob").val();
                var url = window.location.href;
                var validation = 1;
                if (name === "") {
                    alert('Enter Name');
                    validation = 0;
                    return;
                }
                if (num === "") {
                    alert('Enter Mobile Number');
                    validation = 0;
                    return;
                }
                if (validation == 1) {

                    $.ajax({
                        type: 'POST',
                        url: "/products-list.aspx/SubmitOutOfStockEnq",
                        data: "{name: '" + name + "',num: '" + num + "',url: '" + url + "'}",
                        contentType: 'application/json; charset=utf-8',
                        dataType: "json",
                        async: false,
                        success: function (data2) {
                            if (data2.d.toString() == "Success") {
                                alert("Dear customer your enquiry submitted successfully, we will reach you soon...!!!");
                                $("#myModal-22").modal("toggle");
                            }
                            else {
                                alert("There is some problem now. please try after some time.");
                            }
                        }
                    });
                }
                else {

                }

            });
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                $(".st1, .st2, .st3, .st4, .st5").click(function () {
                    var val = $(this).attr("data-val");
                    $(".rating-star .fa-star").css("color", "black");
                    for (var i = 0; i < parseInt(val); i++)
                        $(".st" + (i + 1)).css("color", "#ffc300");
                    $(".txtRating").val(val);
                });
                $(".st1, .st2, .st3, .st4, .st5").hover(
                    function () {
                        var val = $(this).attr("data-val");
                        $(".rating-star .fa-star").css("color", "black");
                        for (var i = 0; i < parseInt(val); i++)
                            $(".st" + (i + 1)).css("color", "#ffc300");
                    },
                    function () {
                        $(".rating-star .fa-star").css("color", "black");
                        var val = $(".txtRating").val();
                        for (var i = 0; i < parseInt(val); i++)
                            $(".st" + (i + 1)).css("color", "#ffc300");
                    }
                );
            };
        })
    </script>
</asp:Content>
