<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ImageAddSepahan.aspx.cs" Inherits="Admin_ImageAddSepahan" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    
<link href="../Themes/Admintheme/Module/jquery-ui-1.9.1.custom.css" rel="stylesheet"  type="text/css" />
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>     
 

    <style>
        .imageerror {
  background-color: #ffedee;
  background-image: url("../images/danger.png") !important;
  background-position: right 5px center;
  background-repeat: no-repeat;
  border-radius: 5px;
  box-shadow: 0 0 1px 0 #ffb6b7;
  color: #f86566;
  float: right;
  height: auto;
  min-width: 220px;
  padding: 0 23px;
  position: relative;
  right: 10px;
  text-align: center;
  width: auto;
  margin-bottom:10px;
}


    </style>
    <script type="text/javascript" >
        $(document).ready(function () {
            $.blockUI({ message: null });
        });
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
    <script type="text/javascript" >
        $(document).ready(function () {
            $(window).load(function () { $.unblockUI(); });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional"  >
        <contenttemplate>
                       <asp:UpdateProgress ID="updateProgress" AssociatedUpdatePanelID="UpdatePanel" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>
    <asp:HiddenField ID="hfImagename" runat="server" />
              <asp:HiddenField ID="hfFileUploadImage" runat="server" />
   <div class="DivFieldsContainerSection">

       <div class="imageerror">
           <p class="matn">
             لطفا عکس با یکی از پسوندهای
               .jpg , .gif , .png , .jpeg , .bmp 
               و حجم کمتر از 
               یک مگا بایت و با سایر ذکر شده باشد.
               (ترجیحا برای بلال بردن سرعت باز گزاری سایت از عکس با پسوند .jpg و سایز زیر 100 کیلوبایت استفاده کنید)
           </p>
       </div>
         <div class="Clear">
            
              <div class="DivFieldSection" style="direction:rtl" runat="server" id="SizeImage">
                   سایز عکس 
                         عرض: <asp:Label ID="lblSizeImageW" runat="server" Style="direction:rtl" ></asp:Label>px
                        طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction:rtl" ></asp:Label>px باشد    
                         <%-- <asp:HiddenField ID="lblSizeImageSmall"  runat="server" />--%>
                     <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff"/>                  
                    <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction:rtl" ></asp:Label>
                         </div>
         </div>
         <br />
        <div class="Clear">
               <div class="divRight" >
      <div class="DivFieldSection"  >
          <div  class="Label">عکس: </div>
          <asp:FileUpload ID="FileUpload" runat="server" />
     
      </div>
            </div>
                  <div class="DivFieldSection">
  <asp:Image ID="ProductImage" Visible="false" Width="50" Height="50"  runat="server" />
                      </div>
         </div>
         <br />
      
        <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">آدرس</div>
        <asp:TextBox runat="server" ID="txtAdress"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
   
         <br />
              <div class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">عنوان</div>
        <asp:TextBox runat="server" ID="txttitle"  Width="400px" style="font-family:Tahoma; border:1px solid #000000;" ToolTip="" />
      </div>
            </div>
         </div>
      <br />
              
              <div id="Show"  class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  id="txtShow" runat="server"  class="Label">نمایش </div>
      <asp:CheckBox ID="chbShow" runat="server" />
      </div>
                   
            </div>
         </div>
         <br />
        <div class="Clear">
         <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  class="Label">تاریخ شروع</div>
         <asp:TextBox ID="txtStartDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
         <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="vldRqComment" Display="Dynamic" ControlToValidate="txtStartDate" ErrorMessage="*"></asp:RequiredFieldValidator>
      </div>
            </div>
         </div>
              <br />
        <div class="Clear">
          <div class="divRight" style="width:600px"  >
              <div class="DivFieldSection"  >
                <div  class="Label">تاریخ پایان</div>
                 <asp:TextBox ID="txtEndDate" Lang="fa" Style="width: 200px" runat="server"></asp:TextBox>
                 <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtEndDate" ErrorMessage="*"></asp:RequiredFieldValidator>
              </div>
            </div>
         </div>
         <br />
          <div id="Div3" class="DivFieldSection">
<asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit"  onclick="btnSubmit_Click" />
              <asp:Label runat="server" ID="lblMsg" ForeColor="red"></asp:Label> 
<asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false" 
                  onclick="btnDeleteImage_Click1" />
          </div>
</contenttemplate>
          <Triggers>
        <asp:PostBackTrigger ControlID = "btnSubmit"/>
        <asp:PostBackTrigger ControlID = "btnDeleteImage"/>
    </Triggers>
       </asp:UpdatePanel>
    </form>

     <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.core.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/calendar.js"></script>
    <script src="../Themes/Public/Paging/datepicker/Js/jquery.ui.datepicker-cc-fa.js"></script>

    <script type="text/javascript">

        $.datepicker.setDefaults($.datepicker.regional['fa']);
        $(function () {

            $('#<%=txtEndDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });
            $('#<%=txtStartDate.ClientID %>').datepicker({
                dateFormat: 'yy/mm/dd',

            });
        });
    </script>
</body>
</html>
