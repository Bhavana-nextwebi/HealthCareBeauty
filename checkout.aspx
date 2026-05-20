<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="checkout.aspx.cs" Inherits="checkout_new" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--<script src="js/jquery-1.10.2.min.js"></script>--%>
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style>
        /*.page-wraper {
            background: #d4e8e3 !important;
        }*/

        section.newsletter {
            background: #f2f2f2 !important;
        }

        .payment td {
            padding: 0 !important;
        }

        .nav-tabs .nav-item.show .nav-link, .nav-tabs .nav-link.active {
            border: 0px;
            border-left: 3px solid #2196f3;
            background-color: #2196f324;
            border-color: #2196f3;
        }

        .cerror {
            color: red;
        }

        .ferror {
            color: red;
        }

        .resultdata {
            color: deepskyblue;
        }

        .price-lists del {
            font-size: 10px;
            margin-left: 5px;
        }

        .addcart1 {
            width: 38px;
        }

        .addcart {
            width: 24px;
            height: 24px;
        }

        .apply_remove {
            cursor: pointer;
        }
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>

    <!------- new-checkout-layout starts here ------>
    <section class="new-checkout">
        <div class="container">
            <div class="row">
                <div class="col-lg-8">

                    <div class="left-form-sec">
                        <div class="row" id="alreadyLogin" runat="server">
                            <div class="col-lg-12 mb-4">
                                <p>Aready have an account ? &nbsp;&nbsp;&nbsp;<a href="/login.aspx?c=checkout" class="login-btn-1">Login</a></p>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="lblStatus" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <h3>Delivery Address</h3>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>Name<sup>*</sup></label>
                                    <asp:TextBox runat="server" ID="txtNameC" EnableViewState="true" MaxLength="50" CssClass="form-control alphaonly" placeholder="Name *" />
                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" ControlToValidate="txtNameC" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>Email</label>
                                    <asp:TextBox runat="server" ID="txtEmailC" MaxLength="100" class="form-control" placeholder="Email Id " />
<%--                                    <asp:RegularExpressionValidator runat="server" ValidationGroup="Checkout" ControlToValidate="txtEmailC" Display="Dynamic" ForeColor="Red" ErrorMessage="Invalid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>--%>
<%--                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator7" ControlToValidate="txtEmailC" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>--%>
                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>Mobile Number<sup>*</sup></label>
                                    <asp:TextBox runat="server" ID="txtCnoC" MaxLength="10" class="form-control" placeholder="Mobile number *" />
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Custom" TargetControlID="txtCnoC" FilterMode="ValidChars" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator8" ControlToValidate="txtCnoC" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"  ControlToValidate="txtCnoC" ForeColor="Red" ErrorMessage="Enter 10 digit Mobile No"  ValidationExpression="[0-9]{10}" ValidationGroup="Checkout"></asp:RegularExpressionValidator> 
                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>Alternate Contact No.</label>
                                    <asp:TextBox runat="server" ID="txtAlt" MaxLength="10" class="form-control" placeholder="" />
