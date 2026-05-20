<%@ Page Title="Sitemap – Explore All Skin Whitening Products | HealthcareBeauty" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="sitemap.aspx.cs" Inherits="about_us" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta name="description" content="Navigate HealthcareBeauty’s full catalog of glutathione skin whitening creams, soaps, capsules, facewash, serum, injections & health wellness products online." />
<meta name="keywords" content="HealthcareBeauty sitemap, skin whitening catalog, glutathione product list, beauty product navigation, skincare categories, wellness site map, anti-aging products, weight management capsules, shop skincare online" />
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style>
        .sitemap a {
            color: blue;
        }

        .sitemap li {
            margin-left: 20px;
            /*list-style: none;*/
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<div class="banner-part" >
        <h1>About Us</h1>
    </div>--%>
    <div class="section-full content-inner" style="background: #FFFEFD;">
        <div class="container">
            <div class="section-head text-black text-center" style="margin-bottom: 0px; border-top: none !important">
                <h1 style="text-align: center; font-size: 28px; letter-spacing: 0.5px; text-transform: uppercase; font-weight: 500; margin-top: 30px; margin-bottom: 0px;">Sitemap</h1>


            </div>

            <div class="content-block">

                <div class="section-full content-inner">
                    <div class="container sitemap">

                        <div class="row">
                            <div class="col-md-1"></div>

                            <div class="col-md-10" style="padding: 0px 60px;">
                                <ul>
                                    <a href="https://www.healthcarebeauty.in">Home</a>
                                    <br />
                                    <span><b><u>Category</u></b></span>
                                    <%=strProductCategory %>
                                    <span><b><u>Brands</u></b></span>
                                    <%=strProductBrands %>
                                    <span><b><u>Other Categories</u></b></span>
                                        <%=strTags %>
                                </ul>


                            </div>
                            <div class="col-md-1"></div>
                        </div>


                    </div>
                </div>
                <!-- Why Chose Us -->
                <!-- Our Pricing -->


            </div>
        </div>
    </div>
</asp:Content>

