
$(document).ready(function () {
    $('.lstChks').fSelect();
    $('.bs-tooltip').tooltip();
    $(".txtProdName").change(function () {
        $(".txtURL").val($(".txtProdName").val().toLowerCase().replace(/\./g, '').replace(/\//g, '').replace(/\\/g, '').replace(/\*/g, '').replace(/\?/g, '').replace(/\~/g, '').replace(/\ /g, '-'));
    });
    $(".textcount1").on('keyup', function (event) {
        var elem = $(this);
        var tps = elem.attr("data-id");
        var len = elem.val().length;
        elem.siblings('span').text("Character count : " + len);
        if (tps === "Title") {
            if (len > 60) {
                elem.siblings('span').css("color", "red");
            }
            else {
                elem.siblings('span').css("color", "green");
            }
        }
        else if (tps === "MetaDesc") {
            if (len > 160) {
                elem.siblings('span').css("color", "red");
            }
            else {
                elem.siblings('span').css("color", "green");
            }
        }
    });

    $(document.body).on("click", '#btnPrice', function () {
        var elem = $(this);
        elem.text("Please Wait...");
        const toast = swal.mixin({
            toast: true,
            position: 'top-end',
            showConfirmButton: false,
            timer: 3000,
            padding: '2em'
        });
        var pid = elem.attr('data-pid');
        var pr_id = elem.attr('data-id') === "" ? "" : elem.attr('data-id');
        var s = elem.attr('data-id') === "" ? "0" : "1";
        var ps = $(".txtProductSize").val();
        var sd = $(".txtSizeDesc").val();
        var ap = $(".txtActualPrice").val();
        var dp = $(".txtSellingPrice").val();
        if (ps !== "" && sd !== "" && ap !== "" && dp !== "") {
            $.ajax({
                type: 'POST',
                url: "add-products.aspx/SaveProductPrice",
                data: "{pid: '" + pid + "',ps: '" + ps + "',sd: '" + sd + "',ap: '" + ap + "',dp: '" + dp + "',s: '" + s + "', pr_id:'" + pr_id + "'}",
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (data2) {
                    if (data2.d.toString() == "Success") {
                        toast({
                            type: 'success',
                            title: 'Saved successfully',
                            padding: '2em',
                        });
                        BindProductPrices($("#pid").val());
                        elem.text(elem.attr('data-id') === "" ? "Save" : "Update");
                    }
                    else if (data2.d.toString() == "Permission") {
                        toast({
                            type: 'error',
                            title: 'Permission denied. Please contact to your administrator',
                            padding: '2em',
                        });
                        elem.text(elem.attr('data-id') === "" ? "Save" : "Update");

                    }
                    else {
                        toast({
                            type: 'error',
                            title: 'There is some problem now.',
                            padding: '2em',
                        });
                        elem.text(elem.attr('data-id') === "" ? "Save" : "Update");
                    }
                }
            });
        }
        else {
            toast({
                type: 'error',
                title: 'Fill all the mandatory fields.',
                padding: '2em',
            });
            elem.text(elem.attr('data-id') === "" ? "Save" : "Update");
        }

    });

    $(document.body).on("click", ".editPrice", function (e) {
        var elem = $(this);
        var id = elem.attr("data-id");
        BindEditProductPrice(id);
    });

    $(document.body).on("click", "#btnPriceCancel", function (e) {
        ClearPrices();
    });

    $(document.body).on("click", ".deleteppItem", function (e) {
        var elem = $(this);
        var id = $(this).attr('data-id');
        swal({
            title: 'Are you sure to delete?',
            text: "You won't be able to revert this!",
            type: 'question',
            showCancelButton: true,
            confirmButtonText: 'Delete',
            padding: '2em'
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    type: 'POST',
                    url: "add-products.aspx/DeleteProductPrices",
                    data: "{id: '" + id + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Success") {
                            swal(
                                'Deleted!',
                                'Price has been deleted.',
                                'success'
                            );
                            elem.parent().parent().remove();
                        }
                        else if (data2.d.toString() == "Permission") {
                            swal(
                                'Error !',
                                'Permission denied. Please contact to your administrator',
                                'error'
                            );
                        }
                        else {
                            swal(
                                'Error !',
                                'There is some problem now.',
                                'error'
                            );
                        }
                    }
                });

            }
        })
    });

    $(document.body).on("click", '#btnFAQ', function () {
        var elem = $(this);
        elem.text("Please Wait...");
        const toast = swal.mixin({
            toast: true,
            position: 'top-end',
            showConfirmButton: false,
            timer: 3000,
            padding: '2em'
        });

        var pid = elem.attr('data-id') === "" ? $("#pid").val() : elem.attr('data-id');
        var s = elem.attr('data-id') === "" ? "0" : "1";
        var q = $(".txtQues").val();
        var a = $(".txtAnswer").val();
        if (q !== "" && a !== "") {
            var dat = { pid: pid, q: q, a: a, s: s };
            $.ajax({
                type: 'POST',
                url: "add-products.aspx/SaveFAQs",
                data: JSON.stringify(dat),
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (data2) {
                    if (data2.d.toString() == "Success") {
                        toast({
                            type: 'success',
                            title: 'Saved successfully',
                            padding: '2em',
                        });
                        if (elem.attr('data-id') === "") {
                            $(".txtQues").val("");
                            $(".txtAnswer").val("");
                        }
                        BindProductFAQs($("#pid").val());
                        elem.text(elem.attr('data-id') === "" ? "Save" : "Update");
                    }
                    else if (data2.d.toString() == "Permission") {
                        toast({
                            type: 'error',
                            title: 'Permission denied. Please contact to your administrator',
                            padding: '2em',
                        });

                        elem.text(elem.attr('data-id') === "" ? "Save" : "Update");
                    }
                    else {
                        toast({
                            type: 'error',
                            title: 'There is some problem now.',
                            padding: '2em',
                        });
                        elem.text(elem.attr('data-id') === "" ? "Save" : "Update");
                    }
                }
            });
        }
        else {
            toast({
                type: 'error',
                title: 'Fill all the mandatory fields.',
                padding: '2em',
            });
            elem.text(elem.attr('data-id') === "" ? "Save" : "Update");
        }

    });

    $(document.body).on("click", ".editFaq", function (e) {
        var elem = $(this);
        var id = elem.attr("data-id");
        BindEditProductFAQs(id);
    });

    $(document.body).on("click", "#btnFAQCancel", function (e) {
        ClearFAQs();
    });

    $(document.body).on("click", ".deletepfaqItem", function (e) {
        var elem = $(this);
        var id = $(this).attr('data-id');
        swal({
            title: 'Are you sure to delete?',
            text: "You won't be able to revert this!",
            type: 'question',
            showCancelButton: true,
            confirmButtonText: 'Delete',
            padding: '2em'
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    type: 'POST',
                    url: "add-products.aspx/DeleteProductFaqs",
                    data: "{id: '" + id + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Success") {
                            swal(
                                'Deleted!',
                                'Your file has been deleted.',
                                'success'
                            );
                            elem.parent().parent().remove();
                        }
                        else if (data2.d.toString() == "Permission") {
                            swal(
                                'Error !',
                                'Permission denied. Please contact to your administrator',
                                'error'
                            );
                        }
                        else {
                            swal(
                                'Error !',
                                'There is some problem now.',
                                'error'
                            );
                        }
                    }
                });

            }
        })
    });

    $('#btnSave1').on('click', function () {
        var elem1 = $('#btnSave1');
        $('#btnSave1').empty();
        $('#btnSave1').append("Please wait...");
        var pid = $("#pid").val();
        var fileUpload = $("#fileUp").get(0);
        var files = fileUpload.files;
        var data = new FormData();
        for (var i = 0; i < files.length; i++) {
            data.append(files[i].name, files[i]);
        }
        data.append("pid", pid);

        const toast = swal.mixin({
            toast: true,
            position: 'top-end',
            showConfirmButton: false,
            timer: 3000,
            padding: '2em'
        });


        $.ajax({
            url: "product-images.ashx",
            type: "POST",
            data: data,
            contentType: false,
            processData: false,
            success: function (result) {

                if (result.split('|')[0] == "Success") {

                    toast({
                        type: 'success',
                        title: 'Uploaded successfully',
                        padding: '2em',
                    });
                    BindGalleryImages(pid);
                    elem1.empty();
                    elem1.append("Upload");
                }
                else if (result.split('|')[0] == "Permission") {
                    toast({
                        type: 'error',
                        title: 'Access denied, Please contact to administrator',
                        padding: '2em',
                    });
                    elem1.empty();
                    elem1.append("Upload");
                }
                else {
                    toast({
                        type: 'error',
                        title: 'There is some problem now. Please try after some time',
                        padding: '2em',
                    });
                    elem1.empty();
                    elem1.append("Upload");
                }
            },
            error: function (err) {

                const toast = swal.mixin({
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    padding: '2em'
                });
                toast({
                    type: 'error',
                    title: 'There is some problem now. Please try after some time',
                    padding: '2em',
                });
                elem1.empty();
                elem1.append("Upload");
                //alert(err.statusText)
            }
        });
    });

    $(document.body).on('click', '.deleteGalleryItem', function () {
        var elem = $(this);
        var id = $(this).attr('data-id');
        swal({
            title: 'Are you sure to delete?',
            text: "You won't be able to revert this!",
            type: 'question',
            showCancelButton: true,
            confirmButtonText: 'Delete',
            padding: '2em'
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    type: 'POST',
                    url: "add-products.aspx/DeleteGallery",
                    data: "{id: '" + id + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Success") {
                            swal(
                                'Deleted!',
                                'Your file has been deleted.',
                                'success'
                            );
                            BindGalleryImages($("#pid").val());
                        }
                        else if (data2.d.toString() == "Permission") {
                            swal(
                                'Error !',
                                'Permission denied. Please contact to your administrator',
                                'error'
                            );
                        }
                        else {
                            swal(
                                'Error !',
                                'There is some problem now.',
                                'error'
                            );
                        }
                    }
                });
            }
        });
    });

    $('#btnSaveResource').on('click', function () {
        var elem1 = $('#btnSaveResource');
        $('#btnSaveResource').empty();
        $('#btnSaveResource').append("Please wait...");
        var pid = $("#pid").val();
        var fileUpload = $("#fileUp2").get(0);
        var files = fileUpload.files;
        var data = new FormData();
        for (var i = 0; i < files.length; i++) {
            data.append(files[i].name, files[i]);
        }
        data.append("pid", pid);

        const toast = swal.mixin({
            toast: true,
            position: 'top-end',
            showConfirmButton: false,
            timer: 3000,
            padding: '2em'
        });


        $.ajax({
            url: "product-resource.ashx",
            type: "POST",
            data: data,
            contentType: false,
            processData: false,
            success: function (result) {

                if (result.split('|')[0] == "Success") {

                    toast({
                        type: 'success',
                        title: 'Uploaded successfully',
                        padding: '2em',
                    });
                    BindResources(pid);
                    elem1.empty();
                    elem1.append("Upload");
                }
                else if (result.split('|')[0] == "Permission") {
                    toast({
                        type: 'error',
                        title: 'Access denied, Please contact to administrator',
                        padding: '2em',
                    });
                    elem1.empty();
                    elem1.append("Upload");
                }
                else {
                    toast({
                        type: 'error',
                        title: 'There is some problem now. Please try after some time',
                        padding: '2em',
                    });
                    elem1.empty();
                    elem1.append("Upload");
                }
            },
            error: function (err) {

                const toast = swal.mixin({
                    toast: true,
                    position: 'top-end',
                    showConfirmButton: false,
                    timer: 3000,
                    padding: '2em'
                });
                toast({
                    type: 'error',
                    title: 'There is some problem now. Please try after some time',
                    padding: '2em',
                });
                elem1.empty();
                elem1.append("Upload");
                //alert(err.statusText)
            }
        });
    });

    $(document.body).on('click', '.deleteResourceItem', function () {
        var elem = $(this);
        var id = $(this).attr('data-id');
        swal({
            title: 'Are you sure to delete?',
            text: "You won't be able to revert this!",
            type: 'question',
            showCancelButton: true,
            confirmButtonText: 'Delete',
            padding: '2em'
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    type: 'POST',
                    url: "add-products.aspx/DeleteResource",
                    data: "{id: '" + id + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        if (data2.d.toString() == "Success") {
                            swal(
                                'Deleted!',
                                'Your file has been deleted.',
                                'success'
                            );
                            BindResources($("#pid").val());
                        }
                        else if (data2.d.toString() == "Permission") {
                            swal(
                                'Error !',
                                'Permission denied. Please contact to your administrator',
                                'error'
                            );
                        }
                        else {
                            swal(
                                'Error !',
                                'There is some problem now.',
                                'error'
                            );
                        }
                    }
                });
            }
        });
    });

    $("#UpdateImgOrder").click(function (e) {
        var product = "";
        var elem = $(this);
        elem.val("Please wait...")
        e.preventDefault();
        $.each($('#left-defaults').find('li'), function () {
            if (product == "") {
                product = product + $(this).attr("data-id");
            }
            else {
                product = product + "|" + $(this).attr("data-id");
            }
        });

        ArrengeCategory(product);

    });

    $(".idTabPrices").click(function () {
        BindProductPrices($("#pid").val());
    });
    $(".idTabFaqs").click(function () {
        BindProductFAQs($("#pid").val());
    });
    $(".idRelResources").click(function () {
        BindResources($("#pid").val());
    });
    $(".idTabGallery").click(function () {
        BindGalleryImages($("#pid").val());
    });

    $(document.body).on('click', '.copyResourceItem', function () {
        var elem = $(this);
        var $temp = $("<input>");
        $("body").append($temp);
        $temp.val(elem.attr("data-url")).select();
        document.execCommand("copy");
        $temp.remove();
        const toast = swal.mixin({
            toast: true,
            position: 'top-end',
            showConfirmButton: false,
            timer: 3000,
            padding: '2em'
        });
        toast({
            type: 'success',
            title: 'Copied Image Url',
            padding: '2em',
        });
    });


    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        $('.lstChks').fSelect();
        $('.bs-tooltip').tooltip();
        $(".txtProdName").change(function () {
            $(".txtURL").val($(".txtProdName").val().toLowerCase().replace(/\./g, '').replace(/\//g, '').replace(/\\/g, '').replace(/\*/g, '').replace(/\?/g, '').replace(/\~/g, '').replace(/\ /g, '-'));
        });
        $(".textcount1").on('keyup', function (event) {
            var elem = $(this);
            var tps = elem.attr("data-id");
            var len = elem.val().length;
            elem.siblings('span').text("Character count : " + len);
            if (tps === "Title") {
                if (len > 60) {
                    elem.siblings('span').css("color", "red");
                }
                else {
                    elem.siblings('span').css("color", "green");
                }
            }
            else if (tps === "MetaDesc") {
                if (len > 160) {
                    elem.siblings('span').css("color", "red");
                }
                else {
                    elem.siblings('span').css("color", "green");
                }
            }
        });
        $('.summernote').summernote({
            height: 200
        });
    };
});

