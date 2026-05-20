<%@ Page Language="C#" AutoEventWireup="true" CodeFile="paymentrequest.aspx.cs" Inherits="paymentrequest" %>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="canonical" href='<%= Request.Url.AbsoluteUri %>' />
    <script src="/Admin/js/jquery-3.3.1.min.js"></script>
        <script type="text/javascript">
           $(document).ready(function () {
               $("#nonseamless").submit();
           });
       </script>
    <title></title>
</head>
<body>
    <form id="nonseamless" method="post" name="redirect" action="https://secure.ccavenue.com/transaction.do?command=initiateTransaction"> 
        <input type="hidden" id="encRequest" name="encRequest" value="<%=strEncRequest%>"/>
        <input type="hidden" name="access_code" id="Hidden1" value="<%=strAccessCode%>"/>
        
    </form>
</body>
</html>