<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="Review-Details.aspx.cs" Inherits="Admin_ReviewD" %>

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
                                <h4>Nextwebi Leads</h4>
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
                                <label>User Name</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtName" />

                            </div>
                            <div class="col-lg-3">
                                <label>Email Id</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtEmail" />
                            </div>
                            <div class="col-lg-3">
                                <label>Ratings</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2" ID="txtRate" />

                            </div>
                            <div class="col-lg-3">
                                <label>Modify Date</label>
                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 datepicker" ID="txtUpdatedDate" />
                            </div>

                        </div>

                        <div class="row">
                            <div class="col-lg-6">
                                <label>Message <span style="color: red;">*</span></label>
                                <asp:TextBox runat="server" Height="100px" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 " ID="txtMsg" />
                            </div>
                            <div class="col-lg-6"><br /><br />
                                <%=strStatus %>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-lg-5">
                                <asp:Button ID="Button1" Style="padding: 8px 30px;" ValidationGroup="cd" class="btn btn-primary" OnClick="Button1_Click" runat="server" Text="Approve"></asp:Button>
                                <asp:Button ID="Button2" Style="padding: 8px 30px;" ValidationGroup="cd" class="btn btn-danger" OnClick="Button2_Click" runat="server" Text="Reject"></asp:Button>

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

