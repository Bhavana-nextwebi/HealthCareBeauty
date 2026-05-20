<%@ Page Title="Contact HealthcareBeauty – Skin Whitening & Wellness Support" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="contact-us.aspx.cs" Inherits="contact_us" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--<title>Contact HealthcareBeauty – Skin Whitening & Wellness Support</title>--%>
    <meta name="keywords" content="HealthcareBeauty contact, skincare products, glutathione products, beauty product queries, customer care India, skin whitening products, call HealthcareBeauty" />
    <meta name="description" content="Reach HealthcareBeauty for skin whitening and health management product queries, orders & expert advice. Call, WhatsApp or email us today. Delivery across India.">
    <meta name="og:title" content="Contact HealthcareBeauty – Skin Whitening & Wellness Support" />
    <meta name="og:type" content="Website" />
    <meta name="og:url" content="https://www.healthcarebeauty.in/contact-us.aspx" />
    <meta property="og:image" content="https://www.healthcarebeauty.in/img/hcb-ogimage.jpg">
    <meta name="og:site_name" content="Health Care Beauty" />
    <meta name="og:description" content="Reach HealthcareBeauty for skin whitening and health management product queries, orders & expert advice. Call, WhatsApp or email us today. Delivery across India." />
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style>
        .capcha-refreshbox {
            height: 20px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="section-full content-inner contact-style-1" style="background: #FFFEFD;">
        <div class="container">
            <div class="section-head text-black text-center" style="margin-bottom: 30px; border-top: none !important">
                <h1 style="text-align: center; font-size: 28px; letter-spacing: 0.5px; text-transform: uppercase; font-weight: 500; margin-top: 0px; margin-bottom: 0px;">Contact Us</h1>

            </div>
            <br />
            <div class="row">
                <!-- right part start -->
                <div class="col-lg-6 col-md-6 d-lg-flex d-md-flex">
                    <div class="p-a30 border bg-white m-b30 contact-area border-1 align-self-stretch" style="width: 100%; box-shadow: 0 0 20px rgba(42, 203, 53, 0.3); border: none !important">
                        <h3>Contact Info</h3>
                        <br />
                        <ul class="no-margin">
                            <li class="icon-bx-wraper left m-b30">
                                <div class="icon-bx-xs border-1"><a href="#" class="icon-cell"><i class="ti-location-pin"></i></a></div>
                                <div class="icon-content">
                                    <h6 class="text-uppercase m-tb0 dlab-tilte">Address:</h6>
                                    <%--<p>
                                        <b>Health Care Beauty Products</b><br />
                                        #31, 1st floor, Chelekere Village
Kalyan Nagar Near Croma Showroom,
Bengaluru, Karnataka 560043
                                    </p>--%>
                                    <p>
                                        <b>HealthCareBeauty Products</b><br />
                                       Etrade Solutions<br />
 Bangalore,<br />
 Karnataka, 560048.
                                    </p>
                                </div>
                            </li>

                            <li class="icon-bx-wraper left m-b30">
                                <div class="icon-bx-xs border-1"><a href="#" class="icon-cell"><i class="ti-location-pin"></i></a></div>
                                <div class="icon-content">
                                    <h6 class="text-uppercase m-tb0 dlab-tilte"> Office:</h6>
                                    <p>
                                     Bengaluru (Bangalore)
                                    </p>
                                </div>
                            </li>
                            <li class="icon-bx-wraper left  m-b30">
                                <div class="icon-bx-xs border-1"><a href="#" class="icon-cell"><i class="ti-email"></i></a></div>
                                <div class="icon-content">
                                    <h6 class="text-uppercase m-tb0 dlab-tilte">Email:</h6>
                                    <%--                                    <p><a href="mailto:itsshashi001@gmail.com">itsshashi001@gmail.com</a></p>--%>
                                    <p>
                                        <a href="mailto:order@healthcarebeauty.in">order@healthcarebeauty.in</a>
                                        <br />
                                        <a href="mailto:info@healthcarebeauty.in">info@healthcarebeauty.in</a>
                                    </p>
                                </div>
                            </li>
                            <li class="icon-bx-wraper left">
                                <div class="icon-bx-xs border-1"><a href="#" class="icon-cell"><i class="ti-mobile"></i></a></div>
                                <div class="icon-content">
                                    <h6 class="text-uppercase m-tb0 dlab-tilte">PHONE</h6>
                                    <p><a href="tel:+918960443238">+91 8960443238</a></p>
                                    <p><a href="tel:+918904240871">+91 8904240871</a></p>
                                </div>
                            </li>
                        </ul>
                        <%-- <div class="m-t20">
                            <ul class="dlab-social-icon dlab-social-icon-lg">
                                <li><a href="https://www.facebook.com/BestHealthCareBeauty/" class="fa fa-facebook bg-primary"></a></li>
                                <li><a href="javascript:void(0);" class="fa fa-twitter bg-primary"></a></li>
                                <li><a href="javascript:void(0);" class="fa fa-linkedin bg-primary"></a></li>
                                <li><a href="javascript:void(0);" class="fa fa-google-plus bg-primary"></a></li>
                            </ul>
                        </div>--%>
                    </div>
                </div>
                <!-- right part END -->
                <!-- Left part start -->
                <div class="col-lg-6 col-md-6">
                    <div class="p-a30 m-b30 bg-white clearfix" style="width: 100%; box-shadow: 0 0 20px rgba(42, 203, 53, 0.3); border: none !important">
                        <h3>Send Message Us</h3>

                        <div>
                            <input type="hidden" value="Contact" name="dzToDo">
                            <asp:ScriptManager ID="ScriptManager1" runat="server" />

                            <div class="row">
                                <div class="col-lg-12">
                                    <div class="form-group">
                                        <asp:Label ID="lblStatus" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-lg-12">
                                    <div class="form-group">
                                        <div class="input-group">
                                            <asp:TextBox ID="txtName" class="form-control" placeholder="Your Name" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtName" Display="Dynamic" ValidationGroup="Contact" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-12">
                                    <div class="form-group">
                                        <div class="input-group">
                                            <asp:TextBox ID="txtEmail" class="form-control" placeholder="Your Email Id" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" ValidationGroup="Contact" SetFocusOnError="true" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="tf1" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ValidationGroup="Contact" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Invalid E-mail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-12">
                                    <div class="form-group">
                                        <div class="input-group">
                                            <asp:TextBox ID="txtPhone" class="form-control" placeholder="Your Phone Number" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtPhone" Display="Dynamic" ForeColor="Red" ValidationGroup="Contact" SetFocusOnError="true" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-12">
                                    <div class="form-group">
                                        <div class="input-group">
                                            <asp:TextBox ID="txtMessage" TextMode="MultiLine" class="form-control" placeholder="Your Message..." runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-4">
                                    <div class="form-group mt-3">
                                        <asp:Image ID="Image1" class="img-captcha" CssClass="border-width: 0px;" src="/capchanum.aspx?637725949916051783" runat="server" />
                                        <asp:ImageButton ID="ImageButton1" OnClick="ImageButton1_Click1" CssClass="capcha-refreshbox" formnovalidate="" ImageUrl="~/images/refresh.jpg" runat="server" />
                                    </div>
                                </div>
                                <div class="col-lg-8">
                                    <div class="form-group">
                                        <asp:TextBox ID="txtCaptcha" placeholder="Please enter result here" CssClass="form-control capcha-box" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" CssClass="clearfix" Display="Dynamic" ForeColor="Red" ControlToValidate="txtCaptcha" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Enter Captcha here"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-lg-12">
                                    <asp:UpdatePanel ID="contactus" runat="server">
                                        <ContentTemplate>
                                            <asp:Button ID="Button1" class="site-button" OnClick="Button1_Click" ValidationGroup="Contact" runat="server" Text="SUBMIT" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Left part END -->

            </div>
        </div>
    </div>

</asp:Content>

