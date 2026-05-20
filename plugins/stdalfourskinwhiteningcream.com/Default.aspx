<%@ Page Title="St Dalfour Skin Whitening Cream Authentic supplier - Dubai and UAE" Language="C#" MasterPageFile="./main.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%--<script type="text/javascript">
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
</script>--%>
<style>
.pro-info
{
    
    border:1px solid #dcdcdc;
}


</style>

<meta name="description" content="Original St Dalfour Skin Whitening Cream Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971 558604002.">
<meta name="google-site-verification" content="Ck5FASBrz-eHVQ0zMsZwX3BE3jZFHA5YHIooH45rq5U" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager runat="server" ID="First"></asp:ScriptManager>
<div class="container">
<div class="main">
	<div class="row content_top">
		<div class="col-md-8 content_left">
	<!-- start slider -->
    <div id="fwslider">
        <div class="slider_container">
            <div class="slide"> 
                <!-- Slide image -->
                    <img src="images/banners/banner1.png" class="img-responsive" alt=""/>
                <!-- /Slide image -->
            </div>
       
            <div class="slide">
              <img src="images/banners/banner2.png" class="img-responsive" alt="" />
            </div>
             <div class="slide">
              <img src="images/banners/banner3.png" class="img-responsive" alt="" />
            </div> 
            <div class="slide">
              <img src="images/banners/banner4.png" class="img-responsive" alt="" />
            </div> 
            <div class="slide">
              <img src="images/banners/banner5.png" class="img-responsive" alt="" />
            </div> 
            <div class="slide">
              <img src="images/banners/banner6.png" class="img-responsive" alt="" />
            </div>
            <!--/slide -->
        </div>
        <div class="timers"></div>
        <div class="slidePrev"><span></span></div>
        <div class="slideNext"><span></span></div>
    </div>

	<!-- end  slider -->
		</div>
		<div class="col-md-4 hidden-xs sidebar">
			
		<h3 class="enquiry">Quick Enquiry</h3>
		 				
		<div class="registration_form register">
        
         <!-- Form -->
			<div id="registration_form">
				<div>
					<label>
                        <asp:TextBox ID="txt_name" placeholder="Name" class="form-control" runat="server"></asp:TextBox>
                          <asp:RequiredFieldValidator runat="server" ID="rfvtxt_name" ControlToValidate="txt_name" ValidationGroup="Regist" Display="Dynamic" ForeColor="Red" ErrorMessage="Please Fill Out This Field"></asp:RequiredFieldValidator>
						
					</label>
				</div>
				<div>
					<label>
                        <asp:TextBox ID="txt_mobile" placeholder="Mobile" class="form-control" runat="server"></asp:TextBox>
                          <asp:RequiredFieldValidator runat="server" ID="rfvtxt_mobile" ControlToValidate="txt_mobile" ValidationGroup="Regist" Display="Dynamic" ForeColor="Red" ErrorMessage="Please Fill Out This Field"></asp:RequiredFieldValidator>
						
					</label>
				</div>
				
				
				<div>
					<label>
					<asp:TextBox ID="txt_city" placeholder="City" class="form-control" runat="server"></asp:TextBox>
                          <asp:RequiredFieldValidator runat="server" ID="rfvtxt_city" ControlToValidate="txt_city" ValidationGroup="Regist" Display="Dynamic" ForeColor="Red" ErrorMessage="Please Fill Out This Field"></asp:RequiredFieldValidator>
					</label>
				</div>						
				<div>
					<label>
						<asp:TextBox ID="txt_msg" placeholder="Message" TextMode="MultiLine" class="form-control" runat="server"></asp:TextBox>
                          <asp:RequiredFieldValidator runat="server" ID="rfvtxt_msg" ControlToValidate="txt_msg" ValidationGroup="Regist" Display="Dynamic" ForeColor="Red" ErrorMessage="Please Fill Out This Field"></asp:RequiredFieldValidator>
					</label>
				</div>	
                 <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="row">
                        <div class="col-md-2 col-xs-4">
                            <asp:Image ID="imgCaptcha" Style="position: relative; right: 0px; top: 0px;margin-left: 18px" runat="server" />

                        </div>
                        <div class="col-md-2 col-xs-4">
                            <asp:ImageButton ID="btnRefresh" Style="border-width: 0px;margin-left:65px;" CausesValidation="false" OnClick="btnRefresh_Click1"  ImageUrl="images/reset-icon.png" runat="server" />

                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnRefresh" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>
            <br />
            <br />
            <asp:TextBox ID="txtCaptcha" placeholder="Please enter above code" Style="margin-top:-40px;" runat="server"
                CssClass="large-field">
            </asp:TextBox>
            <asp:RequiredFieldValidator ControlToValidate="txtCaptcha" ValidationGroup="Regist" Display="Dynamic" ID="RequiredFieldValidator10" runat="server" ErrorMessage="Enter Captcha"></asp:RequiredFieldValidator>

            <asp:Label ID="lbl_captcha" runat="server" ForeColor="Red"></asp:Label><br />
            <asp:Label ID="lblsuccess" runat="server" Text=""></asp:Label><br />
				<div >
                    <asp:Button id="btn_submit" runat="server" style="margin-top:-25px;" ValidationGroup="Regist" Text="Submit" 
                        onclick="btn_submit_Click" />
					
				</div>
				
			</div>
			<!-- /Form -->
		</div>				
		</div>
		<div class="clearfix"></div>
	</div>
    <div class="row grids" style="padding-top:1em;padding-bottom:1em;">

            
     
			<div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="StDalfourSkinWhiteningCream.aspx"><img alt="" style="width:100%;" src="images/st dalfour Whitning Cream.jpg" class="img-responsive"></a>
               
                  <div class="pro-info"> 
                    
                  <a href="StDalfourSkinWhiteningCream.aspx"><h4>St Dalfour Skin Whitening Cream Normal</h4></a>
                
                 <p>The St Dalfour whitening beauty cream normal is known for its faster and surer effect on any skin type and on persons...</p>
                <p><span class="price">Price: 100 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="StDalfourSkinWhiteningCream.aspx">Read More</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>
            
			<div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="StDalfourFilipinaBeautyFairnessCream.aspx"><img alt="" style="width:100%;border:1px solid #ddd;padding:5px;" src="images/St-Dalfour-Filipina-Beauty-Cream.jpg"  class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="StDalfourFilipinaBeautyFairnessCream.aspx"><h4>St Dalfour Filipina Beauty Fairness Cream </h4></a>
                
                 <p>St Dalfour Filipina Beauty Fairness Cream is the all round solution for multiple of skin problems that common people...</p>
                <p><span class="price">Price: 150 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="StDalfourFilipinaBeautyFairnessCream.aspx">Read More</a></span></p>
                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>
        
        <div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="Dermakler.aspx"><img alt="" style="width:100%;" src="images/Dermakler.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="Dermakler.aspx"><h4>St Dalfour Dermakler</h4></a>
                
                 <p>Do you constantly find yourself wishing there was a way to minimise the dark spots, uneven spots and dark skin? For that white, radiant, flawless and glowing skin...</p>
                <p><span class="price">Price: 120 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Dermakler.aspx">Read More</a></span></p>
                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>
            <div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="StDalfourLotion.aspx"><img alt="" style="width:100%;border:1px solid #ddd;padding:5px;" src="images/st dalfour lotion.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="StDalfourLotion.aspx"><h4>St Dalfour Lotion </h4></a>
                
                 <p>Reveal the secret to lighten your overall skin tone with radiance and get overall flawless skin with St Dalfour Lotion.  Say goodbye to all your skin problems...</p>
                <p><span class="price">Price: 150 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="StDalfourLotion.aspx">Read More</a></span></p>
                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>

           
            <div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="stdalfoursoap.aspx"><img alt="" style="width:100%;border:1px solid #ddd;padding:5px;" src="images/st dalfour soap.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="stdalfoursoap.aspx"><h4>St Dalfour Soap</h4></a>
                
                 <p>St Dalfour Soap is a uniquely formulated revolutionary product which contains Glutathione that makes your skin fairer, whiter and glowing...</p>
                <p><span class="price">Price: 70 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="stdalfoursoap.aspx">Read More</a></span></p>
                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>
            
			<div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="stdalfoursunblock.aspx"><img alt="" style="width:100%;" src="images/st dalfour sun block.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="stdalfoursunblock.aspx"><h4 style="margin-top:3px;">St Dalfour Sunblock Cream </h4></a>
                
                 <p>St Dalfour sun block cream is an amazing and effective sunblock that makes sure those harmful ultraviolet rays doesn't penetrate your skin...</p>
                <p><span class="price">Price: 80 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="stdalfoursunblock.aspx">Read More</a></span></p>
                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>
			

            <div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="Vita-Glow-Skin-Whitening-Cream.aspx"><img alt="" style="width:100%;border:1px solid #ddd;padding:5px;" src="images/Vita Glow.jpg" class="img-responsive"></a>
               
                  <div class="pro-info"> 
                    
                  <a href="Vita-Glow-Skin-Whitening-Cream.aspx"><h4>Vita Glow Skin Whitening Cream</h4></a>
                
                 <p>Vita glow skin whitening cream is an all - purpose fairness cream. Once Vita glow Skin Fairness Cream is in action, users need not to pay any extra-attention...</p>
                <p><span class="price">Price: 200 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Vita-Glow-Skin-Whitening-Cream.aspx">Read More</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>

            <div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="Fair-N-Pink-Skin-Whitening-Cream.aspx"><img alt="" style="width:100%;border:1px solid #ddd;padding:5px;" src="images/fairnpink.png" class="img-responsive"></a>
               
                  <div class="pro-info"> 
                    
                  <a href="Fair-N-Pink-Skin-Whitening-Cream.aspx"><h4>Fair N Pink Skin Whitening Cream</h4></a>
                
                 <p>Say goodbye to face apps, filters and airbrushes, as you can now flaunt your dream fair and pink complexion in reality. Fair N Pink Skin Whitening Cream...</p>
                <p><span class="price">Price: 200 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Fair-N-Pink-Skin-Whitening-Cream.aspx">Read More</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>
         <div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="Glow-Plus-Skin-Whitening-Cream.aspx"><img alt="" style="width:100%;border:1px solid #ddd;padding:5px;" src="images/Glow Plus.jpg" class="img-responsive"></a>
               
                  <div class="pro-info"> 
                    
                  <a href="Glow-Plus-Skin-Whitening-Cream.aspx"><h4>Glow Plus Skin Whitening Cream</h4></a>
                
                 <p>Millions of people search internet every day in order to find the best way to have a brighter, younger look, or to remove unwanted scars, wrinkles....</p>
                <p><span class="price">Price: 200 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Glow-Plus-Skin-Whitening-Cream.aspx">Read More</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>

            <div class="col-md-4 grid1">
            <div class="pro"> 
             
                  <a href="Glow-Plus-Gold-Skin-Whitening-Cream.aspx"><img alt="" style="width:100%;border:1px solid #ddd;padding:5px;" src="images/Glow-plus-gold.jpg" class="img-responsive"></a>
               
                  <div class="pro-info"> 
                    
                  <a href="Glow-Plus-Gold-Skin-Whitening-Cream.aspx"><h4>Glow Plus Gold Skin Whitening Cream</h4></a>
                
                 <p style="margin-bottom:21px;">Glow Plus Gold Skin whitening cream is 100% proven and effective for whitening. Unmatchable results in just 7-15 days...</p>
                <p><span class="price">Price: 200 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Glow-Plus-Gold-Skin-Whitening-Cream.aspx">Read More</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>

           
		</div>
    <div class="row grids">
             <h3 style="text-align:center;width:100%;color:#fff;" class="enquiry">Get this Product in</h3>
			  <div style="/*box-shadow:0 2px 4px 0 hsla(0, 0%, 0%, 0.08);background-color:#fff;*/padding:20px;" >
                  <div class="col-md-6 grid1">
                  <div class="custom_bdr">
                    <p style="font-weight:bold; color:red;margin-bottom:3px;font-size:18px;">For Dubai & UAE Customers </p>
                   <p>Razzan : <a href="tel:+971558604002">+971558604002</a></p>
                   </div>
                      </div>
                <div class="col-md-6 grid1">
                 <div class="custom_bdr">
                    <p style="  font-weight:bold; color:Green;margin-bottom:3px;font-size:18px;  ">For International Customers</p>
                    <p>Kabeer : <a href="tel:+971523245566">+971523245566</a></p>
                    </div>
                  </div>
			</div>
    </div>
	<!-- start content -->
	<div class="content">
		
        <div class="row grids">
			<div class="col-md-12 grid1">
            <div class="list-item">
            <div style="background:#fff;padding:20px;border:1px solid #ddd;">

			  <h1>St Dalfour Skin Whitening Cream-A Perfect Skin Brightening Solution</h1>
            <p>Operating as a trusted and authentic supplier of fairness creams and solutions, St Dalfour has set its base in Dubai and UAE. Gradually becoming a household name for offering effective and absolutely safe to use skin fairness solutions, our site has managed to pull customers from all over the world, thanks to the upbeat quality of our topmost fairness creams namely <i><b>St Dalfour Skin Whitening Cream Normal and St Dalfour Filipina Beauty Fairness Cream.</b></i></p>

