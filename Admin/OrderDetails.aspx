<%@ Page Title="" Language="C#" MasterPageFile="~/admin/User.master" AutoEventWireup="true" CodeFile="OrderDetails.aspx.cs" Inherits="Admin_OrderDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row">
        <div class="col-lg-12 layout-top-spacing">
            <div class="statbox widget box box-shadow">
                <div class="widget-header">
                    <div class="row">
                        <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                            <h4 runat="server" id="addupdate">Order Details -<span id="sp_bno" runat="server"></span></h4>
                        </div>
                    </div>
                </div>
                <div class="widget-content widget-content-area">
                    <div class="row">
                        <div class="col-lg-12">
                            <div class="table-responsive mb-4 mt-4">
                                <table class="col-lg-12">
                                    <asp:GridView ID="GridView1" CssClass="table table-bordered table-striped" Width="100%" runat="server" AllowPaging="true" PageSize="50" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:BoundField DataField="id" Visible="false" HeaderText="id" InsertVisible="False" ReadOnly="True" SortExpression="id" />
                                            <asp:TemplateField HeaderText="Order ID">
                                                <ItemTemplate>
                                                    <a href="/<%# Eval("HOverImage") %>" target="_blank">
                                                        <img src="/<%#Eval("SmallImage")%>" height="50px" /></a>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="ProductName" HeaderText="Product Name" SortExpression="ProductName" />
                                            <asp:BoundField DataField="quantity" HeaderText="Quantity" SortExpression="quantity" />
                                            <asp:BoundField DataField="DiscountPrice" HeaderText="Price" SortExpression="DiscountPrice" />
                                            <asp:BoundField DataField="TotalPrice" HeaderText="Total Price" SortExpression="TotalPrice"  />
											
                                        </Columns>
                                        <PagerStyle HorizontalAlign="Left" CssClass="GridPager" />
                                    </asp:GridView>
                                </table>
                                <table class="table table-bordered table-striped col-lg-12" style="width: 100%;">
                                    <tr>
                                        <td>Customer Name</td>

                                        <td><span id="sp_name" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>Email</td>

                                        <td><span id="sp_email" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>Mobile</td>

                                        <td><span id="sp_mobile" style="margin-right: 15px;" runat="server"></span><span id="sp_ver" style="font-weight: bold; color: Green;" runat="server"></span><span id="sp_nver" style="font-weight: bold; color: Red" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>Address</td>

                                        <td><span id="sp_address" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>Landmark</td>

                                        <td><span id="sp_landmark" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>City</td>

                                        <td><span id="sp_city" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>Pincode</td>

                                        <td><span id="sp_pincode" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>Ordered On</td>

                                        <td><span id="sp_orderedon" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>Payment Mode</td>

                                        <td><span id="sp_pm" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>Ordered Status</td>

                                        <td><span id="sp_os" runat="server"></span></td>
                                    </tr>
                                    <tr>
                                        <td>Total Amount</td>

                                        <td><span id="sp_ta" runat="server"></span></td>
                                    </tr>

                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--<div class="content-view">
        <div class="card">
            <div class="flex-xs scroll-y p-a-1">
                <div class="row">
                    <div class="col-md-12">
                        <div class="content-view">
                            <div class="col-md-12">
                                <div class="tilebox updatetax" style="margin-bottom: 20px;">
                                    <h2 runat="server" id="addupdate">Order Details - <span id="sp_bno" runat="server"></span></h2>

                                </div>
                            </div>
                        </div>
                    </div>
                    <table class="col-lg-12">
                        <asp:GridView ID="GridView1" CssClass="table table-bordered table-striped" Width="100%" runat="server" AllowPaging="true" PageSize="50" AutoGenerateColumns="False">
                            <Columns>
                                <asp:BoundField DataField="id" Visible="false" HeaderText="id" InsertVisible="False" ReadOnly="True" SortExpression="id" />
                                <asp:TemplateField HeaderText="Order ID">
                                    <ItemTemplate>
                                        <a href="/<%# Eval("HOverImage") %>" target="_blank">
                                            <img src="/<%#Eval("SmallImage")%>" height="50px" /></a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ProductName" HeaderText="Product Name" SortExpression="ProductName" />
                                <asp:BoundField DataField="quantity" HeaderText="Quantity" SortExpression="quantity" />
                                <asp:BoundField DataField="ActualPrice" HeaderText="Price" SortExpression="ActualPrice" />
                            </Columns>
                            <PagerStyle HorizontalAlign="Left" CssClass="GridPager" />
                        </asp:GridView>
                    </table>
                    <table class="table table-bordered table-striped col-lg-12" style="width: 100%;">
                        <tr>
                            <td>Customer Name</td>

                            <td><span id="sp_name" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>Email</td>

                            <td><span id="sp_email" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>Mobile</td>

                            <td><span id="sp_mobile" style="margin-right: 15px;" runat="server"></span><span id="sp_ver" style="font-weight: bold; color: Green;" runat="server"></span><span id="sp_nver" style="font-weight: bold; color: Red" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>Address</td>

                            <td><span id="sp_address" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>Landmark</td>

                            <td><span id="sp_landmark" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>City</td>

                            <td><span id="sp_city" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>Pincode</td>

                            <td><span id="sp_pincode" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>Ordered On</td>

                            <td><span id="sp_orderedon" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>Payment Mode</td>

                            <td><span id="sp_pm" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>Ordered Status</td>

                            <td><span id="sp_os" runat="server"></span></td>
                        </tr>
                        <tr>
                            <td>Total Amount</td>

                            <td><span id="sp_ta" runat="server"></span></td>
                        </tr>

                    </table>
                </div>
            </div>
        </div>
    </div>--%>
</asp:Content>
