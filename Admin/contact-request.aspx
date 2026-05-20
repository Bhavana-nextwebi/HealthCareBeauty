<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="contact-request.aspx.cs" Inherits="Admin_view_contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        td, th {
            white-space: nowrap;
        }

        .pR .col-lg-2 {
            padding-right: 0px !important;
        }

        .table-striped tbody tr:nth-of-type(odd) {
            background-color: #a38d6026 !important
        }

        thead tr {
            background: #caa254 ;
        }

            thead tr th {
                color: #fff !important;
            }

        .table > tbody:before {
            line-height: 0;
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
                                <h4>Website - Contact Request</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="row">
                                    <div class="col-lg-12">
                                        <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-lg-2">
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control  mb-2 mr-sm-2 basic">
                                            <asp:ListItem Value="">Select Status</asp:ListItem>
                                            <asp:ListItem>Pending</asp:ListItem>
                                            <asp:ListItem>In Process</asp:ListItem>
                                            <asp:ListItem>Closed</asp:ListItem>
                                            <asp:ListItem>Not Closed</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-lg-2">
                                        <asp:DropDownList ID="ddlSource" runat="server" CssClass="form-control  mb-2 mr-sm-2 basic">
                                            <asp:ListItem Value="">Select Source</asp:ListItem>
                                            <asp:ListItem>Website Enquiry</asp:ListItem>
                                            <asp:ListItem>Popup Enquiry</asp:ListItem>
                                            <asp:ListItem>WhatsApp</asp:ListItem>
                                            <asp:ListItem>Facebook</asp:ListItem>
                                            <asp:ListItem>Referral</asp:ListItem>
                                            <asp:ListItem>Call</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-lg-2">
                                        <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control datepicker  mb-2 mr-sm-2 " placeholder="From Date"></asp:TextBox>

                                    </div>
                                    <div class="col-lg-2">
                                        <asp:TextBox ID="txtTo" runat="server" CssClass="form-control datepicker  mb-2 mr-sm-2" placeholder="To Date"></asp:TextBox>

                                    </div>
                                    <div class="col-lg-2">
                                        <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary  mb-2 mr-sm-2" Text="Search" />
                                    </div>
                                    <div class="col-lg-2">
                                        <a class="btn btn-primary" target="_blank" href="add-lead.aspx">Add New Lead</a>
                                    </div>
                                    <%-- <div class="col-lg-2">
                                        <asp:Button runat="server" ID="btnExport" OnClick="btnExport_Click" CssClass="btn btn-primary" Text="Export To Excel" />
                                    </div>--%>
                                </div>
                            </div>
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 ">
                                    <table id="myTable" class="table table-striped myTable" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Name</th>
                                                <th>Email</th>
                                                <th>Contact</th>
                                                <th>Status</th>
                                                <th>Source</th>
                                                <th>Call On</th>
                                                <th>Updated On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%=strContact %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Name</th>
                                                <th>Email</th>
                                                <th>Contact</th>
                                                <th>Status</th>
                                                <th>Source</th>
                                                <th>Call On</th>
                                                <th>Updated On</th>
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
                            url: "contact-request.aspx/Delete",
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
            $('.archiveItem').on('click', function () {
                var elem = $(this);
                var id = $(this).attr('data-id');
                swal({
                    title: 'Are you sure to archive?',
                    text: "You won't be able to revert this!",
                    type: 'question',
                    showCancelButton: true,
                    confirmButtonText: 'Archive',
                    padding: '2em'
                }).then(function (result) {
                    if (result.value) {
                        $.ajax({
                            type: 'POST',
                            url: "contact-request.aspx/Archive",
                            data: "{id: '" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: "json",
                            async: false,
                            success: function (data2) {
                                if (data2.d.toString() == "Success") {
                                    swal(
                                        'Archived!',
                                        'Your file has been archived.',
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
        });
    </script>
</asp:Content>

