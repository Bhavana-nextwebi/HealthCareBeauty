<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="change-password.aspx.cs" Inherits="Admin_change_password" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div class="container ">
        <div class="row">
            <div class="col-lg-7 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Change Password</h4>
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
                            <div class="col-lg-7">
                                <label>Current Password</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 password" TextMode="Password" ID="txtCurrent" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtCurrent" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="clearfix"></div>
                            <div class="col-lg-7">
                                <label>New Password</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 password" TextMode="Password" ID="txtNew" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNew" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="clearfix"></div>
                            <div class="col-lg-7">
                                <label>Confirm New Password</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 password" TextMode="Password" ID="txtConfirm" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtConfirm" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                <asp:CompareValidator ID="cmp1" runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtNew" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Password doesn't match"> </asp:CompareValidator>
                            </div>
                            <div class="col-lg-7">
                                <div class="field-wrapper toggle-pass">
                                    
                                    <label class="switch s-primary">
                                        <input type="checkbox" id="toggle-password" class="d-none">
                                        <span class="slider round"></span>
                                    </label><p class="d-inline-block">Show Password</p>
                                </div>
                            </div>
                            <div class="clearfix"></div>
                            <div class="col-lg-7">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" OnClick="btnSave_Click"  ValidationGroup="Save" Text="Change Password" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>
</asp:Content>

