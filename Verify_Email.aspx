<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Verify_Email.aspx.cs" Inherits="Verify_Email" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <div class="section-full content-inner shop-account">
        <div class="container">
        <div class="row">
            <div class="col-md-12">
                    <h1>Thank You, Your Email verified Successfully You can visit Below link to Login to Your Account</h1>     
                <br />
                <br />
                <a href="https://www.healthcarebeauty.in/login.aspx" style="float:right;" class="site-button">Visit</a>
            </div>
        </div>
    </div>
</div>
</asp:Content>

