<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SendEmailEdit.aspx.cs" Inherits="Admin_Send" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxSpellChecker" tagprefix="dx" %>

<%@ Register assembly="DevExpress.Web.ASPxSpellChecker.v15.2" namespace="DevExpress.Web.ASPxSpellChecker" tagprefix="dx" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
 <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
<script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>
        
    <script type="text/javascript" >
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }
        
        function fail(Msg) {
            success(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">

   <div class="DivFieldsContainerSection">
        <div class="Clear" runat="server" id="divTitle" >
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">عنوان</div>
        <asp:TextBox runat="server" ID="txtTitle"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
         <br />
        <div class="Clear">
                <div class="divRight" style="width:600px"  >
                <div class="DivFieldSection"  >
                <div class="Label">متن: </div>
                        <dx:ASPxHtmlEditor ID="txtDescription"  Width="600px"  RightToLeft="True"     runat="server">
                        <SettingsImageUpload UploadImageFolder="~/Upload/Send"  />
                        </dx:ASPxHtmlEditor>
                </div>
            </div>
         </div>
       </div>
    </form>
</body>
</html>