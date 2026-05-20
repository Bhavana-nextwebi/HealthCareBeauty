<%@ Page Title="St Dalfour Whitening Cream - Original and Authentic - Dubai and UAE" Language="C#" MasterPageFile="./main.master" AutoEventWireup="true" CodeFile="StDalfourSkinWhiteningCream.aspx.cs" Inherits="StDalfourSkinWhiteningCream" %>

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
<meta name="description" content="Original St Dalfour Whitening Cream Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971 558604002.">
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
              <h1>St Dalfour Whitening Cream - Original and Authentic - Dubai and UAE</h1>
              <div class="row">
              <div class="col-md-12">
                  <center>
              <img src="images/banners/banner2.png" class="img-responsive" /></center>
                 <br />
              </div>
              <div class="col-md-12">
              <p>The St Dalfour whitening beauty cream normal is known for its faster and surer effect on any skin type and on persons of any age. It is uniquely formulated with some of the best naturally available ingredients that have no side effect.
               St Dalfour whitening beauty cream normal is formulated in such a way that it can easily penetrate into all the three upper layers of human skin. Hence, this wonderful cream is the best external solution for gorgeous and fair skin. </p>
              </div>
              </div>
              <h3>Who should use this cream?</h3>
              <p>Millions of people all over the world have got immense benefit from St Dalfour whitening beauty cream. Its unique formula has many advantages for common skin problems. Hence, anybody can use the cream who -</p>
              <ul>
              <li>Wants to have fair and gorgeous complexion.</li>
              <li>Facing severe problems due to rashes and pimples.</li>
              <li>Getting blemishes all over the face and other parts of the body.</li>
              <li>Wants to get rid of dark patches in different parts of the skin and also dark circles under the eyes.</li>
              <li>Wants to get rid of wrinkles and fine lines.</li>
              </ul>
              <p>People can also use it to protect their skins from damaging effect of UV light and harmful chemicals in the air. Experts also advise to use the cream to maintain current skin condition and to guard the skin from looking ages with wrinkles and dullness. </p>
              <p>As a whole St Dalfour whitening beauty cream is a wonderful product in the industry tha can make the skin beautiful forever. </p>
              <h3>What are the major ingredients of the product?</h3>
              <p>St Dalfour whitening beauty cream is made of all natural products that are collected from the forest and sea which have immense medical value for the humankind. Apart from these floras, the cream also contains some special cactus oil, Vitamins and minerals. </p>
              <p>There are no harmful ingredients like laboratory made chemicals in the cream. Hence, it is 100% safe to use and people of any age can use it without thinking twice. </p>
              <h3>What difference people saw after using the cream?</h3>
              <p>St Dalfour whitening beauty cream can be used as a solution to many skin problems as also as prevention from many skin problems. </p>
              <ul>
              <li>Skin looks much fair and younger than before.</li>
               <li>Dark circles abolishes under the eyes.</li>
               <li>Elasticity of the skin can be marked right after a few weeks.</li>
               <li>Blemishes will not be visible anymore.</li>
               <li>Pimples, rashes and acnes will not attack the skin for rest of the life.</li>

              </ul>
              <p>St Dalfour whitening beauty cream is not just a cream, but it is all round solution for any type of normal skin problem that frequently bothers ladies and gents all over the world. </p>

                 <p class="price-inner">Price: 100 Aed</p>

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
        <h3 style="text-align:center;width:100%; margin-top:40px;" class="enquiry">Our Distributors</h3>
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

