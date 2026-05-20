
$(document).ready(function () {
    BindAllBlogs();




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


    var PageNo = "1";
    if ($(".pPagination a").hasClass("current")) {
        PageNo = $(".pPagination .current").attr('id').split('_')[1];
    }

    var cat = GetUrlIndex1();




    var dts = { PageNo: PageNo, cat: cat };
    $.ajax({
        type: 'POST',
        url: '/blog-category.aspx/GetAllBlogsByPagination',
        data: JSON.stringify(dts),
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (res) {
            var products = res.d;
            if (products.Status == "Success") {
                $("#blogListBindingSec").empty();
                $("#blogListBindingSec").append(products.Products);
                BindPPage(16, parseInt(PageNo), products.TotalCount);

                //var maxHeight = Math.max.apply(null, $(".post-item .post__title a").map(function () {
                //    return $(this).height();
                //}).get());
                //$(".post-item .post__title a").css("min-height", maxHeight);

            } else {
                $("#blogListBindingSec").empty();
                $("#blogListBindingSec").append("<h2 class='text-center w-100'>No Data Found!</h2>");
            }


        },
        error: function (err) {
            $("#blogListBindingSec").empty();
            $("#blogListBindingSec").append("<h2 class='text-center w-100'>No Data Found!</h2>");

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

    var topOffset = $("#blogListBindingSec").offset().top;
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