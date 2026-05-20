<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="manage-product.aspx.cs" Inherits="Admin_manage_product" %>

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
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 ">
                                    <table class="table table-hover myTable" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Image</th>
                                                <th>Product</th>
                                                <th>Actual Price</th>
                                                <th>Discount Price</th>
                                                <th>Product Size</th>
                                                <th>Status</th>
                                                <th>Stock</th>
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
            $('.actprice, .disprice').on('change', function () {
                var act = $(this).parent().parent().find(".actprice");
                var dis = $(this).parent().parent().find(".disprice");
                var id = $(this).attr('data-pid');
                const toast = swal.mixin({
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    padding: '2em'
                });


                var val = 0;

                if (isNaN(act.val()) || isNaN(dis.val())) {
                    val = 1;
                }
                if (parseFloat(act.val()) < parseFloat(dis.val())) {
                    val = 2;
                }
                if (val === 0) {
                    $.ajax({
                        type: 'POST',
                        url: "manage-product.aspx/ChangePrice",
                        data: "{id: '" + id + "',act: '" + act.val() + "',dis: '" + dis.val() + "'}",
                        contentType: 'application/json; charset=utf-8',
                        dataType: "json",
                        async: false,
                        success: function (data2) {
                            if (data2.d.toString() == "Success") { 
                                toast({
                                    type: 'success',
                                    title: 'Price Updated successfully',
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
                }
                else {
                    if (val === 1) {
                        toast({
                            type: 'error',
                            title: 'Invalid input.',
                            padding: '2em',
                        })
                    }
                    else if (val === 2) {
                        toast({
                            type: 'error',
                            title: 'Actual price should be greater than discount price.',
                            padding: '2em',
                        })
                    }
                }
            });
        });
    </script>
</asp:Content>

