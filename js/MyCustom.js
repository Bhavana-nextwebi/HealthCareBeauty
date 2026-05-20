$(document).ready(function () {
    LeadReview1stTime();
    GetCartCount();
    //GetCart();
    //BindAllCoupons();
    $(document.body).on("click", ".chkRec", function () {
        var name = $("#txtNameC").val();
        var mob = $("#txtCnoC").val();
        $("#txtRecName").val(name);
        $("#txtRecNo").val(mob);
    });

    $("#btnApply").click(function () {
        var name = $("#txtNameC").val(); var email = $("#txtEmailC").val(); var mob = $("#txtCnoC").val(); var flat = $("#txtFlat").val(); var locality = $("#txtLocality").val(); var loc = $("#txtLoc").val(); var city = $("#txtCity").val(); var pin = $("#txtPin").val(); var recnm = $("#txtRecName").val(); var recno = $("#txtRecNo").val(); var cpn = $(".coupns").text(); if (name !== "" && email !== "" && mob !== "" && flat !== "" && locality !== "" && pin !== "" && recnm !== "" && recno !== "") {
            if (cpn === "") {
                $("#cpnModal").modal("show"); var tot = $(".priceval").text(); var parameter = { "tot": tot }; if (tot !== "") {
                    $.ajax({
                        type: "POST", url: "/Checkout.aspx/GetCoupons", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (res) {
                            var cp = ""; if (res.d.toString().split('|')[0] === "Success") { cp = res.d.toString().split('|')[1]; $(".coup").empty(); $(".coup").append("<tr><th>Coupon Code</th><th></th><th>Coupon Value</th></tr>" + cp); }
                            else if (res.d.toString().split('|')[0] === "Fail") { cp = res.d.toString().split('|')[1]; $(".coup").empty(); $(".coup").append(cp); }
                        }
                    });
                }
                else { $("#spcou").empty(); $("#spcou").append("Please Enter Coupon Code"); }
            }
            else { $("#cpnModal").modal("hide"); $(".coup").empty(); $(".coup").html("<p>Coupon Code Already Applied.</p>"); }
        }
        else { $("#spcou").empty(); $("#spcou").append("Please Enter All The Mandatory Fields..."); }
    });

    $(document.body).on("click", ".apply", function () {
        $("#cpnModal").modal("hide"); var coupon = $(this).attr('id'); var parameter = { "coupon": coupon }; if (coupon !== "") {
            $.ajax({
                type: "POST", url: "/Checkout.aspx/ApplyCoupon", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (res) {
                    if (res.d.toString().split('|')[0] === "Success") { var cp = res.d.toString().split('|')[1]; $(".coupns").empty(); $(".coupns").text(res.d.toString().split('|')[2]); $("#spcou").empty(); $("#spcou").append("Coupon Code Applied Successfully...."); var tot = $(".totval").text(); var price = $(".priceval").text(); var ship = $(".lblshipval").text(); cp = (parseFloat(price) / parseFloat(100)) * (parseFloat(cp)); var tt = parseFloat(tot) - parseFloat(cp); var pp = parseFloat(price) - parseFloat(cp); $(".totval").text(tt); $(".priceval").text(pp.toFixed(2)); $("#spDis").append(cp.toFixed(2)); $("#spDis1").append(cp.toFixed(2)); $("#lblCValue").val(cp.toFixed(2)); }
                    if (res.d.toString().split('|')[1] === "Exists") { $("#spcou").empty(); $("#spcou").append("Coupon Code Doesn't Exists...."); }
                    if (res.d.toString().split('|')[1] === "More") { $("#spcou").empty(); $("#spcou").append("Sorry You Cann't Use This Coupon Code...."); }
                    if (res.d.toString().split('|')[1] === "Expire") { $("#spcou").empty(); $("#spcou").append("Sorry Coupon Code Expired...."); }
                }
            });
        }
        else { $("#spcou").empty(); $("#spcou").append("Please Select Coupon Code"); }
    });

    $("#myDiv .close-sec a").click(function () {
        if ($('.top-banner-sec').css('display') == 'none') {
            $(".signin-5").css("cssText", "top: 85px !important;");
            //$(".signin-5").css("top", "85px !important");
        }
        else
            $(".signin-5").css("top", "110px");
    });

    $(document.body).on("click", ".chksave", function () {
        var name = $("#txtNameC").val(); var email = $("#txtEmailC").val(); var mob = $("#txtCnoC").val(); var flat = $("#txtFlat").val(); var locality = $("#txtLocality").val(); var loc = $("#txtLoc").val(); var city = $("#txtCity").val(); var pin = $("#txtPin").val(); var recnm = $("#txtRecName").val(); var recno = $("#txtRecNo").val(); if (name !== "" && email !== "" && mob !== "" && flat !== "" && locality !== "" && pin !== "" && recnm !== "" && recno !== "") {
            if (ValidateEmail(email)) { $("#divchk2").css("display", "none"); }
            else { $("#spem").empty(); $("#spem").append("Invalid Email ID"); }
        }
        else {
            if (name === "") { $("#spnm").empty(); $("#spnm").append("Field Cann't Be Blank!"); }
            if (email === "") { $("#spem").empty(); $("#spem").append("Field Cann't Be Blank!"); }
            if (mob === "") { $("#spmb").empty(); $("#spmb").append("Field Cann't Be Blank!"); }
            if (flat === "") { $("#spflat").empty(); $("#spflat").append("Field Cann't Be Blank!"); }
            if (locality === "") { $("#splcty").empty(); $("#splcty").append("Field Cann't Be Blank!"); }
            if (pin === "") { $("#sppin").empty(); $("#sppin").append("Field Cann't Be Blank!"); }
            if (recnm === "") { $("#sprcnm").empty(); $("#sprcnm").append("Field Cann't Be Blank!"); }
            if (recno === "") { $("#sprcno").empty(); $("#sprcno").append("Field Cann't Be Blank!"); }
        }
    });

    $("#btnSave").click(function () {
        var name = $("#txtNameC").val(); var email = $("#txtEmailC").val(); var mob = $("#txtCnoC").val(); var flat = $("#txtFlat").val(); var locality = $("#txtLocality").val(); var loc = $("#txtLoc").val(); var city = $("#txtCity").val(); var pin = $("#txtPin").val(); var recnm = $("#txtRecName").val(); var recno = $("#txtRecNo").val(); var coupon = $(".coupns").text(); var cvalue = $("#lblCValue").val(); var ship = $(".lblshipval").text(); $("#spnm").empty(); $("#spem").empty(); $("#spmb").empty(); $("#spflat").empty(); $("#splcty").empty(); $("#sppin").empty(); $("#sprcnm").empty(); $("#sprcno").empty(); var parameter = { "name": name, "email": email, "mob": mob, "flat": flat, "locality": locality, "loc": loc, "city": city, "pin": pin, "recnm": recnm, "recno": recno, "coupon": coupon, "cvalue": cvalue, "ship": ship }; if (name !== "" && email !== "" && mob !== "" && flat !== "" && locality !== "" && pin !== "" && recnm !== "" && recno !== "") {
            if (ValidateEmail(email)) { $.ajax({ type: "POST", url: "/Checkout.aspx/ProceedToCheckout", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (res) { if (res.d.toString().split('|')[0] === "Success") { window.location.href = "pb-cart.aspx?id=" + res.d.toString().split('|')[1]; } } }); }
            else { $("#spem").empty(); $("#spem").append("Invalid Email ID"); }
        }
        else {
            if (name === "") { $("#spnm").empty(); $("#spnm").append("Field Cann't Be Blank!"); }
            if (email === "") { $("#spem").empty(); $("#spem").append("Field Cann't Be Blank!"); }
            if (mob === "") { $("#spmb").empty(); $("#spmb").append("Field Cann't Be Blank!"); }
            if (flat === "") { $("#spflat").empty(); $("#spflat").append("Field Cann't Be Blank!"); }
            if (locality === "") { $("#splcty").empty(); $("#splcty").append("Field Cann't Be Blank!"); }
            if (pin === "") { $("#sppin").empty(); $("#sppin").append("Field Cann't Be Blank!"); }
            if (recnm === "") { $("#sprcnm").empty(); $("#sprcnm").append("Field Cann't Be Blank!"); }
            if (recno === "") { $("#sprcno").empty(); $("#sprcno").append("Field Cann't Be Blank!"); }
        }
    });

    $(document.body).on("click", ".cartitemnew, .cartitem", function () {
        var id = $(this).attr('id');
        var pid = $(this).attr('pid');
        var txt = $(this).attr('data-type');
        var qty = "1";
        if (!isNaN(qty)) {
            if (parseInt(qty) > 0)
                if (txt === "Buy") { BuyNowCheckout(id, pid, qty); } else if (txt === "Add") { ItemCartNew(id, pid, qty); }
        }

    });

    $(document.body).on("click", ".addcartitem", function () {
        var id = $(this).attr('id'); var pid = $(this).attr('pid');
        var qty = $(".qty").val(); ItemCart(id, pid, qty); return false;
    });

    $(document.body).on("click", ".paddcart", function () {
        var id = $(this).attr('id');
        var pid = $(this).attr('pid');
        var qty = $(".qty").val();
        var txt = $(this).attr('data-type');
        if (txt === "Buy") { BuyNowCheckout(id, pid, qty); return false; } else if (txt === "Add") { ItemCartNew(id, pid, qty); return false; }
        //ItemCart(id, pid, qty); return false;
    });

    $(document.body).on("click", ".btnCheck", function () {
        $(".chkerror").empty();
        var val = $("#pincode").val();
        if (val === "" || val === undefined) {
            $(".chkerror").empty();
            $(".chkerror").append("Field can't be empty");
            $("#lblStatus").empty();
            $("#lblStatus").append("Enter pincode to check delivery availability.");
        }
        else {
            $(".chkerror").empty();
            $.ajax({
                type: "POST",
                url: "/product-detail.aspx/PincodeValidation",
                data: "{pincode:'" + val + "'}",
                contentType: 'application/json; charset=utf-8',
                success: function (res) {
                    if (res.d === "Success") {
                        $("#lblStatus").removeAttr("style");
                        $("#lblStatus").attr("style", "color:green !important;");
                        $("#lblStatus").empty();
                        $("#lblStatus").append("Delivery is available for this pincode.");
                    }
                    else if (res.d === "N") {
                        $("#lblStatus").removeAttr("style");
                        $("#lblStatus").attr("style", "color:red !important;");
                        $("#lblStatus").empty();
                        $("#lblStatus").append("Delivery is not available for this pincode.");
                    }
                    else {
                        $("#lblStatus").empty();
                        $("#lblStatus").removeAttr("style");
                        $("#lblStatus").attr("style", "color:red !important;"); $("#lblStatus").append("There is some problem now. Please try after sometime.");
                    }
                },
                error: function (errr) {
                    $("#lblStatus").empty();
                    $("#lblStatus").removeAttr("style");
                    $("#lblStatus").attr("style", "color:red !important;"); $("#lblStatus").append("There is some problem now. Please try after sometime.");
                }
            });
        }
    });

    $(document.body).on("click", ".pminus", function () {
        var id = $(this).attr('id').split('_')[1]; var qty = $("#PQ_" + id).val(); var noof = $(".qty").val(); if (!isNaN(qty)) {
            if (parseInt(qty) > 1) { $("#PQ_" + id).val(parseInt(qty) - 1); }
            return false;
        }
    });

    $(".st1, .st2, .st3, .st4, .st5").click(function () {
        var val = $(this).attr("data-val");
        $(".rating-star .fa-star").css("color", "black");
        for (var i = 0; i < parseInt(val); i++)
            $(".st" + (i + 1)).css("color", "#ffc300");
        $(".txtRating").val(val);
    });

    $(".st1, .st2, .st3, .st4, .st5").hover(
        function () {
            var val = $(this).attr("data-val");
            $(".rating-star .fa-star").css("color", "black");
            for (var i = 0; i < parseInt(val); i++)
                $(".st" + (i + 1)).css("color", "#ffc300");
        },
        function () {
            $(".rating-star .fa-star").css("color", "black");
            var val = $(".txtRating").val();
            for (var i = 0; i < parseInt(val); i++)
                $(".st" + (i + 1)).css("color", "#ffc300");
        }
    );

    $("#resotplog").click(function () {
        var mob = $("input[id*='txtCnoR']").val(); var parameter = { "mobile": mob }; if (mob !== "") {
            $.ajax({
                type: "POST", url: "/Backend.asmx/SendOTP", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (res) {
                    if (res.d === "Success") { $("#spotpl").empty(); $("#spotpl").append("OTP Has Resend To Your Number Please check and enter."); }
                    else { $("#spotpl").empty(); $("#spotpl").append("Sorry There Is Some Problem, Please Try after sometime."); }
                }
            });
        }
        else { $("#spotpl").empty(); $("#spotpl").append("Please Enter Mobile No"); }
    });

    $("#veriftotp").click(function () {
        var otp = $("#txtotp").val(); var id = $("#txtguid").val(); var parameter = { "otp": otp, "id": id }; if (otp !== "") {
            $.ajax({
                type: "POST", url: "/Backend.asmx/VerifyOTP", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (res) {
                    if (res.d.toString() === "Success") { $("#verifymsg").css("display", "none"); $("#msg").css("display", "block"); }
                    else { $("#spotpl").append("Invalid OTP"); }
                }
            });
        }
        else { $("#spotpl").empty(); $("#spotpl").append("Please Enter OTP"); }
    });

    $("#ver").click(function () {
        var id = $("#txtguid").val(); var parameter = { "id": id };
        $.ajax({
            type: "POST", url: "/Backend.asmx/VerifyStatus", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (res) {
                if (res.d === "Success") { $("#errmsg").css("display", "none"); $("#msg").css("display", "block"); }
                else { $("#errmsg").CSS("display", "block"); }
            }
        });
    });

    $(document.body).on("click", ".pplus", function () {
        var id = $(this).attr('id').split('_')[1]; var qty = $("#PQ_" + id).val(); var noof = $(".qty").val(); if (!isNaN(qty)) { $("#PQ_" + id).val(parseInt(qty) + 1); }
        return false;
    });

    $(document.body).on('click', '.deletecart', function () {
        var x = confirm("Are you sure to remove packages from cart");
        if (x === true) {
            var id = $(this).attr("id").split('_')[1];
            var parameter = { "id": id };
            RemoveCartGtag(id);
            $.ajax({
                type: 'POST',
                url: "/Backend.asmx/RemoveCart",
                data: JSON.stringify(parameter),
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (res) {
                    GetCartCount();
                    CartView(res.d);
                    NewCheckCartView(res.d);
                }
            });
        }
    });


    $(".qtycart").change(function () {
        var id = $(this).attr("id");
        var qty = $("#qty").val();
        var parameter = { "Id": id, "quantity": qty };
        $.ajax({
            type: 'POST',
            url: "/Backend.asmx/UpdateCart",
            data: JSON.stringify(parameter),
            contentType: 'application/json; charset=utf-8',
            dataType: "json",
            async: false,
            success: function (res) {
                window.location.reload();
            }
        });
    });
    $(document.body).on("click", ".cminus", function () {
        var id = $(this).attr('id').split('_')[1];
        var qty = $("#qty_" + id).val();
        if (!isNaN(qty)) {
            if (parseInt(qty) > 1) {
                $("#qty_" + id).val(parseInt(qty) - 1);
            }
            qty = $("#qty_" + id).val();
            var parameter = { "id": id, "qty": qty };
            $.ajax({
                type: 'POST',
                url: "/Backend.asmx/UpdateCart",
                data: JSON.stringify(parameter),
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (res) {
                    var product_ = res.d;
                    if (product_.length > 0) {

                        for (let i = 0; i < product_.length; i++) {
                            if (product_[i].Id == id) {
                                var itemArray = {
                                    item_id: 'SKU_' + product_[i].ProductId,
                                    item_name: product_[0].ProductName,
                                    affiliation: 'Google Merchandise Store',
                                    discount: (parseFloat(product_[i].ActualPrice) - parseFloat(product_[i].DiscountPrice)),
                                    index: 0,
                                    price: parseFloat(product_[i].DiscountPrice),
                                    quantity: 1
                                };


                                gtag("event", "remove_from_cart", {
                                    currency: "INR",
                                    value: (parseFloat(product_[i].DiscountPrice)),
                                    items: [itemArray]
                                });
                            }
                        }
                    }
                    GetCartCount();
                    CartView(res.d);
                    NewCheckCartView(res.d);
                }
            });
        }
        return false;
    });
    $(document.body).on("click", ".cplus", function () {
        var id = $(this).attr('id').split('_')[1];
        var qty = $("#qty_" + id).val();
        if (!isNaN(qty)) {
            $("#qty_" + id).val(parseInt(qty) + 1);
        }
        qty = $("#qty_" + id).val();
        var parameter = { "id": id, "qty": qty };
        $.ajax({
            type: 'POST',
            url: "/Backend.asmx/UpdateCart",
            data: JSON.stringify(parameter),
            contentType: 'application/json; charset=utf-8',
            dataType: "json",
            async: false,
            success: function (res) {



                var product_ = res.d;
                if (product_.length > 0) {

                    for (let i = 0; i < product_.length; i++) {
                        if (product_[i].Id == id) {
                            var itemArray = {
                                item_id: 'SKU_' + product_[i].ProductId,
                                item_name: product_[0].ProductName,
                                affiliation: 'Google Merchandise Store',
                                discount: (parseFloat(product_[i].ActualPrice) - parseFloat(product_[i].DiscountPrice)),
                                index: 0,
                                price: parseFloat(product_[i].DiscountPrice),
                                quantity: parseFloat(product_[i].Qty)
                            };


                            gtag("event", "add_to_cart", {
                                currency: "INR",
                                value: (parseFloat(product_[i].DiscountPrice) * parseFloat(product_[i].Qty)),
                                items: [itemArray]
                            });
                        }
                    }
                }

                GetCartCount();
                CartView(res.d);
                NewCheckCartView(res.d);
            }
        }); return false;
    });

    //$(document.body).on("click", ".dpbuynow", function () {
    //    var id = $(this).attr('id');
    //    var pid = $(this).attr('pid');
    //    var pid = $(this).attr('data-type');
    //    var qty = $(".qty").val();
    //    BuyNowCheckout(id, pid, qty); return false;
    //});
    //$(document.body).on("click", ".buynowcheck", function () {
    //    var id = $(this).attr('id');
    //    var pid = $(this).attr('pid');
    //    var qty = "1";
    //    if (!isNaN(qty)) {
    //        if (parseInt(qty) > 0)
    //            BuyNowCheckout(id, pid, qty);
    //    }

    //});

    //$(document.body).on("click", ".cartitem", function () {
    //    var id = $(this).attr('id');
    //    var qty = "1";
    //    if (!isNaN(qty)) {
    //        if (parseInt(qty) > 0)
    //            ItemCartNew(id, qty);
    //    }

    //    return false;
    //});
    //$(".st1").click(function () {
    //    $(".fa-star").css("color", "black");
    //    $(".st1").css("color", "#ffc300");
    //    $(".txtRating").val("1");

    //});
    //$(".st2").click(function () {
    //    $(".fa-star").css("color", "black");
    //    $(".st1, .st2").css("color", "#ffc300");
    //    $(".txtRating").val("2");
    //});
    //$(".st3").click(function () {
    //    $(".fa-star").css("color", "black")
    //    $(".st1, .st2, .st3").css("color", "#ffc300");
    //    $(".txtRating").val("3");
    //});
    //$(".st4").click(function () {
    //    $(".fa-star").css("color", "black");
    //    $(".st1, .st2, .st3, .st4").css("color", "#ffc300");
    //    $(".txtRating").val("4");
    //});
    //$(".st1, .st2, .st3, .st4, .st5").mo(function () {
    //    //$(".productRating  .fa-star").css("color", "black");
    //    //$(".st" + $(".txtRating").val()).css("color", "#ffc300");
    //    //$(".txtRating").val("1");
    //    RatingOut();
    //});
    //$(".st2").hover(function () {
    //    $(".fa-star").css("color", "black");
    //    $(".st1, .st2").css("color", "#ffc300");
    //    $(".txtRating").val("2");
    //});
    //$(".st3").hover(function () {
    //    $(".fa-star").css("color", "black")
    //    $(".st1, .st2, .st3").css("color", "#ffc300");
    //    $(".txtRating").val("3");
    //});
    //$(".st4").hover(function () {
    //    $(".fa-star").css("color", "black");
    //    $(".st1, .st2, .st3, .st4").css("color", "#ffc300");
    //    $(".txtRating").val("4");
    //});
    //$(".st5").hover(function () {
    //    $(".fa-star").css("color", "black");
    //    $(".st1, .st2, .st3, .st4, .st5").css("color", "#ffc300");
    //    $(".txtRating").val("5");
    //});
    //-------------------New coupon design binding here------>


    $(document.body).on('click', ".Applycpnoffer", function () {
        var coupon = $(this).attr("data-value")
        $(".txtCoupon").val(coupon);
        $(".cerror").empty();
        $(".resultdata").empty();
        if (coupon != "" || coupon !== undefined) {
            $.ajax({
                type: 'POST',
                url: "/Backend.asmx/ValidateCoupon",
                data: "{coupon: '" + coupon + "'}",
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (res) {

                    var result = res.d;
                    if (result != null) {
                        if (result.CouponStatus == "Valid") {
                            $(".cerror").html("");
                            $(".resultdata").html("Coupon Applied Successfully");
                            $(".noCoupon").addClass("d-none");
                            $(".appliedCoupon").removeClass("d-none");
                            $(".totalamountsave").html("You are saving ₹" + result.TotalSavings + " on this order");
                            $(".Appliedcpndata").html("&nbsp; Code " + coupon + " applied!");
                            $(".discountcpn").html("<h5 class='headsec'>Coupon Discount</h5> <h5 class='detailsec'><span class='text-green '> -" + result.Discount + "</span></h5>");
                        }
                        else {
                            $(".noCoupon").removeClass("d-none");
                            $(".appliedCoupon").addClass("d-none");
                            $(".cerror").html(result.CouponStatus);
                            $(".resultdata").html("");
                            $(".Appliedcpndata").html("");
                            $(".discountcpn").html("");
                        }
                        $(".totalamountsave").html("You are saving ₹" + result.TotalSavings + " on this order");
                        // $(".Ordertotaldata").html("₹" + result.SubTotal);
                        $(".Ordertotaldata").html("<del>₹" + result.ActSubTotal + "</del> <span>₹" + result.SubTotal + "</span>");

                        $(".shippingTotal").html(result.Shipping == "0" || result.Shipping == "" ? "<span class='text-dec'>₹100</span> <span class='text-green'>Free</span>" : "<span >₹100</span>");
                        $(".gtotal").html("₹" + result.FinalAmount);
                    }

                    //if (res.d.toString() === "Couponvalid") {

                    //    $(".totalamountsave").empty();
                    //    $(".discountcpn").empty();
                    //    $(".resultdata").empty();
                    //    $(".cerror").empty();
                    //    $(".gtotal").append("₹" + disccpn);
                    //    $(".txtCoupon").parent().find(".resultdata").html("Coupon added successfully");
                    //    $(".totalamountsave").append("<p>You are saving ₹" + saveprice + "on this order</p>");
                    //    $(".discountcpn").append("<h5 class='headsec'>Coupon Discount</h5> <h5 class='detailsec'><span class='text-green getcdata'  d-ccode=" + cpnselected + " d-ctype=" + CCType + "  d-cvalue=" + CValue + "> -" + CValue + "</span></h5>");
                    //    $(".appliedvalcpn").removeClass("d-none");
                    //    $(".Appliedcpndata").text("" + cpnselected + " applied!");

                    //}
                    //else if (res.d.toString() === "ProCouponvalid") {
                    //    $(".gtotal").empty();
                    //    $(".totalamountsave").empty();
                    //    $(".discountcpn").empty();
                    //    $(".resultdata").empty();
                    //    $(".cerror").empty();
                    //    $(".gtotal").append("₹" + disccpn);
                    //    $(".txtCoupon").parent().find(".resultdata").html("Coupon added successfully");
                    //    $(".totalamountsave").append("<p>You are saving ₹" + saveprice + "on this order</p>");
                    //    $(".discountcpn").append("<h5 class='headsec'>Coupon Discount</h5> <h5 class='detailsec'><span class='text-green getcdata'  d-ccode=" + cpnselected + " d-ctype=" + CCType + "  d-cvalue=" + CValue + "> -" + CValue + "</span></h5>");
                    //    $(".appliedvalcpn").removeClass("d-none");
                    //    $(".Appliedcpndata").text("" + cpnselected + " applied!");
                    //}
                    //else {
                    //    $(".txtCoupon").parent().find(".resultdata").html("");
                    //    $(".discountcpn").empty();
                    //    $(".txtCoupon").parent().find(".cerror").html("Invalid coupon code.");
                    //    $(".appliedvalcpn").addClass("d-none");
                    //}
                    //if (res.d.toString() === "couponval") {
                    //    $(".txtCoupon").parent().find(".cerror").html("Invalid coupon code.");
                    //    $(".appliedvalcpn").addClass("d-none");
                    //}

                },
                error: function (data) {
                    alert("There is some problem now. Please try after sometime.");
                }
            });
        }
        else {
            $(".cerror").append("");
        }


    });

    $(document.body).on('click', "#removeOption", function () {
        if ($(".txtCoupon").val() != "") {
            $.ajax({
                type: 'POST',
                url: "/Backend.asmx/RemoveCoupon",
                data: "{}",
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (res) {
                    var result = res.d;
                    if (result != null) {
                        if (result.CouponStatus == "Success") {
                            $(".noCoupon").removeClass("d-none");
                            $(".appliedCoupon").addClass("d-none");
                            $(".error").html("Coupon Removed");
                            $(".resultdata").html("");
                            $(".Appliedcpndata").html("&nbsp;");
                            $(".discountcpn").html("");
                        }
                        $(".totalamountsave").html("You are saving ₹" + result.TotalSavings + " on this order");
                        $(".Ordertotaldata").html("<del>₹" + result.ActSubTotal + "</del> <span>₹" + result.SubTotal + "</span>");
                        $(".shippingTotal").html(result.Shipping == "0" || result.Shipping == "" ? "<span class='text-dec'>₹100</span> <span class='text-green'>Free</span>" : "<span >₹100</span>");
                        $(".gtotal").html("₹" + result.FinalAmount);
                    }
                },
                error: function (data) {
                }
            });
        }
    });


    //$(document.body).on('click', ".closeBtn", function () {
    //    $(".resultdata").empty();
    //    $(".cerror").empty();
    //    $(".txtCoupon").val("");
    //});







});
function TotalNoOfPax() {
    var x = 0; $(".qty").each(function () {
        if (!isNaN($(this).val()))
            x += parseInt($(this).val());
    }); return x;
}
function ItemCart(id, pid, qty) {
    var parameter = { "id": id, "p_id": pid, "qty": qty };
    $.ajax({
        type: "POST",
        url: "/Backend.asmx/AddToCart",
        data: JSON.stringify(parameter),
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            $("#success-alert").css("display", "block");
            $("#Successmessage").empty();
            $("#Successmessage").append("<strong>Success! </strong>Product added to cart successfully.");
            $("#success-alert").fadeTo(2000, 500).slideUp(500,
                function () { $("#success-alert").slideUp(500); });
            if (data.d.length > 0) {
                window.location.href = "/cart.aspx";
            }
        }, error: function (data, success, error) { }
    });
}
function seourl(url) {
    var strArr = url.split(' '); var resulturl = ""; for (var i = 0; i < strArr.length; i++) {
        if (resulturl === "") { resulturl = strArr[i]; }
        else { resulturl = resulturl + "-" + strArr[i]; }
    }
    return resulturl;
}
function GetCart() {
    $.ajax({
        type: "POST",
        url: "/Backend.asmx/GetUserCart",
        data: "{}",
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            var product_ = data.d;
            CartView(product_);
        },
        error: function (data, success, error) {
        }
    });
}
function CartView(product_) {
    var itemlistArray = [];
    var cList = ""; var price = 0;
    for (var i = 0; i < product_.length; i++) {
        price += (parseFloat(product_[i].DiscountPrice) * parseFloat(product_[i].Qty));
        cList += "<tr class='alert'>"; cList += "<td class='product-item-img'>";
        cList += "<img src='/" + product_[i].ProductImage + "' alt=''></td>";
        cList += "<td class='product-item-name'>" + product_[i].ProductName + "</td>";
        cList += "<td class='product-item-price'>Rs. " + product_[i].DiscountPrice + "</td>";
        cList += "<td class='product-item-quantity'>";
        cList += "<span>";
        cList += "<button id='m_" + product_[i].Id + "' class='addcart cminus'>- </button>";
        cList += "</span><span class='addcart1'>";
        cList += "<input type='text' class='addcart2' id='qty_" + product_[i].Id + "' value='" + product_[i].Qty + "' /></span><span>";
        cList += "<button id='p_" + product_[i].Id + "' class='addcart cplus'>+ </button>";
        cList += "</span>";
        cList += "</td>";
        cList += "<td class='product-item-totle'>Rs. " + (parseFloat(product_[i].DiscountPrice) * parseFloat(product_[i].Qty)) + "</td>";
        cList += "<td class='product-item-close'><a id='del_" + product_[i].Id + "' href='javascript:void();' data-dismiss='alert' class='fa fa-times deletecart'></a></td>";
        cList += "</tr>";





        var itemArray = {
            item_id: 'SKU_' + product_[i].ProductId,
            item_name: product_[i].ProductName,
            affiliation: 'Google Merchandise Store',
            discount: (parseFloat(product_[i].ActualPrice) - parseFloat(product_[i].DiscountPrice)),
            index: 0,
            price: parseFloat(product_[i].DiscountPrice),
            quantity: parseFloat(product_[i].Qty)
        };
        itemlistArray.push(itemArray)

    }
    if (product_.length > 0) {
        var delamt = parseFloat(product_[0].lstShip[0].OrderAmount);
        var shpamt = parseFloat(product_[0].lstShip[0].ShippingAmount);
        var ship = price >= delamt ? 0 : shpamt;
        $(".subTotal").empty();
        $(".shipping").empty();
        $(".finalTotal").empty();
        $(".subTotal").append(price.toString());
        $(".shipping").append(ship.toString());
        $(".finalTotal").append((price + ship).toString());
        $(".cartRow").empty();
        $(".cartRow").append(cList);

        gtag("event", "view_cart", {
            currency: "INR",
            value: price + ship,
            items: itemlistArray
        });
    }
    else {
        $(".cartBody").empty();
        $(".cartBody").append("<div class='col-md-12'><h3>No items are available in cart</h3></div>");
    }
}

