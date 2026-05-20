<%@ Page Title="St Dalfour skin whitening Soap -  for Dubai and all UAE customers" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="stdalfoursoap.aspx.cs" Inherits="stdalfoursoap" %>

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
<meta name="description" content="Original St. Dalfour skin whitening Soap Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971 558604002">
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
              <h1>St Dalfour skin whitening Soap -  for Dubai and all UAE customers</h1>
              <div class="row">
              <div class="col-md-12">
                  <center>
              <img src="images/banners/banner6.png" class="img-responsive" />
                 </center>
                  <br />
              </div>
              <div class="col-md-12">
              <p>St Dalfour Soap is a uniquely formulated revolutionary product which contains Glutathione that makes your skin fairer, whiter and glowing. Our whitening formula is made up of herbal extracts and natural ingredients that elevate your beauty by bringing an even skin tone, brightness and pearl like white soft texture. Now flaunt your beauty and gain the confidence that you always wanted with this amazing soap that not only gives you fairer skin but also protects your skin against any impurities.
                    Glutathione is a strong and natural anti-oxidant that removes free radicle which causes dark pigmentation in our skin resulting in an even silky white texture and beautiful you. It also acts as an anti-ageing component reducing all the signs of ageing and giving you a wonderful younger looking skin. So why wait when this unique St. Dalfour Soap is at your doorsteps and you can become one of our thousands of satisfied customers now!</p>
              </div>
              </div>
              <h3>Benefits of St. Dalfour Soap: </h3>
              <ul>
              <li>Contain a large quantity of glutathione than other Gluta soaps which results in better and visible results in lesser days.</li>
              <li>Reduces hyper-pigmentation and uneven skin tone.</li>
                <li> Removes dark spots, blemishes, acne, pimples and stops its reoccurrence.</li>
                <li> 100% natural and no side effects.</li>
              <li> Give brighter, glowing and radiant skin.</li>

              <li>  Anti-bacterial properties which protect skin against bacterial agents, dust and pollution.</li>

                <li>Restore and maintain younger looking skin by reducing fine line, wrinkles and loose skin.</li>

       <li>  Glutathione also improves immunity by flushing out free radicles from our body.</li>

       <li>  Makes your skin smooth, soft and clear.</li>

         <li>Eliminates sun spots and treats darker areas like underarms, elbows etc.</li>
              </ul>
              <h3>Ingredients:</h3>
              <p>Glutathione, Vitamin C and E, Aloe Barbadensis, sodium Lactate, Lactic Acid, BHT , Alpha Lipoic Acid, Glycerine.</p>
             <h3> Directions to use:</h3>

               <p> During bath, apply it on wet skin and massage softly. Make sure that the soap doesn’t enter your eyes, nose and mouth. Keep soap for at least a minute before washing it off. Use it regularly at least for 3 weeks for visible and effective results.</p>

             <p class="price-inner">Price: 70 Aed</p>

                 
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