<%--                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Custom" TargetControlID="txtAlt" FilterMode="ValidChars" ValidChars="0123456789"></asp:FilteredTextBoxExtender>--%>
<%--                                                                   <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ControlToValidate="txtCnoC" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>--%>

                                    </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>Address (House No, Building, Street, Area)<sup>*</sup> </label>
                                    <asp:TextBox runat="server" ID="txtFlat" class="form-control" placeholder="" />
                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator9" ControlToValidate="txtFlat" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>Address (Colony / Street / Locality)<sup>*</sup></label>
                                    <asp:TextBox runat="server" ID="txtLocality" class="form-control" placeholder="Colony / Street / Locality *" />

                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator10" ControlToValidate="txtLocality" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>PIN Code<sup>*</sup></label>
                                    <asp:TextBox runat="server" ID="txtPin" MaxLength="7" class="form-control" placeholder="Pincode *" />
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Custom" TargetControlID="txtPin" FilterMode="ValidChars" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator13" ControlToValidate="txtPin" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>City<sup>*</sup></label>
                                    <asp:TextBox runat="server" ID="txtCity" placeholder="City *" class="form-control" />
                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator11" ControlToValidate="txtCity" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>State<sup>*</sup></label>
                                    <asp:TextBox runat="server" ID="txtState" class="form-control" placeholder="State *" />
                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator12" ControlToValidate="txtState" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>Country<sup>*</sup></label>
                                    <asp:TextBox runat="server" ID="txtCountry" class="form-control" placeholder="Country *" />
                                    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator14" ControlToValidate="txtCountry" Display="Dynamic" ForeColor="Red" ErrorMessage="Field can't be empty!" ValidationGroup="Checkout"></asp:RequiredFieldValidator>


                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="form-group">
                                    <label>Landmark </label>
                                    <asp:TextBox runat="server" ID="txtLoc" class="form-control" placeholder="Landmark (optional)" />

                                </div>
                            </div>
                        </div>
                        <div class="row desk-view">
                            <div class="col-lg-12">
                                <div class="secure-sec text-center">
                                    <%-- <p class="text-green">
                                        <img src="images/secure.png" alt="Alternate Text" class="w-10" />&nbsp;100% Payment Protection, Easy Return Policy
                                    </p>--%>

                                    <div class="btm-sec">
                                        <h4>We accept</h4>
                                        <p>
                                            <img src="images/secure.png" class="sec-img">&nbsp;100% Secure payment by:
                                        </p>
                                        <img src="images/pay-methods-1.png" alt="Alternate Text" class="img-fluid">
                                    </div>
                                    <div class="m-b10">
                                        <p><a href="shipping-policy.aspx" target="_blank">Shipping Policy</a> for Domestic Delivery</p>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <%--<div class="pay-methods">
                        <h3>Choose payment method</h3>
                        <div class="row">
                            <div class="tabs tabs-vertical tabs-left">
                                <div class="col-md-4">
                                    <ul class="nav nav-tabs">
                                        <li class="nav-item">
                                            <a class="nav-link active" href="#upi" data-toggle="tab">UPI</a>
                                        </li>
                                        <li class="nav-item">
                                            <a class="nav-link" href="#creditdebitcard" data-toggle="tab">Credit/Debit card</a>
                                        </li>
                                        <li class="nav-item">
                                            <a class="nav-link" href="#netbanking" data-toggle="tab">Net Banking</a>
                                        </li>
                                        <li class="nav-item">
                                            <a class="nav-link" href="#wallets" data-toggle="tab">Wallets</a>
                                        </li>
                                        <li class="nav-item">
                                            <a class="nav-link" href="#cashondelivery" data-toggle="tab">Cash on delivery</a>
                                        </li>

                                    </ul>
                                </div>
                                <div class="col-lg-8">

                                    <div class="tab-content">

                                        <!--tab1-->
                                        <div id="upi" class="tab-pane active">
                                            <div class="pay-details">
                                                <div class="d-flex justify-content-between align-items-center mb-5">
                                                    <h4>Pay Using UPI ID</h4>

                                                    <div class="csec">
                                                        <span class="font-bold">Applied:</span>
                                                        <span>Extra 5% Off with Your Order</span>
                                                    </div>
                                                </div>
                                                <div class="form-sec">
                                                    <label>Enter UPI ID  (Google Pay, BHIM & more)</label>
                                                    <div class="form-group">
                                                        <input name="upiPayment" type="text" id="upiPayment" class="form-control" placeholder="Enter your UPI ID">
                                                    </div>
                                                    <input type="submit" name="Button1" value="Place Order" id="Button1" class="site-button w100">
                                                </div>
                                                <div class="secure-sec text-center">
                                                    <p class="text-green">
                                                        <img src="images/secure.png" alt="Alternate Text" class="w-10" />&nbsp;100% Payment Protection, Easy Return Policy
                                                    </p>
                                                </div>
                                                <div class="pay-sec">
                                                    <img src="images/pay-methods-1.png" alt="Alternate Text" class="img-fluid" />
                                                </div>
                                                <div class="lastsec">
                                                    <p>
                                                        <input type="checkbox" id="privacy" name="privacy" value="privacy" checked>
                                                        &nbsp;<label for="privacy">
                                                            By placing this order, you agree to Healthcare Beauty's <a href="/terms-and-conditions.aspx">Terms & conditions</a>  and <a href="/privacy-policy.aspx">privacy policy</a>.
                                                        </label>
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                        <div id="creditdebitcard" class="tab-pane">
                                            <div class="pay-details">
                                                <div class="d-flex justify-content-between align-items-center mb-5">
                                                    <h4>Pay Using Credit Or Debit Cards</h4>

                                                    <div class="csec">
                                                        <span class="font-bold">Applied:</span>
                                                        <span>Extra 5% Off with Your Order</span>
                                                    </div>
                                                </div>
                                                <div class="form-sec">
                                                    <div class="form-group">
                                                        <input name="cardnum" type="text" id="cardnum" class="form-control" placeholder="Card Number">
                                                    </div>
                                                    <div class="form-group row">
                                                        <div class="col-lg-6">
                                                            <input name="mmyy" type="text" id="mmyy" class="form-control" placeholder="MM/YY">
                                                        </div>
                                                        <div class="col-lg-6">
                                                            <input name="cvv" type="text" id="cvv" class="form-control" placeholder="CVV">
                                                        </div>
                                                    </div>
                                                    <div class="form-group">
                                                        <input name="cardname" type="text" id="cardname" class="form-control" placeholder="Name of the card">
                                                    </div>
                                                    <input type="submit" name="Button1" value="Place Order" class="site-button w100">
                                                </div>
                                                <div class="secure-sec text-center">
                                                    <p class="text-green">
                                                        <img src="images/secure.png" alt="Alternate Text" class="w-10" />&nbsp;100% Payment Protection, Easy Return Policy
                                                    </p>
                                                </div>
                                                <div class="pay-sec">
                                                    <img src="images/pay-methods-1.png" alt="Alternate Text" class="img-fluid" />
                                                </div>
                                                <div class="lastsec">
                                                    <p>
                                                        <input type="checkbox" id="privacy1" name="privacy" value="privacy" checked>
                                                        &nbsp;<label for="privacy">
                                                            By placing this order, you agree to Healthcare Beauty's <a href="/terms-and-conditions.aspx">Terms & conditions</a>  and <a href="/privacy-policy.aspx">privacy policy</a>.
                                                        </label>
                                                    </p>
                                                </div>
                                            </div>
                                        </div>
                                        <div id="netbanking" class="tab-pane">
                                            <div class="pay-details">
                                                <div class="pay-details">
                                                    <div class="d-flex justify-content-between align-items-center mb-5">
                                                        <h4>Net Banking</h4>

                                                        <div class="csec">
                                                            <span class="font-bold">Applied:</span>
                                                            <span>Extra 5% Off with Your Order</span>
                                                        </div>
                                                    </div>
                                                    
                                                    <div class="form-sec">
                                                        <div class="form-group">
                                                            <select name="bankname" class="form-control" required>
                                                                <option selected="selected" value="0">Select Bank</option>
                                                                <option value="1">ALLAHABAD BANK </option>
                                                                <option value="2">ANDHRA BANK</option>
                                                                <option value="3">AXIS BANK</option>
                                                                <option value="29">STATE BANK OF INDIA</option>
                                                                <option value="4">BANK OF BARODA</option>
                                                                <option value="29">UCO BANK</option>
                                                                <option value="29">UNION BANK OF INDIA</option>
                                                                <option value="5">BANK OF INDIA</option>
                                                                <option value="20">BANDHAN BANK LIMITED</option>
                                                                <option value="7">CANARA BANK</option>
                                                                <option value="32">GRAMIN VIKASH BANK</option>
                                                                <option value="8">CORPORATION BANK</option>
                                                                <option value="9">INDIAN BANK</option>
                                                                <option value="10">INDIAN OVERSEAS BANK</option>
                                                                <option value="11">ORIENTAL BANK OF COMMERCE</option>
                                                                <option value="12">PUNJAB AND SIND BANK</option>
                                                                <option value="13">PUNJAB NATIONAL BANK</option>
                                                                <option value="14">RESERVE BANK OF INDIA</option>
                                                                <option value="15">SOUTH INDIAN BANK</option>
                                                                <option value="16">UNITED BANK OF INDIA</option>
                                                                <option value="17">CENTRAL BANK OF INDIA</option>
                                                                <option value="18">VIJAYA BANK</option>
                                                                <option value="19">DENA BANK</option>
                                                                <option value="21">BHARATIYA MAHILA BANK LIMITED</option>
                                                                <option value="22">FEDERAL BANK LTD </option>
                                                                <option value="23">HDFC BANK LTD</option>
                                                                <option value="24">ICICI BANK LTD</option>
                                                                <option value="25">IDBI BANK LTD</option>
                                                                <option value="66">PAYTM BANK</option>
                                                                <option value="29">FINO PAYMENT BANK</option>
                                                                <option value="26">INDUSIND BANK LTD</option>
                                                                <option value="27">KARNATAKA BANK LTD</option>
                                                                <option value="28">KOTAK MAHINDRA BANK</option>
                                                                <option value="30">YES BANK LTD</option>
                                                                <option value="31">SYNDICATE BANK</option>
                                                                <option value="5">BANK OF INDIA</option>
                                                                <option value="6">BANK OF MAHARASHTRA</option>
                                                            </select>
                                                        </div>

                                                        <input type="submit" name="Button1" value="Place Order" class="site-button w100">
                                                    </div>
                                                    <div class="secure-sec text-center">
                                                        <p class="text-green">
                                                            <img src="images/secure.png" alt="Alternate Text" class="w-10" />&nbsp;100% Payment Protection, Easy Return Policy
                                                        </p>
                                                    </div>
                                                    <div class="pay-sec">
                                                        <img src="images/pay-methods-1.png" alt="Alternate Text" class="img-fluid" />
                                                    </div>
                                                    <div class="lastsec">
                                                        <p>
                                                            <input type="checkbox" id="privacy1" name="privacy" value="privacy" checked>
                                                            &nbsp;<label for="privacy">
                                                                By placing this order, you agree to Healthcare Beauty's <a href="/terms-and-conditions.aspx">Terms & conditions</a>  and <a href="/privacy-policy.aspx">privacy policy</a>.
                                                            </label>
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div id="wallets" class="tab-pane">
                                            <div class="pay-details">
                                                <div class="pay-details">
                                                    <div class="d-flex justify-content-between align-items-center mb-5">
                                                        <h4>Net Banking</h4>

                                                        <div class="csec">
                                                            <span class="font-bold">Applied:</span>
                                                            <span>Extra 5% Off with Your Order</span>
                                                        </div>
                                                    </div>
                                                    <div class="banklogos-sec">
                                                        <div class="row">
                                                            <div class="col-lg-3">
                                                                <div class="bank-logo">
                                                                    <div class="form-group">
                                                                        <input type="checkbox" id="html">

                                                                        <img src="images/pay/hdfc.jpg" alt="Alternate Text" />
                                                                        <p>HDFC</p>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="col-lg-3">
                                                                <div class="bank-logo">
                                                                    <img src="images/pay/sbi.jpg" alt="Alternate Text" />
                                                                    <p>SBI</p>
                                                                </div>
                                                            </div>
                                                            <div class="col-lg-3">
                                                                <div class="bank-logo">
                                                                    <img src="images/pay/icici.jpg" alt="Alternate Text" />
                                                                    <p>ICICI</p>
                                                                </div>
                                                            </div>
                                                            <div class="col-lg-3">
                                                                <div class="bank-logo">
                                                                    <img src="images/pay/icici.jpg" alt="Alternate Text" />
                                                                    <p>AXIS</p>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="secure-sec text-center">
                                                        <p class="text-green">
                                                            <img src="images/secure.png" alt="Alternate Text" class="w-10" />&nbsp;100% Payment Protection, Easy Return Policy
                                                        </p>
                                                    </div>
                                                    <div class="pay-sec">
                                                        <img src="images/pay-methods-1.png" alt="Alternate Text" class="img-fluid" />
                                                    </div>
                                                    <div class="lastsec">
                                                        <p>
                                                            <input type="checkbox" id="privacy1" name="privacy" value="privacy" checked>
                                                            &nbsp;<label for="privacy">
                                                                By placing this order, you agree to Healthcare Beauty's <a href="/terms-and-conditions.aspx">Terms & conditions</a>  and <a href="/privacy-policy.aspx">privacy policy</a>.
                                                            </label>
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div id="cashondelivery" class="tab-pane">
                                            <div class="pay-details">
                                                <h4>nnn mmsklslkasjakdj</h4>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>--%>
                </div>

                <div class="col-lg-4">
                    <div class="right-sec">
                        <div class="pro-lists">
                            <div class="pro-head">
                                <h3>Order Summary  </h3>
                                <h5><a href="/cart.aspx"><i class="fa fa-edit"></i></a></h5>
                            </div>
                            <div class="all-items checkitemproductlst-">

                                <%=strCarts %>

                                <%-- <div class='item-lits'>
                                    <div class='item-sec'>
                                        <div class='img-sec'>
                                            <img src='https://www.healthcarebeauty.in/Img_Upload/dc7e397b-584d-49d4-83ce-998bff827ef0_sm.jpg' alt='Alternate Text' />
                                        </div>
                                        <div class='text-sec'>
                                            <h4><a href='https://www.healthcarebeauty.in/shop/Tatio-Active-Dx-12g-Glutathione-Injection'>Tatio Active Dx 12g Glutathione Injection </a></h4>
                                            <div class='price-lists'>
                                                <h5>₹12998</h5>
                                                <div class='product-item-quantity'>
                                                    <span>
                                                        <button id='m_6952' class='addcart cminus'>- </button>
                                                    </span><span class='addcart1'>
                                                        <input type='text' class='addcart2' id='qty_6952' value='2'></span><span>
                                                            <button id='p_6952' class='addcart cplus'>+ </button>
                                                        </span>
                                                </div>
                                                <h6><a href='#'><i class='fa fa-trash' aria-hidden='true'></i>
                                                </a></h6>
                                            </div>
                                        </div>
                                    </div>

                                </div>
                                <div class="item-lits">
                                    <div class="item-sec">
                                        <div class="img-sec">
                                            <a href="https://www.healthcarebeauty.in/shop/Tatio-Active-Dx-12g-Glutathione-Injection">
                                                <img src="https://www.healthcarebeauty.in/Img_Upload/2038ecfa-6fc7-4395-bf32-604f814d35a3_sm.png" alt="Alternate Text" />
                                            </a>
                                        </div>
                                        <div class="text-sec">
                                            <h4><a href="https://www.healthcarebeauty.in/shop/Tatio-Active-Dx-12g-Glutathione-Injection">Dr James Glutathione Capsules for Skin Whitening</a></h4>
                                            <div class="price-lists">
                                                <h5>₹1999</h5>
                                                <div class="product-item-quantity">
                                                    <span>
                                                        <button id="m_6952" class="addcart cminus">- </button>
                                                    </span><span class="addcart1">
                                                        <input type="text" class="addcart2" id="qty_6952" value="2"></span><span>
                                                            <button id="p_6952" class="addcart cplus">+ </button>
                                                        </span>
                                                </div>
                                                <h6><a href="#"><i class="fa fa-trash" aria-hidden="true"></i>
                                                </a></h6>
                                            </div>
                                        </div>
                                    </div>

                                </div>
                                <div class="item-lits">

                                    <div class="item-sec">
                                        <div class="img-sec">
                                            <a href="https://www.healthcarebeauty.in/shop/Neutro-Skin-Lemon-and-Glutathione-Injection-for-Skin-Whitening">
                                                <img src="https://www.healthcarebeauty.in/UploadImages/Neutro%20Skin%20Lemon%20and%20Glutathione%20Injection%20for%20Skin%20Whitening-BrandImg.png" alt="Alternate Text" /></a>
                                        </div>
                                        <div class="text-sec">
                                            <h4><a href="https://www.healthcarebeauty.in/shop/Neutro-Skin-Lemon-and-Glutathione-Injection-for-Skin-Whitening">Neutro Skin Lemon and Glutathione Injection for Skin Whitening</a></h4>
                                            <div class="price-lists">
                                                <h5>₹8999</h5>
                                                <div class="product-item-quantity">
                                                    <span>
                                                        <button id="m_6952" class="addcart cminus">- </button>
                                                    </span><span class="addcart1">
                                                        <input type="text" class="addcart2" id="qty_6952" value="2"></span><span>
                                                            <button id="p_6952" class="addcart cplus">+ </button>
                                                        </span>
                                                </div>
                                                <h6><a href="#"><i class="fa fa-trash" aria-hidden="true"></i>
                                                </a></h6>
                                            </div>
                                        </div>
                                    </div>

                                </div>--%>
                            </div>
                            <div class="line-separtor"></div>
                            <div class="coupons-sec">
                                <div class="coupon-list noCoupon <%=(strNoCoupon == "Yes" ? "":"d-none") %>">
                                    <div class="coupon-left">
                                        <h4><i class="fa fa-tag" aria-hidden="true"></i>&nbsp;Use Coupons</h4>
                                    </div>
                                    <div class="coupon-right">
                                        <a href="javascript:void(0)" data-target="#myModalcoupon" role="button" data-toggle="modal"><i class="fa fa-angle-right" style="font-size:25px;" aria-hidden="true"></i></a>
                                    </div>
                                </div>
                                <div class="coupon-list appliedCoupon <%=(strAppliedCoupon == "Yes" ? "":"d-none") %>">
                                    <div class="coupon-left">
                                        <p class="coupon-text">
                                            <img src="images/success.png" alt="Alternate Text" /><span class="Appliedcpndata"><%=strAppliedCouponText %></span>
                                        </p>
                                    </div>
                                    <div class="coupon-right">
                                        <a href="javascript:void(0)" data-target="#myModalcoupon" role="button" data-toggle="modal" class="coupon-change">Change Coupon</a>
                                    </div>
                                </div>

                            </div>
                            <div class="line-separtor"></div>
                            <div class="amnt-sec">
                                <div class="saving-sec totalamountsave">
                                    <p><%=strTotalSaving %></p>
                                </div>
                                <div class="total-amtsec">
                                    <div class="price-head">
                                        <h4>Price Summary  </h4>
                                    </div>
                                    <div class="price-list">
                                        <h5 class="headsec">Order Total</h5>
                                        <h5 class="detailsec Ordertotaldata"><del>₹<%=strActualSubTotal %></del> <span>₹<%=strSubtotal %></span></h5>

                                    </div>
                                    <div class="price-list">
                                        <h5 class="headsec">Shipping <span class="tooltip"><i class="fa fa-info-circle" aria-hidden="true"></i>
                                            <span class="tooltiptext">Shipping charges of Rs.100 will apply on order below Rs.999</span>
                                        </span></h5>
                                        <h5 class="detailsec shippingTotal"><%=strShipping %></h5>
                                    </div>
                                    <div class="price-list discountcpn">
                                        <%=strDiscount %>
                                        <%--<h5 class='headsec'>Coupon Discount</h5>
                                        <h5 class='detailsec'><span class='text-green '>-100</span></h5>--%>
                                    </div>
                                    <div class="price-list grand-total">
                                        <h5 class="headsec">Grand Total</h5>
                                        <h5 class="detailsec"><span class="total gtotal">₹<%=strFinalPrice %></span></h5>
                                    </div>
                                    <div class="radio-sec">
                                        <asp:RadioButtonList ID="rblPayment" CssClass="payment" RepeatDirection="Vertical" runat="server">
                                            <asp:ListItem Selected="True" Value="PAY">&nbsp;Proceed to Pay Prepaid Order</asp:ListItem>
                                            <asp:ListItem Value="COD20"> &nbsp;Pay 20% Now and Rest COD</asp:ListItem>
                                        </asp:RadioButtonList>
                                        <%--  <input id="btnPayNow" type="radio" runat="server" value="Pay" />Proceed to Pay
                                    <input id="btnCOD" type="radio" runat="server" value="cod20" />Pay 20% Now and Rest COD--%>
                                    </div>


                                </div>
                                <div class="order-sec">
                                    <asp:Button runat="server" Text="Place Order" ID="btnPlaceOrder" ValidationGroup="Checkout" OnClick="btnPlaceOrder_Click" class="site-button w100" />
                                </div>
                                <div class="coupon-strip">
                                    <p>Free Shipping on all orders of Rs.999 & above</p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row mob-view mt-3">
                <div class="col-lg-12">
                    <div class="secure-sec text-center">
                        <div class="btm-sec">
                            <h4>We accept</h4>
                            <img src="images/pay-methods-1.png" alt="Alternate Text" class="img-fluid">
                        </div>
                        <div class="m-b10">
                            <p><a href="shipping-policy.aspx" target="_blank">Shipping Policy</a> for Domestic Delivery</p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!-------  new-checkout-layout ends here ------->

    <%--<div class="modal modal-new checkout-popup fade" id="myModal-22" role="dialog">
        <div class="modal-dialog">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close locclose" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title">Login</h4>
                </div>
                <div class="modal-body">
                    <div class="login-popup">
                        <div class="">
                            <div class="row">
                                <div class="col-lg-12">
                                    <div class="form-group">
                                        <label>Email Id *</label>
                                        <input name="emailId" type="email" id="emailId" class="form-control">
                                    </div>
                                    <div class="form-group">
                                        <label>Password *</label>
                                        <input name="PwdL" type="password" id="PwdL" class="form-control">
                                    </div>
                                    <div class="form-group ">

                                        <p class="lost_password">
                                            <a href="/reset-password.aspx" class="hyperlink">Forgot password?</a>
                                        </p>

                                    </div>

                                    <div class="form-group">
                                        <a href="#" class="site-button">Login</a>
                                    </div>
                                    <div>
                                        <span class="OrDivider">OR</span>
                                    </div>
                                    <div class="form-group">
                                        <a data-toggle="modal" data-target="#exampleModal-1"class="site-button loc-close">Create an account</a>
                                    </div>
                                </div>
                            </div>


                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>


    <div class="modal modal-new checkout-popup fade" id="exampleModal-1" role="dialog">
        <div class="modal-dialog">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close locclose" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title">Create an account</h4>
                </div>
                <div class="modal-body">
                    <div class="login-popup">
                        <div class="">
                            <div class="row">
                                <div class="col-lg-12">
                                    <div class="form-group">
                                        <label>Email Id *</label>
                                        <input name="emailId" type="email" id="emailId" class="form-control">
                                    </div>
                                    <div class="form-group">
                                        <label>Password *</label>
                                        <input name="PwdL" type="password" id="PwdL" class="form-control">
                                    </div>
                                    <div class="form-group ">

                                        <p class="lost_password">
                                            <a href="/reset-password.aspx" class="hyperlink">Forgot password?</a>
                                        </p>

                                    </div>

                                    <div class="form-group">
                                        <a href="#" class="site-button">Login</a>
                                    </div>
                                    <div>
                                        <span class="OrDivider">OR</span>
                                    </div>
                                    <div class="form-group">
                                        <a data-toggle="modal" data-target="#exampleModal-1"class="site-button loc-close">Create an account</a>
                                    </div>
                                </div>
                            </div>


                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>--%>
    <div class="modal modal-new checkout-popup coupon-popup fade" id="myModalcoupon" role="dialog">
        <div class="modal-dialog">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title">Coupons & Offers</h4>
                </div>
                <div class="modal-body">
                    <div class="login-popup">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="form-group">
                                    <asp:TextBox ID="txtCoupon" runat="server" class="form-control txtCoupon" placeholder="Offer %" />
                                    <a href="javascript:void(0);" id="removeOption">X</a>
                                    <span class="cerror"><%=strCError %></span><span class="resultdata"><%=strCSuccess %></span>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="all-coupon-lists">
                                    <%=strCouponCodes %>

                                    <%--  <div class='coupons-box'>
                                        <h4>Get Flat Rs. 600 Cashback</h4>
                                        <p>Shop for Rs. 999 and Get Flat Rs. 600 Cashback Today. Not Applicable on Kits &amp; Diapers</p>
                                        <div class='coupon-ftr'>
                                            <div class='coupons'>FLAT600</div>
                                            <div class='apply_remove'>Apply</div>
                                        </div>
                                    </div>
                                    <div class="coupons-box">
                                        <h4>Free Skin Illuminate Face Cream</h4>
                                        <p>Shop for 499 & Get a Free Skin Illuminate Face Cream 20ml, Not Applicable on Kits and Diapers</p>
                                        <div class="coupon-ftr">
                                            <div class="coupons">ORDER499</div>
                                            <div class="apply_remove">Apply</div>
                                        </div>
                                    </div>
                                    <div class="coupons-box">
                                        <h4>Flat 20% Off + 5% Prepaid Off</h4>
                                        <p>Shop for 499 & Get Flat 20% Off + 5% Prepaid Off. Not applicable on Kits & Diapers</p>
                                        <div class="coupon-ftr">
                                            <div class="coupons">SAVE25</div>
                                            <div class="apply_remove">Apply</div>
                                        </div>
                                    </div>--%>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="/Admin/js/jquery-3.3.1.min.js"></script>
    <script>
        gtag("event", "begin_checkout", {
            currency: "INR",
            value: <%=strFinalPrice %>,
            items:[<%=stritemList%>]
                
            
        });



    </script>

</asp:Content>

