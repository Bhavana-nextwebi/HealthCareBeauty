<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="thankyou.aspx.cs" Inherits="thankyou" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
        .thank_div {
            border-top: 1px solid #e78a03;
            padding: 4%;
        }
    </style>
    <div class="page-content bg-white">
     
        <div class="content-area" style="padding-top: 8px;">
            <div class="container">
             <div class="thank_div">
               <div class="section-head text-black text-center" style="margin-bottom: 0px; border-top: none !important">
                    <h2 class="text-primary m-b10">Thank You</h2>
                   <img src="/images/thankimg.jpg" style="width:60px" />
                    <%--<div class="dlab-separator-outer m-b0">
                        <div class="dlab-separator text-primary style-icon"><i class="flaticon-spa text-primary"></i></div>
                    </div>--%>
               </div>
                <div class="clearfix"></div>
                <div class="row" style="display: -webkit-box !important;">
                    <div class="col-md-12 text-center">
                     <h5>Your Order was Successfully Completed.</h5>
                        <p><a href="/">Continue Shopping <i class="fa fa-shopping-cart" aria-hidden="true"></i></a></p>
                    </div>
               </div>
              </div>
            </div>
        </div>
        </div>
</asp:Content>

