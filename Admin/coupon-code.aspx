<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="coupon-code.aspx.cs" Inherits="coupon_code" %>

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
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Add Coupon Code    <a data-toggle='modal' data-target='#sampleP' style="float: right; cursor: pointer;" class="viewMailDocs">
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
                                <label>Coupon Type<sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the Coupon Type from the dropdown menu '><i style="color: blue;">info</i></small></label>
                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" OnSelectedIndexChanged="ddlCouponType_SelectedIndexChanged" AutoPostBack="true" ID="ddlCouponType">
                                    <asp:ListItem Value="0">Coupon Type</asp:ListItem>
                                    <asp:ListItem Value="1">All</asp:ListItem>
                                    <%-- <asp:ListItem Value="2">Brand</asp:ListItem>
                                    <asp:ListItem Value="3">Category</asp:ListItem>--%>
                                    <asp:ListItem Value="4">Products</asp:ListItem>
                                    <%-- <asp:ListItem Value="5">Tags</asp:ListItem>--%>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" InitialValue="0" ControlToValidate="ddlCouponType" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-6" id="idSubCatg" runat="server">
                                <label>Select Product <sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the subcategory from the dropdown menu '><i style="color: blue;">info</i></small></label>
                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" ID="ddlCouponProduct" AutoPostBack="true" OnSelectedIndexChanged="ddlCouponProduct_SelectedIndexChanged">
                                    <%--<asp:ListItem Value="">Select Product</asp:ListItem>
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Select Product</asp:ListItem>--%>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" InitialValue="0" ControlToValidate="ddlCouponProduct" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-6" id="divMin" runat="server" visible="false">
                                <label>Mininum Order Value (INR) <sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Minimum Order value (INR)'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtCourseName" ID="txtMinOrdVal" />
                                <asp:FilteredTextBoxExtender ID="txtNumbers_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txtMinOrdVal" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtMinOrdVal" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty" Visible="false"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6" id="divMax" runat="server" visible="false">
                                <label>Maximum Order Value (INR) <sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Maximum Order value (INR)'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtMaxOrdVal" />
                                <%--<asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtMaxOrdVal" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>--%>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <label>Coupon Code <sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Coupon Code'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtCouponCode" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtCouponCode" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-6">
                                <label>Coupon Value <sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Coupon value'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 " ID="txtCouponValue" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCouponValue" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <label>Expeiry Date<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Expeiry Date'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 datepicker" ID="txtExpDate" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtExpDate" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-6">
                                <label>No.Of Usages<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='NO.Of Usages'><i style="color: blue;">info</i></small></label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtNoOfUsage" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtNoOfUsage" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="row" style="display: none">
                            <div class="col-lg-6">
                                <label>Description</label>
                                <asp:TextBox runat="server" data-id="txtDesc" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtDesc" />
                                <span></span>
                            </div>
                        </div>
                        <div class="row mt-2">
                            <div class="col-lg-5">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save Coupon Details" OnClick="btnSave_Click" ValidationGroup="Save" />
                            </div>
                            <div class="col-lg-12 mt-2">
                                <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Manage Authors</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 mt-4">
                                    <table class="table table-hover myTable" style="width: 100%;">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Coupon Type</th>
                                                <th>Product Name</th>
                                                <th>Coupon Code</th>
                                                <th>Coupon Value</th>
                                                <th>Minimum Value</th>
                                                <%--  <th>Maximum Value</th>--%>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%=strCouponCode %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Coupon Type</th>
                                                <th>Product Name</th>
                                                <th>Coupon Code</th>
                                                <th>Coupon Value</th>
                                                <th>Minimum Value</th>
                                                <%--  <th>Maximum Value</th>--%>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>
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

            $(".txtName").change(function () {
                $(".txtURL").val($(".txtName").val().toLowerCase().replace(/\./g, '').replace(/\//g, '').replace(/\\/g, '').replace(/\*/g, '').replace(/\?/g, '').replace(/\~/g, '').replace(/\ /g, '-'));
            });

            $(".textcount1").on('keyup', function (event) {
                var elem = $(this);
                var tps = elem.attr("data-id");
                var len = elem.val().length;
                elem.siblings('span').text("Character count : " + len);
                if (tps === "Title") {
                    if (len > 60) {
                        elem.siblings('span').css("color", "red");
                    }
                    else {
                        elem.siblings('span').css("color", "green");
                    }
                }
                else if (tps === "MetaDesc") {
                    if (len > 160) {
                        elem.siblings('span').css("color", "red");
                    }
                    else {
                        elem.siblings('span').css("color", "green");
                    }
                }
            });

            $('.deleteItem').on('click', function () {
                var elem = $(this);
                var id = $(this).attr('data-id');
                swal({
                    title: 'Are you sure to delete?',
                    text: "You won't be able to revert this!",
                    type: 'question',
                    showCancelButton: true,
                    confirmButtonText: 'Delete',
                    padding: '2em'
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            type: 'POST',
                            url: "coupon-code.aspx/Delete",
                            data: "{id: '" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: "json",
                            async: false,
                            success: function (data2) {
                                if (data2.d.toString() == "Success") {
                                    swal(
                                        'Deleted!',
                                        'Your file has been deleted.',
                                        'success'
                                    );
                                    elem.parent().parent().remove();
                                }
                                else if (data2.d.toString() == "Permission") {
                                    swal(
                                        'Error !',
                                        'Permission denied. Please contact to your administrator',
                                        'error'
                                    );
                                }
                                else {
                                    swal(
                                        'Error !',
                                        'There is some problem now.',
                                        'error'
                                    );
                                }
                            }
                        });
                    }
                })
            })
        });
    </script>
</asp:Content>

