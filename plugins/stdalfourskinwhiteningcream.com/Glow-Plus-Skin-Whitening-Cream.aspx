<%@ Page Title="Glow Plus Skin Whitening Cream - Dubai and UAE" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="Glow-Plus-Skin-Whitening-Cream.aspx.cs" Inherits="Glow_Plus_Skin_Whitening_Cream" %>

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
              <h1>Glow Plus Skin Whitening Cream in Dubai and UAE</h1>
              <div class="row">
              <div class="col-md-12">
              <center>
                  <img src="images/Glow Plus1.jpg" class="img-responsive" />
                </center>
                  <br /> 
              </div>
              <div class="col-md-12">
                  <h3> Glow Plus is the most preferred skin whitening cream</h3>
              <p>Millions of people search internet every day in order to find the best way to have a brighter, younger look, or to remove unwanted scars, wrinkles and fine lines altogether. People now are not ready to tolerate aging symptoms, or dull skin conditions. Glow Plus skin whitening cream is the best solution for any kind of skin condition. It has a multiple of benefits for everyone, irrespective of their age, gender and an individual lifestyle.</p>
               </div>
              </div>
                 
             
              <h3>Ingredients present in Glow Plus:</h3>
                 <p>Glow Plus is formulated with some of naturally available highly active ingredients that are considered as the most essential ingredients for the overall nourishment of the skin.</p>
              <ul>
<li>Kojic Acid.</li>
<li>Lactic Acid.</li>
<li>Bee wax</li>
<li>Arbutein</li>
<li>Vitamin B3, B5 and E</li>
<li>Emblica Extract</li>
<li>Glucolic Acid.</li>
<li>Honey</li>
<li>Mulberry</li>
<li>Bearberry</li>
<li>Liquorice</li>
<li>Calendula</li></ul>


              <h3>Benefits:</h3>
              <p>Thus, the active ingredients present in Glow Plus Skin Whitening cream solves multiple concern that are the main reasons beyond the dull look of an individual. It effectively eliminates the layer of harmfully chemicals that severely damages the adjoin skin cells and create most of the problems. Glow Plus skin whitening cream has the following benefits for any type of skin –</p>

            <ul>
<li>It reduces the melanin concentration in the skin. Thus, the skin looks healthy and bright.</li>
<li>It effectively reduces aging symptoms including wrinkles and fine lines.</li>
<li>It also reduces blemishes, pimples and acne.</li>
<li>It moisturizes and nourishes the skin nicely.</li>
<li>Prevents the skin from multiple sources of damage like pollutants, bad chemicals, UV rays, etc.</li></ul>

            <p>Regular users of Glow Plus skin whitening cream soon achieves smooth and soft skin, along with a bright and charming face.</p>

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

