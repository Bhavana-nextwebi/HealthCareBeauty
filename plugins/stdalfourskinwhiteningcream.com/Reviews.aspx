<%@ Page Title="St Dalfour Skin Whitening Cream - Customer Reviews and Feedback" Language="C#" MasterPageFile="./main.master" AutoEventWireup="true" CodeFile="Reviews.aspx.cs" Inherits="Reviews" %>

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
<meta name="description" content="Original St Dalfour Skin Whitening Cream - Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971 558604002.">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="container">
<div class="main">
<div class="content">
<div class="row grids">
<div class="col-md-8 content_left">
<h1 class="text-left" style="margin-bottom:20px;border-bottom:2px solid #81AD10;">St Dalfour Skin Whitening Cream - Customer Reviews and Feedback</h1>
<div style="background:#fff;padding:20px;box-shadow:0 2px 4px 0 hsla(0, 0%, 0%, 0.08);">
			 
              <div class="">
              <div class="col-md-3">
             <h3 class="mt0">Saeed-al-Saffar</h3>
             <p>Sharjah</p>
              </div>
             <div class="col-md-9">
             <p>Plenty of skin whitening creams is available in the market, but St Dalfour Skin Whitening Cream is completely different from them all. It is made with will all natural products, selected from different parts of the world and tested by the most efficient researchers in this field. No other products in the market can give the same effect as St Dalfour Skin Whitening Cream.</p>
             </div></div>
             <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Md Shafi</h3>
            <p>Abu Dhabi</p>
            <p></p>
            </div>
            <div class="col-md-9">
            <p>Millions of people all over the world have successfully used St Dalfour Skin Whitening Cream. They are amazed to see the difference in their skin complexion within a few weeks. Not only that, they also reported that many other skin problems like pimples and fine lines are also removed within that period. </p>
            </div></div>
            <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Rizwana</h3>
            <p>Al Ain</p>
            </div>
            <div class="col-md-9">
            <p>St Dalfour Skin Whitening Cream and St Dalfour Filipina Beauty Fairness Cream are now available in India too. After getting huge success in the other parts of the world, these two magical creams are now making great many Indians highly satisfied with their immense benefits. They not only provide supreme fairness to the user, but also protecting the users from many types of skin damages.</p>
            </div></div>
             <div class="">
              <div class="col-md-3">
            <h3 class="mt0" >Alhena</h3>
            <p>Khalifa</p>
            </div>
            <div class="col-md-9">
            <p>St Dalfour Filipina Beauty Fairness Cream works very fast on all types of skin. It is proved that this cream can create huge difference in the complexion within 15 days of using it. In addition, users will be pleased to see that the pimples in their face or the dark circles under the eyes have completely vanished. </p>
            </div></div>
             <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Mehir</h3>
            <p>Jebel Ali</p>
            </div>
            <div class="col-md-9">
            <p>St Dalfour Filipina Beauty Fairness Cream is made of all natural products. There are no harmful chemicals in it; hence, it is 100% safe to use. Even the experts in this field are now advising people to use this cream to get back their young age look once again. </p>
            </div></div>
            <div class="">
              <div class="col-md-3">
            <h3>Md Zameer</h3>
            <p>Abu Dhabi</p>
            </div>
            <div class="col-md-9">
            <p>St Dalfour Skin Whitening Cream is very mild and non-sticky skin whitening cream. Anyone, above the age of 18 years can use it to get fair complexion, as well as to prevent numerous other skin problems. This product is also good for people who need to remain outdoor for a long time like sports persons and marketing executives.</p>
            </div></div>
            <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Sharmas Ali</h3>
            <p>Abu Dhabi</p>
            </div>
            <div class="col-md-9">
            <p>Ordering St Dalfour Skin Whitening Cream and St Dalfour Filipina Beauty Fairness Cream are now easy and fast. The products are now available in this country too. One just needs to call at the customer care number given in the website. Otherwise, willing customers can also email them to order the product. </p>
            </div></div>
            <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Ifra Begum</h3>
            <p>Abu Dhabi</p>
            </div>
            <div class="col-md-9">
            <p>Just by using twice daily for a period of 60 days, users of St Dalfour Filipina Beauty Fairness Cream are getting fair complexion. Moreover, the product is manufactured with some rare natural ingredients extracted from trees and herbs available in different parts of the world. Hence, this cream is safe and good to use. </p>
          </div></div>
           <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Irfana</h3>
            <p>Dibba</p></div>
            <div class="col-md-9">
            <p>Apart from whitening the skin, St Dalfour Skin Whitening Cream also have multiple of other benefits. It acts as good moisturizer and also frees the skin from roughness, wrinkles and dark patches. As a whole, St Dalfour Skin Whitening Cream provides complete solution for all types of common skin issues. </p>
            </div></div>
            <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Ruksana</h3>
            <p>Sharjah</p></div>
            <div class="col-md-9">
            <p>If you want to remove extra shaded from your skin with a month, then St Dalfour Filipina Beauty Fairness cream has no comparison in the market. This non-sticky and nice smelling cream has already received wide accolades from different parts of the world.  And now it is also available in India.

</p>
            </div></div>
            <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Ruhi</h3>
            <p>Dubai</p></div>
            <div class="col-md-9">
            <p>St Dalfour Filipina Beauty Fairness cream is formulated with some unique products selected after much inspection and research. Each and every ingredient of this cream is natural; hence, they don’t harm your skin. The ingredients are quickly soaked in the skin and starts working from the inner layers of the skin. </p>
            </div></div>
             <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Sadiq</h3>
            <p>Sharjah</p></div>
            <div class="col-md-9">
            <p>St Dalfour Skin Whitening Cream works to reduce melanin concentration from the skin; hence, users achieve their desired level of fairness within a month. There are other benefits also and users are pleased to see how beautiful they are looking and how the other people are staring at them with respect. </p>
            </div></div>
            <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Rafiq</h3>
            <p>Fujairah</p></div>
            <div class="col-md-9">
            <p>If you want to use a chemical free natural skin whitening cream, then you can trust St Dalfour Skin Whitening Cream. This is simply the best and most natural product – no mercury, no bleaching elements and no other hazardous ingredients. It is a complete skin whitening solution for you. </p>
            </div></div>
            <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Rehana</h3>
            <p>Al Ain</p></div>
            <div class="col-md-9">
            <p>Want radiant white and attractive skin? St Dalfour Skin Whitening Cream is there to make your dream come true. At the same time get rid of pimples and acnes permanently. Once you start using St Dalfour Skin Whitening Cream, you will realize why so many people prefer this cream and no other product.</p>
            </div></div>
             <div class="">
              <div class="col-md-3">
            <h3 class="mt0">Mubarak Al Besher</h3>
            <p>Dubai</p></div>
            <div class="col-md-9">
            St Dalfour Skin Whitening Cream and St Dalfour Skin Whitening Cream not only give fair and bright look, but also resolve numerous other dermatological problems. Right from pimples to wrinkles, nothing can harm your skin anymore. It is simply the all in one solution and a good return over investment.  
            </div></div>

            <div class="clearfix"></div>
              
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
                    <asp:Button id="btn_submit" runat="server" Text="Submit" 
                        onclick="btn_submit_Click" />
					
				</div>
				
			</div>
			<!-- /Form -->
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
<br />
</asp:Content>

