<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="view-sellers.aspx.cs" Inherits="Admin_view_sellers" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server"> 
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Manage Sellers</h4>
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
                                                <th>Business Name</th>
                                                <th>Contact Person Name</th>
                                                <th>Email</th>
                                                <th>Contact No.</th>
                                                <th>Status</th>
                                                <th>Added On</th>
                                                <th>Block ?</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%=strUserDetails %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                              <th>#</th>
                                                <th>Business Name</th>
                                                <th>Contact Person Name</th>
                                                <th>Email</th>
                                                <th>Contact No.</th>
                                                <th>Status</th>
                                                <th>Added On</th>
                                                <th>Block ?</th>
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
            $('.deleteItem').on('click', function () {
                var elem = $(this);
                var id = elem.attr('data-id');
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
                            url: "view-sellers.aspx/Delete",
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


            $('.markBlocked').on('click', function () {
                var id = $(this).attr('data-id');
                var ftr = $(this).prop("checked") ? "Yes" : "No";
                $.ajax({
                    type: 'POST',
                    url: "view-sellers.aspx/BlockUsers",
                    data: "{id: '" + id + "',ftr: '" + ftr + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Success") {
                            const toast = swal.mixin({
                                toast: true,
                                position: 'top-end',
                                showConfirmButton: false,
                                timer: 3000,
                                padding: '2em'
                            });
                            toast({
                                type: 'success',
                                title: 'Blocked successfully',
                                padding: '2em',
                            })
                            if (ftr === "Yes") {
                                $("#sts_" + id).removeAttr("class");
                                $("#sts_" + id).attr("class", "badge outline-badge-danger shadow");
                                $("#sts_" + id).text("Blocked");
                            }
                            else {
                                $("#sts_" + id).text("Active");
                                $("#sts_" + id).removeAttr("class");
                                $("#sts_" + id).attr("class", "badge outline-badge-success shadow");
                            }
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
            });

        });
    </script>

</asp:Content>

