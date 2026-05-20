<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="dashboard.aspx.cs" Inherits="Admin_dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        td, th {
            white-space: nowrap;
        }

        .widget-card-four {
            background: #caa254
        }

            .widget-card-four .w-info h6 {
                color: #fff;
            }

            .widget-card-four .w-info p {
                color: #fff;
            }

            .widget-card-four .w-icon {
                color: #ffc000;
                background-color: #fff;
            }

        .currency {
            background: #caa254;
            padding: 4px 7px;
            border-radius: 5px;
            color: #fff;
        }

        .cur a:hover {
            color: #fff !important;
        }

        .dropdown:not(.custom-dropdown-icon) .dropdown-menu a.dropdown-item:hover {
            background-color: #caa254;
            padding: 5px 8px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row layout-top-spacing">
            <div class="col-xl-3 col-lg-6 col-md-6 col-sm-6 col-12 layout-spacing">
                <a href="order-report.aspx">
                    <div class="widget widget-card-four">
                        <div class="widget-content">
                            <div class="w-content">
                                <div class="w-info">
                                    <h6 class="value">₹ <%=strTotalSales %></h6>
                                    <p class="">Total Sales</p>
                                </div>
                                <div class="">
                                    <div class="w-icon">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-bar-chart-2">
                                            <line x1="18" y1="20" x2="18" y2="10"></line><line x1="12" y1="20" x2="12" y2="4"></line><line x1="6" y1="20" x2="6" y2="14"></line></svg>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </a>
            </div>

            <div class="col-xl-3 col-lg-6 col-md-6 col-sm-6 col-12 layout-spacing">
                <a href="order-report.aspx">
                    <div class="widget widget-card-four">
                        <div class="widget-content">
                            <div class="w-content">
                                <div class="w-info">
                                    <h6 class="value"><%=strTotalOrder %></h6>
                                    <p class="">Total Orders</p>
                                </div>
                                <div class="">
                                    <div class="w-icon">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-database">
                                            <ellipse cx="12" cy="5" rx="9" ry="3"></ellipse><path d="M21 12c0 1.66-4 3-9 3s-9-1.34-9-3"></path><path d="M3 5v14c0 1.66 4 3 9 3s9-1.34 9-3V5"></path></svg>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </a>
            </div>

            <div class="col-xl-3 col-lg-6 col-md-6 col-sm-6 col-12 layout-spacing">
                <a href="contact-request.aspx">
                    <div class="widget widget-card-four">
                        <div class="widget-content">
                            <div class="w-content">
                                <div class="w-info">
                                    <h6 class="value"><%=strToday %></h6>
                                    <p class="">Today's Order</p>
                                </div>
                                <div class="">
                                    <div class="w-icon">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-message-square">
                                            <path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"></path></svg>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </a>
            </div>
            <div class="col-xl-3 col-lg-6 col-md-6 col-sm-6 col-12 layout-spacing">
                <a href="contact-request.aspx">
                    <div class="widget widget-card-four">
                        <div class="widget-content">
                            <div class="w-content">
                                <div class="w-info">
                                    <h6 class="value"><%=strMonthEnquiry %></h6>
                                    <p class=""><%=DateTime.Now.ToString("MMM") %>'s Orders</p>
                                </div>
                                <div class="">
                                    <div class="w-icon">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-message-square">
                                            <path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"></path></svg>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </a>
            </div>
            <div class="col-xl-3 col-lg-6 col-md-6 col-sm-6 col-12 layout-spacing">
                <a href="view-products.aspx">
                    <div class="widget widget-card-four">
                        <div class="widget-content">
                            <div class="w-content">
                                <div class="w-info">
                                    <h6 class="value"><%=strTotalProduct %></h6>
                                    <p class="">Products</p>
                                </div>
                                <div class="">
                                    <div class="w-icon">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-target">
                                            <circle cx="12" cy="12" r="10"></circle><circle cx="12" cy="12" r="6"></circle><circle cx="12" cy="12" r="2"></circle></svg>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </a>
            </div>
            <div class="col-xl-3 col-lg-6 col-md-6 col-sm-6 col-12 layout-spacing">
                <a href="Brand.aspx">
                    <div class="widget widget-card-four">
                        <div class="widget-content">
                            <div class="w-content">
                                <div class="w-info">
                                    <h6 class="value"><%=strTotalCustomer %></h6>
                                    <p class="">Brands</p>
                                </div>
                                <div class="">
                                    <div class="w-icon">
                                     <svg viewBox="0 0 24 24" width="24" height="24" stroke="currentColor" stroke-width="2" fill="none" stroke-linecap="round" stroke-linejoin="round" class="css-i6dzq1"><path d="M6 4h8a4 4 0 0 1 4 4 4 4 0 0 1-4 4H6z"></path><path d="M6 12h9a4 4 0 0 1 4 4 4 4 0 0 1-4 4H6z"></path></svg>               </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </a>
            </div>
            <div class="col-xl-3 col-lg-6 col-md-6 col-sm-6 col-12 layout-spacing">
                <a href="view-blogs.aspx">
                    <div class="widget widget-card-four">
                        <div class="widget-content">
                            <div class="w-content">
                                <div class="w-info">
                                    <h6 class="value"><%=strBlogs %></h6>
                                    <p class="">Blogs</p>
                                </div>
                                <div class="">
                                    <div class="w-icon">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-edit">
                                            <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"></path><path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"></path></svg>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </a>
            </div>
            <div class="col-xl-3 col-lg-6 col-md-6 col-sm-6 col-12 layout-spacing">
                <a href="contact-request.aspx">
                    <div class="widget widget-card-four">
                        <div class="widget-content">
                            <div class="w-content">
                                <div class="w-info">
                                    <h6 class="value"><%=strContact %></h6>
                                    <p class="">Enquiry</p>
                                </div>
                                <div class="">
                                    <div class="w-icon">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-mail">
                                            <path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"></path><polyline points="22,6 12,13 2,6"></polyline></svg>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </a>
            </div>




        </div>
        <div class="row sales">
            <div class="col-xl-8 col-lg-12 col-md-6 col-sm-6 col-12 layout-spacing">
                <div class="widget widget-table-one">
                    <div class="widget-heading">
                        <h5 class="">Transactions</h5>
                    </div>

                    <div class="widget-content">
                        <%=strOrders %>
                        <%--<div class='transactions-list'>
                            <div class='t-item'>
                                <div class='t-company-name'>
                                    <div class='t-icon'>
                                        <div class='icon'>
                                            <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-home'>
                                                <path d='M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z'></path><polyline points='9 22 9 12 15 12 15 22'></polyline></svg>
                                        </div>
                                    </div>
                                    <div class='t-name'>
                                        <h4>Electricity Bill</h4>
                                        <p class='meta-date'>4 Aug 1:00PM</p>
                                    </div>

                                </div>
                                <div class='t-rate rate-dec'>
                                    <p><span>-$16.44</span>
                                        <svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' class='feather feather-arrow-down'>
                                            <line x1='12' y1='5' x2='12' y2='19'></line><polyline points='19 12 12 19 5 12'></polyline></svg></p>
                                </div>
                            </div>
                        </div>

                        <div class="transactions-list">
                            <div class="t-item">
                                <div class="t-company-name">
                                    <div class="t-icon">
                                        <div class="avatar avatar-xl">
                                            <span class="avatar-title rounded-circle">SP</span>
                                        </div>
                                    </div>
                                    <div class="t-name">
                                        <h4>Shaun Park</h4>
                                        <p class="meta-date">4 Aug 1:00PM</p>
                                    </div>
                                </div>
                                <div class="t-rate rate-inc">
                                    <p><span>+$66.44</span>
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-arrow-up">
                                            <line x1="12" y1="19" x2="12" y2="5"></line><polyline points="5 12 12 5 19 12"></polyline></svg></p>
                                </div>
                            </div>
                        </div>

                        <div class="transactions-list">
                            <div class="t-item">
                                <div class="t-company-name">
                                    <div class="t-icon">
                                        <div class="avatar avatar-xl">
                                            <span class="avatar-title rounded-circle">AD</span>
                                        </div>
                                    </div>
                                    <div class="t-name">
                                        <h4>Amy Diaz</h4>
                                        <p class="meta-date">4 Aug 1:00PM</p>
                                    </div>

                                </div>
                                <div class="t-rate rate-inc">
                                    <p><span>+$66.44</span>
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-arrow-up">
                                            <line x1="12" y1="19" x2="12" y2="5"></line><polyline points="5 12 12 5 19 12"></polyline></svg></p>
                                </div>
                            </div>
                        </div>

                        <div class="transactions-list">
                            <div class="t-item">
                                <div class="t-company-name">
                                    <div class="t-icon">
                                        <div class="icon">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-home">
                                                <path d="M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"></path><polyline points="9 22 9 12 15 12 15 22"></polyline></svg>
                                        </div>
                                    </div>
                                    <div class="t-name">
                                        <h4>Netflix</h4>
                                        <p class="meta-date">4 Aug 1:00PM</p>
                                    </div>

                                </div>
                                <div class="t-rate rate-dec">
                                    <p><span>-$32.00</span>
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-arrow-down">
                                            <line x1="12" y1="5" x2="12" y2="19"></line><polyline points="19 12 12 19 5 12"></polyline></svg></p>
                                </div>
                            </div>
                        </div>

                        <div class="transactions-list">
                            <div class="t-item">
                                <div class="t-company-name">
                                    <div class="t-icon">
                                        <div class="icon">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-home">
                                                <path d="M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"></path><polyline points="9 22 9 12 15 12 15 22"></polyline></svg>
                                        </div>
                                    </div>
                                    <div class="t-name">
                                        <h4>Netflix</h4>
                                        <p class="meta-date">4 Aug 1:00PM</p>
                                    </div>

                                </div>
                                <div class="t-rate rate-dec">
                                    <p><span>-$32.00</span>
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-arrow-down">
                                            <line x1="12" y1="5" x2="12" y2="19"></line><polyline points="19 12 12 19 5 12"></polyline></svg></p>
                                </div>
                            </div>
                        </div>--%>
                    </div>
                </div>
            </div>
            <div class="col-xl-4 col-lg-12 col-md-12 col-sm-12 col-12 layout-spacing">
                <div class="widget widget-chart-two">
                    <div class="widget-heading">
                        <h5 class="">Order Status</h5>
                    </div>
                    <div class="widget-content">
                        <div id="chart-2" class=""></div>
                    </div>
                </div>
            </div>

            <div class="col-xl-12 col-lg-12 col-md-12 col-sm-12 col-12 layout-spacing">
                <div class="widget widget-chart-one">
                    <div class="widget-heading">
                        <h5 class="revDe">Revenue</h5>

                        <div class="task-action">
                            <div class="dropdown custom-dropdown cur">
                                <a class="dropdown-toggle currency" href="#" role="button" id="pendingTask" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">Select Month
                                </a>
                                <div class="dropdown-menu dropdown-menu-right currencyStats" aria-labelledby="pendingTask" style="will-change: transform; height: 150px; overflow: auto;">
                                    <%-- <a class='dropdown-item' data-val='USD' href='javascript:void(0);'>USD</a>
                                    <a class="dropdown-item" data-val="INR" href="javascript:void(0);">INR</a>--%>
                                    <%=strMonths %>
                                </div>
                            </div>
                        </div>

                    </div>
                    <div class="widget-content">
                        <div class="tabs tab-content">
                            <div id="content_1" class="tabcontent">
                                <div id="revenueMonthly"></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div>
    </div>
    <script src="js/jquery-3.3.1.min.js"></script>
    <script src="plugins/apex/apexcharts.min.js"></script>
    <script src="js/widgets/modules-widgets.js"></script>
    <script>
        $(document).ready(function () {
            $(".currencyStats a").click(function () {
                var _this = $(this);
                var mn = _this.attr('data-mon');
                var mnt = _this.attr('data-mmm');
                var yr = _this.attr('data-yr');
                $("#revenueMonthly").empty();

                $(".revDe").empty();
                $(".revDe").append("Revenue - " + mnt + " " + yr);

                $.ajax({
                    type: 'POST',
                    url: "dashboard.aspx/DashBoardMonths",
                    data: "{mnth:'" + mn + "',yr:'" + yr + "'}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: "json",
                    async: false,
                    success: function (data) {
                        products = data.d;
                        var MonthlySale1 = data.d.MonthNYearSale;
                        var MonthlyMonths1 = data.d.MonthNYear;
                        var totalSales1 = 0;
                        for (var i = 0; i < MonthlySale1.length; i++) {
                            totalSales1 += MonthlySale1[i];
                        }
                        totalSales1 = totalSales1.toFixed(2);



                        var optionsDashCurrency = {
                            chart: {
                                fontFamily: 'Nunito, sans-serif',
                                height: 365,
                                type: 'area',
                                zoom: {
                                    enabled: false
                                },
                                dropShadow: {
                                    enabled: true,
                                    opacity: 0.3,
                                    blur: 5,
                                    left: -7,
                                    top: 22
                                },
                                toolbar: {
                                    show: false
                                },
                                events: {
                                    mounted: function (ctx, config) {
                                        const highest1 = ctx.getHighestValueInSeries(0);
                                        const highest2 = ctx.getHighestValueInSeries(1);

                                        ctx.addPointAnnotation({
                                            x: new Date(ctx.w.globals.seriesX[0][ctx.w.globals.series[0].indexOf(highest1)]).getTime(),
                                            y: highest1,
                                            label: {
                                                style: {
                                                    cssClass: 'd-none'
                                                }
                                            },
                                            customSVG: {
                                                SVG: '<svg xmlns="http://www.w3.org/2000/svg" width="15" height="15" viewBox="0 0 24 24" fill="#b10111" stroke="#fff" stroke-width="3" stroke-linecap="round" stroke-linejoin="round" class="feather feather-circle"><circle cx="12" cy="12" r="10"></circle></svg>',
                                                cssClass: undefined,
                                                offsetX: -8,
                                                offsetY: 5
                                            }
                                        })

                                        ctx.addPointAnnotation({
                                            x: new Date(ctx.w.globals.seriesX[1][ctx.w.globals.series[1].indexOf(highest2)]).getTime(),
                                            y: highest2,
                                            label: {
                                                style: {
                                                    cssClass: 'd-none'
                                                }
                                            },
                                            customSVG: {
                                                SVG: '<svg xmlns="http://www.w3.org/2000/svg" width="15" height="15" viewBox="0 0 24 24" fill="#e7515a" stroke="#fff" stroke-width="3" stroke-linecap="round" stroke-linejoin="round" class="feather feather-circle"><circle cx="12" cy="12" r="10"></circle></svg>',
                                                cssClass: undefined,
                                                offsetX: -8,
                                                offsetY: 5
                                            }
                                        })
                                    },
                                }
                            },
                            colors: ['#caa254'],
                            dataLabels: {
                                enabled: false
                            },
                            markers: {
                                discrete: [{
                                    seriesIndex: 0,
                                    dataPointIndex: 7,
                                    fillColor: '#000',
                                    strokeColor: '#000',
                                    size: 5
                                }]
                            },
                            subtitle: {
                                text: 'Total Sales',
                                align: 'left',
                                margin: 0,
                                offsetX: -10,
                                offsetY: 35,
                                floating: false,
                                style: {
                                    fontSize: '14px',
                                    color: '#333'
                                }
                            },
                            title: {
                                text: totalSales1 + " INR",
                                align: 'left',
                                margin: 0,
                                offsetX: -10,
                                offsetY: 0,
                                floating: false,
                                style: {
                                    fontSize: '25px',
                                    color: '#0e1726'
                                },
                            },
                            stroke: {
                                show: true,
                                curve: 'smooth',
                                width: 2,
                                lineCap: 'square'
                            },
                            series: [{
                                name: 'Sales',
                                data: MonthlySale1
                            }],
                            labels: MonthlyMonths1,
                            xaxis: {
                                axisBorder: {
                                    show: false
                                },
                                axisTicks: {
                                    show: false
                                },
                                crosshairs: {
                                    show: true
                                },
                                labels: {
                                    offsetX: 0,
                                    offsetY: 5,
                                    style: {
                                        fontSize: '12px',
                                        fontFamily: 'Nunito, sans-serif',
                                        cssClass: 'apexcharts-xaxis-title',
                                    },
                                }
                            },
                            yaxis: {
                                labels: {
                                    formatter: function (value, index) {
                                        //return (value / 1000) + 'K'
                                        return value + ' INR'
                                    },
                                    offsetX: -22,
                                    offsetY: 0,
                                    style: {
                                        fontSize: '12px',
                                        fontFamily: 'Nunito, sans-serif',
                                        cssClass: 'apexcharts-yaxis-title',
                                    },
                                }
                            },
                            grid: {
                                borderColor: '#e0e6ed',
                                strokeDashArray: 5,
                                xaxis: {
                                    lines: {
                                        show: true
                                    }
                                },
                                yaxis: {
                                    lines: {
                                        show: false,
                                    }
                                },
                                padding: {
                                    top: 0,
                                    right: 0,
                                    bottom: 0,
                                    left: -10
                                },
                            },
                            legend: {
                                position: 'top',
                                horizontalAlign: 'right',
                                offsetY: -50,
                                fontSize: '16px',
                                fontFamily: 'Nunito, sans-serif',
                                markers: {
                                    width: 10,
                                    height: 10,
                                    strokeWidth: 0,
                                    strokeColor: '#fff',
                                    fillColors: undefined,
                                    radius: 12,
                                    onClick: undefined,
                                    offsetX: 0,
                                    offsetY: 0
                                },
                                itemMargin: {
                                    horizontal: 0,
                                    vertical: 20
                                }
                            },
                            tooltip: {
                                theme: 'dark',
                                marker: {
                                    show: true,
                                },
                                x: {
                                    show: false,
                                }
                            },
                            fill: {
                                type: "gradient",
                                gradient: {
                                    type: "vertical",
                                    shadeIntensity: 1,
                                    inverseColors: !1,
                                    opacityFrom: .28,
                                    opacityTo: .05,
                                    stops: [45, 100]
                                }
                            },
                            responsive: [{
                                breakpoint: 575,
                                options: {
                                    legend: {
                                        offsetY: -30,
                                    },
                                },
                            }]
                        }

                        var chartV = new ApexCharts(
                            document.querySelector("#revenueMonthly"),
                            optionsDashCurrency
                        );
                        chartV.render();

                    }
                });
            })
        })
    </script>
</asp:Content>

