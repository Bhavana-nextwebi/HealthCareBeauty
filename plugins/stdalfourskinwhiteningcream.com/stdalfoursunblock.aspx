<%@ Page Title="St Dalfour sun block cream High Quality- Dubai and all UAE" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="stdalfoursunblock.aspx.cs" Inherits="stdalfoursunblock" %>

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
<meta name="description"  content="Original St. Dalfour sun block cream, Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971 558604002.">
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
              <h1>St Dalfour sun block cream High Quality- Dubai and all UAE</h1>
              <div class="row">
              <div class="col-md-12">
                  <center>
              <img src="images/banners/banner5.png" class="img-responsive" />
                 </center>
                  <br />
              </div>
              <div class="col-md-12">
              <p>St Dalfour sun block crème is an amazing and effective sunblock that makes sure those harmful ultraviolet rays doesn’t penetrate your skin and damage it. It maintains a protective shields full day and keeps your skin healthy, youthful and fair always. Besides protecting your skin from sun, it also moisturizes, whitens and reduces dark spots from your skin giving you a radiant, beautiful and lovely skin. It works on virtually all kind of skin problems. It is made up of all natural ingredients and thus safe to use for any kin type.</p>
                    
                  </div>
              </div>
                 <p>St Dalfour sun block crème is a three in one cream which moisturizes, whitens and sun protects you 24 by 7. Now don’t be scared by sun rays, pollution or dust, you can easily roam outdoor all day with no worries for skin care as St. Dalfour sun block crème is there to take care of that. It doesn’t clog pores leaving your skin fairer and even toned. It also gives you powder finish looks and is suitable as a foundation for makeup. It removes dark spots, pimples, blemishes, acne and scar marks bringing the best out of your skin.</p>
              <h3>Benefits of St. Dalfour sun block cream: </h3>
              <ul>
              <li>Protects skin from UV-A and UV-B.</li>
         <li>Best product from the all the sunblocks in the market.</li>
        <li> Lightens, glowing and soften skin.</li>
        <li> Reduce skin irregularities like pimples, melisma, dark circles, blemishes and acne.</li>
        <li>100% natural with no chemicals.</li>
        <li>For face as well as body.</li>
        <li> Moisturizes the skin with all day protection.</li>
         <li>Suitable for any kind of skin.</li>
         <li>Doesn’t clog the pores of skin.</li>
         <li>Perfect foundation. </li>
    </ul>
              <h3>Ingredients:</h3>
              <p>Glutathione, Titanium Dioxide, Distilled Water, Pyridoxine, Allantoin, High Glycerine</p>
             <h3> How to use:</h3>

               <p> Before stepping out in the sun, apply gently on the full face, arms and legs. Try it for few days before using extensively. Continue using it for best results and make it part of your routine.</p>
             
                 <p class="price-inner">Price: 80 Aed</p>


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

