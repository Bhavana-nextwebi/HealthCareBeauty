<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-lead.aspx.cs" Inherits="Admin_add_leads" %>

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
                                <h4>Healthcare Beauty Leads</h4>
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
                                <label>Business Name</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtBusiness" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                            </div>
                            <div class="col-lg-3">
                                <label>User Name</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtName" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                            </div>
                            <div class="col-lg-3">
                                <label>Email Id</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtEmail" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Phone</label>
                                <div class="mobextdiv" style="display: flex;">
                                    <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 contact-phone" ID="txtPhone" />
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>


                        </div>
                        <div class="row  mb-2">
                            <div class="col-lg-3">
                                <label>Area</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtArea" />
                            </div>
                            <div class="col-lg-3">
                                <label>City</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtCity" />
                            </div>
                            <div class="col-lg-3">
                                <label>Country</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtCountry" />
                            </div>
                            <div class="col-lg-3">
                                <label>Followed By</label>
                                <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="ddlFollowedBy">
                                    <asp:ListItem Value="">Select Followed By</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <label>Message <span style="color: red;">*</span></label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 " ID="txtMessage" />
                            </div>
                            <div class="col-lg-3">
                                <label>Lead Source</label>
                                <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="ddlSource">
                                    <asp:ListItem Value="0">Select Source</asp:ListItem>
                                    <asp:ListItem>Website Enquiry</asp:ListItem>
                                    <asp:ListItem>Popup Enquiry</asp:ListItem>
                                    <asp:ListItem>WhatsApp</asp:ListItem>
                                    <asp:ListItem>Facebook</asp:ListItem>
                                    <asp:ListItem>Referral</asp:ListItem>
                                    <asp:ListItem>Call</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="ddlSource" Display="Dynamic" ForeColor="Red" InitialValue="0" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-3">
                                <label>Recall Date</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 datepicker" ID="txtRecall" />
                            </div>
                            <div class="col-lg-3">
                                <label>Recall Time</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 timepicker" ID="txtTime" />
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

    <asp:HiddenField ID="txtHidd" runat="server" />
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {
            var code = $("#<%=txtHidd.ClientID%>").val();
            $.get('country.txt', function (data) {
                var arr = JSON.parse(data);
                if (code != "") {
                    var filtered = arr.filter(a => a.phoneCode == code);
                    console.log(filtered[0].code);
                    $(".contact-phone").CcPicker({ "countryCode": filtered[0].code.toLowerCase() });
                }
                else { $(".contact-phone").CcPicker({ "countryCode": "in" }); }
            }, 'text');
        });
    </script>

</asp:Content>

