<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="subcategory-order.aspx.cs" Inherits="subcategory_order" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="plugins/jquery-ui/jquery-ui.min.css" rel="stylesheet" />

    <style>
        .sortablev {
            list-style-type: none;
            margin: 0;
            float: left;
            margin-right: 10px;
            background-color: #efefef;
            border: 1px solid #ccc;
            padding: 5px;
            width: 100%;
            min-height: auto;
            border-radius: 5px;
        }

            .sortablev li .maindiv {
                margin: 5px;
                /*   padding: 5px;*/
                font-size: 13px;
                width: 100%;
                cursor: pointer;
                background: linear-gradient(to right, #292611 0%, #ff9900 100%);
                color: #fff;
                border-radius: 5px;
                box-shadow: 5px 10px 8px #888888;
                min-height: 85px
            }

                .sortablev li .maindiv div {
                    width: 100%;
                 
                    /*  text-align: center;*/
                    padding: 5px 6px;
                    min-height: 45px;
                }

                .sortablev li .maindiv img {
                    width: 100%;
                 
                    border-radius: 0px;
                    height: auto !important;
                    border: none;
                }

        .outStock {
            background: linear-gradient(to right, #292611 0%, #1c60de 100%) !important;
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Re-Arrange Category Display Order</h4>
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
                            <div class="col-lg-3">
                                <label>Category</label>
                                <asp:DropDownList runat="server" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" AutoPostBack="true" MaxLength="100" class="form-control mb-2 mr-sm-2 ddlCat" ID="ddlCategory">
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-3">
                                <label>Sub Category</label>
                                <asp:DropDownList runat="server" OnSelectedIndexChanged="ddlSubCatg_SelectedIndexChanged" AutoPostBack="true" MaxLength="100" class="form-control mb-2 mr-sm-2 ddlSubCat" ID="ddlSubCatg">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <ul id='left-defaults' class='dragula sortablev form-row'>
                                </ul>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <input type="button" style="margin-top: 10px;" value="Update Order" id="Update" class="btn btn-primary" />
                                <asp:Label ID="lblThumb" runat="server" Visible="false"></asp:Label>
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
            $(document.body).on("click", ".changePos", function () {
                var elem = $(this);
                $('#left-defaults').find("#pos_" + elem.attr("id")).remove();
                $('#left-defaults').prepend(elem);
            });
            PopulateCategory();
            var product = "";
            $("#Update").click(function (e) {
                debugger;
                var elem = $(this);
                elem.val("Please wait...")
                e.preventDefault();
                product = "";
                $.each($('#left-defaults').find('li'), function () {
                    if (product == "") {
                        product = product + $(this).attr("data-id");
                    }
                    else {
                        product = product + "," + $(this).attr("data-id");
                    }
                });
                ArrengeCategory(product);
            });
        });
        function ArrengeCategory(product) {

            var parameter = { "course": product };
            $.ajax({
                type: 'POST',
                url: "subcategory-order.aspx/SubCategoryOrderUpdate",
                data: JSON.stringify(parameter),
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                success: function (data) {
                    if (data.d == 0) {
                        $("#Update").val("Update Order");
                        alert("Product Arrenged Successfully");
                        PopulateCategory();
                    }
                    else {
                        alert("Something went wrong ! please try again later ..");
                        $("#Update").val("Update Order");
                    }
                },
                error: function (error) {
                    alert('error; ' + eval(error));
                    $("#Update").val("Update Order");
                }

            });
        }
        function PopulateCategory() {
            var category = $(".ddlCat").val();
            var subcategory = $(".ddlSubCat").val();
            var parameter = { "category": category, "subcategory": subcategory };
            $.ajax({
                type: 'POST',
                url: "subcategory-order.aspx/SubCategoryOrder",
                data: JSON.stringify(parameter),
                contentType: 'application/json; charset=utf-8',
                dataType: "json",
                async: false,
                success: function (data) {
                    var str = "";
                    for (var i = 0; i < data.d.length; i++) {
                        var clr = "";
                        if (data.d[i].InStock == "No") {
                            clr = " outStock ";
                        }
                        str = str + "<li data-id='" + data.d[i].Id + "' id='pos_" + data.d[i].Id + "' class='ui-state-default media  d-md-flex d-block text-sm-left text-center col-md-3 changePos'><div class='maindiv " + clr + "'><img src='/" + data.d[i].Image + "' alt='" + data.d[i].ProductName + "' class='img-responsive' style='max-width:30%;' /><div><span>" + (i + 1) + ").  " + data.d[i].ProductName + " (₹" + data.d[i].DiscountPrice + "/-)</span></div></div></li>";
                    }
                    $("#left-defaults").html(str);
                },
                error: function (error) {
                    alert('error; ' + eval(error));
                }
            });
        }

    </script>
</asp:Content>

