<%@ Page Title="St Dalfour Lotion-Skin Whitening Products Authentic Sullpier in Dubai and UAE" Language="C#" MasterPageFile="./main.master" AutoEventWireup="true" CodeFile="contact.aspx.cs" Inherits="contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style>
    .form-control 
    {
        width:100%;
    }
    .text-center
    {
        width:40%
    }
    .btn1
    {
        width:100%;
    }
   
    #testimonials p
    {
      
    }
</style>
<meta name="description" content="Original St Dalfour Skin Whitening Products Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971 558604002">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="container" >
<div class="main">
	
	<!-- start content -->
	<div class="content">
		
        <div class="row grids" style="padding-top:0px;">
       <div class="col-md-4 sidebar" style="margin-top:40px;">
			<h3 class="enquiry">Quick Enquiry</h3>	
						
		<div class="registration_form register">
        
         <!-- Form -->
			<div id="registration_form">
				<div>
					<label>
                        <asp:TextBox ID="txt_name" placeholder="Name" class="form-control" runat="server"></asp:TextBox>
						
					</label>
				</div>
				<div>
					<label>
                        <asp:TextBox ID="txt_mobile" placeholder="Mobile" class="form-control" runat="server"></asp:TextBox>
						
					</label>
				</div>
				
				
				<div>
					<label>
						<asp:TextBox ID="txt_city" placeholder="City" class="form-control" runat="server"></asp:TextBox>
					</label>
				</div>						
				<div>
					<label>
						<asp:TextBox ID="txt_msg" placeholder="Message" TextMode="MultiLine" class="form-control" runat="server"></asp:TextBox>
					</label>
				</div>	
				<div style="text-align:left;">
                    <asp:Button id="btn_submit" runat="server" Text="Submit" 
                        onclick="btn_submit_Click" />
					
				</div>
				
			</div>
			<!-- /Form -->
		</div>				
		</div>
        <div class="col-md-1"></div>
            <div class="col-md-6" style="margin-top:40px;">
          
			  <div style="box-shadow:0 2px 4px 0 hsla(0, 0%, 0%, 0.08);background-color:#fff;padding:20px;" >
              <h1  class="mt0" >St Dalfour Lotion-Skin Whitening Products Authentic Sullpier in Dubai and UAE</h1>
                   <p style=" color:red;font-weight:bold;font-size:19px;margin-bottom:3px;">For Dubai & UAE Customers</p>
             <p > Razzan : <a href="tel:+971558604002">+971558604002 </a></p>

             <p style=" color:orange;font-weight:bold;font-size:19px;margin-bottom:3px;" >For International Customers</p>
             <p>Kabeer : <a href="tel:+971523245566">+971523245566</a></p>
            
            <br />
            <div class="contact_email"><b>Email : </b><a href="mailto:magicproductsdubai@gmail.com">magicproductsdubai@gmail.com</a></div>
                  </div>
          </div>
            
			
			
			
		</div>

        
        
		
	</div>
	<!-- end content -->
</div>
</div>
<br />
</asp:Content>

