<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="view-products.aspx.cs" Inherits="view_products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Manage Products</h4>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-3">
                                <label>
                                    Select Type
                                </label>
                                <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 basic" AutoPostBack="true" OnSelectedIndexChanged="ddltype_SelectedIndexChanged" ID="ddltype">
                                    <asp:ListItem Value="0">Select Type</asp:ListItem>
                                    <asp:ListItem Value="1">Category</asp:ListItem>
                                    <asp:ListItem Value="2">Brand</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-3">
                                <label>Select Product Type</label>
                                <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 basic" AutoPostBack="true" OnSelectedIndexChanged="ddlproduttype_SelectedIndexChanged" ID="ddlproduttype">
                                    <asp:ListItem Value="0">Select </asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-2">
                                <label>
                                    Total No of Products
                                </label>
                                <asp:TextBox ID="TxtNoofProduct" runat="server" CssClass="form-control"> </asp:TextBox>
                            </div>

                             <div class="col-lg-2">
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn btn-primary" Text="Search" OnClick="btnSearch_Click" style="margin-top: 35px;" />

                        </div>
                        </div>


                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 ">
                                    <table class="table table-hover myTable" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Product Name</th>
                                                <th>Sub Category</th>
                                                <th>Brand</th>
                                                <th>Status</th>
                                                <th>Publish ?</th>
                                                <th>Featured ?</th>
                                                <th>Stock ?</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%=strProductsList %>
                                        </tbody>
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
                            url: "view-products.aspx/Delete",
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
            });
            $('.pFeatured').on('change', function () {
                var id = $(this).attr('data-id');
                var ftr = $(this).prop("checked") ? "Yes" : "No";

                const toast = swal.mixin({
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    padding: '2em'
                });

                $.ajax({
                    type: 'POST',
                    url: "view-products.aspx/FeatureProduct",   // :white_check_mark: New WebMethod
                    data: "{id: '" + id + "',ftr: '" + ftr + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Success") {

                            toast({
                                type: 'success',
                                title: (ftr === "Yes" ? 'Product marked as Featured' : 'Product unfeatured'),
                                padding: '2em',
                            });
                        }
                        else if (data2.d.toString() == "Permission") {
                            toast({
                                type: 'error',
                                title: 'You do not have permission to perform this action.',
                                padding: '2em',
                            });
                        }
                        else {
                            toast({
                                type: 'error',
                                title: 'There is some problem now. Please try after some time.',
                                padding: '2em',
                            });
                        }
                    },
                    error: function () {
                        toast({
                            type: 'error',
                            title: 'Server error occurred. Please try again later.',
                            padding: '2em',
                        });
                    }
                });
            });


            $('.publishProduct').on('change', function () {
                var id = $(this).attr('data-id');
                var ftr = $(this).prop("checked") ? "Yes" : "No";
                const toast = swal.mixin({
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    padding: '2em'
                });
                $.ajax({
                    type: 'POST',
                    url: "view-products.aspx/PublishProduct",
                    data: "{id: '" + id + "',ftr: '" + ftr + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Success") {

                            toast({
                                type: 'success',
                                title: 'Product published successfully',
                                padding: '2em',
                            })
                            if (ftr === "Yes") {
                                $("#sts_" + id).removeAttr("class");
                                $("#sts_" + id).attr("class", "badge outline-badge-success shadow");
                                $("#sts_" + id).text("Published");
                            }
                            else {
                                $("#sts_" + id).text("Draft");
                                $("#sts_" + id).removeAttr("class");
                                $("#sts_" + id).attr("class", "badge outline-badge-warning shadow");
                            }
                        }
                        else if (data2.d.toString() == "Permission") {
                            toast({
                                type: 'error',
                                title: 'There is some problem now. Please try after some time.',
                                padding: '2em',
                            })
                        }
                        else {
                            toast({
                                type: 'error',
                                title: 'There is some problem now. Please try after some time.',
                                padding: '2em',
                            })
                        }
                    }
                });
            });
            $('.pStock').on('change', function () {
                var id = $(this).attr('data-id');
                var ftr = $(this).prop("checked") ? "Yes" : "No";
                const toast = swal.mixin({
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    padding: '2em'
                });
                $.ajax({
                    type: 'POST',
                    url: "view-products.aspx/ChangeStock",
                    data: "{id: '" + id + "',ftr: '" + ftr + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Success") {

                            toast({
                                type: 'success',
                                title: 'Stock updated successfully',
                                padding: '2em',
                            })
                        }
                        else if (data2.d.toString() == "Permission") {
                            toast({
                                type: 'error',
                                title: 'Permission denied. Please contact to your administrator',
                                padding: '2em',
                            })
                        }
                        else {
                            toast({
                                type: 'error',
                                title: 'There is some problem now. Please try after some time.',
                                padding: '2em',
                            })
                        }
                    }
                });
            });
        });
    </script>
</asp:Content>