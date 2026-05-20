<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="order-report.aspx.cs" Inherits="Admin_order_report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function checkAll(objRef) {

            var GridView = objRef.parentNode.parentNode.parentNode;

            var inputList = GridView.getElementsByTagName("input");

            for (var i = 0; i < inputList.length; i++) {

                //Get the Cell To find out ColumnIndex

                var row = inputList[i].parentNode.parentNode;

                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {

                    if (objRef.checked) {
                        inputList[i].checked = true;
                    }
                    else {
                        if (row.rowIndex % 2 == 0) {
                        }

                        else {
                        }
                        inputList[i].checked = false;
                    }
                }
            }
        }

    </script>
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
            background: #caa254;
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
        <div class="widget-content widget-content-area layout-top-spacing mb-2">
            <div class="row">
                <div class="col-lg-12 ">
                    <h4>Order Reports</h4>
                </div>
                <div class="col-lg-12">
                    <div class="row pR">
                        <%-- <div class="col-lg-2">
                            <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" placeholder="Search by Order Id/Name/Email" ID="txtSearch" />
                        </div>--%>
                        <div class="col-lg-2">
                            <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="ddlDay">
                                <asp:ListItem Value="">Select</asp:ListItem>
                                <asp:ListItem>Today's Order</asp:ListItem>
                                <asp:ListItem>Last 7 Days Order</asp:ListItem>
                                <asp:ListItem>Last 30 Days Order</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-lg-2">
                            <asp:TextBox runat="server" placeholder="From Date" class="form-control mb-2 mr-sm-2 datepicker" ID="txtFrom" />
                        </div>
                        <div class="col-lg-2">
                            <asp:TextBox runat="server" placeholder="To Date" class="form-control mb-2 mr-sm-2 datepicker" ID="txtTo" />
                        </div>
                        <div class="col-lg-2">

                            <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2" ID="ddlStatus">
                                <asp:ListItem Value="">Select Status</asp:ListItem>
                                <asp:ListItem>Initiated</asp:ListItem>
                                <asp:ListItem>In Process</asp:ListItem>
                                <asp:ListItem>Cancelled</asp:ListItem>
                                <asp:ListItem>Dispatched</asp:ListItem>
                                <asp:ListItem>Delivered</asp:ListItem>

                            </asp:DropDownList>
                        </div>
                        <div class="col-lg-2">

                            <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2" ID="ddlPStatus">
                                <asp:ListItem Value="">Payment Status</asp:ListItem>
                                <asp:ListItem>Initiated</asp:ListItem>
                                <asp:ListItem>Paid</asp:ListItem>
                                <asp:ListItem>Failed</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-lg-2">
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn btn-primary" Text="Search" OnClick="btnSearch_Click" />

                        </div>
                    </div>

                </div>
            </div>
            <div class="row">
                <div class="col-lg-12">
                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                </div>
            </div>
            <div class="row pR">
                <div class="col-lg-2">
                    <asp:TextBox runat="server" placeholder="Courier Name" class="form-control mb-2 mr-sm-2" MaxLength="100" ID="txtCourierName" />
                    <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtCourierName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Dispatch" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                </div>
                <div class="col-lg-2">
                    <asp:TextBox runat="server" placeholder="AWB Number" class="form-control mb-2 mr-sm-2" MaxLength="50" ID="txtAwbNumber" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtAwbNumber" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Dispatch" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                </div>
                <div class="col-lg-2">
                    <asp:TextBox runat="server" placeholder="Tracking Link" class="form-control mb-2 mr-sm-2" ID="txtLink" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtLink" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Dispatch" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                </div>
                <div class="col-lg-2">
                    <asp:Button runat="server" ID="btnDispatch" CssClass="btn btn-info" Text="Dispatch" ValidationGroup="Dispatch" OnClick="btnDispatch_Click" />

                </div>
            </div>
            <div class="row">
                <div class="col-lg-12 text-right">
                    <asp:Button runat="server" ID="btnDelivered" CssClass="btn btn-success" Text="Deliver" OnClick="btnDelivered_Click" />
                    <asp:Button runat="server" ID="btnCancel" CssClass="btn btn-danger" Text="Cancel" OnClick="btnCancel_Click" />
                    <asp:Button runat="server" ID="btnDelete" CssClass="btn btn-warning" Text="Delete" OnClick="btnDelete_Click" />
                    <asp:Button runat="server" ID="btnExport" CssClass="btn btn-secondary" Text="Export to Excel" OnClick="btnExport_Click" />
                </div>
            </div>
            <div class="row ">
                <div class="col-lg-12">
                    <div class="table-responsive mb-4 ">
                        <asp:GridView ID="myTable" CssClass=" table myTable table-bordered table-striped" OnRowDataBound="myTable_RowDataBound" runat="server" OnPageIndexChanging="GridView1_PageIndexChanging" DataKeyNames="OrderId,BookingStatus,PaymentStatus" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="CheckBox1" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Sl. No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRowNumber" Text="<%# Container.DataItemIndex + 1 %>" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:BoundField DataField="Id" Visible="false" HeaderText="id" InsertVisible="False" ReadOnly="True" SortExpression="Id" />
                                <asp:TemplateField HeaderText="OrderId">
                                    <ItemTemplate>
                                        <a target="_blank" class=" shadow-none badge outline-badge-primary" href="/admin/orderdetails.aspx?id=<%# Eval("OrderId") %>"><%# Eval("BookingNo") %></a>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="UserName" HeaderText="Name" SortExpression="UserName" />
                                <asp:TemplateField HeaderText="Mobile">
                                    <ItemTemplate>
                                        <a class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Alt Contact : <%# Eval("AltContact")%>, City : <%# Eval("City")%>,State : <%# Eval("States")%>'>
                                            <%# Eval("ContactNo") %>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Order Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrderStatus" runat="server"></asp:Label>

                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TotalPrice" HeaderText="Total Price" SortExpression="TotalPrice" />
                                <asp:BoundField DataField="AdvanceAmount" HeaderText="Advance" SortExpression="AdvanceAmount" />
                                <asp:BoundField DataField="BalanceAmount" HeaderText="Balance" SortExpression="BalanceAmount" />
                                <asp:TemplateField HeaderText="Action">
                                    <ItemTemplate>
                                        <a target="_blank" class="shadow-none badge outline-badge-info" href="/receipt.aspx?id=<%# Eval("OrderId") %>">Receipt</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Payment Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPaymentStatus" runat="server"></asp:Label>
                                        <a href="javascript:void(0);" <%# Eval("PaymentStatus").ToString() == "Initiated"?"":"hidden" %> class="shadow badge badge-success text-light btnpaid bs-tooltip" data-toggle='tooltip' data-placement='top' title='' data-original-title="Mark As Paid" data-id="<%# Eval("OrderId") %>">

                                            <svg xmlns="http://www.w3.org/2000/svg" width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-check-circle">
                                                <path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"></path><polyline points="22 4 12 14.01 9 11.01"></polyline></svg>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="EmailId" HeaderText="Email" SortExpression="EmailId" />
                                <asp:BoundField DataField="PaymentId" HeaderText="PaymentId" SortExpression="PaymentId" />
                                <asp:BoundField DataField="AddedOn" DataFormatString="{0:dd/MMM/yyyy HH:mm tt}" HeaderText="Ordered On" SortExpression="AddedOn" />

                                <asp:BoundField DataField="LastUpdatedOn" DataFormatString="{0:dd/MMM/yyyy HH:mm tt}" HeaderText="Last Updated On" SortExpression="LastUpdatedOn" />

                            </Columns>
                            <%--<PagerStyle HorizontalAlign="Left" CssClass="GridPager" />--%>
                        </asp:GridView>

                    </div>
                </div>
            </div>

        </div>
    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $(document.body).on('click', '.btnpaid', function (e) {
                var Oid = $(this).attr("data-id");
                if (Oid && Oid != "") {
                    $.ajax({
                        type: "POST",
                        url: "order-report.aspx/MarkAsPaid",
                        data: '{OrderId: "' + Oid + '" }',
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            if (response.d == "Success") {
                                alert("Marked as Paid");
                                location.reload();
                            }
                            else {
                                alert("Failed to Mark as Paid");
                            }
                        },
                        failure: function (response) {
                            alert(response.d);
                        }
                    });
                }
            });
        });
    </script>
</asp:Content>

