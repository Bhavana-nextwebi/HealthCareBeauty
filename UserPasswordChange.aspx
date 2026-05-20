<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="UserPasswordChange.aspx.cs" Inherits="my_account" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style>
        .add-new {
            background: #ffffff;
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
    </style>
    <script>
        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }
    </script>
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
                                <a class="nav-link " href="/my-account.aspx">My Account</a>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link" href="/my-orders.aspx">My Orders</a>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link active">Change Password</a>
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
                                Change Password
                            </div>
                            <asp:Label runat="server" ID="Label1" Width="100%" Visible="false"></asp:Label>
                            <div class="checkout-details w100">
                                <div class="checkout-details-in add-new">
                                    <asp:Label runat="server" ID="Label2" Width="100%" Visible="false"></asp:Label>
                                    <div class="address">
                                        <div class="row">
                                            <div class="col-lg-5 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtPswd" CssClass="form-control" TextMode="Password" placeholder="Enter New Password" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator runat="server" ID="rfvtxtPswd" ControlToValidate="txtPswd" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="ch"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-lg-5 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtCPwd" CssClass="form-control" TextMode="Password" placeholder="Enter Confirm Password" runat="server"></asp:TextBox>
                                                <asp:CompareValidator Display="Dynamic" runat="server" ID="cftxtpwd" ControlToCompare="txtPswd" ControlToValidate="txtCPwd" ForeColor="Red" ErrorMessage="Password Didn't Match" ValidationGroup="ch"></asp:CompareValidator>
                                                <asp:RequiredFieldValidator runat="server" ID="rfvtxtCPwd" ControlToValidate="txtCPwd" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="ch"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-6">
                                                <asp:Button ID="btnChange" CssClass="checkout-btn" ValidationGroup="ch" runat="server" Text="Change" OnClick="btnChange_Click" />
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

