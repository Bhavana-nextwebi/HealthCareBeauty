<%@ Page Language="C#" AutoEventWireup="true" CodeFile="productdemo.aspx.cs" Inherits="productdemo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="row">
                <div class="col-lg-12">
                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                </div>
                <div class="col-lg-12">
                    <div class="table-responsive mb-4 mt-4">
                        <asp:GridView ID="GridView1" CssClass="table table-bordered table-striped" OnRowDeleting="GridView1_RowDeleting" runat="server" AllowPaging="true" PageSize="100" OnPageIndexChanging="GridView1_PageIndexChanging" DataKeyNames="ProductName,ProductUrl,ProductShortDesc,Price,InStock,Id,SmallImage,HoverImage,Category,Subcategory,Brand" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="CheckBox1" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sl. No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRowNumber" Text="<%# Container.DataItemIndex + 1 %>" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sl. No.">
                                    <ItemTemplate>
                                        <a target="_blank" href="/<%# Eval("SmallImage") %>">
                                            <img style="max-height: 30px;" src="/<%# Eval("SmallImage") %>" /></a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Product Name">
                                    <ItemTemplate>
                                        <a target="_blank" class="badge text-primary" href="/shop/<%# Eval("ProductUrl") %>"><%# Eval("ProductName") %></a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:BoundField DataField="category" HeaderText="Category" SortExpression="subcategory" />--%>
                                <asp:BoundField DataField="subcategory" HeaderText="Sub Category" SortExpression="subcategory" />
                                <asp:BoundField DataField="brand" HeaderText="Brand" SortExpression="brand" />
                                <asp:BoundField DataField="instock" HeaderText="In Stock" SortExpression="instock" />
                                <asp:BoundField DataField="price" HeaderText="Price" SortExpression="price" />
                            </Columns>
                            <PagerStyle HorizontalAlign="Left" CssClass="GridPager" />
                        </asp:GridView>


                    </div>
                </div>
            </div>
    </form>
</body>
</html>
