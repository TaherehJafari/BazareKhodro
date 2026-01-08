<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdvTypeAdd.aspx.cs" Inherits="Admin_AdvTypeAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Themes/Admin/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admin/Js/jquery.min.js"></script>
    <script src="../Themes/Admin/Js/jquery.blockUI.js"></script>
    <title></title>

    <script type="text/javascript">
        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            success(Msg);
        }
    </script>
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
            margin-bottom: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="DivFieldsContainerSection">
                    <div class="imageerror">
                        <p class="matn">
                            لطفا عکس با یکی از پسوندهای
               .gif , .png , .bmp ,.svg
               و حجم کمتر از 
               یک مگا بایت و با سایر ذکر شده باشد.
               (ترجیحا برای بالا بردن سرعت بار گزاری سایت از عکس با پسوند .jpg و سایز زیر 100 کیلوبایت استفاده کنید)
                        </p>
                    </div>
                    <div class="Clear">
                        <div class="divRight" style="width: 600px">
                            <div class="DivFieldSection">
                                <div class="Label">عنوان  :</div>
                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                            </div>
                        </div>
                    </div>
                    <div class="DivFieldSection">
                        <div class="Label">عکس: </div>
                        <asp:FileUpload ID="fUploadImage" runat="server" onchange="SetImg(this);" />
                        <asp:HiddenField ID="hfImagename" runat="server" />
                        <asp:HiddenField ID="hfFileUploadImage" runat="server" />
                    </div>
                    <div class="DivFieldSection">
                        <asp:Image ID="ProductImage" Width="50" Height="50" runat="server" />
                        <div id="image_container" runat="server"></div>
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
            </Triggers>
        </asp:UpdatePanel>
        <script type="text/javascript">
            function sendFile(file) {
                var formData = new FormData();
                formData.append('file', $('#f_UploadImage')[0].files[0]);
                formData.append('PublicId', 63);
                $.ajax({
                    type: 'post',
                    url: '<%: this.ResolveClientUrl("~/fileUploaderAdSite.ashx") %>',
                    data: formData,
                    success: function (status) {
                        if (status.split(',')[0] == 'Ok') {
                            var my_path = "Upload/Image/Small/" + status.split(',')[1];
                            $('#<%=image_container.ClientID %>').append(' <div   class="upload_thumbnail upload_thumbnail_temp first-image col-md-2 col-sm-3 col-xs-6" style="padding: 5px;">   <a style="cursor:pointer;position: absolute;"  id="' + status.split(',')[1].split(".")[0] + '"  onclick="DeleteImage(this.id)"  ><img src="Themes/Admintheme/Image/Grid/deletet.png" class="btn-delete" title="حذف" style="padding: 2px;"></a> <img width="100" height="100" src=' + my_path + ' alt="" style="max-width: 100%;border: 1px solid #bf1f1f;" ></div>')
                            chek = true;
                        }
                        else {
                            stop();
                            alert(status.split(',')[1])
                        }
                    },
                    processData: false,
                    contentType: false,
                    error: function () {
                        alert("ارتباط با سرور قطع می باشد دوباره تلاش کنید");
                    }
                });
            }

            function SetImg(fUImg) {
                $("#progressBar > .ui-progressbar-value").width(0)
                $("#WaitUpload").show();
                $('#<%=fUploadImage.ClientID %>').attr("src", "../Upload/News/Large/637044077822336315.jpg");                
            }
        </script>
    </form>
</body>
</html>
