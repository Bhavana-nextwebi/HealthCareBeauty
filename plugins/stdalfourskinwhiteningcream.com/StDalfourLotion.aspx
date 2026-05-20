<%@ Page Title="St Dalfour Skin Whitening lotion - Now in Dubai and UAE" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="StDalfourLotion.aspx.cs" Inherits="StDalfourLotion" %>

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
<meta name="description" content="Original St Dalfour Skin Whitening lotion, Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971558604002">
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
             <h1 style="border-bottom:1px solid #7D5000;">St Dalfour Skin Whitening lotion - Now in Dubai and UAE</h1>
              <div class="row">
              <div class="col-md-12">
                  <center>
              <img src="images/banners/banner4.png" style="border:1px solid #dcdcdc" class="img-responsive" />
                 </center>
                  <br />
              </div>
              <div class="col-md-12">
              <p>Reveal the secret to lighten your overall skin tone with radiance and get overall flawless skin with St Dalfour Lotion.  Say goodbye to all your skin problems and uneven complexion. This is a revolutionary product with scientifically blended natural ingredients which are completely safe and natural for your skin. It will not only improve your skin tone but will also do wonders on the skin like removing dark spots, blemishes, acne and pimples. Apart from white, fairer, flawless and glowing skin it also rejuvenates your skin to give a youthful younger looking skin.</p>
              </div>
              </div>
                  <p>It has light and non-greasy formula which makes your skin feel moisturised. It also provide a protective layer on your skin that makes you go all day without any damage to your skin from harmful pollution and dust. It gives you a lighter tone with smooth and soft skin. It has no side effects and works well for all kind of skin types.</p>
              
              <h3>Why choose St Dalfour Lotion? </h3>
              <p>Dalfour is one of the most renowned beauty brand and has thousands of happy customers all over the world who have achieved desired results in a small period of time. It is dermatologist recommended and specialises in whitening any kind of skin with bright, glow and pearl like beauty. St Dalfour Lotion is gentle, nourishing and softens the skin with 100% sure results. We provide 100% authentic St Dalfour products which suits all your skin needs.</p>
              <p>Benefits of St Dalfour Lotion :</p>
              <ul>
              <li>Repair damaged skin. </li>
              <li>Gives younger looking skin.</li>
                <li>Gentle Exfoliation.</li>
                <li>Healthy glow and brighter skin.</li>
                <li>Reduces hyper pigmentation.</li>
                <li>Keeps face looking fresh all day.</li>
                <li>Gives protective to cover from pollution, harmful sun rays and dust.</li>
                <li>Works on freckles, acne and dark spots.</li>
                <li>100% natural ingredients with no side effects.</li>
                <li>Rejuvenates skin.</li>

              </ul>
              <h3>Directions to use:</h3>
              <p>After bath, apply all over the body and gently massage in circular motion concentrating more on affected areas. For best results use it after St Dalfour soap. Use it regularly for atlas 3 weeks for best results.</p>
              
             <p class="price-inner">Price: 150 Aed</p>
                 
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