function NewCheckCartView(product_) {

    var cList = ""; var price = 0; var actuaalprice = 0;
    for (var i = 0; i < product_.length; i++) {
        actuaalprice += (parseFloat(product_[i].ActualPrice) * parseFloat(product_[i].Qty));
        price += (parseFloat(product_[i].DiscountPrice) * parseFloat(product_[i].Qty));
        var pcurl = "/shop/" + product_[i].ProductUrl;
        cList += "<div class='item-lits'>";
        cList += "<div class='item-sec'>";
        cList += "<div class='img-sec'>";
        cList += "<a href='" + pcurl + "'>";
        cList += "<img src='" + product_[i].ProductImage + "' alt='Alternate Text' />";
        cList += "</a>";
        cList += "</div>";
        cList += "<div class='text-sec'>";
        cList += "<h4><a href='" + pcurl + "'>" + product_[i].ProductName + "</a></h4>";
        cList += "<div class='price-lists'>";
        cList += "<h5>₹ " + (parseFloat(product_[i].DiscountPrice)) + "<del>₹ " + (parseFloat(product_[i].ActualPrice)) + "</del></h5>";
        cList += "<div class='product-item-quantity'>";
        cList += "<span> <button id='m_" + product_[i].Id + "' class='addcart cminus'>- </button></span>";
        cList += "<span class='addcart1'> <input type='text' class='addcart2'id='qty_" + product_[i].Id + "' value='" + product_[i].Qty + "'></span>";
        cList += "<span><button  id='p_" + product_[i].Id + "' class='addcart cplus'>+ </button></span>";
        cList += "</div>";
        cList += "<h6><a id='del_" + product_[i].Id + "' href='javascript:void();' class='deletecart'><i class='fa fa-trash' aria-hidden='true'></i> </a> </h6>";
        cList += "</div>";
        cList += "</div>";
        cList += "</div>";
        cList += "</div>";
    }
    if (product_.length > 0) {
        var delamt = parseFloat(product_[0].lstShip[0].OrderAmount);
        var shpamt = parseFloat(product_[0].lstShip[0].ShippingAmount);
        var ship = price >= delamt ? 0 : shpamt;
        var savamnt = parseFloat(actuaalprice.toString()) - parseFloat(price.toString());
        $(".Ordertotaldata").empty();
        $(".gtotal").empty();
        $(".totalamountsave").empty();
        $(".totalamountsave").append("<p>You are saving ₹" + savamnt + "on this order</p>");
        $(".Ordertotaldata").append("<del data-tp='" + (actuaalprice).toString() + "'>₹ " + (actuaalprice).toString() + "</del><span data-sp='" + (price.toString()) + "'>  ₹" + (price.toString()) + "</span>");
        //  $(".actualtotal").append("<p><p>₹" + (actuaalprice).toString());
        var cpnvals = 0;
        var Appliedcpn = parseFloat($(".getcdata").attr("d-cvalue"));
        var Appliedcode = parseFloat($(".getcdata").attr("d-ccode"));
        if (Appliedcpn > cpnvals) {
            price = price - Appliedcpn;
            $(".appliedvalcpn").removeClass("d-none");
            $(".Appliedcpndata").val("" + Appliedcode + " applied!");
        }
        $(".gtotal").append("₹" + price);
        $(".checkitemproductlst").empty();
        $(".checkitemproductlst").append(cList);
    }
    else {
        $(".checkitemproductlst").empty();
        $(".checkitemproductlst").append("<div class='col-md-12'><h3>No items are available in cart</h3></div>");
    }
}
function BindAllCoupons() {
    $.ajax({
        type: "POST",
        url: "/Backend.asmx/GetCouponcode",
        data: "{}",
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (res) {
            var coupns = res.d;
            var cpnlists = "";

            $(".cpnlist").empty();
            coupcnt = coupns.length;
            if (coupns.length > 0) {
                for (var i = 0; i < coupns.length; i++) {
                    // cpnlists += "<div><p><img src='assets/img/discount.png' class='discountImg'> " + coupns[i].CouponCod + "  <a href='javascript:void(0);' data-value='" + coupns[i].CouponValue + "' data-type='" + coupns[i].CouponType + "'  data-val='" + coupns[i].CouponCod + "' data-id='" + coupns[i].Id + "' data-pname='" + coupns[i].ProductName + "' data-vtye='" + coupns[i].CouponValueType + "'  date-prc='" + coupns[i].CouponPrice + "' class='Applycpnoffer'>Apply</a></p><div><p class='couponDetailInfoInCart'>" + coupns[i].Description + "</p></div>";
                    cpnlists += "<div class='coupons-box'>";
                    cpnlists += "<h4>" + coupns[i].CouponTitle + "</h4>";
                    cpnlists += "<p>" + coupns[i].Description + "</p>";
                    cpnlists += "<div class='coupon-ftr'>";
                    cpnlists += "<div class='coupons'>" + coupns[i].CouponCod + "</div>";
                    cpnlists += "<div class='apply_remove Applycpnoffer' data-value='" + coupns[i].CouponValue + "' data-type='" + coupns[i].CouponType + "'  data-val='" + coupns[i].CouponCod + "' data-id='" + coupns[i].Id + "' data-pname='" + coupns[i].ProductName + "' data-vtye='" + coupns[i].CouponValueType + "'  date-prc='" + coupns[i].CouponPrice + "'>Apply</div>";
                    cpnlists += "</div>";
                    cpnlists += "</div>";

                }

                $(".cpnlist").append(cpnlists);
            } else {

                $(".cpnlist").append("No Offers");
            }
        }
    });

};






