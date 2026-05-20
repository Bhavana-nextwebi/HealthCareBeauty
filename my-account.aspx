<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="my-account.aspx.cs" Inherits="my_account" %>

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
                                <a class="nav-link active">My Account</a>
                            </li> 
                            <li class="nav-item">
                                <a class="nav-link" href="/my-orders.aspx">My Orders</a>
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
                                My Account
                            </div>

                            <div class="checkout-details w100">
                                <div class="checkout-details-in add-new">
                                    <asp:Label runat="server" ID="lblStatus" Width="100%" Visible="false"></asp:Label>
                                    <div class="address">
                                        <p style="font-size: 16px;">Add your address</p>

                                        <div class="row">
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtName" CssClass="form-control" placeholder="Name" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator runat="server" ID="rfvtxtNameR" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="cd"></asp:RequiredFieldValidator>
                                            </div>
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtEmail" CssClass="form-control" placeholder="Email Id" runat="server"></asp:TextBox>
                                                <asp:RegularExpressionValidator runat="server" ValidationGroup="cd" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" ErrorMessage="Invalid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                                <asp:RequiredFieldValidator runat="server" ID="rfvtxtEmailR" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="cd"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtCno" CssClass="form-control" onkeypress="return isNumber(event)" placeholder="Mobile number" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator runat="server" ID="rfvtxtCnoR" ControlToValidate="txtCno" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="cd"></asp:RequiredFieldValidator>
                                            </div>
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtFlat" CssClass="form-control" placeholder="Flat / House No. / Floor / Building" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtLocality" CssClass="form-control" placeholder="Colony / Street / Locality" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtLandmark" CssClass="form-control" placeholder="Landmark (optional)" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtPincode" CssClass="form-control" onkeypress="return isNumber(event)" placeholder="Pincode" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtCity" placeholder="City" CssClass="form-control" runat="server">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-lg-6 col-md-12 col-sm-12 m-b10">
                                                <asp:TextBox ID="txtDOB" CssClass="form-control date1" placeholder="DOB" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-6">
                                                <asp:Button ID="btnSub" CssClass="checkout-btn" ValidationGroup="cd" runat="server" Text="Update" OnClick="btnSub_Click" />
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




    <!-- Product -->
    <%--<div class="container">
                <div>
                    <div class="shop-form row">
                        <div class="col-lg-2 col-md-2 col-sm-6 m-b30">
                        </div>
                        <div class="col-lg-8 col-md-6 col-sm-6 m-b30">
                            <div class="checkout-heading">
                                <div class="row">
                                    <div class="col-md-8 col-sm-8 col-xs-8">My Account</div>
                                </div>
                            </div>

                            <br />
                            <div class="clearfix">&nbsp;</div>
                            <div class="clearfix">&nbsp;</div>
                        </div>
                        <div class="col-lg-2 col-md-2 col-sm-6 m-b30">
                        </div>
                    </div>

                    <div class="shop-form row">
                        <div class="col-lg-2 col-md-2 col-sm-6 m-b30">
                        </div>
                        <div class="col-lg-8 col-md-6 col-sm-6 m-b30">
                            <div class="checkout-heading">
                                <div class="row">
                                    <div class="col-md-8 col-sm-8 col-xs-8">Change Your Password</div>
                                </div>
                            </div>

                            <br />
                            <div class="clearfix">&nbsp;</div>
                            <div class="clearfix">&nbsp;</div>
                        </div>
                        <div class="col-lg-2 col-md-2 col-sm-6 m-b30">
                        </div>
                    </div>
                </div>
            </div>--%>
    <!-- Product END -->
    </div>
        <!-- contact area  END -->
    </div>
</asp:Content>

