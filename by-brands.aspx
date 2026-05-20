<%@ Page Title="" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="by-brands.aspx.cs" Inherits="by_brands" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="canonical" href="<%=Request.Url.ToString() %>" />
      <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <asp:PlaceHolder ID="MetaPlaceHolder" runat="server"></asp:PlaceHolder>
    <style>
        .item-box {
            border-radius: 5px;
            background: #fff;
            margin-bottom: 20px;
            /*border: 1px solid #e2e2e2f7;*/
        }

        .section-full {
            background-attachment: fixed;
        }

        .lsb-control-panel {
            display: none !important;
        }

        .about-hair-content h1 {
            /*font-family: "Great Vibes",cursive;*/
            font-family: 'AvenirLTStd-Light';
            font-size: 40px;
            line-height: 38px;
            margin-bottom: 30px;
            margin-top: 0;
        }

        .img-responsive {
            max-width: 100%;
            width: 100%;
        }

        .item-box {
            /*padding:17px 13px;*/
            padding: 17px 13px 0px 13px;
            border: 1px solid #e78a03;
        }

        .product-sec-1 {
            margin-top: 30px;
        }

        .item-box img {
            border-radius: 2px;
        }

        .item-box h6 {
            height: 48px;
        }

        @media only screen and (min-width: 677px) {
            .hidden-xs {
                display: block;
            }
        }
    </style>

    <script type="application/ld+json">
            {
                "@context": "https://www.schema.org/",
                "@type": "Product",
                "name": "<%=strCName %> | Healthcarebeauty",
                "description": "<%=Page.MetaDescription %>",
                "image": "https://www.healthcarebeauty.in/images/healthcare-logo.png",
                "brand": {
                    "@type": "Thing",
                    "name": "Healthcarebeauty"
                },
                "aggregateRating": {
                    "@type": "AggregateRating",
                    "ratingValue": "4.9",
                    "ratingCount": "1658"
                } 
            }
    </script>

    <script type="application/ld+json">
    {
      "@context": "https://schema.org",
      "@type": "FAQPage",
      "mainEntity": [{
        "@type": "Question",
        "name": "How fast will it take for one to experience skin whitening after taking Glutathione tablets?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "Duration of regular systemic impact on an average individual:<br/>
Fair to mediocre brown Complexion – 1 to 3 Months<br/>
Dark Brown Complexion – 1 to 6 Months<br/>
Extremely dark Complexion – 6 to 12 months<br/>
Black Complexion – 12 to 24 months"
        }
      }, {
        "@type": "Question",
        "name": "Why some people get results quickly and others take a long time while using glutathione products?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "Everybody has different metabolism and body weight. The fact that some people see results quickly is because their bodies have absorbed the components well and that's why it gives them a fast result."
        }
      }, {
        "@type": "Question",
        "name": "What is the recommended dosage of glutathione to achieve faster and visible results?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "To achieve a faster result the right dosage for several people must be based on his/her body weight and skin tone. The standard dosage is 20-40mg per kilogram of body weight for 3 to 6 months."
        }
      }, {
        "@type": "Question",
        "name": "Do you think it is right to take a higher dosage of GLUTATHIONE  TABLETS?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "There is no such thing as overdosage in whitening supplements. Fundamentally Glutathione is given at a daily dose of more than 500mg to certain patients. GLUTATHIONE and its components are all supplements; they are in existence in our body. They are water-soluble which just means that if there's anything in excess, it will be just excreted through urine or bile. Some people with darker skin tone report that taking GLUTATHIONE along with vitamin C for three to six months or more lightens the color of their skin."
        }
      }, 
         {
        "@type": "Question",
        "name": "Is it ok to continue some whitening cream or gel along with GLUTATHIONE TABLETS?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text":"There is no problem if you continue using your usual skincare regimen (creams, lotions) but once the whitening process has started you might not need to purchase any creams to apply on skin. GLUTATHIONE  TABLET alone is ok and you will see it for yourself"}
      
      },
         {
        "@type": "Question",
        "name": "How does the GLUTATHIONE TABLETS process start? Can it give an equal skin tone all over?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "The reason why skin becomes white by using GLUTATHIONE TABLETS is that it reverses the dark melanin pigments turning to a light pigment and reduces melanocytes which produce melanin. Less the melanin, whiter the skin. The whitening process starts inside the skin going outside, that's the reason why it takes time to be able to see an initial change in your skin tone. The whitening process goes head to foot meaning that you will have a white even skin tone in your whole body."
        }
      },
         {
        "@type": "Question",
        "name": "How do I consider GLUTATHIONE  TABLETS? Is it a drug, vitamin, or supplement?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "GLUTATHIONE  TABLETS can be considered as food/dietary supplements. This is not a drug and so there are no known contradictions and precautions to be taken into consideration."
        }
      },
         {
        "@type": "Question",
        "name": "Is it ok to take it along with my other medication? Is there anything I avoid when taking GLUTATHIONE  TABLETS?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "GLUTATHIONE TABLETS shouldn't be taken by people taking the anti-psychotic drug and chemotherapeutic drug. Avoid taking alcoholic beverages; the appearance of alcohol in the stomach is one reason for your body to not fully grasp the whitening pill."
        }
      },
         {
        "@type": "Question",
        "name": "Once I have achieved the skin tone I want, is it ok to stop taking GLUTATHIONE TABLETS or should I continue it?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "It is advisable to continue taking even though you have achieved the skin tone you want. Take 1 tablet a day as maintenance."
        }
      },
         {
        "@type": "Question",
        "name": "Are the whitening effects of GLUTATHIONE TABLETS permanent? Will my skin go back to its original color once I quit it?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "Its whitening effects are permanent only if you will maintain it (by avoiding exposure to sunlight). You won't go back to your original skin color even if you stop taking these supplements, however, there is a tendency for you to be tan or darken your skin if you expose yourself to sunlight and other harsh elements."
        }
      },
         {
        "@type": "Question",
        "name": "Will exposure to sun affect the whitening or is it bad when I am taking GLUTATHIONE  TABLETS?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "Sunlight provides vitamin D but it is not safe for our skin to be exposed from it for the fact that our ozone layer is much depleted and so will not protect us from UV rays. Disclosure to sunlight will indirectly affect the whitening process since it enhances the melanin pigments to the skin, thus, it might delay the whitening process. It's not bad to be exposed to sunlight but at least have protection and be certain, not to be exposed for a long period."
        }
      },
         {
        "@type": "Question",
        "name": "What if I am taking GLUTATHIONE  TABLETS and am exposed to sunlight, what should I do?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "Apply sunblock or sunscreen lotion that has an SPF of 45-60. It will shield you from the harmful effects of the sun."
        }
      },
         {
        "@type": "Question",
        "name": "Is there any unfortunate side effect from long time use of GLUTATHIONE TABLETS?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "There are no side effects or interactions known with oral administration of GLUTATHIONE TABLETS even in its continued use."
        }
      },
         {
        "@type": "Question",
        "name": "Can slimming pills be taken along with GLUTATHIONE TABLETS?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "L-GLUTATHIONE is recognized as a supplement and therefore safe to be used with other medications, vitamins, or supplements."
        }
      },
         {
        "@type": "Question",
        "name": "Is it safe to be taken by young teens who want to be white?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text": "Yes, it is safe to be taken by young teens from age 14 years and to all ages who also want to be white. Henceforth, the right dosage should be taken into consideration."
        }
      },{
        "@type": "Question",
        "name": "How long will it take to gain results?",
        "acceptedAnswer": {
          "@type": "Answer",
          "text":"Following is the standard duration for each skin color:
Medium brown skin: 1-3 months
Dark brown skin: 3-6 months
Very dark skin: 6-12 months
Black skin: 2 years or more"}
        }]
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
  "name": "Brands",
  "item": "https://www.healthcarebeauty.in/brands/<%=strBUrl %>"
},{
  "@type": "ListItem",
  "position": 3,
  "name": "<%=strCName %>",
  "item": "https://www.healthcarebeauty.in/brands/<%=strBUrl %>"
} ]
}
    </script>




