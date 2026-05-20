<%@ Page Language="C#" AutoEventWireup="true" CodeFile="password-recovery.aspx.cs" Inherits="Admin_password_recovery" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, shrink-to-fit=no">
    <title>Password Recovery | A2N Academy</title>
    <link rel="icon" type="image/x-icon" href="images/favicon.png" />
    <!-- BEGIN GLOBAL MANDATORY STYLES -->
    <link href="https://fonts.googleapis.com/css?family=Nunito:400,600,700" rel="stylesheet">
    <link href="css/bootstrap/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="css/plugins.css" rel="stylesheet" type="text/css" />
    <link href="css/authentication/form-1.css" rel="stylesheet" type="text/css" />
    <!-- END GLOBAL MANDATORY STYLES -->
    <link rel="stylesheet" type="text/css" href="css/forms/theme-checkbox-radio.css">
    <link rel="stylesheet" type="text/css" href="css/forms/switches.css">
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="form-container">
                <div class="form-form">
                    <div class="form-form-wrap">
                        <div class="form-container">
                            <div class="form-content">

                                <h1 class="">Password Recovery</h1>
                                <p class="signup-link">Enter your email and instructions will sent to you!</p>
                                <div class="text-left">
                                    <div class="form">
                                        <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                        <div id="email-field" class="field-wrapper input">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-at-sign">
                                                <circle cx="12" cy="12" r="4"></circle><path d="M16 8v5a3 3 0 0 0 6 0v-1a10 10 0 1 0-3.92 7.94"></path></svg>
                                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email" />
                                            <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Reset" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator runat="server" ValidationGroup="Reset" SetFocusOnError="true" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" ErrorMessage="Invalid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                        </div>
                                        <div class="d-sm-flex justify-content-between">
                                            <div class="field-wrapper">
                                                <asp:LinkButton runat="server" ID="btnReset" CssClass="btn btn-primary" OnClick="btnReset_Click" ValidationGroup="Reset" Text="Reset"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="field-wrapper">
                                            <a href="Default.aspx" class="forgot-pass-link">Go back to login.</a>
                                        </div>
                                    </div>
                                </div>
                                <p class="terms-conditions">
                                    © <%:DateTime.Now.Year %> All Rights Reserved. <a href="Default.aspx">A2N Academy</a>.
                                   
                             
                               
                                </p>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="form-image">
                    <div class="l-image">
                    </div>
                </div>
            </div>
        </div>
        <script src="js/jquery-3.3.1.min.js"></script>
        <script src="js/bootstrap/popper.min.js"></script>
        <script src="js/bootstrap/bootstrap.min.js"></script>
        <script src="js/authentication/login.js"></script>
    </form>
</body>
</html>
