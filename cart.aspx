<%@ Page Title="Your Cart | Checkout Skin products & health management products" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="cart.aspx.cs" Inherits="cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <meta name="description" content="Your HealthcareBeauty cart: Review your Glutathione whitening and health management picks. Ready to buy? Checkout now or call to complete your order securely." />
    <meta name="keywords" content="cart checkout, glutathione injection cart, skin whitening order, HealthcareBeauty cart, shop now, buy injections" />
    <style>
        .btn-quantity.style-1 .input-group-btn-vertical button:first-child {
            top: 0px;
        }

        .btn-quantity.style-1 .input-group-btn-vertical button:last-child {
            top: 0px;
        }

        .btn-quantity.style-1 input {
            width: 100%
        }

        .btn-quantity.style-1 {
            width: 110px;
        }

        ul.nav.nav-tabs li a {
            height: 49px;
        }

        .input-group-btn-vertical {
            position: relative;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="section-full content-inner" style="background: #f5f5f5">
        <!-- Product -->
        <div class="container">
            <div class="row cartBody">
                <div class="col-md-12">
                    <h3>Cart Items</h3>
                </div>
                <div class="col-lg-9 m-b30">
                    <div class="">
                        <table class="table check-tbl table-responsive cartTable">
                            <thead class="checkout-heading text-left">
                                <tr>
                                    <th class="tb1">Product</th>
                                    <th class="tb2">Product name</th>
                                    <th class="tb3">Unit Price</th>
                                    <th class="tb4">Quantity</th>
                                    <th class="tb5">Total</th>
                                    <th class="tb6">Delete</th>
                                </tr>
                            </thead>
                            <tbody class="cart-heading cartRow">
                            </tbody>
                        </table>
                    </div>
                    <%--<div><a href="Default.aspx" class='site-button'>Continue Shopping</a></div>--%>
                </div>
                <div class="col-lg-3 col-md-6">
                    <h5 style="font-size: 18px;">Cart Subtotal</h5>
                    <table class="table-bordered check-tbl">
                        <tbody>
                            <tr>
                                <td>Order Subtotal</td>
                                <td>Rs.
                                    <span class="subTotal">0</span></td>
                            </tr>
                            <tr>
                                <td>Shipping</td>
                                <td>Rs.
                                    <span class="shipping">0</span></td>
                            </tr>

                            <tr>
                                <td>Grand Total</td>
                                <td>Rs.
                                    <span class="finalTotal">0</span></td>
                            </tr>
                        </tbody>
                    </table>
                    <div class="form-group">
                        <a class="site-button" href="checkout.aspx">Proceed to Checkout</a>
                        <div class="ship">
                            <p>Home Delivery Is Available All Over India</p>
                        </div>
                    </div>
                </div>
            </div>


        </div>
        <!-- Product END -->
    </div>
    <%--<script>
        gtag("event", "view_cart", {
            currency: "INR",
            value: 7.77,
            items: [
                {
                    item_id: "SKU_12345",
                    item_name: "Stan and Friends Tee",
                    affiliation: "Google Merchandise Store",
                    coupon: "SUMMER_FUN",
                    discount: 2.22,
                    index: 0,
                    item_brand: "Google",
                    item_category: "Apparel",
                    item_category2: "Adult",
                    item_category3: "Shirts",
                    item_category4: "Crew",
                    item_category5: "Short sleeve",
                    item_list_id: "related_products",
                    item_list_name: "Related Products",
                    item_variant: "green",
                    location_id: "ChIJIQBpAG2ahYAR_6128GcTUEo",
                    price: 9.99,
                    quantity: 1
                }
            ]
        });
    </script>--%>

    <script>
        $(document).ready(function () {
            GetCart();
        });
    </script>

</asp:Content>

