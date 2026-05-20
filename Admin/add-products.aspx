<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="add-products.aspx.cs" Inherits="_add_products" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .sortablev {
            list-style-type: none;
            margin: 0;
            float: left;
            margin-right: 10px;
            background-color: #ffffff;
            border: 1px solid #ccc;
            padding: 5px;
            width: 100%;
            min-height: 300px;
            border-radius: 5px;
        }

            .sortablev span {
                font-size: 13px;
            }

            .sortablev li .maindiv {
                margin: 5px;
                /*   padding: 5px;*/
                font-size: 1.2em;
                width: 100%;
                cursor: pointer;
                background: #d52d21; /*linear-gradient(to right, #292611 0%, #ff9900 100%);*/
                color: #fff;
                border-radius: 5px;
                box-shadow: 5px 10px 8px #888888;
            }


                .sortablev li .maindiv div {
                    width: 100%;
                    text-align: center;
                    padding: 8px 0px;
                }

                .sortablev li .maindiv img {
                    width: 100%;
                    border-radius: 0px;
                    height: auto !important;
                    border: none;
                    max-height: 156px;
                }


        .ui-state-default, .ui-widget-content .ui-state-default, .ui-widget-header .ui-state-default, .ui-button, html .ui-button.ui-state-disabled:hover, html .ui-button.ui-state-disabled:active {
            border: none;
            background: none;
            padding: 5px;
        }

        @media only screen and (max-width: 767px) {
            .sortablev li .maindiv {
                height: auto !important;
            }

                .sortablev li .maindiv img {
                    height: auto !important;
                }
        }
    </style>
    <style>
        .widget-content-area sup {
            color: red;
        }

        .fs-wrap {
            width: 100%;
        }

        .fs-dropdown {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="sc1" runat="server"></asp:ToolkitScriptManager>
    <div class="container">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Add/Edit Product</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                        <div class="new-tab">
                            <div class="tabs tabs-bottom tabs-center tabs-simple">
                                <ul class="nav nav-tabs">
                                    <li class="nav-item active" id="idTabGeneral" runat="server" visible="false">
                                        <a class="nav-link active" href="#tabsNavigationSimple1" data-toggle="tab">General Info</a>
                                    </li>
                                    <li class="nav-item " id="idTabPrices" runat="server" visible="false">
                                        <a class="nav-link idTabPrices" href="#tabsNavigationSimple2" data-toggle="tab">Prices</a>
                                    </li>
                                    <li class="nav-item" id="idTabSeo" runat="server" visible="false">
                                        <a class="nav-link" href="#tabsNavigationSimple5" data-toggle="tab">SEO</a>
                                    </li>
                                    <li class="nav-item" id="idTabGallery" runat="server" visible="false">
                                        <a class="nav-link idTabGallery" href="#tabsNavigationSimple3" data-toggle="tab">Gallery</a>
                                    </li>
                                    <li class="nav-item " id="idTabFaqs" runat="server" visible="false">
                                        <a class="nav-link idTabFaqs" href="#tabsNavigationSimple4" data-toggle="tab">FAQ's</a>
                                    </li>
                                    <li class="nav-item " id="idRelResources" runat="server" visible="false">
                                        <a class="nav-link idRelResources" href="#tabsNavigationSimple6" data-toggle="tab">Related Resources</a>
                                    </li>
                                </ul>

                                <div class="tab-content">
                                    <div class="tab-content">
                                        <div class="tab-pane active" id="tabsNavigationSimple1">
                                            <asp:UpdatePanel ID="UpdatePanel6" runat="server"
                                                UpdateMode="Conditional">
                                                <ContentTemplate>

                                                    <div>
                                                        <div class="row">
                                                            <div class="col-lg-12">
                                                                <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-6">
                                                                <label>Product Category <sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the category name from the dropdown menu '><i style="color: blue;">info</i></small></label>
                                                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" AutoPostBack="true" ID="ddlCategory">
                                                                    <asp:ListItem Value="0">Select Category</asp:ListItem>
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" InitialValue="0" ControlToValidate="ddlCategory" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <label>Product SubCategory <sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the subcategory from the dropdown menu '><i style="color: blue;">info</i></small></label>
                                                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" ID="ddlSubCatg">
                                                                    <asp:ListItem Value="0">Select SubCategory</asp:ListItem>
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" InitialValue="0" ControlToValidate="ddlSubCatg" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-6">
                                                                <label>Product Brand <sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the Brand from the dropdown menu '><i style="color: blue;">info</i></small></label>
                                                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" ID="ddlBrand">
                                                                    <asp:ListItem Value="0">Select Brand</asp:ListItem>
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" InitialValue="0" ControlToValidate="ddlBrand" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <label>Delivered By<sup>*</sup> <small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Select the Delivery Days from the dropdown menu '><i style="color: blue;">info</i></small></label>
                                                                <asp:DropDownList runat="server" class="form-control mb-2 mr-sm-2 basic" ID="ddlDeliveredBy">
                                                                    <asp:ListItem Value="0">Delivered By</asp:ListItem>
                                                                    <asp:ListItem Value="1">Same Day</asp:ListItem>
                                                                    <asp:ListItem Value="2">Within 1 Day</asp:ListItem>
                                                                    <asp:ListItem Value="3">Within 2 to 3 Days</asp:ListItem>
                                                                    <asp:ListItem Value="3">Within 5 Days</asp:ListItem>
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" InitialValue="0" ControlToValidate="ddlDeliveredBy" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-6">
                                                                <label>Product Name <sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Product Name'><i style="color: blue;">info</i></small></label>
                                                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtProdName" ID="txtProdName" />
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtProdName" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <label>Product Url<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Automatically it will take the url no need to add'><i style="color: blue;">info</i></small></label>
                                                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtURL" ID="txtURL" />
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="col-lg-6">
                                                                <label>Product ShortDesc<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter product ShortDesc'><i style="color: blue;">info</i></small></label>
                                                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1 summernote" ID="txtShortDesc" />
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtShortDesc" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <label>Product Tags</label>
                                                                <asp:ListBox ID="lstTags" runat="server" CssClass="lstChks" SelectionMode="Multiple"></asp:ListBox>

                                                            </div>

                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-6">
                                                                <label>Image Title</label>
                                                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 textcount1" ID="txtImgTitle" />
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txtImgTitle" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                                <span></span>
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <label>Alt tags</label>
                                                                <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 textcount1" ID="txtAltTags" />
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtAltTags" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                                                <span></span>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-12" style="display: none;">
                                                                <label>How To Use</label>
                                                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" ID="txtHowToUse" />
                                                                <span></span>
                                                            </div>
                                                            <div class="col-lg-12">
                                                                <label>Full Description</label>
                                                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 summernote" ID="txtFullDesc" />
                                                                <span></span>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-3">
                                                                <label>In Stock<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the product is in stock please select the checkbox'><i style="color: blue;">info</i></small></label>
                                                                <asp:CheckBox CssClass="form-control" ID="chkInStock" runat="server" />
                                                                <span></span>
                                                            </div>
                                                            <div class="col-lg-3">
                                                                <label>Trending Product<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the product is BestSelling please select the checkbox'><i style="color: blue;">info</i></small></label>
                                                                <asp:CheckBox CssClass="form-control" ID="chbBestSelling" runat="server" />
                                                                <span></span>
                                                            </div>
                                                            <div class="col-lg-3">
                                                                <label>Highly Recomended<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the product is Highly Recomended please select the checkbox'><i style="color: blue;">info</i></small></label>
                                                                <asp:CheckBox CssClass="form-control" ID="chbHighRecomnd" runat="server" />
                                                                <span></span>
                                                            </div>
                                                            <div class="col-lg-3">
                                                                <label>Publish ?<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Product will be published to website.'><i style="color: blue;">info</i></small></label>
                                                                <asp:CheckBox CssClass="form-control" ID="chbDispHome" runat="server" />
                                                                <span></span>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-4">
                                                                <label>Small Image <sup>*</sup></label>
                                                       
                                                                                                                            <asp:FileUpload CssClass="form-control" ID="fuIndSamll" runat="server"
onchange="previewSmallImage(this)" />
                                                                <small style="color: red;">.png, .jpeg, .jpg, .gif formats to be uploaded and size should be 340px x 340px</small>
                                                                <%--225px x 196px--%>
                                                                <br />
                                                                <img id="imgPreviewSmall" src="#" style="display:none; margin-top:10px; height:100px; width:170px; border:1px solid #ddd; padding:5px;" />

    <br />

                                                                <%=strBannerImage %>
                                                            </div>
                                                            <div class="col-lg-4">
                                                                <label>Hover Image<sup>*</sup></label>
                                                                <asp:FileUpload CssClass="form-control" ID="fuIndThumb" runat="server" onChange="previewSmallImage1(this)" />

                                                                <small style="color: red;">.png, .jpeg, .jpg, .gif formats to be uploaded and size should be 340px x 340px</small>
                                                                <%--570px x 327px--%>
                                                                <br />
                                                                 <img id="imgPreviewSmall1" src="#" style="display:none; margin-top:10px; height:100px; width:170px; border:1px solid #ddd; padding:5px;" />
                                                                <br />
                                                                <%=strMobileImage %>
                                                            </div>
                                                            <div class="col-lg-4">
                                                                <label>Seller<sup>*</sup></label>
                                                                <asp:DropDownList ID="ddlSeller" runat="server" CssClass="form-control">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" InitialValue="0" ControlToValidate="ddlSeller" Display="Dynamic" ForeColor="Red" ValidationGroup="Save" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>

                                                            </div>
                                                        </div>
                                                        <div class="row mt-2">
                                                            <div class="col-lg-5">
                                                                <asp:Button runat="server" ID="btnSave" CssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" />
                                                                <asp:Label ID="lblIndustrialInternImage1" runat="server" Visible="false"></asp:Label>
                                                                <asp:Label ID="lblIndustrialInternImage2" runat="server" Visible="false"></asp:Label>
                                                                <input type="hidden" id="idPid" runat="server" />
                                                            </div>
                                                            <div class="col-lg-12 mt-2">
                                                                <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:PostBackTrigger ControlID="btnSave" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="tab-pane" id="tabsNavigationSimple2">
                                            <div>
                                                <div class="row">
                                                    <div class="col-lg-6">
                                                        <label>Product Size<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Actual price of a product'><i style="color: blue;">info</i></small></label>
                                                        <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtProductSize" ID="txtProductSize" />
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <label>Size Description<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Selling price of a product'><i style="color: blue;">info</i></small></label>
                                                        <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtSizeDesc" ID="txtSizeDesc" />
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-lg-6">
                                                        <label>Actual Price<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Actual price of a product'><i style="color: blue;">info</i></small></label>
                                                        <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtActualPrice" ID="txtActualPrice" onkeypress="return onlyNumbers(event)" onpaste="return false;" />
                                                        <asp:FilteredTextBoxExtender ID="filter1" runat="server" FilterMode="ValidChars" ValidChars="0123456789" TargetControlID="txtActualPrice"></asp:FilteredTextBoxExtender>
                                                    </div>
                                                    <div class="col-lg-6">
                                                        <label>Selling Price<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Enter Selling price of a product'><i style="color: blue;">info</i></small></label>
                                                        <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtSellingPrice" ID="txtSellingPrice" onkeypress="return onlyNumbers(event)" onpaste="return false;" />
                                                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars" ValidChars="0123456789" TargetControlID="txtSellingPrice"></asp:FilteredTextBoxExtender>
                                                    </div>
                                                </div>
                                                <div class="row mt-2">
                                                    <div class="col-lg-5">
                                                        <a href="javascript:void();" id="btnPrice" data-pid="<%=Request.QueryString["id"] %>" data-id="" class="btn btn-primary">Save</a>
                                                        <a href="javascript:void();" id="btnPriceCancel" data-pid="<%=Request.QueryString["id"] %>" style="display: none;" class="btn btn-outline-primary">Cancel</a>
                                                    </div>
                                                    <div class="col-lg-12 mt-2">
                                                        <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-lg-12">
                                                    <div class="table-responsive mb-4 mt-4">
                                                        <table class="table table-hover" style="width: 100%;">
                                                            <thead>
                                                                <tr>
                                                                    <th>#</th>
                                                                    <th>Product Size</th>
                                                                    <th>Actual Price</th>
                                                                    <th>Discount Price</th>
                                                                    <th>Added On</th>
                                                                    <th class="text-center">Action</th>
                                                                </tr>
                                                            </thead>
                                                            <tbody id="priceBody">
                                                            </tbody>
                                                            <tfoot>
                                                                <tr>
                                                                    <th>#</th>
                                                                    <th>Product Size</th>
                                                                    <th>Actual Price</th>
                                                                    <th>Discount Price</th>
                                                                    <th>Added On</th>
                                                                    <th class="text-center">Action</th>
                                                                </tr>
                                                            </tfoot>
                                                        </table>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="tab-pane" id="tabsNavigationSimple3">
                                            <div>

                                                <div class="row">
                                                    <div class="col-lg-12">
                                                        <asp:Label ID="lblProdImg" runat="server" Visible="false" Width="100%"></asp:Label>

                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-lg-10">
                                                        <div class="custom-file-container" data-upload-id="mySecondImage">
                                                            <label>Upload (Select Multiple) <a href="javascript:void(0)" class="custom-file-container__image-clear" title="Clear Image">x</a></label>
                                                            <label class="custom-file-container__custom-file">
                                                                <input type="file" class="custom-file-container__custom-file__custom-file-input" id="fileUp" multiple>
                                                                <input type="hidden" name="MAX_FILE_SIZE" value="10485760" />
                                                                <span class="custom-file-container__custom-file__custom-file-control"></span>
                                                            </label>
                                                            <span>.png, .jpeg, .jpg, .gif formats are required, Image Size Should be 533*800 px</span>
                                                            <div class="custom-file-container__image-preview"></div>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-2">
                                                        <a id="btnSave1" class="btn btn-primary" style="margin-top: 40px;">Upload</a>

                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-lg-12">
                                                        <ul id='left-defaults' class='dragula sortablev row'>
                                                        </ul>


                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-lg-12">
                                                        <input type="button" style="margin-top: 10px;" value="Update Gallery Order" id="UpdateImgOrder" class="btn btn-primary" />


                                                    </div>
                                                </div>

                                            </div>
                                        </div>
                                        <div class="tab-pane" id="tabsNavigationSimple4">

                                            <div>

                                                <div class="row">
                                                    <div class="col-lg-12">
                                                        <asp:Label ID="lblProdFaqs" runat="server" Visible="false" Width="100%"></asp:Label>

                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-lg-6">
                                                        <label>Question<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Add FAQ Question'><i style="color: blue;">info</i></small></label>
                                                        <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtQues" Height="100" TextMode="MultiLine" ID="txtQues" />

                                                    </div>
                                                    <div class="col-lg-6">
                                                        <label>Answer<sup>*</sup><small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='Add FAQ Answer'><i style="color: blue;">info</i></small></label>
                                                        <asp:TextBox runat="server" class="form-control mb-2 mr-sm-2 txtAnswer" Height="100" TextMode="MultiLine" ID="txtAnswer" />

                                                    </div>
                                                    <div class="col-lg-12 mt-2">
                                                        <a href="javascript:void();" id="btnFAQ" data-pid="<%=Request.QueryString["id"] %>" data-id="" class="btn btn-primary">Save</a>
                                                        <a href="javascript:void();" id="btnFAQCancel" data-pid="<%=Request.QueryString["id"] %>" style="display: none;" class="btn btn-outline-primary">Cancel</a>
                                                        <%--<asp:Button runat="server" ID="btnFAQ" CssClass="btn btn-primary" Text="Update" OnClick="btnFAQ_Click" ValidationGroup="Save22" />--%>
                                                    </div>
                                                </div>
                                                <div class="row mt-2">

                                                    <div class="col-lg-12 mt-2">
                                                        <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-lg-12">
                                                        <div class="table-responsive mb-4 mt-4">
                                                            <table class="table table-hover " style="width: 100%;">
                                                                <thead>
                                                                    <tr>
                                                                        <th>#</th>
                                                                        <th>Question</th>
                                                                        <th>Answer</th>
                                                                        <th>Added On</th>
                                                                        <th class="text-center">Action</th>
                                                                    </tr>
                                                                </thead>
                                                                <tbody id="faqBody">
                                                                </tbody>
                                                                <tfoot>
                                                                    <tr>
                                                                        <th>#</th>
                                                                        <th>Question</th>
                                                                        <th>Answer</th>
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
                                        <div class="tab-pane" id="tabsNavigationSimple5">
                                            <div>
                                                <asp:UpdatePanel ID="UpdatePanel5" runat="server"
                                                    UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="row">
                                                            <div class="col-lg-12">
                                                                <asp:Label ID="lblProdSeo" runat="server" Visible="false" Width="100%"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-6">
                                                                <label>Page Title(Product)</label>
                                                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtPTitle" />
                                                                <span></span>
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <label>Page Title (Brand)</label>
                                                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtBrandPgTitle" />
                                                                <span></span>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-6">
                                                                <label>Meta Keys(Product)</label>
                                                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtMKeys" />
                                                                <span></span>
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <label>Meta Keys (Brand)</label>
                                                                <asp:TextBox runat="server" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtBMkeys" />
                                                                <span></span>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-lg-6">
                                                                <label>Meta Desc(Product)</label>
                                                                <asp:TextBox runat="server" data-id="MetaDesc" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtMetaDesc" />
                                                                <span></span>
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <label>Meta Desc (Brand)</label>
                                                                <asp:TextBox runat="server" data-id="MetaDesc" TextMode="MultiLine" class="form-control mb-2 mr-sm-2 textcount1" ID="txtBMetaDesc" />
                                                                <span></span>
                                                            </div>
                                                        </div>
                                                        <%-- <div class="row">
                                                            <div class="col-lg-4">
                                                                <label>Meta Robot(Index)<small class='bs-tooltip' data-toggle='tooltip' data-placement='top' title='' data-original-title='If the product is in robot index please select the checkbox'><i style="color: blue;">info</i></small></label>
                                                                <asp:CheckBox CssClass="form-control" ID="ChkRobot" runat="server" />
                                                                <span></span>
                                                            </div>
                                                        </div>--%>
                                                        <div class="row mt-2">
                                                            <div class="col-lg-5">
                                                                <asp:Button runat="server" ID="btnSeo" CssClass="btn btn-primary" Text="Update" OnClick="btnSeo_Click" />
                                                            </div>
                                                            <div class="col-lg-12 mt-2">
                                                                <p style="color: red; font-weight: bold;">Note : <sup>*</sup> are required fields</p>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="btnSeo" EventName="click" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="tab-pane" id="tabsNavigationSimple6">
                                            <div class="row">
                                                <div class="col-lg-10">
                                                    <div class="custom-file-container" data-upload-id="my3rdImage">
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
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <input type="hidden" id="pid" value="<%=Request.QueryString["id"] %>" />

    <script src="js/jquery-3.3.1.min.js"></script>
    <script>
        function onlyNumbers(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;

            // Allow backspace, delete, tab
            if (charCode == 8 || charCode == 46 || charCode == 9) {
                return true;
            }

            // Allow numbers only
            if (charCode < 48 || charCode > 57) {
                return false;
            }

            return true;
        }
    </script>
    <script>
function previewSmallImage(input) {

    if (input.files && input.files[0]) {

        var file = input.files[0];
        var allowedTypes = ["image/jpeg", "image/png", "image/jpg", "image/gif"];

        if (!allowedTypes.includes(file.type)) {
            alert("Only JPG, PNG, GIF images allowed");
            input.value = "";
            return;
        }

        var reader = new FileReader();

        reader.onload = function (e) {
            var img = document.getElementById("imgPreviewSmall");
            img.src = e.target.result;
            img.style.display = "block";
        };

        reader.readAsDataURL(file);
    }
        }
        function previewSmallImage1(input) {

            if (input.files && input.files[0]) {

                var file = input.files[0];
                var allowedTypes = ["image/jpeg", "image/png", "image/jpg", "image/gif"];

                if (!allowedTypes.includes(file.type)) {
                    alert("Only JPG, PNG, GIF images allowed");
                    input.value = "";
                    return;
                }

                var reader = new FileReader();

                reader.onload = function (e) {
                    var img = document.getElementById("imgPreviewSmall1");
                    img.src = e.target.result;
                    img.style.display = "block";
                };

                reader.readAsDataURL(file);
            }
        }
    </script>
    <script src="js/product-2.js"></script>
</asp:Content>
