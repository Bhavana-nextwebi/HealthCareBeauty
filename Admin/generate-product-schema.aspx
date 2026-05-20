<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="generate-product-schema.aspx.cs" Inherits="Admin_generate_product_schema" %>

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

        .col-lg-3, .col-lg-2 {
            padding-right: 0px !important;
        }

        .col-lg-1 {
            padding-left: 5px !important;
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
                                <h4>Genrate Product Schema Sitemap <a style="float: right;" href="/product-schema.xml" target="_blank">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-eye">
                                        <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></a></h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-xl-3 col-md-3 col-sm-3 col-3">
                                <asp:Button runat="server" ID="btnDynamic" Style="margin-top: 10px;margin-bottom:10px;" CssClass="btn btn-primary" Text="Generate Dynamic Sitemap" OnClick="btnDynamic_Click" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                            <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                        </div>
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 mt-4">
                                    <asp:GridView ID="GridView1" CssClass="table table-bordered table-striped" OnRowDeleting="GridView1_RowDeleting" runat="server" AllowPaging="true" PageSize="1000" OnPageIndexChanging="GridView1_PageIndexChanging" DataKeyNames="ProductName,ProductUrl,ProductShortDesc,Price,InStock,Id,SmallImage,HoverImage,Category,Subcategory,Brand" AutoGenerateColumns="False">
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
                                            <asp:TemplateField HeaderText="ThumbImage">
                                                <ItemTemplate>
                                                    <a target="_blank"  href="/<%# Eval("SmallImage") %>"><img style="max-height:30px;" src="/<%# Eval("SmallImage") %>" /></a>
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
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