<p>Both the above-listed products are our hot-selling items that have fulfilled the fairness dream of millions. We have managed to discover safest and most effective method of manufacturing these skin whitening products that are also counted as the reason for our unique proposition. Our fairness products promise high quality and come in a beautifully packaged material that makes the shipping safe globally. </p>

<p>Gaining popularity as iconic beauty treatments, these creams are composed of natural ingredients and are perfect for buyers who have sensitive skin. These products act safely and gently in making skin tone lighter along with improving its texture. Suited for all skin types, these creams can be used by people of all age groups (above 18) without a tinge of worry. Existing clients of these creams have acknowledged the fact that these creams are wonderful at providing pinkish fairness with its twice a day application. The fairness provided is an outcome of the combination of special cactus oil, vitamins, and minerals used in making these creams.</p>

<p>Apart from delivering stunning fairness results, the skin brightening creams help in decreasing the dark spots along with lightening skin tone naturally. We guarantee that these skin whitening products do wonders at nourishing the skin by imparting added moisture thereby livening the dead skin cells. Application of these products has also proven to be effective at safeguarding the skin from harmful UV rays that damage the skin cells, leaving it dead and dry. </p>

<p> St Dalfour Skin Whitening Cream Normal and St Dalfour Filipina Beauty Fairness Cream are being highly admired and widely demanded by people with darker skin tones owing to their natural skin lightening function. Apart from this, people with fair skin tone also find their use startling wherein the creams work on improving the overall skin texture, leaving it supple and smooth for years to come. Consistent use of these skin whitening products has proven
effective in eradicating wrinkles, under eye circles and fine lines. Users have also recorded benefits wherein the skin can be applied to different body parts such as the elbow, underarm, neck, knee etc. to improve skin tone and remove dead skin. </p>

