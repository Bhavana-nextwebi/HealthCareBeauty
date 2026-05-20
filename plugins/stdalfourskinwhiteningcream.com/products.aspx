<%@ Page Title="St Dalfour Skin Whitening Cream, Lotion and soap - Dubai and UAE" Language="C#" MasterPageFile="./main.master" AutoEventWireup="true" CodeFile="products.aspx.cs" Inherits="products" %>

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


<meta name="description" content="Original St. Dalfour Skin Whitening Cream, Lotion and soap Now available in Dubai and UAE. 100% authentic and safe.To Order Call Us +971 558604002.">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="container">
<div class="main">
	
	<!-- start content -->
	<div class="content">
		
        <div class="row grids">
       
   
			<div class="col-md-8 grid1">
           
           <h1 class="text-left" style="border-bottom:2px solid #81AD10;">St Dalfour Skin Whitening Cream, Lotion and soap - Dubai and UAE</h1>

         


             <div class="row grids" style="padding-top:1em;padding-bottom:1em;">
			<div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="StDalfourSkinWhiteningCream.aspx"><img alt="" style="width:100%;" src="images/st dalfour Whitning Cream.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                  <a href="StDalfourSkinWhiteningCream.aspx"><h4>St Dalfour Skin Whitening Cream Normal</h4></a>
                
                 <p>The St Dalfour whitening beauty cream normal is known for its faster and surer effect on any skin type and on persons of any age. It is uniquely formulated with some of the best naturally available...</p>
                <p><span class="price">Price: 100 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="StDalfourSkinWhiteningCream.aspx">ReadMore</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>
			<div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="StDalfourFilipinaBeautyFairnessCream.aspx"><img alt=""  style="width:100%;border:1px solid #ddd;padding:5px;" src="images/St-Dalfour-Filipina-Beauty-Cream.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="StDalfourFilipinaBeautyFairnessCream.aspx"><h4>St Dalfour Filipina Beauty Fairness Cream </h4></a>
                
                 <p>St Dalfour Filipina Beauty Fairness Cream is the all round solution for multiple of skin problems that common people all over the face frequently. Human skin could be damaged due to multiple of reasons...</p>
                      <p><span class="price">Price: 150 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="StDalfourFilipinaBeautyFairnessCream.aspx">ReadMore</a></span></p>
                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>
			
		</div>

                <div class="row grids" style="padding-top:1em;padding-bottom:1em;">
			<div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="Dermakler.aspx"><img alt="" style="width:100%;" src="images/Dermakler.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="Dermakler.aspx"><h4>St Dalfour Dermakler</h4></a>
                
                 <p>Do you constantly find yourself wishing there was a way to minimise the dark spots, uneven spots and dark skin? For that white, radiant, flawless and glowing skin you...</p>
                      <p><span class="price">Price: 120 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Dermakler.aspx">ReadMore</a></span></p>
                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>
			<div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="StDalfourLotion.aspx"><img alt=""  style="width:100%;border:1px solid #ddd;padding:5px;" src="images/st dalfour lotion.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="StDalfourLotion.aspx"><h4>St Dalfour Lotion </h4></a>
                
                 <p>Reveal the secret to lighten your overall skin tone with radiance and get overall flawless skin with St. Dalfour Lotion.  Say goodbye to all your skin problems and uneven...</p>
                      <p><span class="price">Price: 150 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="StDalfourLotion.aspx">ReadMore</a></span></p>
                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>
			
		</div>

     <div class="row grids" style="padding-top:1em;padding-bottom:1em;">
			<div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="stdalfoursoap.aspx"><img alt=""  style="width:100%;border:1px solid #ddd;padding:5px;" src="images/st dalfour soap1.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="stdalfoursoap.aspx"><h4>St Dalfour Soap</h4></a>
                
                 <p>St Dalfour Soap is a uniquely formulated revolutionary product which contains Glutathione that makes your skin fairer, whiter and glowing. Our whitening formula is made up of herbal extracts and natural...</p>
                      <p><span class="price">Price: 70 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="stdalfoursoap.aspx">ReadMore</a></span></p>
                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>
			<div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="stdalfoursunblock.aspx"><img alt="" style="width:100%;" src="images/st dalfour sun block.jpg" class="img-responsive"></a>
                  <div class="pro-info"> 
                   <a href="stdalfoursunblock.aspx"><h4>St Dalfour Sun Block Cream </h4></a>
                
                 <p>St Dalfour sun block crème is an amazing and effective sunblock that makes sure those harmful ultraviolet rays doesn’t penetrate your skin and damage it....<br /><br /></p>
                      <p><span class="price">Price: 80 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="stdalfoursunblock.aspx">ReadMore</a></span></p>

                     <div class="clearfix"></div>
                       </div>

                </div>
            </div>
			
		</div>

                <div class="row grids" style="padding-top:1em;padding-bottom:1em;">
               <div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="Vita-Glow-Skin-Whitening-Cream.aspx"><img alt=""  style="width:100%;border:1px solid #ddd;padding:5px;" src="images/Vita Glow.jpg" class="img-responsive"></a>
               
                  <div class="pro-info"> 
                    
                  <a href="Vita-Glow-Skin-Whitening-Cream.aspx"><h4>Vita Glow Skin Whitening Cream</h4></a>
                
                 <p>Vita glow skin whitening cream is an all - purpose fairness cream. Once Vita glow Skin Fairness Cream is in action, users need not to pay any extra-attention on their skin care. This is an all-in-one solution for multiple...</p>
                <p><span class="price">Price: 200 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Vita-Glow-Skin-Whitening-Cream.aspx">Read More</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>

            <div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="Fair-N-Pink-Skin-Whitening-Cream.aspx"><img alt=""  style="width:100%;border:1px solid #ddd;padding:5px;" src="images/fairnpink.png" class="img-responsive"></a>
               
                  <div class="pro-info"> 
                    
                  <a href="Fair-N-Pink-Skin-Whitening-Cream.aspx"><h4>Fair N Pink Skin Whitening Cream</h4></a>
                
                 <p>Say goodbye to face apps, filters and airbrushes, as you can now flaunt your dream fair and pink complexion in reality. Fair N Pink Skin Whitening Cream turns your dark and dusky skin into fair and pink skin...</p>
                <p><span class="price">Price: 200 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Fair-N-Pink-Skin-Whitening-Cream.aspx">Read More</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>

           </div>
        
        <div class="row grids" style="padding-top:1em;padding-bottom:1em;">
             <div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="Glow-Plus-Gold-Skin-Whitening-Cream.aspx"><img alt=""  style="width:100%;border:1px solid #ddd;padding:5px;" src="images/Glow-plus-gold.jpg" class="img-responsive"></a>
               
                  <div class="pro-info"> 
                    
                  <a href="Glow-Plus-Gold-Skin-Whitening-Cream.aspx"><h4>Glow Plus Gold Skin Whitening Cream</h4></a>
                
                 <p>Glow Plus Gold Skin whitening cream is 100% proven and effective for whitening. Unmatchable results in just 7-15 days and this cream is dermatologically tested. It will be work for both men and women...</p>
                <p><span class="price">Price: 200 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Glow-Plus-Gold-Skin-Whitening-Cream.aspx">Read More</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>

            <div class="col-md-6 grid1">
            <div class="pro"> 
             
                  <a href="Glow-Plus-Skin-Whitening-Cream.aspx"><img alt=""  style="width:100%;border:1px solid #ddd;padding:5px;" src="images/Glow Plus.jpg" class="img-responsive"></a>
               
                  <div class="pro-info"> 
                    
                  <a href="Glow-Plus-Skin-Whitening-Cream.aspx"><h4>Glow Plus Skin Whitening Cream</h4></a>
                
                 <p>Millions of people search internet every day in order to find the best way to have a brighter, younger look, or to remove unwanted scars, wrinkles and fine lines altogether. People now are not ready to tolerate aging symptoms...</p>
                <p><span class="price">Price: 200 Aed</span></p>
                 <p class="pr"><span class="text-right"><a href="Glow-Plus-Skin-Whitening-Cream.aspx">Read More</a></span></p>
                   <div class="clearfix"></div>
                       </div>
                </div>
            </div>
        </div>


            </div>
            <div class="col-md-4 sidebar" >
			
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
        <br />
        <h3 style="text-align:center;width:100%; margin-top:40px;" class="enquiry" >Get this Product in</h3>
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
	<!-- end content -->
</div>
</div>
</asp:Content>

