<%@ Page Title="St Dalfour Skin Whitening Cream | Blogs" Language="C#" MasterPageFile="./main.master" AutoEventWireup="true" CodeFile="blog.aspx.cs" Inherits="Blog" %>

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
<div class="content">
<div class="row grids">
<div class="col-md-8 content_left">
<h1 class="text-left" style="margin-bottom:20px;border-bottom:2px solid #81AD10;">Blog</h1>
<div style="background:#fff;padding:20px;box-shadow:0 2px 4px 0 hsla(0, 0%, 0%, 0.08);">
			 
			 
              <h3>Use St Dalfour skin whitening creams to look attractive and more beautiful</h3>
              <p>St Dalfour Skin Whitening Cream Normal and St Dalfour Filipina Beauty Fairness Creams are best available beauty products so far in the market. These products are now available in India too. The best part of these products is, these are made of natural ingredients which belong to Saudi Arabia & Egypt. These special ingredients make these products free from any side effect and enhance results. </p>
<p>St Dalfour Skin Whitening Cream Normal is a product which can be used for all the skin types. It gives safe and steady progress on the skin in removing scars & in improving skin color. While St Dalfour Filipina Beauty Fairness Cream is famous for its three times faster results on skin. Both the products are safe in use and have the same effect on the skin. </P>

<p>St Dalfour Skin Whitening Cream Normal and St Dalfour Filipina Beauty Fairness Creams are made with all natural ingredients. Basic ingredients are glycine, red cactus extract oil, seaweed extract and vitamin E. While these products got mixed in proper proposition they give the best solution to the skin. Ingredients show that these creams are oil-based creams which it shows that these products are faster in results and their effects last longer than the usual creams.</P>

<p>Benefits of St Dalfour Skin Whitening Cream Normal and St Dalfour Filipina Beauty Fairness Creams are many but few of them are listed below:-</p>
					<ul>
                  <li>The most important benefit is it helps in look skin fairer and younger</li>
                     <li>To look younger these creams remove wrinkles and improve elasticity of skin for stopping further damage</li>
                      <li>These creams remove a pimple from skin by supplying required elements to skin</li>
					<li>These creams are very much effective on dark circles, acne marks & dark patches</li>
						<li>These creams are having oil base so moisturize skin is required which makes skin hydrated and fresh for whole day</li>
					<li>These creams also contain UV protection which safeguards skin from sunlight and UV rays, so further damage is also </li>
				</ul>

<p>St Dalfour Skin Whitening Cream Normal and St Dalfour Filipina Beauty Fairness Creams give the best result if the consumer applies it 3 times in a day on regular basis. Effects of these creams are long lasting and faster with proper use. These products should be applied to the skin with lighter hands and should massage gently for few minutes. </p>
<p>St Dalfour Skin Whitening Cream Normal and St Dalfour Filipina Beauty Fairness Creams have made its different place in the market by showing results with millions of humans. These creams can be used for all type of skin and put the same effect on both male & female. St Dalfour Skin Whitening Cream Normal and St Dalfour Filipina Beauty Fairness Creams have given the boost to the confidence of millions of people. </p>

              <h3 class="mt30">Contact now</h3>
             <a href="tel:+97 1558604002"><img src="images/contact2.jpg" /></a>
             <h3 style=" color:red;">For Dubai & UAE Customers  </h3>
             <p > Razzan : <a href="tel:+971558604002">+971558604002</a></p>
             <h3  style=" color:orange;" >For International Customers</h3>
               <p>Kabeer : <a href="tel:+971523245566">+971523245566</a></p>
              
                            </div>

</div>
<div class="col-md-4 sidebar"  >
			
			<h3 class="enquiry mt0">Quick Enquiry</h3>
		<div class="registration_form register">
        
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
				<div >
                    <asp:Button id="btn_submit" runat="server" Text="Submit" 
                        onclick="btn_submit_Click" />
					
				</div>
				
			</div>
		</div>
        <br />
        <h3 style="text-align:center;width:100%; margin-top:40px;" class="enquiry">Get this Product in</h3>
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

