<%@ Page Title="" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="Reviews.aspx.cs" Inherits="Reviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <link rel="canonical" href="<%=Request.Url.ToString() %>" />
    <asp:PlaceHolder ID="MetaPlaceHolder" runat="server"></asp:PlaceHolder>
    <style>
        .imgs {
            max-height: 200px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="reviews-breadgram" style="background: #f8f8f8;">
        <div class="breadcrumb-part">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <ul>
                            <li><a href="https://www.healthcarebeauty.in">Home <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                            </span></a></li>
                            <li><a href="/review/<%=strPLink %>"><%=strProductName %></a></li>

                        </ul>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="section-full content-inner reviews-head" style="background: #FFFEFD;">
        <div class="container">
            <div class="section-head text-black text-center" style="margin-bottom: 0px; border-top: none !important">
                <h1 class="text-primary m-b10"><%=strProductName %> Reviews</h1>
                <div class="dlab-separator-outer m-b0">
                    <div class="dlab-separator text-primary style-icon"><i class="flaticon-spa text-primary"></i></div>
                </div>
            </div>
        </div>
    </div>
    <section class="views" style="background: #FFFEFD;">
        <div class="container">
            <div class="row">
                <div class="col-lg-1"></div>
                <div class="col-lg-10 main-review">
                    <div class="row">
                        <div class="col-lg-12">
                            <div class="img-sec text-center">
                                <a href="/shop/<%=strPLink %>" target="_blank">
                                    <center>
                                                    <img class="imgs" alt="<%=strProductName %> reviews" title="<%=strProductName %> reviews" src="<%=strPImage %>" />
                                     </center>
                                </a>

                            </div>
                            <div class="new-para-sec pshotdesc">
                                <p>
                                    <%=strShortDesc %>
                                </p>

                            </div>

                        </div>
                        <div class="col-lg-12">

                            <ol class="comment-list">
                                <%=strRev %>
                                <%--<li class="comment">
                                    <div class="comment-body">
                                        <div class="comment-author vcard">
                                            <cite class="fn">vedavathi</cite> <span class="says">says:</span>
                                        </div>
                                        <div class="comment-meta"><a href="#">&nbsp;July 27, 2020 20:35 PM </a></div>

                                        <div class="ratings">
                                            <div class="rating-box">
                                                <div style="width: 100%" class="rating"></div>
                                            </div>
                                        </div>
                                        <p>
                                            Very Good Product for weight gain.
I have gained 6.5 kg in one month
                                        </p>

                                    </div>
                                </li>
                                <li class="comment">
                                    <div class="comment-body">
                                        <div class="comment-author vcard">
                                            <cite class="fn">Shruthi</cite> <span class="says">says:</span>
                                        </div>
                                        <div class="comment-meta"><a href="#">&nbsp;January 14, 2021 14:36 PM </a></div>

                                        <div class="ratings">
                                            <div class="rating-box">
                                                <div style="width: 80%" class="rating"></div>
                                            </div>
                                        </div>
                                        <p>
                                            I have tried many supplements in the market for weight gain but nothing worked. Then, one of my friends suggested taking the Health Tone Weight Gain Formula which really did wonders for me. I strongly recommend this product for gaining weight.
                                        </p>

                                    </div>
                                </li>--%>
                            </ol>
                            <div class="back-btn">
                                <center>
                           <div class="new-btn-1 site-button text-center"><a href="/shop/<%=strPLink %>"><i class="fa fa-arrow-left" aria-hidden="true"></i> Go Back</a></div>

                            </center>
                            </div>
                        </div>

                    </div>

                </div>
                <div class="col-lg-1"></div>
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
                <%=strAlternativeProd %>
            </div>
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
    </section>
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
        })
    </script>
</asp:Content>
