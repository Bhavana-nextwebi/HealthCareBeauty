$(document).ready(function () {
    GetCartCount(); GetCart(); function ValidateEmail(email) { var expr = /^[\w\-\.\+]+\@[a-zA-Z0-9\.\-]+\.[a-zA-z0-9]{2,4}$/; return expr.test(email); }; $(document.body).on("click", ".chkRec", function () { var name = $("#txtNameC").val(); var mob = $("#txtCnoC").val(); $("#txtRecName").val(name); $("#txtRecNo").val(mob); }); $("#btnApply").click(function () {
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
    }); $(document.body).on("click", ".apply", function () {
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
    }); $(document.body).on("click", ".chksave", function () {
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
    }); $("#btnSave").click(function () {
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
    $(document.body).on("click", ".cartitem", function () {
        var id = $(this).attr('id'); var qty = $(".qty").val();
        if (!isNaN(qty)) {
            if (parseInt(qty) > 0)
                ItemCart(id, qty);
        }
        
        return false;
    });
    $(document.body).on("click", ".addcartitem", function () { var id = $(this).attr('id'); var qty = $(".qty").val(); ItemCart(id, qty); return false; }); $(document.body).on("click", ".paddcart", function () { var id = $(this).attr('id'); var qty = $(".qty").val(); ItemCart(id, qty); return false; });
    $(document.body).on("click", ".pminus", function () {
        var id = $(this).attr('id').split('_')[1]; var qty = $("#PQ_" + id).val(); var noof = $(".qty").val(); if (!isNaN(qty)) {
            if (parseInt(qty) > 1) { $("#PQ_" + id).val(parseInt(qty) - 1); }
            return false;
        }
    }); $("#resotplog").click(function () {
        var mob = $("input[id*='txtCnoR']").val(); var parameter = { "mobile": mob }; if (mob !== "") {
            $.ajax({
                type: "POST", url: "/Backend.asmx/SendOTP", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (res) {
                    if (res.d === "Success") { $("#spotpl").empty(); $("#spotpl").append("OTP Has Resend To Your Number Please check and enter."); }
                    else { $("#spotpl").empty(); $("#spotpl").append("Sorry There Is Some Problem, Please Try after sometime."); }
                }
            });
        }
        else { $("#spotpl").empty(); $("#spotpl").append("Please Enter Mobile No"); }
    }); $("#veriftotp").click(function () {
        var otp = $("#txtotp").val(); var id = $("#txtguid").val(); var parameter = { "otp": otp, "id": id }; if (otp !== "") {
            $.ajax({
                type: "POST", url: "/Backend.asmx/VerifyOTP", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (res) {
                    if (res.d.toString() === "Success") { $("#verifymsg").css("display", "none"); $("#msg").css("display", "block"); }
                    else { $("#spotpl").append("Invalid OTP"); }
                }
            });
        }
        else { $("#spotpl").empty(); $("#spotpl").append("Please Enter OTP"); }
    }); $("#ver").click(function () {
        var id = $("#txtguid").val(); var parameter = { "id": id }; $.ajax({
            type: "POST", url: "/Backend.asmx/VerifyStatus", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (res) {
                if (res.d === "Success") { $("#errmsg").css("display", "none"); $("#msg").css("display", "block"); }
                else { $("#errmsg").CSS("display", "block"); }
            }
        });
    }); $(document.body).on("click", ".pplus", function () {
        var id = $(this).attr('id').split('_')[1]; var qty = $("#PQ_" + id).val(); var noof = $(".qty").val(); if (!isNaN(qty)) { $("#PQ_" + id).val(parseInt(qty) + 1); }
        return false;
    }); $(document.body).on('click', '.deletecart', function () { var x = confirm("Are you sure to remove packages from cart"); if (x === true) { var id = $(this).attr("id").split('_')[1]; var parameter = { "id": id }; $.ajax({ type: 'POST', url: "/Backend.asmx/RemoveCart", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', dataType: "json", async: false, success: function (res) { CartView(res.d); } }); } }); $(".qtycart").change(function () { var id = $(this).attr("id"); var qty = $("#qty").val(); var parameter = { "Id": id, "quantity": qty }; $.ajax({ type: 'POST', url: "/Backend.asmx/EditCart", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', dataType: "json", async: false, success: function (res) { window.location.reload(); } }); }); $(document.body).on("click", ".cminus", function () {
        var id = $(this).attr('id').split('_')[1]; var qty = $("#qty_" + id).val(); if (!isNaN(qty)) {
            if (parseInt(qty) > 1) { $("#qty_" + id).val(parseInt(qty) - 1); }
            qty = $("#qty_" + id).val(); var parameter = { "id": id, "qty": qty }; $.ajax({ type: 'POST', url: "/Backend.asmx/UpdateCart", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', dataType: "json", async: false, success: function (res) { CartView(res.d); } });
        }
        return false;
    }); $(document.body).on("click", ".cplus", function () {
        var id = $(this).attr('id').split('_')[1]; var qty = $("#qty_" + id).val(); if (!isNaN(qty)) { $("#qty_" + id).val(parseInt(qty) + 1); }
        qty = $("#qty_" + id).val(); var parameter = { "id": id, "qty": qty }; $.ajax({ type: 'POST', url: "/Backend.asmx/UpdateCart", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', dataType: "json", async: false, success: function (res) { CartView(res.d); } }); return false;
    });
}); function TotalNoOfPax() {
    var x = 0; $(".qty").each(function () {
        if (!isNaN($(this).val()))
            x += parseInt($(this).val());
    }); return x;
}
function ItemCart(id, qty) { var parameter = { "id": id, "qty": qty }; $.ajax({ type: "POST", url: "/Backend.asmx/AddToCart", data: JSON.stringify(parameter), contentType: 'application/json; charset=utf-8', success: function (data) { $("#success-alert").css("display", "block"); $("#Successmessage").empty(); $("#Successmessage").append("<strong>Success! </strong>Product added to cart successfully."); $("#success-alert").fadeTo(2000, 500).slideUp(500, function () { $("#success-alert").slideUp(500); }); if (data.d.length > 0) { window.location.href = "/cart.aspx"; } }, error: function (data, success, error) { } }); }
function seourl(url) {
    var strArr = url.split(' '); var resulturl = ""; for (var i = 0; i < strArr.length; i++) {
        if (resulturl === "") { resulturl = strArr[i]; }
        else { resulturl = resulturl + "-" + strArr[i]; }
    }
    return resulturl;
}
function GetCart() { $.ajax({ type: "POST", url: "/Backend.asmx/GetUserCart", data: "{}", contentType: 'application/json; charset=utf-8', success: function (data) { var product_ = data.d; CartView(product_); }, error: function (data, success, error) { } }); }
function CartView(product_) {
    var cList = ""; var price = 0; for (var i = 0; i < product_.length; i++) { price += (parseFloat(product_[i].Price) * parseFloat(product_[i].Qty)); cList += "<tr class='alert'>"; cList += "<td class='product-item-img'>"; cList += "<img src='/" + product_[i].ProImage + "' alt=''></td>"; cList += "<td class='product-item-name'>" + product_[i].ProductName + "</td>"; cList += "<td class='product-item-price'>Rs. " + product_[i].Price + "</td>"; cList += "<td class='product-item-quantity'>"; cList += "<span>"; cList += "<button id='m_" + product_[i].Id + "' class='addcart cminus'>- </button>"; cList += "</span><span class='addcart1'>"; cList += "<input type='text' class='addcart2' id='qty_" + product_[i].Id + "' value='" + product_[i].Qty + "' /></span><span>"; cList += "<button id='p_" + product_[i].Id + "' class='addcart cplus'>+ </button>"; cList += "</span>"; cList += "</td>"; cList += "<td class='product-item-totle'>Rs. " + (parseFloat(product_[i].Price) * parseFloat(product_[i].Qty)) + "</td>"; cList += "<td class='product-item-close'><a id='del_" + product_[i].Id + "' href='javascript:void();' data-dismiss='alert' class='fa fa-times deletecart'></a></td>"; cList += "</tr>"; }
    if (product_.length > 0) { var ship = price >= 2000 ? 0 : 70; $(".subTotal").empty(); $(".shipping").empty(); $(".finalTotal").empty(); $(".subTotal").append(price.toString()); $(".shipping").append(ship.toString()); $(".finalTotal").append((price + ship).toString()); $(".cartRow").empty(); $(".cartRow").append(cList); }
    else { $(".cartBody").empty(); $(".cartBody").append("<div class='col-md-12'><h3>No items are available in cart</h3></div>"); }
}
function GetCartCount() { $.ajax({ type: "POST", url: "/Backend.asmx/GetCartCount", data: "{}", contentType: 'application/json; charset=utf-8', success: function (data) { $(".cartqty1").empty(); $(".cartqty1").append(data.d.toString()); }, error: function (data, success, error) { } }); }