<%@ Page Title="" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="products-list.aspx.cs" Inherits="products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
        <link rel="canonical" href="<%=Request.Url.ToString() %>" />

    <asp:PlaceHolder ID="MetaPlaceHolder" runat="server"></asp:PlaceHolder>

    <style>
        .item-box {
            border-radius: 5px;
            margin-bottom: 20px;
            min-height: 450px;
        }

        .section-full {
            background-attachment: fixed;
        }

        .lsb-control-panel {
            display: none !important;
        }

        .about-hair-content h1 {
            line-height: 55px;
            margin-bottom: 30px;
            margin-top: 0;
            font-size: 32px;
            line-height: 38px;
        }

        .img-responsive {
            max-width: 100%;
            width: 100%;
        }

        .item-box {
            padding: 0px 25px;
        }

            .item-box img {
                border-radius: 2px;
            }

        .content-inner {
            padding-bottom: 0px !important;
        }

        .product-sec-1 {
            margin-top: 30px;
        }

        /*@media only screen and (min-width: 677px) {
            .hidden-xs {
                display: block;
            }
        }*/
    </style>
   <style>
        .wtsapp2 {
            position: fixed;
            bottom: 80px;
            z-index: 9999999;
            width: 60px;
            right: 60px;
        }

        .wtsapp2 a {
           color: #043c93;
         }

        .wtsapp2 a img {
           max-width: 100%;
        }
        /*for mobile*/
        /*@media only screen and (min-width:320px) and (max-width:767px) {
            .wtsapp2 a b {
                display: none;
            }
        }*/
    </style>

    <script type="application/ld+json">
            {
                "@context": "https://www.schema.org/",
                "@type": "Product",
                "name": "<%=strCName %> | Healthcarebeauty",
                "description": "<%=strMetaDesc %>",
                "image": "https://www.healthcarebeauty.in/images/healthcare-logo.png",
                "brand": {
                    "@type": "Thing",
                    "name": "Healthcarebeauty"
                },
                "aggregateRating": {
                    "@type": "AggregateRating",
                    "ratingValue": "4.8",
                    "ratingCount": "<%=strRatingCount %>"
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
  "name": "<%=strCategory %>",
  "item": "https://www.healthcarebeauty.in/<%=strCatUrl %>"
},{
  "@type": "ListItem",
  "position": 3,
  "name": "<%=strCName %>",
  "item": "https://www.healthcarebeauty.in/<%=strCatUrl %>/<%=strSubcatUrl %>"
} ]
}
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="section-full content-inner product-page new-products-lists">
        <div class="breadcrumb-part">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <ul>
                            <li><a href="https://www.healthcarebeauty.in">Home <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                            </span></a></li>
                            <li><a href="/<%=strCatUrl %>"><%=strCategory %> <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                            </span></a></li>
                            <li><%=strCName %></li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <section class="filter-sec desk-filter">
        <div class="container">
            <div class="row">
                <div class="col-lg-5"></div>
                <div class="col-lg-7">
                    <div class="">
                        <ul class="new-list">
                            <li>
                                <select id="ddlDelivery">
                                    <option value="0">Delivery by</option>
                                    <option value="1">Same Day</option>
                                    <option value="2">Within 1 Day</option>
                                    <option value="3">Within 2 to 3 Days</option>
                                    <option value="4">Within 5 Days</option>
                                </select>


                                <%--  <asp:DropDownList runat="server" ID="ddlD" OnSelectedIndexChanged="ddlD_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Value="0" Text="Delivery by"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Same Day"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Within 1 Day"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Within 2 to 3 Days"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="Within 5 Days"></asp:ListItem>
                                </asp:DropDownList>--%>

                            </li>
                            <li>
                                <label class="check-box-sec">
                                    Only in stock
              <%--<asp:CheckBox ID="chbINStock" runat="server" OnCheckedChanged="ddlD_SelectedIndexChanged" AutoPostBack="true" />--%>
                                    <input type="checkbox" id="chbINStock" />
                                    <span class="checkmark"></span>
                                </label>
                            </li>
                            <li>
                                <label class="check-box-sec">
                                    Highly rated by customer review
                <%--<asp:CheckBox ID="chbHighRecomend" runat="server" OnCheckedChanged="ddlD_SelectedIndexChanged" AutoPostBack="true" />--%>
                                    <input type="checkbox" id="chbHighRecomend" />

                                    <span class="checkmark"></span>
                                </label>
                            </li>
                            <li>
                                <div class="dropdown">

                                    <select id="ddlPriceRange">
                                        <option value="0">Price Filter</option>
                                        <option value="1">100-3000</option>
                                        <option value="2">3000-5000</option>
                                        <option value="3">5000-10000</option>
                                        <option value="4">10000-20000</option>
                                        <option value="5">20000-50000</option>
                                    </select>

                                </div>
                            </li>
                        </ul>
                    </div>

                </div>
            </div>
        </div>
    </section>
    <section class="filter-sec mob-filter">
        <div class="container">
            <div class="row">

                <div class="col-7">
                    <%--<div class="product-sec-1">
                        <center>
             <h2 class="product-head"><%=strCName %></h2>
          </center>
                    </div>--%>
                </div>
                <div class="col-5">
                    <div class="">
                        <p>
                            <a class="btn btn-primary" data-toggle="collapse" href="#collapseExample" role="button" aria-expanded="false" aria-controls="collapseExample">Filter <i class="fa fa-filter" aria-hidden="true"></i>

                            </a>

                        </p>
                        <div class="collapse" id="collapseExample">
                            <div class="card card-body">

                                <ul class="new-list">
                                    <li>

                                        <select id="ddlDelivery_1">
                                            <option value="0">Delivery by</option>
                                            <option value="1">Same Day</option>
                                            <option value="2">Within 1 Day</option>
                                            <option value="3">Within 2 to 3 Days</option>
                                            <option value="4">Within 5 Days</option>
                                        </select>



                                    </li>
                                    <li>
                                        <label class="check-box-sec">
                                            Only in stock
                                            <input type="checkbox" id="chbINStock_1" />
                                            <span class="checkmark"></span>
                                        </label>
                                    </li>
                                    <li>
                                        <label class="check-box-sec">
                                            Highly rated by customer review
                                            <input type="checkbox" id="chbHighRecomend_1" />

                                            <%--<input type="checkbox">--%>
                                            <span class="checkmark"></span>
                                        </label>
                                    </li>
                                    <li>
                                        <div class="dropdown">
                                            <select id="ddlPriceRange_1">
                                                <option value="0">Price Filter</option>
                                                <option value="1">100-3000</option>
                                                <option value="2">3000-5000</option>
                                                <option value="3">5000-10000</option>
                                                <option value="4">10000-20000</option>
                                                <option value="5">20000-50000</option>
                                            </select>
                                        </div>
                                    </li>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>


            </div>
        </div>
    </section>

    <section class="phead-sec prd-sec-new">


        <div class="container">
            <div class="row">
                <div class="col-lg-12 col-md-12 col-sm-">
                    <div class="">
                        <h1 class="product-head"><%=h1Title %></h1>
                        <p class="m-t10 m-b20">
                            <%=srtDesc %>
                        </p>
                    </div>



                </div>
            </div>
        </div>
    </section>



    <section class="products-main">
    <div class="container">
        <div class="row"  id="productListBindingSec">
            <%--<%=strProducts %>--%>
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
    <section class="pdown-sec prd-sec-new">
        <div class="container">
            <div class="row">
                <div class="col-lg-12 col-md-12 col-sm-12">
                    <div class="prd-sec-btm">

                        <%=strDesc %>
                    </div>


                </div>
            </div>
        </div>
    </section>
    <section class="rblog-sec" id="divRelevantBlogs" runat="server">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <h3>Relevant Blogs</h3>
                </div>
                <%=strBlogs %>
                <%--<div class='col-sm-12 col-md-3'>
                <div class='blog-div newbloglist'>
                    <img src='/Img_Upload/7e02cdc0-4196-444a-ad13-9ab2a889d6cb_mob.png' class='img-responsive'>
