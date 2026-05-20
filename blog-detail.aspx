<%@ Page Title="Blogs | Healthcare Beauty" Language="C#" MasterPageFile="~/main.master" AutoEventWireup="true" CodeFile="blog-detail.aspx.cs" Inherits="blog_detail" %>

<%@ Register Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <asp:PlaceHolder ID="MetaPlaceHolder" runat="server"></asp:PlaceHolder>
      <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <style>
        .blog-img-sec {
            height: 530px;
            display: flex;
            justify-content: center;
            align-items: center;
            background-repeat: no-repeat;
            background-position: center;
            position: relative
        }

        .dlab-post-media {
            position: relative;
            z-index: 1;
            height: 100%;
        }

        .blog-post {
            width: auto;
            height: 100%;
        }

        .blog-img-sec .blur-img {
            position: absolute;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background-size: cover;
            background-position: center;
            filter: url(/img/blur.svg#blur);
            filter: blur(15px) grayscale(0.5);
            -webkit-filter: blur(15px) grayscale(0.5);
        }

            .blog-img-sec .blur-img img {
                width: 100%;
                height: 100%;
                opacity: 1;
                transition: opacity 400ms ease;
                transform-style: preserve-3d;
            }

        .dlab-post-media.dlab-img-effect img {
            width: auto !important;
            height: 100%;
        }

        /*      new blog detail page style starts here*/
        html {
            scroll-behavior: smooth;
        }

        .lnkYes {
            float: right;
            border: 2px solid #e78a03 !important;
            color: #e78a03;
        }

        .lnkNo {
            float: left;
            border: 2px solid #f03d21 !important;
            color: #f03d21;
        }

        .main-sec h2 {
            font-size: 28px;
        }

        .entry-content li strong {
            color: unset;
        }
        /*new blog details page style ends here*/
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ft1" runat="server"></asp:ToolkitScriptManager>
    <div class="content-area blog-content-area mt-100" style="background: white;">
        <div class="breadgram-sec-1">
            <div class="breadcrumb-part">
                <div class="container">
                    <div class="row">
                        <div class="col-md-12">
                            <ul>
                                <li><a href="https://www.healthcarebeauty.in">Home <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                                </span></a></li>
                                <li><a href="/blogs.aspx">Blogs <span class="icon-1"><i class="fa fa-angle-right" aria-hidden="true"></i>
                                </span></a></li>
                                <li><%=strBlogName %></li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <section class="blog-new-detail">
            <div class="container">
                <div class="row">
                    <div class="col-md-8">
                        <div class="detail-left">
                            <div class="blog-post blog-single blog-style-1 bloggrid pr-5">
                                <div class="dlab-post-title">
                                    <h1 class="entry-title"><a href="javascript:void(0);"><%=strBlogName %></a></h1>
                                </div>
                                <p>By <%=strPostedBy %> -  <%=strDateTime %></p>
                                <div class="blog-img-sec">
                                    <div class="dlab-post-media dlab-img-effect">

                                        <img src="/<%=strBigImage %>" alt="Thumb Image">
                                    </div>
                                    <div class="blur-img">
                                        <img src="/<%=strBigImage %>" alt="Thumb Image">
                                    </div>
                                </div>
                                <%=strArticles %>

                                <div class="main-sec">
                                    <div class="dlab-post-text">
                                        <div class="entry-content">
                                            <%=strFullDesc %>
                                            <%=strArticleDescription %>
                                        </div>
                                    </div>
                                </div>
                                <div class="accordion no-gap details-accoedion" id="accordionblog2" runat="server">
                                    <div class="panel">
                                        <div class="acod-head">
                                            <h6 class="acod-title">
                                                <a href="#" data-toggle="collapse" data-target="#new-blog" class="collapsed" aria-expanded="false">
                                                    <span class="article-head">Sources</span>

                                                </a></h6>
                                        </div>

                                        <div id="new-blog" class="acod-body collapse acod-content" data-parent="#accordionblog2" style="">
                                            <div class="reflinks active">
                                                <ul>
                                                    <%=strSources %>
                                                </ul>
                                            </div>
                                        </div>
                                    </div>
                                </div>



                                <div class="about-author" id="idAuthor" runat="server">
                                    <h2>About The Author</h2>

                                    <div class="about-author-timeline">
                                        <div class="row">
                                            <div class="col-md-2">
                                                <a href="#">
                                                    <%=strAuthorImage %>
                                                </a>
                                            </div>
                                            <div class="col-md-10">
                                                <h3><a href="#"><%=strAuthorName %></a></h3>
                                                <p>
                                                    <%=strAuthorDesc %>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>


                                <div class="readnext" id="idBlogCatg" runat="server">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <h2>Read This Next</h2>

                                        </div>
                                        <%=strCatgBlogs %>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="detail-right">
                            <asp:Label ID="lblStatus" Visible="false" runat="server" Width="100%"></asp:Label>
                            <%--<div class="question-form d-none">
                                <div class="question-text">
                                    <h3>Ask Our Specialists</h3>
                                    <p>Tell us a little more about yourself so we can deal with your enquiry.</p>
                                </div>
                                <div class="question-input">
                                    <div class="form-group">
                                        <div class="contect_form1">
                                            <span class="fa fa-user"></span>
                                            <span class="wpcf7-form-control-wrap user-name">
                                                <asp:TextBox runat="server" ID="txtName" placeholder="Name *" CssClass="wpcf7-form-control wpcf7-text wpcf7-validates-as-required" />
                                                <asp:RequiredFieldValidator ID="rfv1" runat="server" Display="Dynamic" ControlToValidate="txtName" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <div class="contect_form1">
                                            <span class="fa fa-phone"></span>
                                            <span class="wpcf7-form-control-wrap user-mobile">
                                                <asp:TextBox runat="server" placeholder="Mobile Number *" class="input_field" MaxLength="10" ID="number" CssClass="wpcf7-form-control wpcf7-text wpcf7-tel wpcf7-validates-as-required wpcf7-validates-as-tel" />
                                                <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="number" FilterType="Custom" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ControlToValidate="number" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <div class="contect_form1">
                                            <span class="fa fa-crosshairs"></span>
                                            <span class="wpcf7-form-control-wrap select-service">
                                                <asp:TextBox runat="server" ID="ddlProduct" placeholder="Product *" CssClass="wpcf7-form-control wpcf7-text wpcf7-validates-as-required" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ControlToValidate="ddlProduct" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <div class="contect_form1">
                                            <span class="fa fa-map-marker"></span>
                                            <span class="wpcf7-form-control-wrap select-city">
                                                <asp:TextBox runat="server" ID="ddlCity" placeholder="City *" CssClass="wpcf7-form-control wpcf7-text wpcf7-validates-as-required" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="ddlCity" ForeColor="Red" SetFocusOnError="true" ErrorMessage="Field can't be empty" ValidationGroup="contact"></asp:RequiredFieldValidator>
                                            </span>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <div class="contect_form1">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <div class="contect_btn">
                                            <asp:Button Text="submit" ID="btnSubmit" CssClass="wpcf7-form-control wpcf7-submit" OnClick="btnSubmit_Click" ValidationGroup="contact" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix"></div>
                            <div class="ysno-sec">
                                <div id="post_helpful" class="sidebar-helpful">
                                    <h4>Was this article helpful?</h4>
                                    <ul>
                                        <asp:UpdatePanel ID="UseFul" runat="server">
                                            <ContentTemplate>
                                                <li>
                                                    <asp:LinkButton ID="yes" runat="server" OnClick="lnkYes_Click" CssClass="lnkYes">Yes</asp:LinkButton></li>
                                                <li>
                                                    <asp:LinkButton ID="no" runat="server" OnClick="lnkNo_Click" CssClass="lnkNo">No</asp:LinkButton></li>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </ul>
                                </div>
                            </div>--%>
                            <div class="clearfix"></div>
                            <div class="sidebar-stories" id="idRelatedStories" runat="server">
                                <h4>Relevant Blogs</h4>
                                <%=strRelatedStories %>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>

