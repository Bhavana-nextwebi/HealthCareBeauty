<%@ Page Title="St Dalfour Cream - Authentic supplier- Dubai and UAE" Language="C#" MasterPageFile="./main.master" AutoEventWireup="true" CodeFile="about-us.aspx.cs" Inherits="about_us" %>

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
<style>
    .grids {
    padding: 2em 0;
}
    
</style>
<meta name="description" content="Original St Dalfour Cream -Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971 558604002.">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="container">
<div class="main">
<div class="content">
<div class="row grids">
<div class="col-md-8 content_left">
<h1 style="border-bottom:2px solid #81AD10;" class="text-left">St Dalfour Cream - Authentic supplier for Dubai and all UAE</h1>
<div class="list-item">
<div style="background:#fff;padding:20px;   box-shadow:0 2px 4px 0 hsla(0, 0%, 0%, 0.08);">
			  
              <p>There are many available sources on which one can buy St Dalfour skin whitening Creams, but it should be authenticated as the skin is a very sensitive part of the body. Any fake product can cause harmful side effects on the skin. In order to provide our customer original St Dalfour skin whitening Creams, we are the most reliable source in the world. We took ample stock of all the Creams available in the market of St Dalfour skin whitening Creams so as to reduce customer waiting time. In our few years journey we have seen millions of our customers getting benefited by these Creams.</p>

<p>List of St Dalfour skin whitening Creams which we supply:- </p>
     
              <ul>
             <li>St Dalfour Skin whitening cream normal</li>
             <li> Dalfour Filipina Beauty Fairness cream</li>
             <li> Dalfour Dalmarkler</li>
              <li> Dalfour Lotion</li>
            <li> Dalfour soap</li>          
             </ul>

<p>St Dalfour skin whitening Creams are the most reliable Creams on the market. They provide best results in minimum time. These Creams are mainly made of natural ingredients which helps in getting skin fairer by natural ways. St Dalfour skin whitening Creams cause no side effects and are best in class. These Creams are for external use and these are also clinically tested for safety of human skin. These Creams can be used by both male and female.</p>
<p>In this competitive world, people get the first impression by skin color and body structure. Fair people get more attraction. Colour of skin also plays a major role in your confidence. We have seen many customers growing in their professional field after getting the confidence boost by using these Creams. </p>
<p>We get our inventory of St Dalfour skin whitening Creams from very reliable sources from many places in the world. For the maximum satisfaction of our customers, we have a very effective distribution channel so that we can supply our product to the customer in best possible time. By proper availability of stock helps us in serving our customer in a better manner. Besides this, we also gather proper knowledge about these Creams and provide the same updated knowledge to our customers on regular basis.</p>
<p>We have one more feature which is our 24*7 customer support on which customer can call for all sort of information as well as expert advice. We have a trained team at the backend to support our customer and help them in getting best out of us.</p>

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
       		
		</div>
</div>
</div>

</div>
</div>
</asp:Content>

