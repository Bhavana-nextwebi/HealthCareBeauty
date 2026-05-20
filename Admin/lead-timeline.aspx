<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="lead-timeline.aspx.cs" Inherits="Admin_lead_timeline" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .widget-activity-three .mt-container {
            height: auto;
        }

        .links {
            font-weight: 700;
            color: #079ff7;
        }

        .note-editor {
            border: 1px solid #e0e0e0;
            min-height: 60px;
            padding: 10px;
        }

        .note-editable {
            min-height: 60px;
        }

        .timecolor {
            color: #1b55e2 !important;
            font-size: 12px !important;
            font-weight: 700 !important;
        }

        .note-popover {
            display: none;
        }

        .updatedby {
            color: #1b55e2 !important;
            font-weight: 700 !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row layout-top-spacing">

            <div class="col-xl-12 col-lg-12 col-md-12 col-sm-12 col-12 layout-spacing">
                <div class="widget widget-activity-three">

                    <div class="widget-heading">
                        <div class="row  col-12">
                            <div class="col-md-6">
                                <h5 class="">Lead Timeline - <b><%=strUserName %> <%=strStatus %></b></h5>
                            </div>
                            <div class="col-md-6 text-right">
                                <a href="contact-request.aspx" style="margin: 5px;" class="btn btn-info">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-arrow-left-circle">
                                        <circle cx="12" cy="12" r="10"></circle><polyline points="12 8 8 12 12 16"></polyline><line x1="16" y1="12" x2="8" y2="12"></line></svg></a>


                                <a data-toggle='modal' data-target='#exampleSendMail' style="margin: 5px;" class="btn btn-warning viewMailDocs">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-mail">
                                        <path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"></path><polyline points="22,6 12,13 2,6"></polyline></svg></a>
                                <a data-toggle='modal' data-target='#exampleModalCenter' style="margin: 5px;" class='btn btn-primary'>Update Status</a>
                                <a id="closeLead" class="btn btn-success" style="margin: 5px;">Close Lead</a>
                            </div>
                        </div>

                    </div>
                    <div class="widget-content">
                        <div class="row  col-12">
                            <div class="col-md-6">
                                <b>City  : <%=strCity %></b><br />
                                <b>Phone : <%=strPhone %></b><br />
                                <b>Email : <%=strEmail %></b><br />
                                <b>Source : <%=strSource %></b><br />
                                <b>Message : <%=strMessage %></b>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content">
                        <div class="mt-container mx-auto ps ps--active-y">
                            <div class="timeline-line">
                                <%=strLeadUpdate %>
                                <%--<div class='item-timeline timeline-new'>
                                    <div class='t-dot' data-original-title='' title=''>
                                        <div class='t-primary'>
                                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-check'>
                                                <polyline points='20 6 9 17 4 12'></polyline></svg>
                                        </div>
                                    </div>
                                    <div class='t-content'>
                                        <div class='t-uppercontent'>
                                            <h5>Logs</h5>
                                            <span class=''>27 Feb, 2020</span>
                                        </div>
                                        <p><span>Updated</span> Server Logs</p>
                                        <div class='tags'>
                                            <div class='badge badge-primary'>Logs</div>
                                            <div class='badge badge-success'>CPanel</div>
                                            <div class='badge badge-warning'>Update</div>
                                        </div>
                                    </div>
                                </div>

                                <div class="item-timeline timeline-new">
                                    <div class="t-dot" data-original-title="" title="">
                                        <div class="t-success">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-mail">
                                                <path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"></path><polyline points="22,6 12,13 2,6"></polyline></svg>
                                        </div>
                                    </div>
                                    <div class="t-content">
                                        <div class="t-uppercontent">
                                            <h5>Mail</h5>
                                            <span class="">28 Feb, 2020</span>
                                        </div>
                                        <p>Send Mail to <a href="javascript:void(0);">HR</a> and <a href="javascript:void(0);">Admin</a></p>
                                        <div class="tags">
                                            <div class="badge badge-primary">Admin</div>
                                            <div class="badge badge-success">HR</div>
                                            <div class="badge badge-warning">Mail</div>
                                        </div>
                                    </div>
                                </div>

                                <div class="item-timeline timeline-new">
                                    <div class="t-dot" data-original-title="" title="">
                                        <div class="t-danger">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-check">
                                                <polyline points="20 6 9 17 4 12"></polyline></svg>
                                        </div>
                                    </div>
                                    <div class="t-content">
                                        <div class="t-uppercontent">
                                            <h5>Task Completed</h5>
                                            <span class="">01 Mar, 2020</span>
                                        </div>
                                        <p>Backup <span>Files EOD</span></p>
                                        <div class="tags">
                                            <div class="badge badge-primary">Backup</div>
                                            <div class="badge badge-success">EOD</div>
                                        </div>
                                    </div>
                                </div>

                                <div class="item-timeline timeline-new">
                                    <div class="t-dot" data-original-title="" title="">
                                        <div class="t-warning">
                                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-file'>
                                                <path d='M13 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9z'></path><polyline points='13 2 13 9 20 9'></polyline></svg>
                                        </div>
                                    </div>
                                    <div class="t-content">
                                        <div class="t-uppercontent">
                                            <h5>Collect Docs</h5>
                                            <span class="">10 Mar, 2020</span>
                                        </div>
                                        <p>Collected documents from <a href="javascript:void(0);">Sara</a></p>
                                        <div class="tags">
                                            <div class="badge badge-success">Collect</div>
                                            <div class="badge badge-warning">Docs</div>
                                        </div>
                                    </div>
                                </div>

                                <div class="item-timeline timeline-new">
                                    <div class="t-dot" data-original-title="" title="">
                                        <div class="t-dark">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-server">
                                                <rect x="2" y="2" width="20" height="8" rx="2" ry="2"></rect><rect x="2" y="14" width="20" height="8" rx="2" ry="2"></rect><line x1="6" y1="6" x2="6" y2="6"></line><line x1="6" y1="18" x2="6" y2="18"></line></svg>
                                        </div>
                                    </div>
                                    <div class="t-content">
                                        <div class="t-uppercontent">
                                            <h5>Reboot</h5>
                                            <span class="">06 Apr, 2020</span>
                                        </div>
                                        <p>Server rebooted successfully</p>
                                        <div class="tags">
                                            <div class="badge badge-warning">Reboot</div>
                                            <div class="badge badge-primary">Server</div>
                                        </div>
                                    </div>
                                </div>--%>
                            </div>
                            <%--  <div class="ps__rail-x" style="left: 0px; bottom: -130px;">
                                <div class="ps__thumb-x" tabindex="0" style="left: 0px; width: 0px;"></div>
                            </div>
                            <div class="ps__rail-y" style="top: 130px; height: 325px; right: 0px;">
                                <div class="ps__thumb-y" tabindex="0" style="top: 93px; height: 232px;"></div>
                            </div>--%>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="modal fade bd-example-modal-lg" id="exampleSendMail" tabindex="-1" role="dialog" aria-labelledby="addContactModalTitle" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="exampleSendMailTitle2">Send Mail To - <%=strUserName %></h5>
                    <button type="button" class="close clearMaildocs" data-dismiss="modal" aria-label="Close">
                        <svg aria-hidden="true" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-x">
                            <line x1="18" y1="6" x2="6" y2="18"></line><line x1="6" y1="6" x2="18" y2="18"></line></svg>
                    </button>
                </div>
                <div class="modal-body">

                    <div class="row mb-2">
                        <div class="col-md-12">
                            <label>Mail Body : </label>
                            <textarea id="txtMailContent" class="form-control summernote" placeholder="Enter mail comments here" rows="5"></textarea>
                        </div>
                    </div>
                    <div class="row" id="divUpload2">
                        <div class="col-lg-12">
                            <div class="custom-file-container" data-upload-id="mySecondImage">
                                <label>Upload (Select Multiple) <a href="javascript:void(0)" class="custom-file-container__image-clear" title="Clear Image">x</a></label>
                                <label class="custom-file-container__custom-file">
                                    <input type="file" class="custom-file-container__custom-file__custom-file-input" id="fileUp2" multiple>
                                    <input type="hidden" name="MAX_FILE_SIZE" value="10485760" />
                                    <span class="custom-file-container__custom-file__custom-file-control"></span>
                                </label>

                                <div class="custom-file-container__image-preview"></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <a id="btnSendMail" class="float-left btn btn-success">Send Mail</a>
                    <button class="btn btn-outline-primary clearMaildocs" data-dismiss="modal"><i class="flaticon-delete-1"></i>Close</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal fade bd-example-modal-lg" id="exampleModalCenter2" tabindex="-1" role="dialog" aria-labelledby="addContactModalTitle" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="exampleModalCenterTitle2">View Uploaded Documents - <%=strUserName %></h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <svg aria-hidden="true" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-x">
                            <line x1="18" y1="6" x2="6" y2="18"></line><line x1="6" y1="6" x2="18" y2="18"></line></svg>
                    </button>
                </div>
                <div class="modal-body">
                    <span class="close" data-dismiss="modal">×</span>
                    <div class="widget-content widget-content-area mb-2 divDocs">
                    </div>

                </div>
                <div class="modal-footer">
                    <button class="btn btn-outline-primary" data-dismiss="modal"><i class="flaticon-delete-1"></i>Close</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal fade bd-example-modal-xl" id="exampleModalCenter" tabindex="-1" role="dialog" aria-labelledby="addContactModalTitle" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-xl" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="exampleModalCenterTitle">Update Status</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <svg aria-hidden="true" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-x">
                            <line x1="18" y1="6" x2="6" y2="18"></line><line x1="6" y1="6" x2="18" y2="18"></line></svg>
                    </button>
                </div>
                <div class="modal-body">
                    <span class="close" data-dismiss="modal">×</span>
                    <div class="widget-content widget-content-area mb-2">
                        <div class="row mb-2">
                            <div class="col-md-3">
                                <select id="ddlType" class="form-control">
                                    <option value="Comment">Comment</option>
                                    <option value="Upload">Comments and Upload</option>
                                </select>
                            </div>
                            <div class="col-md-3">
                                <select id="ddlStatus" class="form-control">
                                    <option value="">Select Status</option>
                                    <option value="In Process">In Process</option>
                                    <option value="Closed">Closed</option>
                                    <option value="Not Closed">Not Closed</option>
                                </select>
                            </div>
                            <div class="col-md-3">
                                <input type="text" id="txtRecall" class="form-control datepicker" placeholder="Recall date" />
                            </div>
                              <div class="col-md-3">
                                <input type="text" id="txtRecallT" class="form-control timepicker" placeholder="Recall Time" />
                            </div>
                        </div>
                        <div class="row mb-2">
                            <div class="col-md-12">
                                <label>Comments : </label>
                                <textarea id="txtComments" class="form-control" placeholder="Enter comments here" rows="5"></textarea>
                            </div>
                        </div>
                        <div class="row" id="divUpload" style="display: none;">
                            <div class="col-lg-12">
                                <div class="custom-file-container" data-upload-id="my3rdImage">
                                    <label>Upload (Select Multiple) <a href="javascript:void(0)" class="custom-file-container__image-clear" title="Clear Image">x</a></label>
                                    <label class="custom-file-container__custom-file">
                                        <input type="file" class="custom-file-container__custom-file__custom-file-input" id="fileUp" multiple>
                                        <input type="hidden" name="MAX_FILE_SIZE" value="10485760" />
                                        <span class="custom-file-container__custom-file__custom-file-control"></span>
                                    </label>

                                    <div class="custom-file-container__image-preview"></div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">

                    <a id="btnSave" class="changeStatus float-left btn btn-success">Save</a>
                    <button class="btn btn-outline-primary" data-dismiss="modal"><i class="flaticon-delete-1"></i>Discard</button>
                </div>
            </div>
        </div>
    </div>
    <input type="hidden" id="lid" value="<%=Request.QueryString["id"] %>" />
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $("#ddlType").change(function () {
                var val = $("#ddlType").val();
                if (val === "Upload") {
                    $("#divUpload").css("display", "block");
                }
                else {
                    $("#divUpload").css("display", "none");
                }
            });


            $('#btnSave').on('click', function () {
                $('#btnSave').empty();
                $('#btnSave').append("Please wait...");
                var lid = $("#lid").val();
                var cmts = $("#txtComments").val();
                var recall = $("#txtRecall").val();
                var recallT = $("#txtRecallR").val();
                var tp = $("#ddlType").val();
                var sts = $("#ddlStatus").val();
                var email = "0";
                var fileUpload = $("#fileUp").get(0);
                var files = fileUpload.files;

                var data = new FormData();
                for (var i = 0; i < files.length; i++) {
                    data.append(files[i].name, files[i]);
                }
                data.append("tp", tp);
                data.append("email", email);
                data.append("lid", lid);
                data.append("cmts", cmts);
                data.append("sts", sts);
                data.append("recall", recall);
                data.append("recallT", recallT);
                $.ajax({
                    url: "upload-lead-docs.ashx",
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
                                title: 'Updated successfully',
                                padding: '2em',
                            })
                            setTimeout(function () { window.location.href = "lead-timeline.aspx?id=" + lid; }, 3000);
                        }
                        else {
                            alert("error");
                            $('#btnSave').empty();
                            $('#btnSave').append("Save");
                        }
                    },
                    error: function (err) {
                        $('#btnSave').empty();
                        $('#btnSave').append("Save");
                        //alert(err.statusText)
                    }
                });
            });

            $('.deleteUpdate').on('click', function () {
                var elem = $(this);
                var id = $(this).attr('data-id');
                var pid = $("#lid").val();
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
                            url: "lead-timeline.aspx/DeleteUpdates",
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
                                    elem.parent().parent().parent().remove();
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

            $('#closeLead').on('click', function () {
                var pid = $("#lid").val();
                swal({
                    title: 'Are you sure to close?',
                    text: "You won't be able to revert this!",
                    type: 'question',
                    showCancelButton: true,
                    confirmButtonText: 'Close',
                    padding: '2em'
                }).then(function (result) {
                    if (result.value) {

                        $.ajax({
                            type: 'POST',
                            url: "lead-timeline.aspx/CloseLead",
                            data: "{id: '" + pid + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: "json",
                            async: false,
                            success: function (data2) {
                                if (data2.d.toString() == "Success") {
                                    swal(
                                        'Closed!',
                                        'Closed successfully.',
                                        'success'
                                    );
                                    setTimeout(function () { window.location.href = "lead-timeline.aspx?id=" + pid; }, 3000);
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

            //divDocs 

            $('.viewDocs').on('click', function () {
                var id = $(this).attr('data-id');
                var lid = $("#lid").val();

                $.ajax({
                    type: 'POST',
                    url: "lead-timeline.aspx/ViewDocs",
                    data: "{id: '" + id + "',lid: '" + lid + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data2) {
                        var dts = data2.d;
                        var docs = "";
                        for (var i = 0; i < dts.length; i++) {
                            docs += "<div class='row '><div class='col-lg-12 mb-2'><a class='links' href='/" + dts[i].Docs + "' target='_blank' >Attachment " + (i + 1) + "</a> <span style='cursor:pointer;' data-id='" + dts[i].Id + "' class='badge badge-danger deleteDocs'>Remove</span></div></div>";
                        }
                        if (dts.length > 0) {
                            $(".divDocs").empty();
                            $(".divDocs").append(docs);
                        }
                        else {
                            $(".divDocs").empty();
                        }
                    }
                });
            });

            //$('.viewMailDocs').on('click', function () {
            //    var lid = $("#lid").val();

            //    //spinner-border text-primary  align-self-center  
            //    $.ajax({
            //        type: 'POST',
            //        url: "lead-timeline.aspx/ViewMailDocs",
            //        data: "{sid: '" + lid + "'}",
            //        contentType: 'application/json; charset=utf-8',
            //        dataType: "json",
            //        async: true,
            //        success: function (data2) {
            //            var dts = data2.d;
            //            var docs = "";
            //            var x1 = 0;
            //            for (var i = 0; i < dts.length; i++) {
            //                if (dts[i].docs.length > 0) {
            //                    docs += "<div class='row '><div class='col-lg-12'><h5 style='border-botom:1px solid #c5c5c5'>---" + dts[i].DocTime + "---</h5></div></div>";
            //                }
            //                for (var j = 0; j < dts[i].docs.length; j++) {
            //                    docs += "<div class='row '><div class='col-lg-12 mb-2'><input type='checkbox' name='MailDocs' value='" + dts[i].docs[j].Id + "' />&nbsp;<a class='links' href='/" + dts[i].docs[j].Docs + "' target='_blank' >Attachment " + (j + 1) + "</a></div></div>";
            //                    x1 = 1;
            //                }
            //            }
            //            if (dts.length > 0) {
            //                $(".divMailDocs").empty();
            //                $(".divMailDocs").append(docs);
            //            }
            //            if (x1 == 0) {
            //                $(".divMailDocs").empty();
            //                $(".divMailDocs").append("<div class='row '><div class='col-lg-12'><h5 style='border-botom:1px solid #c5c5c5'>---No attachment found---</h5></div></div>");
            //            }
            //        }
            //    });
            //});



            //$(document.body).on('click', '.clearMaildocs', function () {
            //    $(".divMailDocs").empty();
            //    $(".divMailDocs").append("<span class='spinner-border text-primary  align-self-center'>Loading...</span>");
            //    //
            //});

            $(document.body).on('click', '.deleteDocs', function () {
                var elem = $(this);
                var id = $(this).attr('data-id');
                var pid = $("#lid").val();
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
                            url: "lead-timeline.aspx/DeleteDocs",
                            data: "{id: '" + id + "'}",
                            contentType: 'application/json; charset=utf-8',
                            dataType: "json",
                            async: false,
                            success: function (data2) {
                                if (result.split('|')[0] == "Success") {
                                    swal(
                                        'Deleted!',
                                        'Your file has been deleted.',
                                        'success'
                                    );
                                    elem.parent().parent().remove();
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

            $(document.body).on('click', '#btnSendMail', function () {
                var ids = "";
                var lid = $("#lid").val();
                var cmts = $("#txtMailContent").val();
                var fileUpload = $("#fileUp2").get(0);
                var files = fileUpload.files;

                var data = new FormData();
                for (var i = 0; i < files.length; i++) {
                    data.append(files[i].name, files[i]);
                }
                data.append("lid", lid);
                data.append("cmts", cmts);

                $('#btnSendMail').empty();
                $('#btnSendMail').append("Please wait...");
                $.ajax({
                    type: 'POST',
                    url: "send-mail-student.ashx",
                    data: data,
                    contentType: false,
                    processData: false,
                    success: function (data2) {
                        const toast = swal.mixin({
                            toast: true,
                            position: 'top-end',
                            showConfirmButton: false,
                            timer: 3000,
                            padding: '2em'
                        });
                        if (data2.split('|')[0] === "Success") {
                            toast({
                                type: 'success',
                                title: 'Mail sent successfully',
                                padding: '2em',
                            })
                            $('#btnSendMail').empty();
                            $('#btnSendMail').append("Send Mail");
                        }
                        else {
                            toast({
                                type: 'error',
                                title: 'Mail could not sent.',
                                padding: '2em',
                            })
                            $('#btnSendMail').empty();
                            $('#btnSendMail').append("Send Mail");
                        }
                    }
                });

            });


        });
    </script>
</asp:Content>

