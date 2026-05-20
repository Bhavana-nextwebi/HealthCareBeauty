$(document).ready(function () {
    BindProducts();
    GetUserCart();
    $(document.body).on("click", ".qPlus", function () {
        var val = $("#product_quantity").val();
        if (!isNaN(val)) {
            $("#product_quantity").val(parseInt(val) + 1);
        }
    });

    $(document.body).on("click", ".qMinus", function () {
        var val = $("#product_quantity").val();
        if (!isNaN(val)) {
            if (parseInt(val) > 1) {
                $("#product_quantity").val(parseInt(val) - 1);
            }
        }
    });

    $(document.body).on("click", ".cPlus", function (e) {
        e.preventDefault();
        var id = $(this).attr('id').split('_')[1];
        var val = $("#cQty_" + id).val();
        if (!isNaN(val)) {
            $("#cQty_" + id).val(parseInt(val) + 1);
            UpdateCart(id, $("#cQty_" + id).val());
        }
    });

    $(document.body).on("click", ".cMinus", function (e) {
        e.preventDefault();
        var id = $(this).attr('id').split('_')[1];
        var val = $("#cQty_" + id).val();
        if (!isNaN(val)) {
            $("#cQty_" + id).val(parseInt(val) - 1);
            if ((parseInt(val) - 1) < 1) {
                RemoveCart(id);
            }
            else {
                UpdateCart(id, $("#cQty_" + id).val());
            }
        }
    });

    $(document.body).on("change", ".changePrice", function () {
        var elem = $(this);
        var actPrice = $('option:selected', this).attr('act-price');
        var disPrice = $('option:selected', this).attr('dis-price');
        $("#prcActual").empty();
        if (actPrice !== "0.00")
            $("#prcActual").append("₹" + actPrice);
        $("#prcDiscount").empty();
        $("#prcDiscount").append("₹" + disPrice);


        //var per = Math.round(parseFloat(100) - (parseFloat(disPrice) / (parseFloat(actPrice) / parseFloat(100))));
        //$("#disPercent").empty();
        //$("#disPercent").append("" + per + "%");
    });

    $(document.body).on("click", ".btnToCart", function (e) {
        e.preventDefault();
        var id = $(this).attr('data-id');
        var pid = $(this).attr('data-pid');

        $.ajax({
            type: "POST",
            url: "/WebServiceAPI.asmx/AddToCart",
            async: false,
            data: "{id:'" + id + "', p_id :'" + pid + "', qty:'1'}",
            contentType: 'application/json; charset=utf-8',
            success: function (res) {
                if (res.d.length > 0) {
                    CartDetailBindMini(res.d);
                    CartDetailBind(res.d);
                    $("#success-alert").css("display", "block");
                    $("#Successmessage").empty();
                    $("#Successmessage").append("<strong>Success! </strong>Product added to cart successfully.");
                    $("#success-alert").fadeTo(2000, 500).slideUp(500, function () {
                        $("#success-alert").slideUp(500);
                    });
                }
            }
        });
    });
     
    $(document.body).on("click", ".btnCoupon", function (e) {
        e.preventDefault();

        if ($(".txtDate").val() !== "") {
            var cCode = $(".txtCoupon").val();

            var cDate = $(".txtDate").val();
            $.ajax({
                type: "POST",
                url: "/WebServiceAPI.asmx/AddCoupon",
                async: false,
                data: "{cCode:'" + cCode + "',cDate:'" + cDate + "'}",
                contentType: 'application/json; charset=utf-8',
                success: function (res) {
                    if (res.d.toString() !== "") {
                        if (res.d.toString().split('|')[0] === "Success") {
                            $("#disStatus").empty();
                            $("#disStatus").css("color", "green");
                            $("#disStatus").append("Coupon Applied successfully");
                            $(".cFTotal").empty();
                            $(".cDiscount").empty();
                            $(".cFTotal").append("" + res.d.toString().split('|')[1]);
                            $(".cDiscount").append("- " + res.d.toString().split('|')[2]);
                        }
                        else if (res.d.toString().split('|')[0] === "Invalid") {
                            $("#disStatus").empty();
                            $("#disStatus").css("color", "red");
                            $("#disStatus").append("Invalid  Coupon code");
                            $(".cFTotal").empty();
                            $(".cDiscount").empty();
                            $(".cFTotal").append("" + res.d.toString().split('|')[1]);
                            $(".cDiscount").append("-" + res.d.toString().split('|')[2]);
                        }
                        else {
                            $("#disStatus").empty();
                            $("#disStatus").append("There is some problem now. Please try after some time.");
                        }
                    }

                }

            });
        }
        else {
            alert("Please select a checkout date");
        }

    });
 
    $(document.body).one("click", ".btnAddToCartP", function (e) {
        e.preventDefault();
        $(".btnAddToCartP").empty();
        $(".btnAddToCartP").append("Please wait...");
        var id = $(this).attr('data-id');
        var pid = $("#ddlPriceSize").val();
        var qty = $("#product_quantity").val();

        $.ajax({
            type: "POST",
            url: "/WebServiceAPI.asmx/AddToCart",
            async: false,
            data: "{id:'" + id + "', p_id :'" + pid + "', qty:'" + qty + "'}",
            contentType: 'application/json; charset=utf-8',
            success: function (res) {
                if (res.d.length > 0)
                    window.location.href = "/shopping-cart.aspx";
            }
        });

        $(".btnAddToCartP").empty();
        $(".btnAddToCartP").append("<i class='zmdi zmdi-shopping-cart'></i>Add to cart");
    });

    $(document.body).on("click", ".removeCart", function () {
        var id = $(this).attr('data-id');
        $.ajax({
            type: "POST",
            url: "/WebServiceAPI.asmx/RemoveCart",
            data: "{id:'" + id + "' }",
            contentType: 'application/json; charset=utf-8',
            success: function (res) {
                CartDetailBind(res.d);
                CartDetailBindMini(res.d);
                CartDetailBindPopup(res.d);
            }
        });

    });

    $(document.body).on("change", "#min_price", function () {
        BindProducts();
    });

    $("[id*=chkColor]").change(function () {
        BindProducts();
    });

    $("#selectProductSort").change(function () {
        BindProducts();
    });

    $(document.body).on("click", "#max_price", function () {
        BindProducts();
    });

    var products = function (request, response) {
        var url = '/WebServiceAPI.asmx/AutoComplete';
        var products = [];
        $.ajax({
            type: 'POST',
            url: url,
            data: "{type:'Tl', para:'" + $("#product").val() + "'}",
            contentType: 'application/json; charset=utf-8',
            dataType: "json",
            success: function (data) {
                response(data.d);
            }
        });
    };

    $("#product").autocomplete({
        minLength: 0,
        source: products,
        focus: function (event, ui) {
            // $("#product").val(ui.item.label);
            return false;
        },
        select: function (event, ui) {
            var productName = ui.item.label.split(" ");
            //window.location = ui.item.surl;
            return false;
        }
    }).autocomplete("instance")._renderItem = function (ul, item) {
        return $("<li>")
            .append("<a href='" + item.surl + "'><div class='row'><div class='col-md-12'><div class='col-xs-3'><img class='img-responsive' width='150' src='/" + item.imgurl + "'/></div><div class='col-xs-9'><b>" + item.label + "</b></div></div></div></a>")
            .appendTo(ul);
    };



});

