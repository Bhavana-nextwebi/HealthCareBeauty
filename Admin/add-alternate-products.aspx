<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-alternate-products.aspx.cs" Inherits="add_alternate_products" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .widget-content-area sup {
            color: red;
        }

        .fs-wrap {
            width: 100%;
        }

        .fs-dropdown {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div class="container">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Alternative Products <a data-toggle='modal' data-target='#sampleP' style="float: right; cursor: pointer;" class="viewMailDocs">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-info">
                                        <circle cx="12" cy="12" r="10"></circle><line x1="12" y1="16" x2="12" y2="12"></line><line x1="12" y1="8" x2="12.01" y2="8"></line></svg></a>
                                </h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <label>Select Product <sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the subcategory name from the dropdown menu '><i style="color: blue;">info</i></small></label>
                                <asp:DropDownList runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true" class="form-control mb-2 mr-sm-2 basic" ID="DropDownList1">
                                    <asp:ListItem Value="0">Select SubCategory</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" InitialValue="0" ControlToValidate="DropDownList1" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-6">
                                <label>Select Product <sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the product name from the dropdown menu '><i style="color: blue;">info</i></small></label>
                                <asp:DropDownList runat="server" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged" AutoPostBack="true" class="form-control mb-2 mr-sm-2 basic" ID="ddlProduct">
                                    <asp:ListItem Value="0">Select Product</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" InitialValue="0" ControlToValidate="ddlProduct" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-6">
                                <label>Map Products <sup>*</sup></label>
                                <asp:ListBox ID="chkMapProducts" runat="server" CssClass="lstChks" SelectionMode="Multiple"></asp:ListBox>

                            </div>
                        </div>
                        <div class="row mt-2">
                            <div class="col-lg-5">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save Course Details" OnClick="btnSave_Click" ValidationGroup="Save" />
                            </div>
                            <div class="col-lg-12 mt-2">
                                <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $(document).ready(function () {
                $('.lstChks').fSelect();
            });
        });
    </script>
</asp:Content>
