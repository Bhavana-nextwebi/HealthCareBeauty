<%@ Page Title="St Dalfour Dermakler  Cream - Now available in Dubai and UAE" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="Dermakler.aspx.cs" Inherits="Dermakler" %>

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

<meta name="description" content="Original St Dalfour Dermakler  Cream Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971 558604002.">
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
              <h1>St Dalfour Dermakler  Cream - Now available in Dubai and UAE</h1>
              <div class="row">
              <div class="col-md-12">
              <center>
                  <img src="images/Dermakler-1.jpg" class="img-responsive" />
                </center>
                  <br /> 
              </div>
              <div class="col-md-12">
              <p>Do you constantly find yourself wishing there was a way to minimise the dark spots, uneven spots and dark skin? For that white, radiant, flawless and glowing skin you always wanted, St Dalfour cream, is the way to be. With 100% proven results and many satisfied and happy customers, we bring you full stop to all your skin worries. St Dalfour cream gives you white, radiant, fair, smooth and mesmerising skin. It is very effective in giving you a even tone to your skin by removing impurities and spots.</p>
               </div>
              </div>
                  <p>This cream is carefully created with the purest and most natural ingredients to meet everybody’s skin type and problems. It is a all in one solution and is dermatologist recommended. Within 3 weeks your skin will be whiter, clearer and softer. It will give you confidence to feel beautiful all day long. It is particularly effective in removing discolouration problems like dark spots, melasma, scars, acne and other hyper pigmentation. It does not contain any harmful ingredients like bleach, mercury, Hydroquinone etc.</p>
             
              <h3>Dermaker benefits: </h3>
              <ul>
              <li>Non-Oily.</li>
              <li>Effective for both men and women.</li>
                <li>Controls pimples, reduces acne and blemishes.</li>
                <li>Anti-ageing and anti-wrinkle.</li>
                <li>Removes dark circles and nourishes the skin.</li>
                <li>Moisturises and revitalises skin.</li>
                <li>Exfoliator.</li>
                <li>Healthy and natural, no chemicals.</li>
                <li>Will not clog pores.</li>
                <li>Protects from harmful ultraviolet rays from sun.</li>
                    <li>For entire body.</li>

              </ul>
              <h3>Ingredients:</h3>
              <p>Seaweed Extracts, Glutathione, Vitamin E, Organic Milk, Glycerin, Mineral Oil, Steric Acid, Shea butter, Cityl Alcohol etc.</p>
             <h3> Directions to use:</h3>

               <p> Before going to bed, wash your soap with St Dalfour soap and dry it. Apply small quantity of cream  and rub gently on affected areas. Repeat once every two days for the first week and then everyday till the skin is clear. Use it continuously for 3 weeks for visible and best results. Also you can take St Dalfour soap along with it for better results.</p>

             <p class="price-inner">Price: 120 Aed</p>
                 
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