function UpdateCart(id, qty) {
    if (parseInt(qty) > 0) {
        $.ajax({
            type: "POST",
            url: "/WebServiceAPI.asmx/UpdateCart",
            data: "{id:'" + id + "', qty:'" + qty.toString() + "' }",
            contentType: 'application/json; charset=utf-8',
            success: function (res) {
                CartDetailBind(res.d);

            }
        });
    }
    else {
        alert("Minimum quantity should be 1");
    }

};

function RemoveCart(id) {
    $.ajax({
        type: "POST",
        url: "/WebServiceAPI.asmx/RemoveCart",
        data: "{id:'" + id + "' }",
        contentType: 'application/json; charset=utf-8',
        success: function (res) {
            CartDetailBindMini(res.d);
            CartDetailBind(res.d);

        }
    });
};

function CartDetailBind(products) {
    var listings = "";
    var price = 0, minShip = 0, shipAmount = 0, pqtys = 0;
    for (var i = 0; i < products.length; i++) {

        //minShip = parseFloat(products[0].MinimumShipping === "" ? "0" : products[0].MinimumShipping);
        //shipAmount = parseFloat(products[0].ShippingCost === "" ? "0" : products[0].ShippingCost); 

        var qty = parseFloat(products[i].Qty);
        price += (parseFloat(products[i].DiscountPrice) * qty);

        pqtys += parseFloat(products[i].Qty);


        shipAmount = products[0].ShippingFee === "" ? 0 : parseFloat(products[0].ShippingFee);

        listings += "<tr>";
        listings += "<td class='cart_delete text-center'>";
        listings += "<a title='Remove this item' class='remove removeCart' data-id='" + products[i].Id + "' href='javascript:void();'>";
        listings += "<i class='fa fa-times'></i>";
        listings += "</a>";
        listings += "</td>";
        listings += "<td class='cart_product'>";
        listings += "<a href='/shop/" + products[i].ProductUrl + "'>";
        listings += "<img width='80' height='107' alt='' class='img-responsive' src='/" + products[i].ProductImage + "'>";
        listings += "</a>";
        listings += "</td>";
        listings += "<td class='cart_description'>";
        listings += "<p><a href='/shop/" + products[i].ProductUrl + "'>" + products[i].ProductName + "</a></p>";
        listings += "<p><span>Item id:</span> " + products[i].ItemNo + "</p>";
        listings += "<p><span>Size</span> : " + products[i].ProductSize + "</p>";
        listings += "</td>";
        listings += "<td class='cart_unit text-right'>";
        listings += "<span class='amount'>₹" + products[i].DiscountPrice + "</span>";
        listings += "</td>";
        listings += "<td class='cart_quantity text-center'>";
        listings += "<div class='quantity'>";
        listings += "<input id='m_" + products[i].Id + "' type='button' class='minus cMinus' value='-'>";
        listings += "<input type='text' class='input-text qty text' title='Qty' value='" + products[i].Qty + "' id='cQty_" + products[i].Id + "'>";
        listings += "<input id='p_" + products[i].Id + "' type='button' class='plus cPlus' value='+'>";
        listings += "</div>";
        listings += "</td>";
        listings += "<td class='cart_total text-right'>";
        listings += "<span class='amount'>₹" + (parseFloat(products[i].DiscountPrice) * qty).toFixed(2) + "</span>";
        listings += "</td>";
        listings += "</tr>";

    }



    $(".cartList").empty();

    if (products.length > 0) {

        $(".crtQty").empty();
        $(".crtQty").append(pqtys);

        $(".subTotal").empty();
        $(".shipping").empty();
        $(".finalPrice").empty();
        var sh = shipAmount;
        $(".subTotal").append("₹" + price.toFixed(2));
        $(".shipping").append("₹" + sh.toFixed(2));
        $(".finalPrice").append("₹" + (price + sh).toFixed(2));
        $(".divCheckout").css("display", "block");
        $(".cartList").append(listings);
        $("#cart_summary").css("display", "block");
        $(".divNoItem").css("display", "none");
    }
    else {
        $(".crtQty").empty();
        $(".crtQty").append("0");
        $(".divNoItem").css("display", "block");
        $(".divCheckout").css("display", "none");
        $("#cart_summary").css("display", "none");
    }
}