</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="section-full content-inner product-page new-products-lists">

        <div class="breadcrumb-part">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <ul>
                            <li><a href="https://www.healthcarebeauty.in">Home <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                            </span></a></li>
                            <li><a href="#">Brands <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                            </span></a></li>
                            <li><%=strCName %></li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    </section>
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
    <%--<div class="container">
            <div class="row">
                <div class="col-lg-5"></div>
                <div class="col-lg-7">
                    <div class="desk-filter">
                        <ul class="new-list">

                            <li>
                                <div class="dropdown">
                                    <button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                                        Delivery by
                                    </button>
                                    <div class="dropdown-menu" aria-labelledby="dropdownMenuButton">
                                        <a class="dropdown-item" href="#">Same Day</a>
                                        <a class="dropdown-item" href="#">Within 1 Day</a>
                                        <a class="dropdown-item" href="#">Within 2 to 3 Days</a>
                                        <a class="dropdown-item" href="#">Within 5 Days</a>
                                    </div>
                                </div>

                            </li>
                            <li>
                                <label class="check-box-sec">
                                    Only in stock
  <input type="checkbox">
                                    <span class="checkmark"></span>
                                </label>
                            </li>
                            <li>
                                <label class="check-box-sec">
                                    Highly Rated by Customer Review
  <input type="checkbox">
                                    <span class="checkmark"></span>
                                </label>
                            </li>
                            <li>
                                <div class="dropdown">
                                    <button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton1" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                                        Price Filter
                                    </button>
                                    <div class="dropdown-menu" aria-labelledby="dropdownMenuButton1">
                                        <a class="dropdown-item" href="#">100-3000</a>
                                        <a class="dropdown-item" href="#">3000-5000</a>
                                        <a class="dropdown-item" href="#">5000-10000</a>
                                        <a class="dropdown-item" href="#">10000-20000</a>
                                        <a class="dropdown-item" href="#">20000-50000</a>
                                    </div>
                                </div>
                            </li>
                        </ul>
                    </div>
                    <div class="mob-filter">
                        <p>
                            <a class="btn btn-primary" data-toggle="collapse" href="#collapseExample" role="button" aria-expanded="false" aria-controls="collapseExample">Filter <i class="fa fa-filter" aria-hidden="true"></i>

                            </a>

                        </p>
                        <div class="collapse" id="collapseExample">
                            <div class="card card-body">
                                <ul class="new-list">
                                    <li>
                                        <div class="dropdown">
                                            <button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton11" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                                                Delivery by
                                            </button>
                                            <div class="dropdown-menu" aria-labelledby="dropdownMenuButton11">
                                                <a class="dropdown-item" href="#">Same Day</a>
                                                <a class="dropdown-item" href="#">Within 1 Day</a>
                                                <a class="dropdown-item" href="#">Within 2 to 3 Days</a>
                                                <a class="dropdown-item" href="#">Within 5 Days</a>
                                            </div>
                                        </div>

                                    </li>
                                    <li>
                                        <label class="check-box-sec">
                                            Only in stock
  <input type="checkbox">
                                            <span class="checkmark"></span>
                                        </label>
                                    </li>
                                    <li>
                                        <label class="check-box-sec">
                                            Highly Rated by Customer Review
  <input type="checkbox">
                                            <span class="checkmark"></span>
                                        </label>
                                    </li>
                                    <li>
                                        <div class="dropdown">
                                            <button class="btn btn-secondary dropdown-toggle" type="button" id="dropdownMenuButton12" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                                                Price Filter
                                            </button>
                                            <div class="dropdown-menu" aria-labelledby="dropdownMenuButton12">
                                                <a class="dropdown-item" href="#">100-3000</a>
                                                <a class="dropdown-item" href="#">3000-5000</a>
                                                <a class="dropdown-item" href="#">5000-10000</a>
                                                <a class="dropdown-item" href="#">10000-20000</a>
                                                <a class="dropdown-item" href="#">20000-50000</a>
                                            </div>
                                        </div>
                                    </li>
                                </ul>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>--%>
    <section class="phead-sec prd-sec-new">


        <div class="container">
            <div class="row">
                <div class="col-lg-12 col-md-12 col-sm-12">
                    <div>
                        <h1 class="product-head"><%=h1Title %></h1>
                        <%--<p class="m-t10 m-b20">
                    <%=strShortDesc %>
                </p>--%>
                        <%=strShortDesc %>
                        <%--<p class="m-t10">
                    A bright, fair, and glowing skin will never go out of fashion, but it is a little difficult to manage a healthy skin regime in the hassle of today’s lifestyle. There are so many skin brightening treatments available in the market that can be taken advantage of. All you have to do is choose the best option under the guidance of a dermatologist and let the fairness miracle happen.
                    </p>
                    <p class="m-t10">
