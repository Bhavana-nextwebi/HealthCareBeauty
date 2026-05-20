
$(document).ready(function () {
    BindAllBlogs();


    $(document.body).on('change', "#ddlDelivery", function () {
        $(".pPagination a").removeClass("current");
        BindAllBlogs();
    });
    $(document.body).on('change', "#ddlDelivery_1", function () {
        $(".pPagination a").removeClass("current");
        BindAllBlogs();
    });
    $(document.body).on('change', "#chbINStock", function () {
        $(".pPagination a").removeClass("current");
        BindAllBlogs();
    });
    $(document.body).on('change', "#chbINStock_1", function () {
        $(".pPagination a").removeClass("current");
        BindAllBlogs();
    });
    $(document.body).on('change', "#chbHighRecomend", function () {
        $(".pPagination a").removeClass("current");
        BindAllBlogs();
    });
    $(document.body).on('change', "#chbHighRecomend_1", function () {
        $(".pPagination a").removeClass("current");
        BindAllBlogs();
    });

    $(document.body).on('change', "#ddlPriceRange", function () {
        $(".pPagination a").removeClass("current");
        BindAllBlogs();
    });
    $(document.body).on('change', "#ddlPriceRange_1", function () {
        $(".pPagination a").removeClass("current");
        BindAllBlogs();
    });


    $(document.body).on('click', ".pPVClick", function () {
        var ele = $(this);
        $(".pPagination a").removeClass("current");
        ele.addClass("current");
        BindAllBlogs();

    });
    $(document.body).on('click', ".prPVClick", function () {


        var ele = $(this);
        var activeIndex = $(".pPagination li.active a").attr("id").split('_')[1];
        var currentIndex = ele.attr("id").split('_')[1];
        if (activeIndex == currentIndex) {
            $(".pPagination li a.dNonePrev").css("display", "none");
            return;
        }
        $(".pPagination a").removeClass("current");
        ele.addClass("current");
        BindAllBlogs();

    });
    $(document.body).on('click', ".nxPVClick", function () {
        $(".pPagination li.dNonePrev").css("display", "flex");
        var ele = $(this);

        var currentIndex = ele.attr("id").split('_')[1];
        var activeIndex = $(".pPagination li.active a").attr("id").split('_')[1];

        if (currentIndex == activeIndex) {
            $(".pPagination li a.dNoneNext").css("display", "none");
            return;
        }

        $(".pPagination a").removeClass("current");
        ele.addClass("current");
        BindAllBlogs();

    });

});


function BindAllBlogs() {
    var itemlistArray = [];


    var PageNo = "1";
    if ($(".pPagination a").hasClass("current")) {
        PageNo = $(".pPagination .current").attr('id').split('_')[1];
    }
    var deliveryBy = "";
    var mainCategory = GetUrlIndex2().split('?')[0];
    var category = GetUrlIndex1().split('?')[0];

    var inStock = "";
    var highlyRated = "";
    var priceRange = "";

    if ($(window).width() > 767) {
        if ($("#ddlDelivery").val() != "0") {
            deliveryBy = $("#ddlDelivery option:selected").text();
        }
        if ($("#chbINStock").is(':checked')) {
            inStock = "Yes";
        }
        if ($("#chbHighRecomend").is(':checked')) {
            inStock = "Yes";
        }

        if ($("#ddlPriceRange").val() != "0") {
            deliveryBy = $("#ddlPriceRange option:selected").text();
        }

    } else {
        if ($("#ddlDelivery_1").val() != "0") {
            deliveryBy = $("#ddlDelivery option:selected").text();
        }
        if ($("#chbINStock_1").is(':checked')) {
            inStock = "Yes";
        }
        if ($("#chbHighRecomend_1").is(':checked')) {
            inStock = "Yes";
        }

        if ($("#ddlPriceRange_1").val() != "0") {
            deliveryBy = $("#ddlPriceRange option:selected").text();
        }
    }



    var dts = { deliveryBy: deliveryBy, mainCategory: mainCategory, category: category, inStock: inStock, highlyRated: highlyRated, priceRange: priceRange, PageNo: PageNo };
    $.ajax({
        type: 'POST',
        url: '/products-list.aspx/GetAllProductsByPagination',
        data: JSON.stringify(dts),
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (res) {
            var products = res.d;
            var listings = "";
            var pLength = "";
            if (products.Status == "Success") {
                $("#productListBindingSec").empty();
                $("#productListBindingSec").append(products.Products);
                BindPPage(200, parseInt(PageNo), products.TotalCount);
                var product_ = products.ItemList;

                if (product_ != "" && product_ != undefined && product_ != null) {

                    if (product_.length > 0) {
                        for (let i = 0; i < product_.length; i++) {
                            var itemArray = {
                                item_id: product_[i].item_id,
                                item_name: product_[i].item_name,
                                affiliation: product_[i].affiliation,
                                discount: product_[i].discount,
                                index: product_[i].index,
                                price: product_[i].price,
                                quantity: product_[i].quantity
                            };
                            itemlistArray.push(itemArray)
                        }
                    }



                    gtag("event", "view_item_list", {
                        item_list_id: "related_products",
                        item_list_name: "" + category + "",
                        items: itemlistArray
                    });
                }
                //var maxHeight = Math.max.apply(null, $(".post-item .post__title a").map(function () {
                //    return $(this).height();
                //}).get());
                //$(".post-item .post__title a").css("min-height", maxHeight);

            } else {
                $("#productListBindingSec").empty();
                $("#productListBindingSec").append("<h2 class='text-center w-100'>No Data Found!</h2>");
            }


        },
        error: function (err) {

            $("#productListBindingSec").empty();
            $("#productListBindingSec").append("<h2 class='text-center w-100'>No Data Found!</h2>");

        }
    });


};