function GetUserCart() {
    $.ajax({
        type: "POST",
        url: "/WebServiceAPI.asmx/GetUserCart",
        data: "{}",
        async: true,
        contentType: 'application/json; charset=utf-8',
        success: function (res) {
            CartDetailBindMini(res.d);
            CartDetailBind(res.d);
        }
    });
}

function ApplyCouponCode() {
    $.ajax({
        type: "POST",
        url: "/WebServiceAPI.asmx/ApplyCoupon",
        data: "{}",
        async: true,
        contentType: 'application/json; charset=utf-8',
        success: function (res) {

        }
    });
}

function CartDetailBindMini(products) {
    var listings = "";
    var price = 0, sameDayShip = 0, shipAmount = 0, pqtys = 0;
    for (var i = 0; i < products.length; i++) {

        //minShip = parseFloat(products[0].MinimumShipping === "" ? "0" : products[0].MinimumShipping);
        //shipAmount = parseFloat(products[0].ShippingCost === "" ? "0" : products[0].ShippingCost); 

        var qty = parseFloat(products[i].Qty);
        price += (parseFloat(products[i].DiscountPrice) * qty);

        pqtys += parseFloat(products[i].Qty);


        shipAmount = products[0].ShippingFee === "" ? 0 : parseFloat(products[0].ShippingFee);
        sameDayShip = products[0].SameDayShippingFee === "" ? 0 : parseFloat(products[0].SameDayShippingFee);



        listings += "<div class='single-product'>";
        listings += "<div class='row'>";
        listings += "<div class='col-md-3'>";
        listings += "<img src='/" + products[i].ProductImage + "' class='img-responsive' />";
        listings += "</div>";
        listings += "<div class='col-md-7'>";
        listings += "<h5>" + products[i].ProductName + "</h5>";
        listings += "<p>₹" + products[i].DiscountPrice + "</p>";
        listings += "<p>Qty - " + products[i].Qty + "</p>";
        listings += "</div><div class='col-md-2'><a title='Remove this item' class='remove removeCart' data-id='" + products[i].Id + "' href='javascript:void();'><i class='fa fa-trash'></i></a></div>";
        listings += "</div>";
        listings += "</div>";

    }



    $(".miniCartList").empty();
    $(".cSubTotal").empty();
    $(".cShipping").empty();
    $(".cFTotal").empty();
    $(".cDiscount").empty();
    if (products.length > 0) {


        var sh = shipAmount;

        if ($(".txtDate").length > 0) {
            var selDate = new Date($(".txtDate").val()).getUTCDate();
            var tDate = new Date().getUTCDate();
            if (selDate === tDate) {
                sh = sameDayShip;
            }
        }
        $(".cDiscount").append("- ₹0");
        $(".cSubTotal").append("₹" + price.toFixed(2));
        $(".cShipping").append("₹" + sh.toFixed(2));
        $(".cFTotal").append("₹" + (price + sh).toFixed(2));
        $(".miniCartList").append(listings);
    }

}