function BindGalleryImages(id) {
    $.ajax({
        type: 'POST',
        url: "add-products.aspx/GetProductGalleries",
        data: "{id: '" + id + "'}",
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (data2) {
            var lnt = data2.d;
            var strL = "";
            var str = "";
            for (var i = 0; i < lnt.length; i++) {
                var del = "";
                del += "<a href='javascript:void(0);' class='bs-tooltip deleteGalleryItem' style='color:#fff;margin-right:10px;' data-id='" + lnt[i].Id + "' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>";
                del += "<svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>";

                var cop = "";
                cop += "<a href='javascript:void(0);' class='bs-tooltip copyResourceItem' style='color:#fff;' data-url='https://www.healthcarebeauty.in/" + lnt[i].Images + "' data-id='" + lnt[i].Id + "' data-toggle='tooltip' data-placement='top' title='' data-original-title='Copy Link'>";
                cop += "<svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-copy'><rect x='9' y='9' width='13' height='13' rx='2' ry='2'></rect><path d='M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1'></path></svg></a>";



                str = str + "<li data-id='" + lnt[i].Id + "' class='ui-state-default media  d-md-flex d-block text-sm-left text-center col-md-3'><div class='maindiv'><img src='/" + lnt[i].Images + "' class='img-responsive' style='max-width:100%;' /><div><span>" + del + " " + cop + "</span></div></div></li>";

            }
            $("#left-defaults").html(str);

            if (lnt.length > 0) {
                $("#galleryImages").empty();
                $("#galleryImages").append(strL);
            }
            else {
                $("#galleryImages").empty();
            }
        }
    });
}

