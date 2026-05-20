<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="write-blog.aspx.cs" Inherits="write_blog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .fs-wrap {
            width: 100%;
        }

        .fs-dropdown {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Write Blogs</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">

                        <div class="new-tab">
                            <div class="tabs tabs-bottom tabs-center tabs-simple">
                                <ul class="nav nav-tabs">
                                    <li class="nav-item active" id="idTabGeneral" runat="server">
                                        <a class="nav-link active" href="#tabsNavigationSimple1" data-toggle="tab">General Info</a>
                                    </li>
                                    <%-- <li class="nav-item " id="idRelResources" runat="server">
                                        <a class="nav-link idRelResources" href="#tabsNavigationSimple2" data-toggle="tab">Related Resources</a>
                                    </li>--%>
                                </ul>

                                <div class="tab-content">
                                    <div class="tab-content">
                                        <div class="tab-pane active" id="tabsNavigationSimple1">
                                            <div class="row">
                                                <div class="col-lg-12">
                                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-6">
                                                    <label>Blog Category</label>
                                                    <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 basic" ID="ddlCategory">
                                                        <asp:ListItem>Select Category</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-lg-6">
                                                    <label>Blog Author</label>
                                                    <asp:DropDownList runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 basic" ID="ddlAuthor">
                                                        <asp:ListItem>Select Author</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-lg-6">
                                                    <label>Blog Name</label>
                                                    <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtName" ID="txtBlogName" />
                                                    <asp:RequiredFieldValidator ID="req1" runat="server" ControlToValidate="txtBlogName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                </div>
                                                <div class="col-lg-6">
                                                    <label>Blog URL</label>
                                                    <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 txtURL" ID="txtURL" />
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtURL" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="row  mb-2">
                                                <div class="col-lg-6">
                                                    <label>Posted On</label>
                                                    <asp:TextBox runat="server" MaxLength="100" class="form-control mb-2 mr-sm-2 datepicker" ID="txtDate" />

                                                </div>
                                                <div class="col-lg-6">
                                                    <label>Page Title</label>
                                                    <asp:TextBox runat="server" data-id="Title" class="form-control mb-2 mr-sm-2 textcount1" ID="txtPageTitle" />
                                                    <span></span>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-6">
                                                    <label>Meta Descriptions</label>
                                                    <asp:TextBox runat="server" data-id="MetaDesc" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtMetaDesc" />
                                                    <span></span>
                                                </div>
                                                <div class="col-lg-6">
                                                    <label>Metakeys</label>
                                                    <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtMetaKeys" />
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-8">
                                                    <label>Short Descriptions</label>
                                                    <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2" ID="txtShortDesc" />

                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-12">
                                                    <label>Sources</label>
                                                    <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" ID="txtSources" />

                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-12">
                                                    <label>Descriptions</label>
                                                    <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" ID="txtDesc" />

                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-5">
                                                    <label>Banner Image <sup>*</sup></label>
                                                    <asp:FileUpload CssClass="form-control" ID="fuIndSamll" runat="server" />
                                                    <small style="color: red;">.png, .jpeg, .jpg, .gif formats to be uploaded and size should be 225px x 196px  </small>
                                                    <br />
                                                    <%=strBannerImage %>
                                                </div>
                                                <div class="col-lg-5">
                                                    <label>Mobile Image <sup>*</sup></label>
                                                    <asp:FileUpload CssClass="form-control" ID="fuIndThumb" runat="server" />
                                                    <small style="color: red;">.png, .jpeg, .jpg, .gif formats to be uploaded and size should be 570px x 327px </small>
                                                    <br />
                                                    <%=strMobileImage %>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-5">
                                                    <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" Style="margin-top: 35px;" />
                                                    <asp:Label ID="lblIndustrialInternImage1" runat="server" Visible="false"></asp:Label>
                                                    <asp:Label ID="lblIndustrialInternImage2" runat="server" Visible="false"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <%-- <div class="tab-pane active" id="tabsNavigationSimple2">
                                            <div class="row">
                                                <div class="col-lg-10">
                                                    <div class="custom-file-container" data-upload-id="mySecondImage">
                                                        <label>Upload (Select Multiple) <a href="javascript:void(0)" class="custom-file-container__image-clear" title="Clear Image">x</a></label>
                                                        <label class="custom-file-container__custom-file">
                                                            <input type="file" class="custom-file-container__custom-file__custom-file-input" id="fileUp2" multiple>
                                                            <input type="hidden" name="MAX_FILE_SIZE" value="10485760" />
                                                            <span class="custom-file-container__custom-file__custom-file-control"></span>
                                                        </label>
                                                        <span>.png, .jpeg, .jpg, .gif formats are required</span>
                                                        <div class="custom-file-container__image-preview"></div>
                                                    </div>
                                                </div>
                                                <div class="col-lg-2">
                                                    <a id="btnSaveResource" class="btn btn-primary" style="margin-top: 40px;">Upload</a>

                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-12">
                                                    <ul id='left-defaults1' class='dragula sortablev row'>
                                                    </ul>
                                                </div>
                                            </div>
                                        </div>--%>
                                    </div>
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
            $('.lstChks').fSelect();
        });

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


    </script>

</asp:Content>

