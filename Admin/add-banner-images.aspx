<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="add-banner-images.aspx.cs" Inherits="add_banner_images" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .custom-file-container__image-preview {
            margin-top: 0px;
            margin-bottom: 0px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container">
        <div class="row">
            <div class="col-lg-6 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Upload Banner Images </h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="custom-file-container" data-upload-id="mySecondImage">
                                    <label>Upload (Select Multiple) <a href="javascript:void(0)" class="custom-file-container__image-clear" title="Clear Image">x</a></label>
                                    <label class="custom-file-container__custom-file">
                                        <input type="file" class="custom-file-container__custom-file__custom-file-input" id="fileUp" multiple>
                                        <input type="hidden" name="MAX_FILE_SIZE" value="10485760" />
                                        <span class="custom-file-container__custom-file__custom-file-control"></span>
                                    </label>
                                    <span>.png, .jpeg, .jpg, .gif formats are required, Image Size Should be 1349*400 px</span>
                                    <div class="custom-file-container__image-preview"></div>
                                </div>
                            </div>
                            <div class="col-lg-5">
                                <a id="btnSave" class="btn btn-primary" style="margin-top: 35px;">Upload</a>
<%--                                <input type="hidden" id="pid" value="<%=strAddedBy %>" />--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-lg-6 layout-top-spacing">
                <div class="statbox widget box box-shadow">

                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 mt-4">
                                    <table class="table table-hover" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Image</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%=strImages %>
                                        </tbody>

                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
        </div>
    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function ()
        {
            $('#btnSave').on('click', function ()
            {
                debugger;
                $('#btnSave').empty();
                $('#btnSave').append("Please wait...");
                //var pid = $("#pid").val();
                var fileUpload = $("#fileUp").get(0);
                var files = fileUpload.files;
                var data = new FormData();
                for (var i = 0; i < files.length; i++)
                {
                    data.append(files[i].name, files[i]);
                }
                $.ajax({
                    url: "Banner-Images.ashx",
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
                            setTimeout(function () { window.location.href = "add-banner-images.aspx"; }, 3000);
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
                            $('#btnSave').empty();
                            $('#btnSave').append("Upload");
                        }
                    },
                    error: function (err) {
                        $('#btnSave').empty();
                        $('#btnSave').append("Upload");
                        //alert(err.statusText)
                    }
                });
            });
            $('.deleteItem').on('click', function () {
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
                            url: "add-banner-images.aspx/Delete",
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
        });
    </script>
</asp:Content>