<div class='blog-inner'>
<p> By <a href='' class='links'>Authorname</a> </p>  <p>13-May-2021</p>
                    <a href='/Blogs/Skin-Whitening-Injection'><h6>Skin Whitening Injection</h6></a>
</div>
                </div>
            </div>
                <div class="col-sm-12 col-md-3">
                <div class="blog-div newbloglist">
                    <img src="/Img_Upload/c9e240ce-4a44-48c9-b9ac-6aa8c5fc014b_mob.jpg" class="img-responsive">
<div class="blog-inner">
<p> By <a href="" class="links">Authorname</a> </p>  <p>13-May-2021</p>
                    <a href="/Blogs/Glutax-5GS-Micro-5000-MG-Skin-Whitening-Injections"><h6>Glutax 5GS Micro 5000 MG Skin Whitening Injections</h6></a>
</div>
                </div>
            </div>
                <div class="col-sm-12 col-md-3">
                <div class="blog-div newbloglist">
                    <img src="/Img_Upload/22667d6e-be89-4e13-94e9-04c9db0b4b42_mob.jpg" class="img-responsive">
<div class="blog-inner">
<p> By <a href="" class="links">Authorname</a> </p>  <p>13-May-2021</p>
                    <a href="/Blogs/Vita-Glow-Skin-Whitening-Night-Cream"><h6>Vita Glow Skin Whitening Night Cream</h6></a>
</div>
                </div>
            </div>
                <div class="col-sm-12 col-md-3">
                <div class="blog-div newbloglist">
                    <img src="/Img_Upload/ea3e571b-e3b4-4c9c-9388-4cc129763aa2_mob.png" class="img-responsive">
<div class="blog-inner">
<p> By <a href="" class="links">Authorname</a> </p>  <p>13-May-2021</p>
                    <a href="/Blogs/Glutathione-and-Its-Benefits"><h6>Glutathione and Its Benefits</h6></a>
</div>
                </div>
            </div>--%>
            </div>
        </div>
    </section>


    <div class="wtsapp2">
                <a href="https://api.whatsapp.com/send?phone=918960443238" target="_blank"><b>Free Consultation</b><img src="/img/whatsapp.png" alt="whatsapp icon"></a>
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
    <script src="/js/jquery-1.11.1.min.js"></script>
    <script src="/js/page/productslist.min.js"></script>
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
        })
    </script>
</asp:Content>

