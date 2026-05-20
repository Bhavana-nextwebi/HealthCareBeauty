<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="Tags.aspx.cs" Inherits="_Tags" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Tags</h4>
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
                            <div class="col-lg-4">
                                <label>Category<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Please select category'><i style="color: blue;">info</i></small></label>
                                <asp:DropDownList ID="ddlCateory" runat="server" CssClass="form-control mb-2 mr-sm-2">
                                    <asp:ListItem>Select Category</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlCateory" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-4">
                                <label>Tags Name</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtName" ID="txtCategory" />
                                <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtCategory" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-4">
                                <label>Tags URL</label>
                                <asp:TextBox runat="server" MaxLength="10" class="form-control mb-2 mr-sm-2 txtURL" ID="txtUrl" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <label>Meta Desc</label>
                                <asp:TextBox runat="server" data-id="MetaDesc" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtMetaDesc" />
                                <span></span>
                            </div>
                            <div class="col-lg-6">
                                <label>Page Title</label>
                                <asp:TextBox runat="server" data-id="Title" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtPageTitle" />
                                <span></span>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <label>Full Desc</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" ID="txtFullDesc" />
                                <span></span>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <label>Short Desc</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtShortDesc" />
                                <span></span>
                            </div>
                            <div class="col-lg-6">
                                <label>Meta Keys</label>
                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtMetaKeys" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-3">
                                <label>Tags Order</label>
                                <asp:TextBox runat="server" MaxLength="10" class="form-control mb-2 mr-sm-2" ID="txtOrder" />

                            </div>

                            <div class="col-lg-3">
                                <br />
                                <label>
                                    <asp:CheckBox ID="chkHome" runat="server" Text="Display Home" />
                                </label>
                            </div>
                            <div class="col-lg-6">
                                <label>H1 Title Tag</label>
                                <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 " ID="txtH1Title" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <label>Banner Image <sup>*</sup></label>
                                <asp:FileUpload CssClass="form-control" ID="fuIndSamll" runat="server" />
                                <small style="color: red;">.png, .jpeg, .jpg, .gif formats to be uploaded and size should be 225px x 196px  </small>
                                <br />
                                <%=strBannerImage %>
                            </div>
                            <div class="col-lg-6">
                                <label>Mobile Image <sup>*</sup></label>
                                <asp:FileUpload CssClass="form-control" ID="fuIndThumb" runat="server" />
                                <small style="color: red;">.png, .jpeg, .jpg, .gif formats to be uploaded and size should be 570px x 327px </small>
                                <br />
                                <%=strMobileImage %>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12 mt-2">
                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" />
                                <asp:Label ID="lblIndustrialInternImage1" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="lblIndustrialInternImage2" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Manage Tags</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive mb-4 mt-4">
                                    <table id="myTable" class="table myTable table-hover" style="width: 100%;">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Category Name</th>
                                                <th>Tags</th>
                                                <th>Tags Order </th>
                                                <th>Display Home</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%=strCategory %>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Tags</th>
                                                <th>Tags Order </th>
                                                <th>Display Home</th>
                                                <th>Added On</th>
                                                <th class="text-center">Action</th>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $(".txtName").change(function () {
                $(".txtURL").val($(".txtName").val().toLowerCase().replace(/\./g, '').replace(/\//g, '').replace(/\\/g, '').replace(/\*/g, '').replace(/\?/g, '').replace(/\~/g, '').replace(/\ /g, '-'));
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
                            url: "Tags.aspx/Delete",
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
            })
        });
    </script>
</asp:Content>