function BindResources(id) {
    $.ajax({
        type: 'POST',
        url: "add-products.aspx/GetProductResources",
        data: "{id: '" + id + "'}",
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (data2) {
            var lnt = data2.d;
            var strL = "";
            var str = "";
            for (var i = 0; i < lnt.length; i++) {
                var del = "";
                del += "<a href='javascript:void(0);' class='bs-tooltip deleteResourceItem' style='color:#fff;margin-right:10px;' data-id='" + lnt[i].Id + "' data-toggle='tooltip' data-placement='top' title='' data-original-title='Delete'>";
                del += "<svg xmlns='http://www.w3.org/2000/svg' width='20' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-trash-2'><polyline points='3 6 5 6 21 6'></polyline><path d='M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2'></path><line x1='10' y1='11' x2='10' y2='17'></line><line x1='14' y1='11' x2='14' y2='17'></line></svg></a>";

                var cop = "";
                cop += "<a href='javascript:void(0);' class='bs-tooltip copyResourceItem' style='color:#fff;' data-url='https://www.healthcarebeauty.in/" + lnt[i].Images + "' data-id='" + lnt[i].Id + "' data-toggle='tooltip' data-placement='top' title='' data-original-title='Copy Link'>";
                cop += "<svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-copy'><rect x='9' y='9' width='13' height='13' rx='2' ry='2'></rect><path d='M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1'></path></svg></a>";


                str = str + "<li data-id='" + lnt[i].Id + "' class='ui-state-default media  d-md-flex d-block text-sm-left text-center col-md-3'><div class='maindiv'><img src='/" + lnt[i].Images + "' class='img-responsive' style='max-width:100%;' /><div><span>" + del + "&nbsp;" + cop + "</span></div></div></li>";

            }
            $("#left-defaults1").html(str);


        }
    });
}

