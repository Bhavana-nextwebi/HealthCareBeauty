<%@ Page Title="Vita Glow Skin Whitening Cream - Dubai and UAE" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="Vita-Glow-Skin-Whitening-Cream.aspx.cs" Inherits="Vita_Glow_Skin_Whitening_Cream" %>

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
              <h1>Vita Glow Skin Whitening Cream in Dubai and UAE</h1>
              <div class="row">
              <div class="col-md-12">
              <center>
                  <img src="images/vita-glow.jpg" class="img-responsive" />
                </center>
                  <br /> 
              </div>
              <div class="col-md-12">
              <p>Vita glow skin whitening cream is an all-purpose fairness cream. Once Vita glow Skin Fairness Cream is in action, users need not to pay any extra-attention on their skin care. This is an all-in-one solution for multiple of skin related issues. vita glow is recommended for all types of skin. Off-course result vary from person to person.</p>
               </div>
              </div>
                 
             
              <h3>Benefits: </h3>
              <ul>
              <li>Keep using cream till achieving the required Goals.</li>
              <li>After attaining the required result use twice a week.</li>
              <li>Before sleep wash your face with soap and gently dry..</li>
              <li>Vita Glow Night Cream is beneficiary for men and women.</li>
                <li>For 7 days regular use making your skin acne free, fresh and whitening.</li>
                <li>So that it could protect Your Skin from the fatigues which may cause by sunlight, pollution & Dust.</li>
                <li>Apply small amount of Cream and massage gently into skin so that cream could penetrate into the skin.</li>
                <li>Give you fairer skin within 7 days and with SPF curves wrinkles,dark circles, and spots without any side effect.</li>
                <li>Helpful in all types of skin.</li>
                <li>It has natural ingredients.</li>
               
              </ul>
              <h3>Ingredients:</h3>
              <p>Neem , Honey Kumkum,  Bee Wax, Avocado Turmeric, Curcumin, Vitamin C, Jojoba Oil,  Sandalwood Oil, Water Germ Oil.</p>
             <h3>How to use:</h3>

               <p>Wash your face gently with mild soap and Apply small amount of Cream and massage gently into skin so that cream could penetrate into the skin.</p>

            <h3>Package:</h3>
                <p>30gm</p>

            <h3>Avoid:</h3>
                 <p>Avoid all creams if you have any skin allergy or skin disease. Consult to the dermatologist or cosmatelogist or any reputed skin doctor for any kind of skin allergy or skin disease.</p>

            <h3>Note:</h3>
                 <p>Vita glow skin lightening cream does not cure any allergy or any skin disease. it only helps in skin whitening / Skin lightening, Acne removal, Pimple removal.</p>

            <h3></h3>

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

