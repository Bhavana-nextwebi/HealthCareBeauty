$(document).ready(function () {
    $('.lstChks').fSelect();
    if ($("#hiddPrice").val() == "Yes") {
        $(".idTabPrices").click();
    }
    if ($("#hiddFaq").val() == "Yes") {
        $(".idTabFaqs").click();
    }
    if ($("#hiddGallery").val() == "Yes") {
        $(".idTabGallery").click();
    }
    // 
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

    $('.deleteppItem').on('click', function () {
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

    $('.deletepfaqItem').on('click', function () {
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

    $('.deletepseoItem').on('click', function () {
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
                    url: "add-products.aspx/DeleteProductSeo",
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

    $('#btnSave2').on('click', function () {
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
        $.ajax({
            url: "product-images.ashx",
            type: "POST",
            data: data,
            contentType: false,
            processData: false,
            success: function (result) {
                if (result.split('|')[0] == "Success") {
                    const toast = swal.mixin({
                        toast: true,
                        position: 'top-end',
                        showConfirmButton: false,
                        timer: 3000,
                        padding: '2em'
                    });
                    toast({
                        type: 'success',
                        title: 'Uploaded successfully',
                        padding: '2em',
                    })
                    setTimeout(function () { window.location.href = "add-products.aspx?gid=1&id="+pid; }, 3000);
                }
                else if (result.split('|')[0] == "Permission") {
                    const toast = swal.mixin({
                        toast: true,
                        position: 'top-end',
                        showConfirmButton: false,
                        timer: 3000,
                        padding: '2em'
                    });
                    toast({
                        type: 'error',
                        title: 'Permission denied.',
                        padding: '2em',
                    })
                }
                else {
                    alert("error");
                    $('#btnSave1').empty();
                    $('#btnSave1').append("Upload");
                }
            },
            error: function (err) {
                $('#btnSave1').empty();
                $('#btnSave1').append("Upload");
                //alert(err.statusText)
            }
        });
    });
    $('.deletePImgItem').on('click', function () {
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
                    url: "add-products.aspx/Delete",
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

    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        $('.lstChks').fSelect();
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

        $('#btnSave12').on('click', function () {
            debugger;
            $('#btnSave1').empty();
            $('#btnSave1').append("Please wait...");
            //var pid = $("#pid").val();
            var fileUpload = $("#fileUp").get(0);
            var files = fileUpload.files;
            var data = new FormData();
            for (var i = 0; i < files.length; i++) {
                data.append(files[i].name, files[i]);
            }
            $.ajax({
                url: "product-images.ashx",
                type: "POST",
                data: data,
                contentType: false,
                processData: false,
                success: function (result) {
                    if (result.split('|')[0] == "Success") {
                        const toast = swal.mixin({
                            toast: true,
                            position: 'top-end',
                            showConfirmButton: false,
                            timer: 3000,
                            padding: '2em'
                        });
                        toast({
                            type: 'success',
                            title: 'Uploaded successfully',
                            padding: '2em',
                        })
                        setTimeout(function () { window.location.href = "add-products.aspx?id="+pid; }, 3000);
                    }
                    else if (result.split('|')[0] == "Permission") {
                        const toast = swal.mixin({
                            toast: true,
                            position: 'top-end',
                            showConfirmButton: false,
                            timer: 3000,
                            padding: '2em'
                        });
                        toast({
                            type: 'error',
                            title: 'Permission denied.',
                            padding: '2em',
                        })
                    }
                    else {
                        alert("error");
                        $('#btnSave1').empty();
                        $('#btnSave1').append("Upload");
                    }
                },
                error: function (err) {
                    $('#btnSave1').empty();
                    $('#btnSave1').append("Upload");
                    //alert(err.statusText)
                }
            });
        });
        $('.deletePImgItem').on('click', function () {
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
                        url: "add-products.aspx/Delete",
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

        $('.deleteppItem').on('click', function () {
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
        $('.deletepfaqItem').on('click', function () {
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
    }
});