function BindProductFAQs(id) {
    $.ajax({
        type: 'POST',
        url: "add-products.aspx/GetAllProductsFaqs",
        data: "{pid: '" + id + "'}",
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (data2) {
            var lnt = data2.d;
            $("#faqBody").empty();
            $("#faqBody").append(lnt);
        }
    });
}

function BindProductPrices(id) {
    $.ajax({
        type: 'POST',
        url: "add-products.aspx/GetEditedProductPrices",
        data: "{id: '" + id + "'}",
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (data2) {
            var lnt = data2.d;
            $("#priceBody").empty();
            $("#priceBody").append(lnt);
        }
    });
}

function BindEditProductFAQs(id) {
    $.ajax({
        type: 'POST',
        url: "add-products.aspx/GetEditedFAQs",
        data: "{id: '" + id + "'}",
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (data2) {
            var lnt = data2.d;
            if (lnt !== null) {
                $(".txtQues").val(data2.d.Question);
                $(".txtAnswer").val(data2.d.Answer);
                $("#btnFAQ").attr("data-id", data2.d.Id);
                $("#btnFAQ").attr("data-pid", data2.d.Pid);
                $("#btnFAQ").text("Update");
                $("#btnFAQCancel").css("display", "inline-block");

            }
        }
    });
}

