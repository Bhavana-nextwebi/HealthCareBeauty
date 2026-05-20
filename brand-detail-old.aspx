<%@ Page Title="" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="brand-detail-old.aspx.cs" Inherits="brand_detail_old" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
      <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style>
        .mar-bm {
            margin-bottom: 10px;
            text-align: right;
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
    <asp:PlaceHolder ID="MetaPlaceHolder" runat="server"></asp:PlaceHolder>


    <script type="application/ld+json">
{
  "@context": "https://schema.org/", 
  "@type": "Product", 
  "name": "<%=strProductName %>",
  "image": "<%=strPImage %>",
  "description": "<%=Page.MetaDescription %>",
  "brand": "Health Care Beauty",
  "sku": "<%=strProductId %>",
  "offers": {
    "@type": "Offer",
    "url": "https://www.healthcarebeauty.in<%=Request.Url.PathAndQuery %>",
    "priceCurrency": "INR",
    "price": "<%=strDiscount %>",
    "priceValidUntil": "2021-05-12",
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
    "name": "Rohini",
    "reviewBody": "Very effective <%=strProductName %>, I got very good result after using this. Thank you HealthCareBeauty.",
    "datePublished": "2020-02-03",
    "author": {"@type": "Person", "name": "Rohini"},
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <section class="m-t-90 pdetail">
        <div class="section-full content-inner bg-white" style="background: #FFFEFD!important;">
            <div class="breadcrumb-part">
                <div class="container">
                    <div class="row">
                        <div class="col-md-12">
                            <ul>
                                <li><a href="https://www.healthcarebeauty.in">Home <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
</span></a> </li>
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
                <div class="row" style="display: -webkit-box !important;">
                    <div class="col-lg-12 order-1 order-lg-2 nnn">

                        <div class="product-details-inner mt-5">
                            <div class="row" style="display: -webkit-box !important;">
                                <div class="col-lg-6">
                                    <div class="row" style="display: -webkit-box !important;">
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
                                        <h1 class="text-dark"><%=strProductName %></h1>
                                        <p class="m-b10"><%=strShortDesc %>.</p>
                                        <div class="dlab-divider bg-gray tb15"><i class="icon-dot c-square"></i></div>
                                        <div class='shop-item-tage'>
                                            <span style='color: forestgreen;'><%=strStock %></span> <span class="prd-id">PC0012</span>
                                        </div>
                                        <div class="new-offer">
                                            <p><i class="fa fa-tag" aria-hidden="true"></i> <b>Offer :</b> Use Coupon code <span class="offer-code">GET20OFF</span> while checkout and get additional 20% discount, Applicable for Today Only.</p>
                                        </div>
                                        <div class="relative">
                                            <h4 class="m-tb10 pricetxt" style="color: #e78a03"><del style="font-size: 18px; color: #6b6b6b;">Rs. <%=strActual %></del> Rs. <%=strDiscount %> <i><%=strPercentage %> Off</i></h4>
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
                                        <div class="shop-item-tage margint-25">
                                            <span>Tags : </span><%=strTags %>
                                            <%-- <a href="#">Face Mask,</a>
                                            <a href="#">Skin Care</a>--%>
                                        </div>
                                        <div class='shop-item-tage'>
                                            <span>Product Weight : </span>
                                            <a class="product-weight"><%=strWeight %></a>
                                        </div>
                                        
                                        <div class="dlab-divider bg-gray tb15"><i class="icon-dot c-square"></i></div>
                                        <div class="row" style="width: 100%">

                                            <div class="m-b30 col-lg-6 col-md-5">
                                                <h6>Select quantity</h6>
                                                <div class="">
                                                    <div class="col-md-6 col-lg-6 ">
                                                        <div class="quantity btn-quantity style-1">
                                                            <input id="PQ_<%=strPId %>" class="qty" type="text" value="1" />
                                                            <span class="input-group-btn-vertical">
                                                                <button type="button" class="btn btn-default bootstrap-touchspin-up pplus" id='PP_<%=strPId %>'><i class="ti-plus"></i></button>
                                                                <button type="button" class="btn btn-default bootstrap-touchspin-down pminus" id='PM_<%=strPId %>'><i class="ti-minus"></i></button>
                                                            </span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <%=strCart %>
                                        <div class="alt-prds">
                                        <a class="site-button radius-no paddcart" href="#avilablepdt">View Alternative Product</a>
                                       </div>
                                           <br />
                                        <div class="share-social">
                            <span class="share-1"><b>Share this on:</b></span>
                            <div id="share"></div>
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
                   
                    <div class="col-md-3 col-sm-6 col-6 sec-isec">
                        <div class="row align-items-center d-flex">
                            <div class="col-md-4 icon-1">
                                <img src="/images/icons/genuine-new-1.png" alt="Genuine" class="img-responsive">
<%--                                <img src="/images/icons/100%genuine.png" alt="team" class="img-responsive">--%>
                            </div>
                            <div class="col-md-8">
                                <p>100% Genuine Products</p>
                                
                            </div>
                        </div>

                    </div>
                   
                    <div class="col-md-3 col-sm-6 col-6 sec-isec">
                        <div class="row align-items-center d-flex">
                            <div class="col-md-4">
                                <img src="/images/icons/fda-2.png" alt="FDA" class="img-responsive">
                            </div>
                            <div class="col-md-8 ">
                                <p>FDA Approved</p>
                                
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3 col-sm-6 col-6 sec-isec">
                        <div class="row align-items-center d-flex">
                            <div class="col-md-4 icon-1">
                                <img src="/images/icons/gmp-new-1.png" alt="GMP approved" class="img-responsive">
                            </div>
                            <div class="col-md-8">
                                <p>GMP Approved</p>
                                
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3 col-sm-6 col-6 sec-isec">
                        <div class="row align-items-center d-flex">
                            <div class="col-md-4">
                                <img src="/images/icons/free-delivery-new.png" alt="free-delivery" class="img-responsive">
                            </div>
                            <div class="col-md-8">
                                <p>Free Delivery Entire India</p>
                                
                            </div>
                        </div>
                    </div>
                    </div>
                
            </div>
            </section>
            <section class="review-sec-1">
                <div class="container">
                <div class="row" style="display: -webkit-box !important;">
                    <div class="col-lg-12 order-1 order-lg-2">
                            <div class="product-details-reviews pt-98 pt-lg-90 pt-md-90 pt-sm-44 pb-0 ">
                                <div class="row" style="display: -webkit-box !important;">
                                    <div class="col-lg-12">
                                        <div class="product-review-info">
                                            <div class="row" style="display: -webkit-box !important;">
                                                <div class="col-md-12">
                                                    <div class="dlab-tabs product-description tabs-site-button">
                                                        <ul class="nav nav-tabs ">
                                                            <li><a data-toggle="tab" href="#1d" class="active"><i class="fa fa-newspaper-o" aria-hidden="true"></i>Description</a></li>
                                                                                                                         <li><a href="how-to-use"><i class="fa fa-certificate" aria-hidden="true"></i>How to Use</a></li>

                                                            <li><a href="#2w"><i class="fa fa-certificate" aria-hidden="true"></i>FAQ</a></li>
                                                            <li><a href="#3h"><i class="fa fa-hourglass-half" aria-hidden="true"></i>Review</a></li>
                                                            <%--   <li><a data-toggle="tab" href="#4p"><i class="fa fa-product-hunt" aria-hidden="true"></i>Product Facts</a></li>
                                                            <li><a data-toggle="tab" href="#5q"><i class="fa fa-ravelry"></i>Quality Promise.</a></li>--%>
                                                        </ul>

                                                        <div class="tab-content">
                                                            <div id="1d" class="tab-pane active">
                                                                <%=strDesc %>
                                                            </div>
                                                            <div class="tab-pane">
                                                            </div>
                                                            <div class="tab-pane">
                                                            </div>


                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                                <div class="row " id="2w">
                                    <div class="col-md-8">
                                        <h3>FAQs</h3>
                                        <div class="accordion no-gap" id="accordion1">
                                            <%=strFaq2 %>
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
                                                        
                                                    </ol>

                                                </div>
                                            </div>
                                        </div>
                                                                                <div class="new-btn-1 site-button text-center view-btn">
                                            <center><a href="#">View All Reviews</a></center>
                                        </div>
                                    </div>
                                    <%--    <%=strRev %>--%>
                                    <div class="col-md-5">
                                        <div id="reviews">
                                            <div class="">
                                                <div class="row" style="display: -webkit-box !important;">
                                                    <div class="col-lg-12 col-md-12 col-sm-12">
                                                        <div id="review_form_wrapper">
                                                            <div id="review_form">
                                                                <div id="respond" class="comment-respond">
                                                                    <h3 class="comment-reply-title text-center" id="reply-title">Add a review</h3>
                                                                    <div class="comment-form-author">
                                                                        <div class="row mar-bm" style="display: -webkit-box !important;">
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
                                                                        <div class="row mar-bm" style="display: -webkit-box !important;">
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
                                                                        <div class="row mar-bm" style="display: -webkit-box !important;">
                                                                            <div class="col-md-3">
                                                                                <label>Rating</label>
                                                                            </div>
                                                                            <div class="col-md-8 text-left">
                                                                                <asp:Rating ID="rating" CurrentRating="4" MaxRating="5"
                                                                                    StarCssClass="rating_star" CssClass="rating"
                                                                                    FilledStarCssClass="rating_filled"
                                                                                    EmptyStarCssClass="rating_empty"
                                                                                    WaitingStarCssClass="rating_empty"
                                                                                    runat="server">
                                                                                </asp:Rating>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="comment-form-comment">
                                                                        <div class="row mar-bm" style="display: -webkit-box !important;">
                                                                            <div class="col-md-3">
                                                                                <label>Review</label>
                                                                            </div>
                                                                            <div class="col-md-8">
                                                                                <textarea runat="server" rows="5" cols="30" class="form-control" name="comment" id="txtrev"></textarea>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-submit text-center">
                                                                        <asp:Button runat="server" ID="btnRev" Text="Submit" class="site-button" ValidationGroup="btnrate" OnClick="btnRev_Click" />
                                                                    </div>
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
            <section class="question-sec">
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
                                                    <i class="fa fa-check-circle" aria-hidden="true"></i> Certified Buyer

                                                </p>
                                            </div>
                                            <div class="col-md-4"></div>
                                            <div class="col-md-4 text-right">
                                                <ul>
                                                    <li>
                                                      <i class="fa fa-thumbs-o-up" aria-hidden="true"></i> 329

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
                                                    <i class="fa fa-check-circle" aria-hidden="true"></i> Certified Buyer

                                                </p>
                                            </div>
                                            <div class="col-md-4"></div>
                                            <div class="col-md-4 text-right">
                                                <ul>
                                                    <li>
                                                      <i class="fa fa-thumbs-o-up" aria-hidden="true"></i> 329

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
                                                    <i class="fa fa-check-circle" aria-hidden="true"></i> Certified Buyer

                                                </p>
                                            </div>
                                            <div class="col-md-4"></div>
                                            <div class="col-md-4 text-right">
                                                <ul>
                                                    <li>
                                                      <i class="fa fa-thumbs-o-up" aria-hidden="true"></i> 329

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
                        <div class="col-md-12">
                            <div class="new-btn-1 site-button text-center view-btn">
                                            <a href="#">View All Questions & Answers</a>
                                        </div>
                        </div>
                    </div>
                </div>
            </section>

            <section class="available">
                <div class="container">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="answer-sec">
                                <h3>Available Products</h3>
                                </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec">
                                <div class="item-box item-box11 m-b10">
                       <div class="item-img">
                            <a href="/shop/Active-White-L-Glutathione-Skin-Whitening-Cream"><img src="/Img_Upload/5d09fca9-36b7-4f00-b760-1edbd08729e7_small.jpg" title="Active White L Glutathione Skin Whitening Cream | Healthcare Beauty" alt="Active White L Glutathione Skin Whitening Cream | Healthcare Beauty">
                              <img src="/Img_Upload/58ff0eb4-b068-4787-a27d-93361721a6ca_sm.jpg" alt="Active White L Glutathione Skin Whitening Cream | Healthcare Beauty" title="Active White L Glutathione Skin Whitening Cream | Healthcare Beauty" class="main-top"></a>
                            <a href="/shop/Active-White-L-Glutathione-Skin-Whitening-Cream"><div class="item-info-in"><p class="m - b10">Healthcarebeauty offers Active white skin whitening cream at Best prices. Active White Skin Whitening is a skincare product that works to remove skin problems.</p></div></a>
                        </div>

                        <div class="item-info item-info11 text-center text-black p-a10">
                            <h6 class="item-title font-weight-500"><a href="/shop/Active-White-L-Glutathione-Skin-Whitening-Cream">Active White L Glutathione Skin Whitening Cream</a></h6>
                            <ul class="item-review"><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star-o"></i></ul>
                            <h4 class="item-price"><del><i class="fa fa-inr"></i> 3000</del> &nbsp;&nbsp;<span class="text-primary"><i class="fa fa-inr"></i> 1949</span></h4>
                        </div>




<div class="new-btn-sec">
<div>
<div class="cart-btn-1 new-sec-1">
<p><a href="javascript:void(0);" class="cartitem" id="86"><i class="ti-shopping-cart"></i> Add to Cart</a></p>
</div>

</div>


                         </div>
                    </div>
                </div>
                    <div class="col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec">
                                <div class="item-box item-box11 m-b10">
                       <div class="item-img">
                            <a href="/shop/Advanced-Vita-Glow-Glutathione-Skin-Whitening-Night-Cream"><img src="/Img_Upload/4feddea1-e45b-4baf-91ab-286617cbcbcb_small.jpeg" title="Advanced Vita Glow Glutathione Skin Whitening Night Cream | Healthcare Beauty" alt="Advanced Vita Glow Glutathione Skin Whitening Night Cream | Healthcare Beauty">
                              <img src="/Img_Upload/033083a5-2568-485c-8eb6-e4b37effb06e_sm.jpeg" alt="Advanced Vita Glow Glutathione Skin Whitening Night Cream | Healthcare Beauty" title="Advanced Vita Glow Glutathione Skin Whitening Night Cream | Healthcare Beauty" class="main-top"></a>
                            <a href="/shop/Advanced-Vita-Glow-Glutathione-Skin-Whitening-Night-Cream"><div class="item-info-in"><p class="m - b10">Advanced Vita Glow cream gives positive results to the skin. Maintains healthy and radiant skin. Made from natural ingredients. No known side effects. Buy now.</p></div></a>
                        </div>

                        <div class="item-info item-info11 text-center text-black p-a10">
                            <h6 class="item-title font-weight-500"><a href="/shop/Advanced-Vita-Glow-Glutathione-Skin-Whitening-Night-Cream">Advanced Vita Glow Glutathione Skin Whitening Night Cream</a></h6>
                            <ul class="item-review"><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star-o"></i></ul>
                            <h4 class="item-price"><del><i class="fa fa-inr"></i> 3000</del> &nbsp;&nbsp;<span class="text-primary"><i class="fa fa-inr"></i> 2499</span></h4>
                        </div>




<div class="new-btn-sec">
<div>
<div class="cart-btn-1 new-sec-1">
<p><a href="javascript:void(0);" class="cartitem" id="163"><i class="ti-shopping-cart"></i> Add to Cart</a></p>
</div>

</div>


                         </div>
                    </div>
                </div>
             <div class="col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec">
                                <div class="item-box item-box11 m-b10">
                       <div class="item-img">
                            <a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-2-Bottle"><img src="/Img_Upload/1026743e-5dc7-4d16-90d1-19ba260aca0e_small.jpg" title="Fair N Pink Moisturiser Face Whitening Night Cream | Skin Whitening Cream |" alt="Fair N Pink Moisturiser Face Whitening Night Cream | Skin Whitening Cream |">
                              <img src="/Img_Upload/26e0106b-b4bb-4c60-b56d-a52945ef24d2_sm.jpg" alt="Fair N Pink Moisturiser Face Whitening Night Cream | Skin Whitening Cream |" title="Fair N Pink Moisturiser Face Whitening Night Cream | Skin Whitening Cream |" class="main-top"></a>
                            <a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-2-Bottle"><div class="item-info-in"><p class="m - b10">Fair N Pink Moisturiser Face Whitening Night Cream 2 Bottle. Face whitening cream for all skin types from the official Healthcare Beauty website. cash on delivery available..</p></div></a>
                        </div>

                        <div class="item-info item-info11 text-center text-black p-a10">
                            <h6 class="item-title font-weight-500"><a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-2-Bottle">Fair N Pink Moisturiser Face Whitening Night Cream 2 Bottle</a></h6>
                            <ul class="item-review"><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star-o"></i></ul>
                            <h4 class="item-price"><del><i class="fa fa-inr"></i> 5000</del> &nbsp;&nbsp;<span class="text-primary"><i class="fa fa-inr"></i> 3799</span></h4>
                        </div>




<div class="new-btn-sec">
<div>
<div class="cart-btn-1 new-sec-1">
<p><a href="javascript:void(0);" class="cartitem" id="182"><i class="ti-shopping-cart"></i> Add to Cart</a></p>
</div>

</div>


                         </div>
                    </div>
                </div>      
                      <div class="col-lg-3 col-md-6 col-sm-6 col-6 new-products-sec">
                                <div class="item-box item-box11 m-b10">
                       <div class="item-img">
                            <a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-3-Bottle-Pack"><img src="/Img_Upload/24abf44a-0c70-40d7-b292-cb4a38035527_small.jpg" title="Fair n Pink Skin Whitening Cream" alt="Fair n Pink Skin Whitening Cream">
                              <img src="/Img_Upload/1fdda9c3-1f43-4244-a367-5e9393204f42_sm.jpg" alt="Fair n Pink Skin Whitening Cream" title="Fair n Pink Skin Whitening Cream" class="main-top"></a>
                            <a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-3-Bottle-Pack"><div class="item-info-in"><p class="m - b10">Fair n Pink Skin Whitening Cream makes your skin glowing, bright, radiant and smooth. It works in days to lighten skin tone, reduce dark spots. .</p></div></a>
                        </div>

                        <div class="item-info item-info11 text-center text-black p-a10">
                            <h6 class="item-title font-weight-500"><a href="/shop/Fair-N-Pink-Moisturiser-Face-Whitening-Night-Cream-3-Bottle-Pack">Fair N Pink Moisturiser Face Whitening Night Cream 3 Bottle Pack</a></h6>
                            <ul class="item-review"><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star"></i><i class="fa fa-star-o"></i></ul>
                            <h4 class="item-price"><del><i class="fa fa-inr"></i> 7500</del> &nbsp;&nbsp;<span class="text-primary"><i class="fa fa-inr"></i> 5699</span></h4>
                        </div>




<div class="new-btn-sec">
<div>
<div class="cart-btn-1 new-sec-1">
<p><a href="javascript:void(0);" class="cartitem" id="183"><i class="ti-shopping-cart"></i> Add to Cart</a></p>
</div>

</div>


                         </div>
                    </div>
                </div>  
                    </div>
                </div>
            </section>
                </div>
           

        <!-- Product END 
      <a class="bt-buy-now theme-btn" target="_blank" href="cart.aspx"><i class="ti-shopping-cart"></i><span>View Cart</span></a>-->
    </section>
</asp:Content>

