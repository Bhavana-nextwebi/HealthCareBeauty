<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-seller.aspx.cs" Inherits="Admin_add_seller" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .cc-picker-code-select-enabled {
            border-radius: 6px 0px 0px 5px;
            width: 135px;
        }
    </style>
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
                                <h4>Seller Registration</h4>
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
                                <label>Seller Code</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 " ReadOnly="true" ID="txtCode" />
                            </div>
                            <div class="col-lg-3">
                                <label>Business Name</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtBusiness" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                            </div>
                            <div class="col-lg-3">
                                <label>Contact Person Name</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtName" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                            </div>
                            <div class="col-lg-3">
                                <label>Email Id</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtEmail" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="row  mb-2">
                            <div class="col-lg-3">
                                <label>Phone</label>
                                <asp:TextBox runat="server" MaxLength="15" class="form-control mb-2 mr-sm-2" ID="txtPhone" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtPhone" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="fttt" runat="server" TargetControlID="txtPhone" FilterMode="ValidChars" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-lg-3">
                                <label>Flat/House No</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtArea" />
                            </div>
                            <div class="col-lg-3">
                                <label>Street</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtStreet" />
                            </div>
                            <div class="col-lg-3">
                                <label>City</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtCity" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-3">
                                <label>Country</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtCountry" />
                            </div>
                            <div class="col-lg-3">
                                <label>Pincode</label>
                                <asp:TextBox runat="server" MaxLength="7" class="form-control mb-2 mr-sm-2" ID="txtPincode" />
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtPincode" FilterMode="ValidChars" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-lg-3">
                                <label>Seller User Id</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtUserId" />
                            </div>
                            <div class="col-lg-3">
                                <label>Password</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtPassword" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <label>About Seller <span style="color: red;">*</span></label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 " ID="txtMessage" />
                            </div>
                            <div class="col-lg-3">
                                <label>Seller Image <sup>*</sup></label>
                                <asp:FileUpload CssClass="form-control" ID="fuIndSamll" runat="server" />
                                <small style="color: red;">.png, .jpeg, .jpg, .gif formats to be uploaded and size should be 200px x 200px  </small>
                                <br />
                                <%=strSellerImage %>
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


</asp:Content>

