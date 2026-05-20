<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="cod-success.aspx.cs" Inherits="popup1_iu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="section-full content-inner">
        <!-- Product -->
        <div class="container">
            <div class="row w100">
                <div class="col-md-2">
                </div>
                <div class="col-md-8 text-center">
                    <h1>Thank You!<br />
                        Your order placed suceesfully.<br />
                        Your order id is <%=strStatus %><br />
                    </h1>
                </div>
                <div class="col-md-2">
                </div>
            </div>
            <div class="clearfix"></div>
            <br />
            <br />
            <div class="row w100">
                <div class="col-md-2">
                </div>
                <div class="col-md-8 text-center"><a class="site-button check-out" href="/">Continue Shopping</a></div>
            </div>
        </div>
    </div>
</asp:Content>

