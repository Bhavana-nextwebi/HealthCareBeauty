<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="my-profile.aspx.cs" Inherits="my_profile" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>My Profile</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-3">
                                <label>User Role</label>
                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2" ID="ddlRole">
                                    <asp:ListItem Value="">User Role</asp:ListItem>
                                    <asp:ListItem Value="1">Admin</asp:ListItem>
                                    <asp:ListItem Value="2">User</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-3">
                                <label>Login Id</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtUserId" />
                            </div>
                            <div class="col-lg-3">
                                <label>User Name</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtName" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Email</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtEmail" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-3">
                                <label>Contact No</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2" ID="txtContactNo" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-5">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" Style="margin-top: 35px;" />
                                <asp:Label ID="lblThumb" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script type="text/javascript">  
        $(document).ready(function () {
            $(document).on("keypress", function (e) {
                if (e.which == 13) { document.getElementById("<%=btnSave.ClientID %>").click(); }
            });
        });
    </script>
</asp:Content>
