<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="my-orders.aspx.cs" Inherits="my_orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style>
        .sidebar ul > li:nth-child(2) > a {
            background-color: #00447C;
            color: #fff;
        }

        .HeadingLink {
            background-color: #615d5d !important;
            border-radius: 2px 2px 0 0;
            color: #fff !important;
            font-size: 18px;
            line-height: 20px;
            font-weight: 500;
            height: 48px;
            padding: 14px 24px;
            text-transform: capitalize;
        }


        td {
            font-size: 12px !important;
        }
         

        th {
            padding: 0px 10px !important;
            font-size: 14px !important;
            vertical-align: middle !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page-content bg-grey myAccountNewSection">
        <div class="section-full content-inner ">

            <div class="container">
                <div class="row">
                    <div class="col-lg-3">
                        <ul class="nav nav-tabs CustomizedNavTabsForHCB" id="myTab" role="tablist">
                            <li class="nav-item ">
                                <span class="nav-link HeadingLink">User Profile</span>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link " href="my-account.aspx">My Account</a>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link active">My Orders</a>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link" href="/UserPasswordChange.aspx">Change Password</a>
                            </li>
                            <li class="nav-item">
                                <asp:LinkButton CssClass="nav-link" runat="server" ID="LogOutBtn" OnClick="LogOutBtn_Click">
                                    Log out
                                </asp:LinkButton>
                                <%--          <a class="nav-link" href="/">Log out</a>--%>
                            </li>

                        </ul>

                    </div>
                    <div class="col-lg-9 col-md-12 col-sm-12 col-xs-12 ">

                        <div class="accountColumn">
                            <div class="checkout-heading">
                                My Orders
                            </div>

                            <div class="checkout-details w100">
                                <div class="checkout-details-in add-new">
                                    <asp:Label runat="server" ID="lblStatus" Width="100%" Visible="false"></asp:Label>
                                    <div class="address">

                                        <div class="row">
                                            <div class="OrderSearch">
                                                <div class="col-md-9" style="position: relative; float: left; margin-bottom: 15px">
                                                    <asp:TextBox runat="server" ID="txtSearch" Style="height: 45px;" CssClass="form-control" placeholder="Search By Booking No"></asp:TextBox>
                                                </div>
                                                <div class="col-md-3" style="position: relative; float: left; margin-bottom: 15px">
                                                    <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="site-button" OnClick="btnSearch_Click" />
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="table-responsive">
                                                    <table class="table table-bordered table-striped">
                                                        <thead class="checkout-heading">
                                                            <tr>
                                                                <th>S.No</th>
                                                                <th>Order No</th>
                                                                <th>Payment Mode</th>
                                                                <th>Order Date</th>
                                                                <th>TotalPrice</th>
                                                                <th>Status</th>
                                                                <th>View Receipt</th>
                                                            </tr>
                                                        </thead>
                                                        <%=strorders %>
                                                    </table>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>

