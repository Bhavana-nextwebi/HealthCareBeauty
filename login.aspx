<%@ Page Title="HealthcareBeauty Login | Access Your Account with us" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
	<meta name="description" content="Login to HealthcareBeauty to manage orders, track cart & reorder glutathione whitening products and health management products. Access Your Account with us." />
<meta name="keywords" content="HealthcareBeauty login, account access, reorder glutathione, order injections, membership login, shop administration" />
    <style>
		.pull-right {
     margin-right: 0% !important; 
     margin-top: 0% !important; 
}	.fade.show{
			opacity:1!important;
		}
		.tab-pane{
			display:none;

		}
        .tab-pane.active {
			display:block !important;

        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="section-full content-inner shop-account" style="background:#fafafa">
            <!-- Product -->
            <div class="container">
                <div class="row">
					<div class="col-md-12 text-center">
						<h3 class="font-weight-700 m-t0 m-b20">Already Registered?</h3>
					</div>
				</div>
                <div class="row dzseth">
					<div class="col-lg-6 col-md-12 col-sm-12 m-b30">
						<div class="p-a30 border-1 seth bg-white">
							<div class="tab-content">
									<h4 class="font-weight-700">New Customer</h4>
									<p class="font-weight-600">By creating an account with our store, you will be able to move through the checkout process faster, view and track your orders in your account and more.</p>
									<a class="site-button m-r5 button-lg radius-no" href="register.aspx">CREATE AN ACCOUNT</a>
							</div>
						</div>
					</div>
					<div class="col-lg-6 col-md-12 col-sm-12 m-b30">
                         <asp:Label runat="server" ID="lblStatus" Width="100%" Visible="false"></asp:Label>
						<div class="p-a30 border-1 bg-white" style="min-height: 378px;">
							<div class=" nav">
								<div id="login" class="tab-pane active col-12 p-a0 ">
									<h4 class="font-weight-700">Login</h4>
								
									<div class="form-group">
										<label class="font-weight-700">Email Id *</label>
										<asp:TextBox ID="txtEmailL" runat="server" CssClass="form-control" placeholder="Your Email Id"></asp:TextBox>
                                         <asp:RegularExpressionValidator runat="server" ValidationGroup="log" ControlToValidate="txtEmailL" Display="Dynamic" ForeColor="Red" ErrorMessage="Invalid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                        <asp:RequiredFieldValidator runat="server" ID="rfvtxtEmailL" ControlToValidate="txtEmailL" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="log"></asp:RequiredFieldValidator>
									</div>
									<div class="form-group">
										<label class="font-weight-700">Password *</label>
										<asp:TextBox runat="server" ID="txtPwdL" CssClass="form-control " placeholder="Type Password" TextMode="Password"></asp:TextBox>
                                        <asp:RequiredFieldValidator runat="server" ID="rfvtxtPwdL" ControlToValidate="txtPwdL" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="log"></asp:RequiredFieldValidator>
									</div>
									<div class="text-left">
										<asp:Button runat="server" ID="btnLogin" ValidationGroup="log" OnClick="btnLogin_Click" CssClass="site-button m-r5 button-lg radius-no" Text="Login" />
										<a data-toggle="tab" style="color:orange" href="#forgot-password" class="m-l5 fnt-login"><i class="fa fa-unlock-alt"></i> Forgot Password</a> 
									</div>
								</div>
								<div id="forgot-password" class="tab-pane fade  col-12 p-a0">
									<h4 class="font-weight-700">Forgot Password ?</h4>
									<p class="font-weight-600">We will send you an email to reset your password. </p>
									<div class="form-group">
										<label class="font-weight-700">E-MAIL *</label>
										<asp:TextBox ID="txtEmailF" runat="server" CssClass="form-control" placeholder="Your Email Id"></asp:TextBox>
                                         <asp:RegularExpressionValidator runat="server" ValidationGroup="for" ControlToValidate="txtEmailF" Display="Dynamic" ForeColor="Red" ErrorMessage="Invalid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                        <asp:RequiredFieldValidator runat="server" ID="rfvtxtEmailF" ControlToValidate="txtEmailF" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can not empty!" ValidationGroup="for"></asp:RequiredFieldValidator>
									</div>
									<div class="text-left"> 
										<%--<a class="site-button outline gray button-lg radius-no" data-toggle="tab" href="#login">Back</a>--%>
										<asp:Button runat="server" ID="btnForget"  Text="Submit" CssClass="site-button pull-right button-lg radius-no" ValidationGroup="for" OnClick="btnForget_Click" />
									</div>
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
            <!-- Product END -->
		</div>
</asp:Content>