function GetCartCount() {
    $.ajax({
        type: "POST",
        url: "/Backend.asmx/GetCartCount",
        data: "{}",
        contentType: 'application/json; charset=utf-8',
        success: function (data) {
            $(".cartqty1").empty();
            $(".cartqty1").append(data.d.toString());
        }, error: function (data, success, error) {
        }
    });
}
function RatingIn(val) {
    $(".productRating  .fa-star").css("color", "black");
    for (var i = 0; i < parseInt(val); i++)
        $(".st" + (i + 1)).css("color", "#ffc300");
}
function RatingOut() {
    $(".productrating  .fa-star").css("color", "black");
    var val = $(".txtRating").val();
    for (var i = 0; i < parseInt(val); i++)
        $(".st" + (i + 1)).css("color", "#ffc300");
}
function LeadReview1stTime() {
    $(".rating-star .fa-star").css("color", "black");
    var val = $(".txtRating").val();
    for (var i = 0; i < parseInt(val); i++)
        $(".st" + (i + 1)).css("color", "#ffc300");
}
function ValidateEmail(email) {
    var expr = /^[\w\-\.\+]+\@[a-zA-Z0-9\.\-]+\.[a-zA-z0-9]{2,4}$/;
    return expr.test(email);
};
//function isPhoneNumber(evt) {
//    evt = (evt) ? evt : window.event;
//    var charCode = (evt.which) ? evt.which : evt.keyCode;
//    switch (charCode < 48 || charCode > 57) {
//        case true: if (charCode == 45 || charCode == 43 || charCode == 46 || charCode == 32) {
//            return true;
//        } else { return false; };
//        case false: return true; break;
//    }
//};
function BuyNowCheckout(id, pid, qty) {
    var parameter = { "id": id, "p_id": pid, "qty": qty }; $.ajax({
        type: "POST", url: "/Backend.asmx/AddToCart",
        data: JSON.stringify(parameter),
        contentType: 'application/json; charset=utf-8',
        async: false,
        success: function (data) {
            var product_ = data.d;
            if (product_.length > 0) {
                var itemArray = {
                    item_id: 'SKU_' + product_[0].ProductId,
                    item_name: product_[0].ProductName,
                    affiliation: 'Google Merchandise Store',
                    discount: (parseFloat(product_[0].ActualPrice) - parseFloat(product_[0].DiscountPrice)),
                    index: 0,
                    price: parseFloat(product_[0].DiscountPrice),
                    quantity: parseFloat(product_[0].Qty)
                };


                gtag("event", "add_to_cart", {
                    currency: "INR",
                    value: (parseFloat(product_[0].DiscountPrice) * parseFloat(product_[0].Qty)),
                    items: [itemArray]
                });
            }
            GetCartCount();
            window.location = "/checkout.aspx";
        }, error: function (data, success, error) { }
    });
}
function ItemCartNew(id, pid, qty) {

    var parameter = { "id": id, "p_id": pid, "qty": qty };
    $.ajax({
        type: "POST", url: "/Backend.asmx/AddToCart", data: JSON.stringify(parameter),
        contentType: 'application/json; charset=utf-8', async: false,
        success: function (data) {


            var product_ = data.d;
            if (product_.length > 0) {
                var itemArray = {
                    item_id: 'SKU_' + product_[0].ProductId,
                    item_name: product_[0].ProductName,
                    affiliation: 'Google Merchandise Store',
                    discount: (parseFloat(product_[0].ActualPrice) - parseFloat(product_[0].DiscountPrice)),
                    index: 0,
                    price: parseFloat(product_[0].DiscountPrice),
                    quantity: parseFloat(product_[0].Qty)
                };


                gtag("event", "add_to_cart", {
                    currency: "INR",
                    value: (parseFloat(product_[0].DiscountPrice) * parseFloat(product_[0].Qty)),
                    items: [itemArray]
                });
            }




            GetCartCount();

            $("#success-alert").css("display", "block");
            $("#Successmessage").empty(); $("#Successmessage").append("<strong>Success! </strong>Product added to cart successfully."); $("#success-alert").fadeTo(2000, 500).slideUp(500, function () { $("#success-alert").slideUp(500); });
        },
        error: function (data, success, error) { }
    });
}


