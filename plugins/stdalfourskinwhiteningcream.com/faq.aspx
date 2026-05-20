<%@ Page Title="St Dalfour Skin Whitening Cream -Top 10 Question and Answer" Language="C#" MasterPageFile="./main.master" AutoEventWireup="true" CodeFile="faq.aspx.cs" Inherits="faq" %>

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
   
    .grids p{
        margin-bottom:25px;
        padding:3px;
        margin-left:20px;
    }
    .grids hr{
        border-bottom:solid;
       color:#f1f1f1;
    }
</style>
<meta name="description" content="Original St Dalfour Skin Whitening products FAQ, 100% authentic and safe. To Order Call Us +971 558604002.">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="container">
<div class="main">
<div class="content">
<div class="row grids">

<div class="col-md-8 content_left">
<h1 class="text-left" style="margin-bottom:20px;border-bottom:2px solid #81AD10;">St Dalfour Skin Whitening Cream -Top 10 Question and Answer</h1>
<div style="background:#fff;padding:20px;   box-shadow:0 2px 4px 0 hsla(0, 0%, 0%, 0.08);">
			  
              <h3>1. What is the purpose of St Dalfour Skin Whitening Cream Normal?</h3>
              <p>This is an ultimate skin whitening solution that also possesses numerous other damage control properties like freeing the skin from aging symptoms and removing blemishes from the skin.</p>
    <hr />          
    <h3>2. What is the purpose of St Dalfour Filipina Beauty Fairness Cream?</h3>
              <p>This is the most effective skin whitening skin with numerous other solutions like removing wrinkles, pimples and providing the skin with required moisturizer.</p>
    <hr />      
        <h3>3. Which of the above two creams are better?</h3>
              <p>Both the creams, i.e. St Dalfour Skin Whitening and Filipina Beauty Fairness Creams are good for all types of skins. But, Filipina Beauty Fairness cream works almost three times faster than the normal one. </p>
    <hr />
              <h3>4. Are there any side effects of the creams?</h3>
              <p>No, the creams are manufactured with all natural ingredients. Hence, they are completely safe to use.</p>
    <hr />      
        <h3>5. Does St Dalfour Skin Whitening Cream protect of UV rays?</h3>
              <p>Yes, The cream protects the skin from all harmful effects of UV rays.</p>
    <hr />      
        <h3>6. How many times a day St Dalfour Skin Whitening Cream is to be applied?</h3>
              <p>The skin is to be applied at least twice a day to get desired result.</p>
    <hr />      
        <h3>7. Does the Filipina Beauty Fairness Cream helps to remove pimples?</h3>
              <p>Yes, This fairness cream is very effective in pimples and also in similar types of skin problems.</p>
    <hr />      
        <h3>8. Will we get proper advice in case we need to know more about the creams?</h3>
              <p>Yes. You will get all relevant advice that you need to know about the creams and their utilities. </p>
    <hr />      
        <h3>9. How to contact for purchasing the creams?</h3>
              <p>It's very simple. You just need to contact through the telephone numbers given in the website. You can also fill up the “contact us” form or send us an email. </p>
    <hr />
              <h3>10. Who can use the creams?</h3>
              <p>Anybody above the age of 18 can use the creams as per directions given by the dermatologists or as advised by the customer care experts. </p>
    <hr />      
       <h3 class="mt30">Contact now</h3>
             <a href="tel:+97 1558604002"><img src="images/contact2.jpg" /></a>
             <h3 style=" color:red;">For Dubai & UAE Customers  </h3>
             <p > Razzan : <a href="tel:+97 1558604002">+971558604002</a></p>
             <h3  style=" color:orange;" >For International Customers</h3>
              <p>Kabeer : <a href="tel:+971523245566">+971523245566</a></p>
              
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
</asp:Content>

