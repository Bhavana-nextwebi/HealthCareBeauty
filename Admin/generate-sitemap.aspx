<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="generate-sitemap.aspx.cs" Inherits="Admin_generate_sitemap" %>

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
                                <h4>Generate Sitemap</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                        <div class="col-lg-12">
                            <div class="row">
                                <div class="col-lg-12">
                                    <asp:Label ID="Label1" runat="server" Visible="false" Width="100%"></asp:Label>
                                </div>
                                <div class="col-lg-4">
                                    <label>Link</label>
                                    <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtLink" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtLink" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-lg-2">
                                    <label>Priority</label>
                                    <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 decimalInput" ID="txtPrority" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtPrority" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-lg-3">
                                    <asp:Button runat="server" ID="btnSave" Style="margin-top: 35px;" CssClass="btn btn-primary" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" />
                                    <asp:Button runat="server" ID="btnUpdateLastmod" Style="margin-top: 35px;" CssClass="btn btn-outline-primary" Text="Update Lastmod" OnClick="btnUpdateLastmod_Click" />
                                </div>

                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <asp:Label ID="lblLabel" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12 d-flex justify-content-between">
                                <h4>Manage Sitemap</h4>
                                <div class="d-flex text-center align-items-center">
                                    <asp:Button runat="server" ID="btnDynamic" CssClass="btn btn-sm btn-primary" Text="Generate Dynamic Sitemap" OnClick="btnDynamic_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="table-responsive mb-4 mt-4">
                            <asp:GridView ID="GridView1" CssClass="table table-bordered table-striped" OnRowDeleting="GridView1_RowDeleting" runat="server" AllowPaging="true" PageSize="100" OnPageIndexChanging="GridView1_PageIndexChanging" AutoGenerateColumns="False">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl. No.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRowNumber" Text="<%# Container.DataItemIndex + 1 %>" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="loc" HeaderText="Link" SortExpression="loc" />
                                    <asp:BoundField DataField="priority" HeaderText="Priority" SortExpression="priority" />
                                    <asp:BoundField DataField="lastmod" HeaderText="Time Stamp" SortExpression="lastmod" />
                                    <asp:TemplateField HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton CommandName="Delete" ID="lnkDelete" runat="server" OnClientClick="return confirm('Are you sure to delete ?');">
                                                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-trash-2"><polyline points="3 6 5 6 21 6"></polyline><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path><line x1="10" y1="11" x2="10" y2="17"></line><line x1="14" y1="11" x2="14" y2="17"></line></svg>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle HorizontalAlign="Left" CssClass="GridPager" />
                            </asp:GridView>


                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