<p>Both these creams help in controlling skin problems such as pimples and rashes that are mostly a resultant of polluted air, sun rays, and skin contact with polluted water. On applying these creams twice a day, users have spotted the difference in skin troubles. The beauty fairness cream is 3 times powerful at eliminating the deep-rooted skin problems and has been effective at lightening the dark complexion by controlling pigmentation thereby delivering faster and surer results.</p>

<p>The site promises to deliver skin whitening results only within a few weeks, leaving the skin looking fairer, youthful and lustrous. The skin creams act as skin repair solution and help the users achieve natural brightening effect that is a result of its anti-aging properties. Our products work on fading uneven marks along with soothing the skin. The healing, repairing and brightening properties of these skin products help in purifying and reviving the skin texture. Also, users have bowed down to its cleansing, exfoliating, toning, and moisturizing properties that act as refining the skin tone. These products function as consistent skin care regime to get rid of skin impairment. </p>

<p>These skin whitening products are being touched by a number of leading beauty experts who have expertise in assessing the effectiveness of best brightening products being sold worldwide. The creams are widely prescribed for dull, damaged, pigmented, and aging skin for brightening the skin complexion, fading dark circles and adding a noticeable glow to it. </p>

 <p>These creams must be tried to experience their positive effects on skin that is backed by a healing system. A holistic beauty treatment, users must apply these creams twice a day for skin betterment. The use can be reduced once a day eventually when you start registering improvement in skin and work towards sustaining the added glow.</p>

