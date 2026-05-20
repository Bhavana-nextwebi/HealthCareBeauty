<%@ Page Title="Register at HealthcareBeauty – Shop Skin Whitening & Wellness" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="register.aspx.cs" Inherits="register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta name="description" content="Create your account at HealthcareBeauty for exclusive access to glutathione whitening skincare, weight capsules & beauty deals. Fast delivery & expert support." />
<meta name="keywords" content="register HealthcareBeauty, create account, skin whitening products, glutathione skincare, weight gain capsules, beauty deals India, wellness store login, skincare signup, shop beauty online" />
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style>
        .modal-dialog {
            margin-top: 15% !important;
        }
        .modal-header{
            padding:10px 15px;
            background:unset;
            min-height:unset;
        }
        .modal-content{
            padding:0px;
        }
        .modal-header .modal-title {
    color: #232323;
    font-size: 17px;
    font-weight: 600;
}
        .modal-header .close {
    margin-top: -11px;
}
        .modal .modal-body {
    padding: 15px 15px;
}
        .modal-body p {
    font-size: 12px;
    line-height: 20px;
}
       .modal-body label{
            font-weight: 500;
    font-size: 12px;
        }
       .btn1 {
    color: #212529;
    font-weight: 600;
    text-decoration: underline;
    font-size:12px;
}
    </style>
    <script>
        function isNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }
    </script>
    <script>
        $('#otpModal').modal({
            backdrop: 'static',
            keyboard: false
        })
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="section-full content-inner shop-account">
        <div class="container">
            <div class="row">
                <div class="col-md-12 m-b30">
                    <h3 class="text-center">Create an Account</h3>
                    <div class="p-a30 border-1 bg-white  max-w500 m-auto">
                        <div class="">
                            <asp:Label runat="server" ID="lblStatus" Width="100%" Visible="false"></asp:Label>
                            <div id="login" class="tab-pane active">
                                <div class="form-group">
                                    <asp:TextBox runat="server" ID="txtNameR" CssClass="form-control" placeholder="Full Name *"></asp:TextBox>
                                    <asp:RequiredFieldValidator runat="server" ID="rfvtxtNameR" ControlToValidate="txtNameR" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="cd"></asp:RequiredFieldValidator>
                                </div>
                                <div class="form-group">
                                    <asp:TextBox runat="server" ID="txtCnoR" onkeypress="return isNumber(event)" CssClass="form-control" placeholder="Mobile Number *"></asp:TextBox>
                                    <asp:RequiredFieldValidator runat="server" ID="rfvtxtCnoR" ControlToValidate="txtCnoR" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="cd"></asp:RequiredFieldValidator>
                                </div>
                                <div class="form-group">
                                    <asp:TextBox runat="server" ID="txtEmailR" AutoPostBack="true" OnTextChanged="txtEmailR_TextChanged" CssClass="form-control" placeholder="Your Email Id *"></asp:TextBox>
                                    <asp:RegularExpressionValidator runat="server" ValidationGroup="cd" ControlToValidate="txtEmailR" Display="Dynamic" ForeColor="Red" ErrorMessage="Invalid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator runat="server" ID="rfvtxtEmailR" ControlToValidate="txtEmailR" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="cd"></asp:RequiredFieldValidator>
                                </div>
                                <div class="form-group d-none">
                                    <asp:TextBox runat="server" ID="txtDOB" CssClass="form-control date1" placeholder="DOB "></asp:TextBox>
                                    <%--<asp:RequiredFieldValidator runat="server" ID="rfvtxtDOB" ControlToValidate="txtDOB" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="cd"></asp:RequiredFieldValidator>--%>
                                </div>
                                <div class="form-group">
                                    <asp:TextBox runat="server" ID="txtPwdR" CssClass="form-control " placeholder="Type Password *" TextMode="Password"></asp:TextBox>
                                    <asp:RequiredFieldValidator runat="server" ID="rfvtxtPwdR" ControlToValidate="txtPwdR" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="cd"></asp:RequiredFieldValidator>
                                </div>
                                <div class="text-left">
                                    <div class="row align-items-center">
                                        <div class="col-md-4">
                                            <input type="text" id="txtguid" value="<%=stgid %>" style="display:none;" />
                                            <asp:Button runat="server" CssClass="site-button" ID="btnRegister" Text="Create Now" ValidationGroup="cd" OnClick="btnRegister_Click" />
<%--                                            <a href="login.aspx" data-toggle="modal" data-target="#otpModal"  data-dismiss="modal" class="site-button"></a>--%>
                                        </div>
                                        <div class="col-md-8">
                                            <a class="register-text" href="login.aspx">Already have an account ?login here</a>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="modal otp-popup" id="otpModal" role="dialog">
        <div class="modal-dialog modal-sm" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="otpModal1">Account Verification</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true"><i class="fa fa-times"></i></span></button>
                </div>
                <div class="modal-body" id="verifymsg">
                    <p>We have sent an OTP on your Registered Mobile Number </p>
                    <div class="form-group">
                        <label class="mb-xs">Enter Your OTP<span class="required">*</span></label>
                        <input type="text" id="txtotp" class="form-control" />
                        <span id="spotpl" style="color: red;"></span>
                    </div>
                    <div class="form-group text-center">
                        <label>Didn't get the OTP? <a href="javascript:void(0);" id="resotplog" style="color: #007bff; text-decoration: underline;">Resend OTP</a></label>
                    </div>
                    <div class="text-center"><a class="btn1" href="javascript:void(0);" id="veriftotp">Verify</a></div>
                </div>
                <div class="modal-body" id="msg" style="display: none;">
                    <p>Thank you for registering with us! Happy Shopping.
                        <br />
                        <a href="/login.aspx" style="float: right;" class="site-button">OK</a></p>
                </div>
                <div class="modal-body" id="errmsg" style="display: none;">
                    <p>Sorry, Please Verify Your Email to Complete the Registration
                        <br />
                        <a href="/login.aspx" style="float: right;" class="site-button" id="ver">OK</a></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

