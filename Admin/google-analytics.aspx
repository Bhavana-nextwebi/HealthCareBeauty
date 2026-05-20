<%@ Page Title="" Language="C#" Async="true" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="google-analytics.aspx.cs" Inherits="google_analytics" %>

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
                                <h4>Google Analytics</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row mb-5">
                            <div class="col-lg-3">
                                <asp:DropDownList ID="ddlDateRange" CssClass="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDateRange_SelectedIndexChanged">
                                    <asp:ListItem Text="Last 7 Days" Value="7daysAgo" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Last 14 Days" Value="14daysAgo"></asp:ListItem>
                                    <asp:ListItem Text="Last 30 Days" Value="30daysAgo"></asp:ListItem>
                                    <asp:ListItem Text="This Year" Value="yearToDate"></asp:ListItem>
                                </asp:DropDownList>

                            </div>
                            <div class="col-lg-3">
                                <asp:DropDownList ID="ddlDevice" CssClass="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDevice_SelectedIndexChanged">
                                    <asp:ListItem Text="Select Device" Value="" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Mobile" Value="mobile"></asp:ListItem>
                                    <asp:ListItem Text="Desktop" Value="desktop"></asp:ListItem>
                                    <asp:ListItem Text="Tablet" Value="tablet"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-lg-3">
                                <asp:TextBox ID="txtPageFilter" runat="server" CssClass="form-control" Placeholder="Enter Page Path"></asp:TextBox>

                            </div>
                            <div class="col-lg-3">
                                <asp:TextBox ID="txtLocationFilter" runat="server" CssClass="form-control" Placeholder="Enter Country"></asp:TextBox>

                            </div>

                            <div class="col-lg-4 mt-3">
                                <asp:Button ID="btnFilter" runat="server" Text="Apply Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />

                            </div>


                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 mt-4">

                                    <table id="" class="table table-striped myTable table-hover" style="width: 100%;">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Page Path</th>
                                                <th>Country </th>
                                                <th>Device</th>
                                                <th>ScreenPageViews</th>
                                                <th>AvgSessionDuration</th>
                                                <th>EngagedSessions</th>
                                                <th>TotalUsers</th>
                                                <th>NewUsers</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%=strAnalyticsData %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Page Path</th>
                                                <th>Country </th>
                                                <th>Device</th>
                                                <th>ScreenPageViews</th>
                                                <th>AvgSessionDuration</th>
                                                <th>EngagedSessions</th>
                                                <th>TotalUsers</th>
                                                <th>NewUsers</th>
                                            </tr>
                                        </tfoot>
                                    </table>
                                    <%--<asp:GridView ID="GridView1" runat="server" CssClass="table myTable table-hover dataTable" AutoGenerateColumns="true"></asp:GridView>--%>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