<p> These whitening products are perceived as skin brightening treatments that act on offering an extra layer of protection and function towards de-tanning the skin both for men and women.
All-natural in composition, users can now say goodbye to fine lines, wrinkles, and dull skin by ordering <b>St Dalfour Skin Whitening Cream Normal and St Dalfour Filipina Beauty Fairness Cream</b> from our site. You can contact us on our site to order these creams to star your beauty treatment at home.</p>
             <h3 class="mt30">Contact now</h3>
             <a href="tel:+97 1558604002"><img src="images/contact2.jpg" /></a>
             <h3 style=" color:red;">For Dubai & UAE Customers  </h3>
             <p>Razzan : <a href="tel:+971558604002">+971558604002</a></p>
             <h3  style=" color:orange;" >For International Customers</h3>
             <p>Kabeer : <a href="tel:+971523245566">+971523245566</a></p>
              
			</div></div>
            </div>
			
			<div class="col-md-4 hidden-lg hidden-md hidden-sm sidebar">
			
		<h3 class="enquiry">Quick Enquiry</h3>
		 				
		<div class="registration_form register">
        
         <!-- Form -->
			<div id="registration_form">
				<div>
					<label>
                        <asp:TextBox ID="TextBox1" placeholder="Name" class="form-control" runat="server"></asp:TextBox>
						
					</label>
				</div>
				<div>
					<label>
                        <asp:TextBox ID="TextBox2" placeholder="Mobile" class="form-control" runat="server"></asp:TextBox>
						
					</label>
				</div>
				
				
				<div>
					<label>
					<asp:TextBox ID="TextBox3" placeholder="City" class="form-control" runat="server"></asp:TextBox>
					</label>
				</div>						
				<div>
					<label>
						<asp:TextBox ID="TextBox4" placeholder="Message" TextMode="MultiLine" class="form-control" runat="server"></asp:TextBox>
					</label>
				</div>	
				<div >
                    <asp:Button id="Button1" runat="server" Text="Submit" 
                        onclick="btn_submit_Click" />
					
				</div>
				
			</div>
			<!-- /Form -->
		</div>				
		</div>
			
		</div>
        
        

        
        

		
	</div>
	<!-- end content -->
</div>
</div>
</asp:Content>

