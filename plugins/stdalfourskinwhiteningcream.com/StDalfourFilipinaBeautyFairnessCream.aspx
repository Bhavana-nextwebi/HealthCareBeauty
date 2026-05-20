<%@ Page Title="St Dalfour Filipina Beauty Fairness Cream - Dubai and UAE" Language="C#" MasterPageFile="./main.master" AutoEventWireup="true" CodeFile="StDalfourFilipinaBeautyFairnessCream.aspx.cs" Inherits="StDalfourFilipinaBeautyFairnessCream" %>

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
<meta name="description" content="Original St Dalfour Filipina Beauty Fairness Cream, Now available in Dubai and UAE. 100% authentic and safe. To Order Call Us +971 558604002">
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
              <h1>St Dalfour Filipina Beauty Fairness Cream - Dubai and UAE</h1>
              <div class="row">
              <div class="col-md-12">
                  <center>
              <img src="images/banners/banner3.png" class="img-responsive" />
                      </center>
                 <br />
              </div>
              <div class="col-md-12">
              <p>St Dalfour Filipina Beauty Fairness Cream is the all round solution for multiple of skin problems that common people all over the face frequently. Human skin could be damaged due to multiple of reasons, like :</p>
              <ul>
              <li>Due to side effects of certain medicines and illness.</li>
              <li>Due to life style and over indulgence on fast food.</li>
              <li>Due to working environment when people need to work outdoor for long hours.</li>
              <li>Due to any accident.</li>
              </ul>
              </div>
              </div>
              <h3>Advantages of St Dalfour Filipina Beauty Fairness Cream </h3>
              <p>Whatever may be the reasons, everybody has right to get back his or her old skin type. St Dalfour Filipina Beauty Fairness Cream is that magical cream which can be applied on the skin for all these reasons. The utility of St Dalfour Filipina Beauty Fairness Cream doesn’t end here.</p>
              <p>The product has innumerable other utilities like as follows :</p>
              <ul>
              <li>It can give the user a fair complexion that he or she has always dreamt of. </li>
              <li>It can remove dark circles from the eyes and dark patches from different parts of the body. </li>
              <li>Anyone who is getting wrinkles and fine lines on the face and other parts of the body can also use the cream to erase out these aging symptoms.</li>
              <li>Pimples, acnes and any other types of rashes are removed quickly and blemishes on the face can be cleared with the help of St Dalfour Filipina Beauty Fairness Cream.</li>


              </ul>
              <h3>Process of using the cream</h3>
              <p>To get the best result, user needs to adhere to the process as described by the expert or as directed by the manufacturer of this wonderful cream.</p>
              <p>The skin is to be washed with a good soap, preferably with glycerin soap. It is to be dried with a clean and soft towel. The cream is to be dotted on all parts of the face, neck and hand. Each dot of the cream is to be messaged on that part in circular movements as long as it is not mixing up with the skin. </p>
              <p>The product needs to be used twice a day initially. Later, after 2-3 months, the application of the cream can be reduced to once a day. Millions of people all over the world use the cream even after achieving the desired result to maintain his or her current skin complexion. </p>
              <p>The product is made from all natural ingredients; hence, it has no side effect or any damaging effect on the skin. </p>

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