function BindPPage(pageS, cPage, pCount) {
    var noOfPagesCreated = ~~(parseFloat(pCount) / parseInt(pageS));
    var isExtra = (parseFloat(pCount) % parseInt(pageS)) === 0 ? 0 : 1;

    noOfPagesCreated = noOfPagesCreated + isExtra;

    $(".pPagination").empty();

    var pagesss = "";

    var np = parseInt(cPage) % 5 === 0 ? (parseInt(cPage) / parseInt(5) - 1) : parseInt(cPage) / parseInt(5);
    var nearestNextP = (~~np + 1) * 5;
    var pLength = noOfPagesCreated < parseInt(nearestNextP) ? noOfPagesCreated : parseInt(nearestNextP);
    var startPage = (parseInt(nearestNextP) - 4);


    for (var i = startPage; i <= pLength; i++) {
        var act = i === parseInt(cPage) ? "current" : "";
        var activ = i === parseInt(cPage) ? "active" : "";
        var LastIndex = i === pLength ? "LastIndex" : "";
        pagesss += "<li class='page-item " + activ + "'><a class=' pPVClick " + act + " " + LastIndex + "' href='javascript:void(0);' id='pno_" + (i) + "'>" + (i) + "</a></li>";
    }
    if (noOfPagesCreated > pLength) {
        pagesss += "<li class='page-item'><a class=' pPVClick' href='javascript:void(0);' id='pno_" + (pLength + 1) + "'>...</a></li>";
        pagesss += "<li class='page-item'><a class='pPVClick LastIndex' href='javascript:void(0);' id='pno_" + (noOfPagesCreated) + "'>" + (noOfPagesCreated) + "</a></li>";
    }

    var prvPg = startPage === 1 ? 1 : startPage - 1;
    var nxtPg = noOfPagesCreated > pLength ? (pLength + 1) : pLength;

    if (noOfPagesCreated <= 5) {
        prvPg = parseInt(cPage) === 1 ? 1 : parseInt(cPage) - 1;
        nxtPg = parseInt(cPage) === pLength ? pLength : parseInt(cPage) + 1;
    }

    var dNonePrev = parseInt(cPage) === 1 ? "dNonePrev" : "";
    var dNoneNext = parseInt(cPage) === nxtPg ? "dNoneNext" : "";

    var pgnPrev = "<li class='page-item " + dNonePrev + "'><a id='pnon_" + prvPg + "' class=' prPVClick' href='javascript:void(0);' aria-label='Previous'><</a></li>";

    var pgnNext = "<li class='page-item " + dNoneNext + "'><a class=' nxPVClick ' href='javascript:void(0);' id='pnon_" + nxtPg + "' aria-label='Next'>></a></li>";


    $(".pPagination").append(pgnPrev + pagesss + pgnNext);

    var topOffset = $("#productListBindingSec").offset().top;
    $(document).scrollTop(topOffset - 150)
}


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