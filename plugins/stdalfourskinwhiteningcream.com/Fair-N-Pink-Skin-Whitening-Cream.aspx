<%@ Page Title="Fair N Pink Skin Whitening Cream - Dubai and UAE" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="Fair-N-Pink-Skin-Whitening-Cream.aspx.cs" Inherits="Fair_N_Pink_Skin_Whitening_Cream" %>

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
              <h1>Fair N Pink Skin Whitening Cream in Dubai and UAE</h1>
              <div class="row">
              <div class="col-md-12">
              <center>
                  <img src="images/fairnpink1.png" class="img-responsive" />
                </center>
                  <br /> 
              </div>
              <div class="col-md-12">
              <p>Say goodbye to face apps, filters and airbrushes, as you can now flaunt your dream fair and pink complexion in reality. Fair N Pink Skin Whitening Cream turns your dark and dusky skin into fair and pink skin, while making your face look spotless without wrinkles, dark spots and age spots.Grow younger day-by-day, as you age forward with the all new Fair N Pink cream.</p>
               </div>
              </div>
                 
             
              <h3>Fair N Pink Skin Whitening Cream – What does it do? </h3>
              <p>Fair N Pink Skin Whitening Cream usesCitric Acid and Ionized water as its natural components to make the skinwhitening process quite natural. The ingredients also help maintain the balance of your skin, which also helps improve your overall health. The micro nutrients, as part of the mixture, including Vitamins A, B, B3 and E,nourish and rejuvenate your skin to render a healthy look to your personality.</p>

                <p>Zinc Oxide performs the role of sunscreen protection on your skin to prevent sun tan, sun burn, etc. “Fair N Pink Skin Whitening Cream” works on all three layers of your skin—the epidermis, dermisand hypodermis. So, the effect created by using the cream is long lasting and permanent. Below are some of the benefits of using Fair N Pink Skin Whitening Cream:</p>
                 <ul>
                     <li>Get fair and pink skin from dark and dusky skin.</li>
                     <li>Remove dark circles, dark spots and other skin blemishes as freckles and wrinkles.</li>
                     <li>Skin turns bright, radiant and glowing with no dullness or darkness.</li>
                     <li>Works on all three layers of the skin to cause permanent changes.</li>
                     <li>Detoxifies your skin to make your skin healthy.</li>
                     <li>Micro nutrients as Vitamins and Minerals improve your skin health.</li>
                     <li>Maintains pH balance at the levels they should be on your skin.</li>
                     <li>Makes your skin soft, smooth,evenly toned and elastic.</li>
                     <li>Renews damaged skin cells and rejuvenates them.</li>
                     <li>Use as sunscreen lotion to protect from skin damage like tan, burn, inflammation, etc.</li>
                 </ul>


              <h3>Directions for Use:</h3>
              <p>Use twice daily for best results.</p>

             <h3>Usage Instructions:</h3>

              <ul>
                  <li>Scoop cream as required.</li>
                  <li>Place scoop on your palms.</li>
                  <li>Dab with fingers and smear cream on face.</li>
                  <li>Massage in counter-clockwise motion to apply fully.</li>
              </ul>

            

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

