<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="manage-role-access.aspx.cs" Inherits="Admin_role_access" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .compname {
            color: #0094ff;
            font-weight: 700;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Manage User Access - <%=strRole %></h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4">
                                    <table class="table table-hover" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Page Group</th>
                                                <th>Page Name</th>
                                                <th>Page Link</th>
                                                <th>View</th>
                                                <th>Add</th>
                                                <th>Edit</th>
                                                <th>Delete</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%=strUserAccess %>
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
    <input type="hidden" id="rid" value="<%=Request.QueryString["id"] %>" />
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $('.changeAccess').on('click', function () {
                var id = $(this).attr('data-id');
                var rid = $("#rid").val();
                var id = $(this).attr('data-id');
                var ftr1 = $("#v_" + id).prop("checked") ? "Y" : "N";
                var ftr2 = $("#a_" + id).prop("checked") ? "Y" : "N";
                var ftr3 = $("#e_" + id).prop("checked") ? "Y" : "N";
                var ftr4 = $("#d_" + id).prop("checked") ? "Y" : "N";
                $.ajax({
                    type: 'POST',
                    url: "manage-role-access.aspx/ChangeStatus",
                    data: "{pid: '" + id + "',rid: '" + rid + "',v: '" + ftr1 + "',a: '" + ftr2 + "',e: '" + ftr3 + "',d: '" + ftr4 + "'}",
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
                                title: 'Updated successfully',
                                padding: '2em',
                            })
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

