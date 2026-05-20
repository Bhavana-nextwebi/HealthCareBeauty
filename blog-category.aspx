<%@ Page Title="Healthcarebeauty Blogs - Healthcarebeauty.in" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="blog-category.aspx.cs" Inherits="blogs_category" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <asp:PlaceHolder ID="MetaPlaceHolder" runat="server"></asp:PlaceHolder>
      <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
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
                        <div class="col-xs-12 col-sm-12 col-md-12">
                            <h1 class="product-head"><%=strCatgName %></h1>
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
                <div class="row" >
                    <div class="col-md-12">
                        <%=strCatDesc %>
                    </div>
                </div>
                
            </div>
        </section>
    </div>
        <script src="/js/jquery-1.11.1.min.js"></script>
    <script src="/js/page/blogcategory.min.js"></script>
</asp:Content>

