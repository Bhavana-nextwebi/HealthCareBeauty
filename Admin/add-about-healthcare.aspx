<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-about-healthcare.aspx.cs" Inherits="add_about_healthcare" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .err {
            color: red !important;
        }
        .note-editor .note-editing-area{
            min-height:400px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Manage About Healthcare</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                            <div class="col-lg-12">
                                <label>About Healthcare<sup class="err">*</sup></label>
                                <asp:TextBox ID="txtAbout" runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote"></asp:TextBox>
                            </div>
                            <div class="col-lg-5 mt-4">
                                <asp:Button class="btn btn-primary" ID="btnSave" OnClick="btnSave_Click" runat="server" Text="Save" ValidationGroup="Save" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>