function RemoveCartGtag(id) {

    var parameter = { "id": id };
    $.ajax({
        type: 'POST',
        url: "/Backend.asmx/GetCartDetailsToRemoveCart",
        data: JSON.stringify(parameter),
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (data) {
            var product_ = data.d;
            if (product_.length > 0) {
                var itemArray = {
                    item_id: 'SKU_' + product_[0].ProductId,
                    item_name: product_[0].ProductName,
                    affiliation: 'Google Merchandise Store',
                    discount: (parseFloat(product_[0].ActualPrice) - parseFloat(product_[0].DiscountPrice)),
                    index: 0,
                    price: parseFloat(product_[0].DiscountPrice),
                    quantity: parseFloat(product_[0].Qty)
                };


                gtag("event", "remove_from_cart", {
                    currency: "INR",
                    value: (parseFloat(product_[0].DiscountPrice) * parseFloat(product_[0].Qty)),
                    items: [itemArray]
                });
            }

        }
    });
}

function ItemViewed(id) {
    var parameter = { "id": id };
    $.ajax({
        type: 'POST',
        url: "/Backend.asmx/GetProductDetailById",
        data: JSON.stringify(parameter),
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (data) {
            var product_ = data.d;
            if (product_.length > 0) {
                var itemArray = {
                    item_id: 'SKU_' + product_[0].Id,
                    item_name: product_[0].ProductName,
                    affiliation: 'Google Merchandise Store',
                    discount: (parseFloat(product_[0].ActualPrice) - parseFloat(product_[0].DiscountPrice)),
                    index: 0,
                    price: parseFloat(product_[0].DiscountPrice),
                    quantity: 1
                };
                gtag("event", "select_item", {
                    item_list_id: "related_products",
                    item_list_name: "",
                    items: [itemArray]
                });

            }
        }
    });
}