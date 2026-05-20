<%@ Page Language="C#" AutoEventWireup="true" CodeFile="receipt.aspx.cs" Inherits="receipt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Healthcarebeauty Order No - <%=strBookingId %></title>
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style type="text/css">
        body {
            background: #FFFFFF;
        }

        body, td, th, input, select, textarea, option, optgroup {
            font-family: Verdana, Arial, Helvetica, sans-serif;
            font-size: 12px;
            color: #000000;
        }

        h1 {
            text-transform: uppercase;
            color: #CCCCCC;
            text-align: left;
            font-size: 24px;
            font-weight: normal;
            padding-bottom: 5px;
            margin-top: 0px;
            margin-bottom: 15px;
            border-bottom: 1px solid #CDDDDD;
            background-color: #f3f3f3;
        }

            h1 span {
                color: #333;
                float: right;
                padding: 25px 15px;
            }

        .store {
            width: 100%;
            margin-bottom: 20px;
        }

        .div2 {
            float: left;
            display: inline-block;
        }

        .div3 {
            float: right;
            display: inline-block;
            padding: 5px;
        }

        .heading td {
            background: #f3f3f3;
        }

        .address, .product {
            border-collapse: collapse;
        }

        .address {
            width: 100%;
            margin-bottom: 20px;
            border-top: 1px solid #CDDDDD;
            border-right: 1px solid #CDDDDD;
        }

            .address th, .address td {
                border-left: 1px solid #CDDDDD;
                border-bottom: 1px solid #CDDDDD;
                padding: 5px;
                vertical-align: text-bottom;
            }

            .address td {
                width: 50%;
            }

        .product {
            width: 100%;
            margin-bottom: 20px;
            border-top: 1px solid #CDDDDD;
            border-right: 1px solid #CDDDDD;
        }

            .product td {
                border-left: 1px solid #CDDDDD;
                border-bottom: 1px solid #CDDDDD;
                padding: 5px;
            }

        tr.second-row td {
            border-top: 0px !important;
        }

        tr.first-row td {
            border-bottom: 0px !important;
        }

        td.rate-sec {
            border-top: 0px solid #CDDDDD !important;
        }

        .mainsty {
            border-right: 1px solid #CDDDDD !important;
        }

        .formalign {
            padding-left: 100px !important;
            padding-right: 100px !important;
            padding-top: 50px !important;
            padding-bottom: 50px !important;
        }
    </style>
    <script src="js/jquery-1.12.0.min.js"></script>
    <script src="js/MyCustom1.js"></script>
    <script>
        $(document).ready(function () {
            $("#Button1").click(function () {
                $("#Button1").css("display", "none");
                window.print();
                $("#Button1").css("display", "block");
            });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server" class="formalign">
        <div style="page-break-after: always;">
            <h1>
                <img src="/images/blogimgs/healthcarebeauty-logo.png" style="max-height: 60px; padding: 10px 5px 1px;" />
                <span>Order Details - Healthcarebeauty</span></h1>
            <table class="store">
                <tr>
                    <td>Healthcarebeauty<br />
                        Website: https://www.healthcarebeauty.in<br />
                        E-Mail : order@healthcarebeauty.in<br />
                        Mobile : +91 8960443238                     </td>
                    <td align="right" valign="top">
                        <table>
                            <tr>
                                <%--   <td><b>Order No&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:</b></td>
                                <td><%=strBookingId %></td>--%>
                            </tr>
                            <tr>
                                <%-- <td><b>Order Date&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:</b></td>
                                <td><%=strBookDate %></td>--%>
                            </tr>
                            <tr>
                                <%-- <td><b>Order Status&nbsp;&nbsp;&nbsp;&nbsp;:</b></td>
                                <td><%=strBookStatus %></td>--%>
                            </tr>
                            <tr>
                                <%-- <td><b>Payment Mode&nbsp;:</b></td>
                                <td><%=strPayMode %></td>--%>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table class="address">
                <tr class="heading">
                    <td width="50%"><b>Customer Delivery address </b></td>
                    <td width="50%"><b>Order Details </b></td>
                </tr>
                <tr>
                    <td>Name : <%=strName %>
                        <br />
                        <%=strContact %><br />
                        Email : <%=StrEmail %><br />
                        <br />
                        <%=straddr %><br />
                        <%=strland %>
                    </td>
                    <td>Order No : <%=strBookingId %><br />
                        Order Date : <%=strBookDate %><br />
                        Order Status : <%=strBookStatus %><br />
                        Payment Mode : <%=strPayMode %>
                    </td>
                </tr>
            </table>
            <table class="product">
                <tr class="heading">
                    <td><b>SI.NO</b></td>
                    <td><b>Item</b></td>
                    <td align="right"><b>Quantity</b></td>
                    <td align="right"><b>Price</b></td>
                    <td align="right"><b>Total</b></td>
                </tr>
                <%=strPackage %>
                <tr id="trsub" runat="server">
                    <td align="right" colspan="4"><b>Subtotal</b></td>
                    <td align="right" class="mainsty">₹  <%=strsubtot %></td>
                </tr>
                <tr id="trship" runat="server">
                    <td align="right" colspan="4"><b>Shipping charge</b></td>
                    <td align="right" class="mainsty">₹  <%=strshpamt %></td>
                </tr>
                <tr id="trdis" runat="server">
                    <td align="right" colspan="4"><b>Discount</b></td>
                    <td align="right" class="mainsty">- ₹  <%=strDis %></td>
                </tr>
                <%--   <tr id="trcpdis" runat="server" visible="false">
                    <td align="right" colspan="5"><b>Coupon Discount</b></td>
                    <td align="right" class="mainsty">- ₹  <%=strAddDiscount %></td>
                </tr>--%>
                <tr>
                    <td align="right" colspan="4"><b>Booking Amount:</b></td>
                    <td align="right" class="mainsty">&#8377 <%=strPaidAmt %></td>
                </tr>
                <%=strcodAmt %>
                <tr id="trtotal" runat="server">
                    <td align="right" colspan="4"><b>Total amount</b></td>
                    <td align="right" class="mainsty">₹  <%=strTotalAmt %></td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr style="border: none">
                    <td colspan="5" align="center">
                        <asp:Button ID="Button1" runat="server" Text="Print" /></td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
