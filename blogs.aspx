<%@ Page Title="HealthcareBeauty Blogs – Skin Whitening Tips & Wellness Guides" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="blogs.aspx.cs" Inherits="blogs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta name="keywords" content="skin whitening blogs, glutathione skincare tips, beauty guides India, weight loss capsules, anti-aging advice, HealthcareBeauty blog, wellness articles, fairness cream reviews, collagen insights, skincare education" />
    <meta name="description" content="Read expert blogs on glutathione skin whitening creams, injections, soap, capsules, weight loss capsules & skincare routines. Stay informed with HealthcareBeauty.">
    <meta name="og:title" content="HealthcareBeauty Blogs – Skin Whitening Tips & Wellness Guides" />
    <meta name="og:type" content="Website" />
      <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <meta name="og:url" content="https://www.healthcarebeauty.in/blogs.aspx" />
    <meta property="og:image" content="https://www.healthcarebeauty.in/img/hcb-ogimage.jpg">
    <meta name="og:site_name" content="Healthcarebeauty" />
    <meta name="og:description" content="Read expert blogs on glutathione skin whitening creams, injections, soap, capsules, weight loss capsules & skincare routines. Stay informed with HealthcareBeauty." />
    <style>
        .blogp h6 {
            height: 47px;
        }

        .content-area.blog-content-area.mt-100 {
            padding-bottom: 30px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%-- <section>
        <img src="/images/blog-banner.jpg">
    </section>
    <div class="breadcrumb-part">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <ul>
                        <li><a href="https://www.healthcarebeauty.in">Home <span>/</span></a> </li>
                        <li>Blogs</li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
    <div class="container blogs1 blogp">
        <div class="text-black1 text-center">
            <h2 style="text-align: center; font-size: 28px; letter-spacing: 0.5px; text-transform: uppercase; font-weight: 500; margin-top: 0px; margin-bottom: 0px;">BLOGS</h2>

        </div>
        <div class="row">
            <%=strBlogs %>
                  </div>
    </div>--%>


    <div class="content-area blog-content-area mt-100" style="background: white;">
        <div class="breadgram-sec-2">
            <div class="breadcrumb-part">
                <div class="container">
                    <div class="row">
                        <div class="col-md-12">
                            <ul>
                                <li><a href="https://www.healthcarebeauty.in">Home <span><i class="fa fa-angle-right" aria-hidden="true"></i></span></a></li>
                                <li>Blogs</li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <section class="topbanner mt-100">
            <div class="container">
                <div class="row">
                    <div class="col-xs-12 col-sm-12 col-md-12 blog-trending">
                        <div class="col-xs-12 col-sm-12 col-md-4">
                            <h1>Trending Topics</h1>
                        </div>
                        <div class="col-xs-12 col-sm-12 col-md-8">
                            <ul>
                                <%=strCategories %>
                                <%--<li><a href='#'>Skin Whitening Injections</a></li>
                                <li><a href="#">Skin Whitening Creams</a></li>
                                <li><a href="#">Weight Gain Capsules</a></li>
                                <li><a href="#">Weight Loss Capsules</a></li>
                                <li><a href="#">Skin Whitening Soaps</a></li>
                                <li><a href="#">Vitamin-C Products</a></li>
                                <li><a href="#">Skin Whitening Creams & Capsules</a></li>--%>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>

        </section>

        <section>
            <div class="container blogs1 blogp">

                <div class="row" id="blogListBindingSec">
                    <%--<%=strBlogs %>--%>
                </div>
                <div class="row">
                    <div class="col-lg-12 text-center">
                        <ul class="pagination pPagination justify-content-center">
                            <%--   <li class="page-item active"><a class="" href="#">1</a></li>
               <li class="page-item"><a class="" href="#">2</a></li>
               <li class="page-item"><a class="" href="#">3</a></li>
               <li class="page-item"><span class="">...</span></li>
               <li class="page-item"><a class="" href="#">15</a></li>--%>
                        </ul>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script src="/js/jquery-1.11.1.min.js"></script>
    <script src="/js/page/blogs.min.js"></script>
</asp:Content>

