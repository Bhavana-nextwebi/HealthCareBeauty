<%@ Page Title="" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="pay-error.aspx.cs" Inherits="pay_error" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="section-full p-t40 p-b100 our-projects-galery cartpagesec" style="margin-top:80px;">
        <div class="container">
            <div class="row">
                <div class="col-md-12 text-center">
                    <h1>"Transaction failed ! Kindly try again."</h1>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

