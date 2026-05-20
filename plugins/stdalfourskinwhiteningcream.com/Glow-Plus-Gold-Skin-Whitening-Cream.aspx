<%@ Page Title="Glow Plus Gold Skin Whitening Cream - Dubai and UAE " Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="Glow-Plus-Gold-Skin-Whitening-Cream.aspx.cs" Inherits="Glow_Plus_Gold_Skin_Whitening_Cream" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript">
    $(document).ready(function () {

        $('#<%=btn_submit.ClientID %>').click(function () {
            var name = $('#<%=txt_name.ClientID %>').val();
            if (name == "" || name.length < 3) {
                alert(" Please Enter Your Name ..");
                return false;
            }
            var mobile = $('#<%=txt_mobile.ClientID %>').val();
            if (mobile == "" || isNaN(mobile) || mobile.length < 10) {
                alert("Please Enter Valid Mobile Number !");
                return false;
            }

            var city = $('#<%=txt_city.ClientID %>').val();
            if (city == "" || city.length < 3) {
                alert(" Please Enter Your City ..");
                return false;
            }
            var message = $('#<%=txt_msg.ClientID %>').val();
            if (message == "" || message.length < 3) {
                alert(" Please Enter Your Message ..");
                return false;
            }

        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
<div class="main">
	
	<!-- start content -->
	<div class="content">
		
        <div class="row grids">
        <div class="col-md-8 grid1">
              <div class="list-item">
             <div style="background:#ffffff;padding:20px;   box-shadow:0 2px 4px 0 hsla(0, 0%, 0%, 0.08);">
              <h1>Glow Plus Gold Skin Whitening Cream in Dubai and UAE </h1>
              <div class="row">
              <div class="col-md-12">
              <center>
                  <img src="images/Glow plus gold1.jpg" class="img-responsive" />
                </center>
                  <br /> 
              </div>
              <div class="col-md-12">
              <p>Glow Plus Gold Skin whitening cream is 100% proven and effective for whitening. Unmatchable results in just 7-15 days and this cream is dermatologically tested. It will be work for both men and women.</p>
               </div>
              </div>
                 
             
              <h3>Benefits: </h3>
              <ul>
                  <li>It Makes Skin whiten and Brighter.</li>
                  <li>It Removes Dark spots And Pigmentation.</li>
                  <li>It Removes Hyperpigmentation And its Marks.</li>
                  <li>It Removes scars and freckles.</li>
                  <li>It Protects from Sun Damage And UV Rays.</li>
              </ul>


              <h3>Directions for Use:</h3>
              <p>For best results wash the affected area and apply the skin whitening cream each night focusing on areas that need smore attention. Use the cream regularly until achieved the desired results on your skin, then use it frequently once or twice a week to maintain results.</p>

            

            

             <p class="price-inner">Price:200 Aed</p>
                 
                 <h3 class="mt30">Contact now</h3>
             <a href="tel:+97 1558604002"><img src="images/contact2.jpg" /></a>
             <h3 style=" color:red;">For Dubai & UAE Customers  </h3>
             <p > Razzan : <a href="tel:+971558604002">+971558604002</a></p>
             <h3  style=" color:orange;" >For International Customers</h3>
              <p>Kabeer : <a href="tel:+971523245566">+971523245566</a></p>
              
              </div>
              </div>
              </div>
              <div class="col-md-4 sidebar" >
			
			<h3 class="enquiry mt0">Quick Enquiry</h3>			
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
                    <asp:Button id="btn_submit" onclick="btn_submit_Click" runat="server" Text="Submit" 
                         />
					
				</div>
				
			</div>
			<!-- /Form -->
            </div>
            <br />
             <h3 style="text-align:center;width:100%;" class="enquiry">Get this Product in</h3>
             <div style="box-shadow:0 2px 4px 0 hsla(0, 0%, 0%, 0.08);background-color:#fff;padding:20px;" >
                   <div class="custom_bdr">
                    <p style="font-weight:bold; color:red;margin-bottom:3px;font-size:18px;">For Dubai & UAE Customers </p>
                   <p>Razzan : <a href="tel:+971558604002">+971558604002</a></p>
                   </div>

                    <br>
                    <div class="custom_bdr">
                    <p style="  font-weight:bold; color:Green;margin-bottom:3px;font-size:18px;  ">For International Customers</p>
                    <p>Kabeer : <a href="tel:+971523245566">+971523245566</a></p>
                    </div>
                  </div>		
		
		</div>
       
      </div>
      </div>
      </div>
      </div>
</asp:Content>

