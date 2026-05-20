<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Our-Story.aspx.cs" Inherits="Our_Story" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <div class="section-full content-inner" style="background:#FFFEFD;">
           <div class="hidden-xs"> <img src="<%=strImg %>" /></div>
            <div class="hidden-lg hidden-md visible-xs"> <img src="<%=strImgM %>" /></div>
        <div class="container">
           <%-- <div class="section-head text-black text-center" style="margin-bottom: 0px; border-top: none !important">
                <h2 class="text-primary m-b10">Our Story</h2>
                <div class="dlab-separator-outer m-b0">
                    <div class="dlab-separator text-primary style-icon"><i class="flaticon-spa text-primary"></i></div>
                </div>

            </div>--%>

            <div class="content-block">

                <div class="section-full content-inner">
                    <div class="container">
                           
                        <div class="row">
                            <div class="col-md-1"></div>
                       
                            <div class="col-md-10 text-center" style="padding: 0px 60px;">
                                      <div style="visibility:hidden;" id="reasons"></div>
                                <p><%=strStory %></p>

                            </div>
                            <div class="col-md-1"></div>
                        </div>


                    </div>
                </div>
                

            </div>
        </div>
    </div>

</asp:Content>