function BindEditProductPrice(id) {
    $.ajax({
        type: 'POST',
        url: "add-products.aspx/GetEditedPrices",
        data: "{id: '" + id + "'}",
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        async: false,
        success: function (data2) {
            var lnt = data2.d;
            if (lnt !== null) {
                $(".txtProductSize").val(lnt.ProductSize);
                $(".txtSizeDesc").val(lnt.SizeDesc);
                $(".txtActualPrice").val(lnt.ActualPrice);
                $(".txtSellingPrice").val(lnt.DiscountPrice);
                $("#btnPrice").attr("data-id", lnt.Id);
                $("#btnPrice").attr("data-pid", lnt.Pid);
                $("#btnPrice").text("Update");
                $("#btnPriceCancel").css("display", "inline-block");
            }
        }
    });
}

function ArrengeCategory(product) {

    var parameter = { "package": product };
    $.ajax({
        type: 'POST',
        url: "add-products.aspx/ImageOrderUpdate",
        data: JSON.stringify(parameter),
        contentType: 'application/json; charset=utf-8',
        dataType: "json",
        success: function (data) {
            if (data.d == 0) {
                $("#UpdateImgOrder").val("Update Gallery Order");
                alert("Image Arraged Successfully");
                BindGalleryImages($("#pid").val());
            }
            else {
                alert("Something went wrong ! please try again later ..");
                $("#UpdateImgOrder").val("Update Gallery Order");
            }
        },
        error: function (error) {
            alert('error; ' + eval(error));
            $("#UpdateImgOrder").val("Update Order");
        }

    });
}

function ClearPrices() {
    $(".txtProductSize").val("");
    $(".txtSizeDesc").val("");
    $(".txtActualPrice").val("");
    $(".txtSellingPrice").val("");
    $("#btnPrice").attr("data-id", "");
    $("#btnPrice").text("Save");
    $("#btnPriceCancel").css("display", "none");
}

function ClearFAQs() {
    $(".txtQues").val("");
    $(".txtAnswer").val("");
    $("#btnFAQ").attr("data-id", "");
    $("#btnFAQ").text("Save");
    $("#btnFAQCancel").css("display", "none");
}