What Is A Skin Whitening Injection?
Skin whitening injections use glutathione, a skin lightening agent. There are glutathione pills sold in the market as well. This element acts on the melanin and turns eumelanin into pheomelanin, which is a pigment that is commonly found in fair-skinned people. It also stops the production of an enzyme called tyrosinase, which is involved in making melanin in the body. In short, GSH injection helps in protecting the skin from UV radiation and reducing the amount of melanin present in the body.

Must Read: Glutathione Injections: Benefits, Cost And Side Effects
                </p>--%>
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
                        <%=strBrandDesc %>
                        <%--<p class="m-t10 m-b20">
                    A bright, fair, and glowing skin will never go out of fashion, but it is a little difficult to manage a healthy skin regime in the hassle of today’s lifestyle. There are so many skin brightening treatments available in the market that can be taken advantage of. All you have to do is choose the best option under the guidance of a dermatologist and let the fairness miracle happen.

What Is A Skin Whitening Injection?
Skin whitening injections use glutathione, a skin lightening agent. There are glutathione pills sold in the market as well. This element acts on the melanin and turns eumelanin into pheomelanin, which is a pigment that is commonly found in fair-skinned people. It also stops the production of an enzyme called tyrosinase, which is involved in making melanin in the body. In short, GSH injection helps in protecting the skin from UV radiation and reducing the amount of melanin present in the body.

Must Read: Glutathione Injections: Benefits, Cost And Side Effects
                </p>--%>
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
                <%--<div class="col-sm-12 col-md-3">
                <div class="blog-div newbloglist">
                    <img src="/Img_Upload/7e02cdc0-4196-444a-ad13-9ab2a889d6cb_mob.png" class="img-responsive">
<div class="blog-inner">
<p> By <a href="" class="links">Authorname</a> </p>  <p>13-May-2021</p>
                    <a href="/Blogs/Skin-Whitening-Injection"><h6>Skin Whitening Injection</h6></a>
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
                                    <input type="submit" id="btnSubmit" class="ttm-btn ttm-btn-size-md ttm-btn-bgcolor-skincolor quick-enquiry" value="submit" />
                                    <%--<button type="submit" id="btnSubmit" class="ttm-btn ttm-btn-size-md ttm-btn-bgcolor-skincolor quick-enquiry" value="">
                                                Submit
                                            </button>--%>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>

            </div>

        </div>
    </div>
    <script src="/js/jquery-1.11.1.min.js"></script>
    <script src="/js/page/bybrands.min.js"></script>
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

