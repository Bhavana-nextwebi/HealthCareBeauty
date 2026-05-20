<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="order-status.aspx.cs" Inherits="popup1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
     <style>
        @media only screen and (min-width:280px) and (max-width:767px) {
            .order-success-msg h1{
                font-size:24px;
            }
                .content-inner {
        padding-bottom: 20px;
        padding-top: 40px;
    }
               
        }
         .btn-sec-one{
                    margin-top:20px!important;
                }
         .content-inner {
    padding-top: 70px!important;
    padding-bottom: 50px;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="section-full content-inner order-success-msg">
        <!-- Product -->
        <div class="container">
            <div class="row w100">
                <div class="col-md-2">
                </div>
                <div class="col-md-8 text-center">
                    <h1>Thank You!<br />
                        Your payment processed suceesfully.<br />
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
                <div class="col-md-8 text-center btn-sec-one"><a class="site-button check-out" href="/">Continue Shopping</a></div>
            </div>
        </div>
    </div>

    <script>
        gtag("event", "purchase", {
            transaction_id: "<%=strTransId%>",
            value: <%=strTotal%>,
            tax:  <%=strTax%>,
            shipping:  <%=strShip%>,
            currency: "INR",
            coupon: "<%=strCC%>",
            items: [ <%=stritemList%>
                ]
        });
    </script>
</asp:Content>