function BindProducts() {
    var tp = GetUrlIndex2();
    if (tp === "category" || tp === "brand") {
        var pstart = $("#min_price").val();
        var pend = $("#max_price").val();
        var cat = GetUrlIndex1();
        var sort = $("#selectProductSort").val();
        var colors = "";
        $("[id*=chkColor] input:checked").each(function () {
            colors += $(this).val() + "|";
        });
        $.ajax({
            type: "POST",
            url: "/WebServiceAPI.asmx/GetProductList",
            data: "{cat:'" + cat + "', colors:'" + colors + "', start_price:'" + pstart + "', end_price:'" + pend + "', sort:'" + sort + "', tp:'" + tp + "'}",
            contentType: 'application/json; charset=utf-8',
            success: function (res) {
                var products = res.d;
                var listings = "";
                for (var i = 0; i < products.length; i++) {


                    var act = products[i].ActualPrice === "" ? 0 : parseFloat(products[i].ActualPrice);
                    var dis = products[i].DiscountPrice === "" ? 0 : parseFloat(products[i].DiscountPrice);
                    var taggg = ""; var disPrice = "";
                    var per = Math.round(parseFloat(100) - (parseFloat(dis) / (parseFloat(act) / parseFloat(100))));
                    if (per > 0) {
                        disPrice = "<span class='old-price product-price'>₹" + parseFloat(act).toFixed(2) + "</span>";
                        taggg = "<span class='label-sale label'>Sale</span><span class='label-reduction label'>-" + per + "%</span>";
                    }
                    else {
                        taggg = "<span class='label-new label'>New</span>";
                    }

                    listings += "<div class='type_block_product col-sp-12 col-xs-6 col-sm-4 col-md-4 col-lg-4'>";
                    listings += "<div class='product-container'>";
                    listings += "<div class='left-block'>";
                    listings += "<div class='product-image-container'>";
                    listings += "<a class='product_img_link' href='/shop/" + products[i].ProductUrl + "' title='" + products[i].ProductName + "'>";
                    listings += "<img src='/" + products[i].ThumbImage + "' alt='" + products[i].ProductName + "' class='img-responsive image-no-effect' width='480' height='640'>";
                    listings += "</a>";
                    listings += taggg;
                    listings += "</div>";
                    listings += "</div>";
                    listings += "<div class='right-block'>";
                    listings += "<div class='product-box'>";
                    listings += "<h5 class='name'>";
                    listings += "<a class='product-name' href='/shop/" + products[i].ProductUrl + "' title='" + products[i].ProductName + "'>" + products[i].ProductName + "";
                    listings += "</a>";
                    listings += "</h5>";
                    listings += "<div class='content_price'>";
                    listings += "<span class='price product-price'>₹" + parseFloat(dis).toFixed(2) + "</span>&nbsp;" + disPrice;
                    listings += "</div>";
                    listings += "<div class='product-detail'>";
                    listings += "<p>incl. sales tax plus shipping costs</p>";
                    listings += "<p class='delivery-time'><span>Delivery time</span>: " + products[i].DeliveryTime + "</p>";
                    listings += "</div>";
                    listings += "<div class='product_comments clearfix'>";
                    listings += "<a class='exclusive btn button btn-primary btnToCart' data-id='" + products[i].Id + "' data-pid='" + products[i].PriceId + "'><i class='zmdi zmdi-shopping-cart btnAddtoCart'></i>Add to cart</a>";
                    listings += "</div>";
                    listings += "</div>";
                    listings += "</div>";
                    listings += "</div>";
                    listings += "</div>";

                    if ((i + 1) % 3 === 0) {
                        listings += "<div class='clearfix'></div>";
                    }

                }

                $(".plist").empty();
                $(".noOfList").empty();
                if (products.length > 0) {
                    $(".plist").append(listings);
                    $(".noOfList").append("(" + products.length + ") results found");
                }
                else {
                    $(".noOfList").append("(0) results found");

                }
            }

        });
    }
}
 
function ValidateEmail(email) {
    var expr = /^(([^<>()\[\]\.,;:\s@\"]+(\.[^<>()\[\]\.,;:\s@\"]+)*)|(\".+\"))@(([^<>()[\]\.,;:\s@\"]+\.)+[^<>()[\]\.,;:\s@\"]{2,})$/i;
    return expr.test(email);
};

function GetUrlIndex1() {
    var pageURL = $(location).attr("href");
    var array_fragment = pageURL.split('/');
    var ind = array_fragment[array_fragment.length - 1];
    return ind;
}

function GetUrlIndex2() {
    var pageURL = $(location).attr("href");
    var array_fragment = pageURL.split('/');
    var ind = array_fragment[array_fragment.length - 2];
    return ind;
}