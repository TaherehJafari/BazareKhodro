<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GalleryImageAdd.aspx.cs" Inherits="Admin_GalleryImage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <title></title>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
               
                <%--<asp:HiddenField runat="server" ID="hfColor" Value="#ffffff"/>
                --%>     <asp:HiddenField ID="hfFileUploadImage" runat="server" />

                <asp:HiddenField ID="hfImagename" runat="server" />
                <div class="DivFieldsContainerSection">

                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عکس: </div>
                                <asp:FileUpload ID="FileUpload" runat="server" />
                                <asp:Image ID="ProductImage" Visible="false" runat="server" />
                                             <div class="DivFieldSection" style="direction:rtl" runat="server" id="SizeImage">
                   سایز عکس 
                         عرض: <asp:Label ID="lblSizeImageW" runat="server" Style="direction:rtl" ></asp:Label>px
                        طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction:rtl" ></asp:Label>px باشد    
                         <%-- <asp:HiddenField ID="lblSizeImageSmall"  runat="server" />--%>
                  <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction:rtl" ></asp:Label>
                  <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff"/>
                         </div>
                            </div>
                        </div>

                    </div>
                    <br />
              
              <div id="Show"  class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  id="Div1" runat="server"  class="Label">تغییر نمایش عکس </div>
      <asp:CheckBox ID="ChekRsize" Checked="false"  runat="server" />
         (  با فعال کردن این گزینه  عکس شما متناسب با سایز داده شده تغیر می کند  در صورتی که عکس شما با فرمت png باشد  و ضمینه عکس شفاف (Transparent) این گزینه را غیر فعال کنید)
      </div>
                   
            </div>
         </div>
                        <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />
                              <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">ویژه</div>
                                <asp:CheckBox ID="chbSpecial" runat="server" />
                                                    </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear" runat="server" visible="false" id="Password">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">پسورد</div>
                                <asp:TextBox runat="server" ID="txtPass" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">توضیحات</div>
                                <asp:TextBox runat="server" ID="txtDescription" Rows="3" TextMode="MultiLine" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <br />

                    <div id="Div3" class="DivFieldSection">
                        <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false"
                            OnClick="btnDeleteImage_Click1" />
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
                <asp:PostBackTrigger ControlID="btnDeleteImage" />
            </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
