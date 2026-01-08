<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CategoryAdd.aspx.cs" Inherits="Admin_CategoryAdd" %>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>


    <link href="../Themes/Admintheme/Styles/Grid.css" rel="stylesheet" />
    <script src="../Themes/Admintheme/Js/jquery.min.js"></script>
    <script src="../Themes/Admintheme/Js/jquery.blockUI.js"></script>
    <script type="text/javascript">


        function SuccessSubmit() {
            window.top.window.RefreshPage();
        }

        function fail(Msg) {
            alert(Msg);
        }
    </script>

    <style>
        #wizHeader li .prevStep {
            background-color: #669966;
        }

            #wizHeader li .prevStep:after {
                border-left-color: #669966 !important;
            }

        #wizHeader li .currentStep {
            background-color: #50849C;
        }

            #wizHeader li .currentStep:after {
                border-left-color: #50849C !important;
            }

        #wizHeader li .nextStep {
            background-color: #C2C2C2;
        }

            #wizHeader li .nextStep:after {
                border-left-color: #C2C2C2 !important;
            }

        #wizHeader {
            list-style: none;
            overflow: hidden;
            font: 18px Helvetica, Arial, Sans-Serif;
            margin: 0px;
            padding: 0px;
        }

            #wizHeader li {
                float: left;
            }

                #wizHeader li a {
                    color: white;
                    text-decoration: none;
                    padding: 10px 0 10px 55px;
                    background: brown; /* fallback color */
                    background: hsla(34,85%,35%,1);
                    position: relative;
                    display: block;
                    float: left;
                }

                    #wizHeader li a:after {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent; /* Go big on the size, and let overflow hide */
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid hsla(34,85%,35%,1);
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        left: 100%;
                        z-index: 2;
                    }

                    #wizHeader li a:before {
                        content: " ";
                        display: block;
                        width: 0;
                        height: 0;
                        border-top: 50px solid transparent;
                        border-bottom: 50px solid transparent;
                        border-left: 30px solid white;
                        position: absolute;
                        top: 50%;
                        margin-top: -50px;
                        margin-left: 1px;
                        left: 100%;
                        z-index: 1;
                    }

                #wizHeader li:first-child a {
                    padding-left: 10px;
                }

                #wizHeader li:last-child {
                    padding-right: 50px;
                }

                #wizHeader li a:hover {
                    background: #FE9400;
                }

                    #wizHeader li a:hover:after {
                        border-left-color: #FE9400 !important;
                    }

        .content {
            height: 150px;
            padding-top: 75px;
            text-align: center;
            background-color: #F9F9F9;
            font-size: 48px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div>
            <asp:Wizard ID="Wizard1" runat="server" ActiveStepIndex="0" OnFinishButtonClick="Wizard1_FinishButtonClick" OnNextButtonClick="Wizard1_NextButtonClick" OnPreviousButtonClick="Wizard1_PreviousButtonClick" Width="100%" DisplaySideBar="false" StartNextButtonStyle-CssClass="Submit" StartNextButtonText="مرحله ی بعد" StepNextButtonStyle-CssClass="Submit" StepNextButtonText="مرحله ی بعد" StepPreviousButtonStyle-CssClass="Submit" StepPreviousButtonText="مرحله ی قبلی" FinishCompleteButtonText="ثبت نهایی" FinishPreviousButtonStyle-CssClass="Submit" FinishCompleteButtonStyle-CssClass="Submit" FinishPreviousButtonText="مرحله ی قبلی" Font-Names="Verdana" Font-Size="1.0em">
                <HeaderTemplate>
                    <ul id="wizHeader">
                        <asp:Repeater ID="SideBarList" runat="server">
                            <ItemTemplate>
                                <li>
                                    <a class="<%# GetClassForWizardStep(Container.DataItem) %>" title="<%#Eval("Name")%>">
                                        <%# Eval("Name")%></a> </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </HeaderTemplate>
                <WizardSteps>
                    <asp:WizardStep ID="WizardStep1" runat="server" Title="اطلاعات اصلی">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:HiddenField ID="hfImagename" runat="server" />
                                <div class="DivFieldsContainerSection">

                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div class="Label">عنوان</div>
                                                <asp:TextBox runat="server" ID="txtTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                                <asp:RequiredFieldValidator runat="server" ForeColor="Red" ClientIDMode="Static" ID="vldRqTitle" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div class="Label">تگ گروه کالا </div>
                                                <asp:TextBox runat="server" ID="txtTagTitle" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div class="Label">کلمات کلیدی</div>
                                                <asp:TextBox runat="server" ID="txtKeyword" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                                <p>کلمات کلیدی با کاما از هم جداکنید مثال(شرکت،دانلود) </p>
                                                <%-- <asp:RequiredFieldValidator runat="server" ForeColor="Red"   ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtTitle" ErrorMessage="*"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="DivFieldSection" style="direction: rtl">
                                        سایز عکس 
                         عرض:
                                        <asp:Label ID="lblSizeImageW" runat="server" Style="direction: rtl" Text="600"></asp:Label>px
                        طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction: rtl" Text="600"></asp:Label>px باشد    
                         <asp:HiddenField ID="lblSizeImageSmall" Value="50*50" runat="server" />
                                        <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                                    </div>
                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div class="Label">عکس: </div>
                                                <asp:FileUpload ID="FileUpload" runat="server" />
                                                <asp:Image ID="ProductImage" Visible="false" Width="100" Height="100" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                              <br />

                                     <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div class="Label">قابلیت مقایسه: </div>
                                               <asp:CheckBox ID="chCompare" Checked="false"  runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                              <br />

              
              <div id="Show"  class="Clear">
               <div class="divRight" style="width:600px"  >
      <div class="DivFieldSection"  >
        <div  id="Div8" runat="server"  class="Label">تغییر نمایش عکس </div>
      <asp:CheckBox ID="ChekRsize" Checked="false"  runat="server" />
         (  با فعال کردن این گزینه  عکس شما متناسب با سایز داده شده تغیر می کند  در صورتی که عکس شما با فرمت png باشد  و ضمینه عکس شفاف (Transparent) این گزینه را غیر فعال کنید)
      </div>
                   
            </div>
         </div>
                                    <br />
                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div class="Label">توضیحات: </div>
                                                <asp:TextBox ID="txtDescription" TextMode="MultiLine" Rows="6" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" runat="server"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div class="Label">MetaDescription : </div>
                                                <asp:TextBox ID="txtMetaDescription" TextMode="MultiLine" Rows="6" Width="400px" Style="font-family: Tahoma; border: 1px solid #000000;" runat="server"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>
                                    <br />

                                    <div id="Div3" class="DivFieldSection">

                                        <asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false"
                                            OnClick="btnDeleteImage_Click1" />
                                    </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnDeleteImage" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </asp:WizardStep>
                    <asp:WizardStep ID="WizardStep2" runat="server" Title="تنظیمات صفحه">

                        <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div>
                                    <asp:RadioButtonList Style="float: right;" runat="server" ID="rblType" OnSelectedIndexChanged="rblType_SelectedIndexChanged" AutoPostBack="true" RepeatDirection="Horizontal" Width="40%" CssClass="productoffdt">
                                        <asp:ListItem Text="نمایش زیردسته ها" Value="1" Selected="True"></asp:ListItem>



                                        <asp:ListItem Text="نمایش محصولات " Value="2"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <asp:Panel runat="server" ID="pnlCategory">
                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div id="txtShow" runat="server" class="Label">نمایش زیرگروهها </div>
                                                <asp:CheckBox ID="ChbShowSubCategories" AutoPostBack="true" OnCheckedChanged="ChbShowSubCategories_CheckedChanged" runat="server" />(در صورت انتخاب این گزینه در صفحه لیست دسته بندیها زیر دسته های مربوطه نمایش داده می شود)
                                            </div>
                                        </div>
                                    </div>

                                    <br />


                                    <asp:PlaceHolder ID="PlcShowProduct" Visible="false" runat="server">
                                        <div class="Clear">
                                            <div class="divRight" style="width: 600px">
                                                <div class="DivFieldSection">
                                                    <div id="Div5" runat="server" class="Label">نمایش محصولات درزیر گروه </div>
                                                    <asp:CheckBox ID="ChbShowProduct" AutoPostBack="true" OnCheckedChanged="ChbShowProduct_CheckedChanged" runat="server" />(در صورت انتخاب این گزینه درهر زیر دسته محصولات مر بوط به زیر دسته رانمایش می دهد)
                                                </div>
                                            </div>


                                        </div>

                                        <div class="Clear" id="Product" runat="server">
                                            <div class="divRight" style="width: 600px">
                                                <div class="DivFieldSection">
                                                    <div id="Div7" runat="server" class="Label">تعداد کالا نمایشی</div>
                                                    <asp:TextBox ID="txtProduct" Text="4" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:PlaceHolder>


                                    <br />

                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div id="Div1" runat="server" class="Label">نمایش محبوبترین کالاها </div>
                                                <asp:CheckBox ID="chFavoritProduct" runat="server" OnClick="CheckChangeFavoritProduct();" />(در صورت انتخاب این گزینه در صفحه لیست دسته بندیها محبوبترین کالاها نمایش داده می شود)
                                            </div>
                                        </div>
                                        <div class="divRight" style="width: 600px" id="FavoritProductCnt">
                                            <div class="DivFieldSection">
                                                <div id="Div6" runat="server" class="Label">تعداد </div>
                                                <asp:TextBox ID="txtFavoritProductCnt" Width="50px" runat="server" />
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="rq" ControlToValidate="txtFavoritProductCnt" ErrorMessage="عدد حداکثر 2 رقمی وارد شود" ValidationExpression="^\d{1,2}$"></asp:RegularExpressionValidator>

                                                <span>ترتیب نمایش در صفحه</span>
                                                <asp:TextBox ID="txtFavoritProductOrder" Width="50px" runat="server">
                                               
                                                </asp:TextBox>
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="RegularExpressionValidator1" ControlToValidate="txtFavoritProductOrder" ErrorMessage="عدد حداکثر1 رقمی وارد شود" ValidationExpression="^\d{1}$"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>

                                    </div>

                                    <br />
                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div id="Div2" runat="server" class="Label">نمایش پرفروشترین کالاها </div>
                                                <asp:CheckBox ID="chMaxSeller" runat="server" OnClick="CheckChangeMaxSeller();" />(در صورت انتخاب این گزینه در صفحه لیست دسته بندیها پرفروشترین کالاها نمایش داده می شود)
                                            </div>
                                        </div>
                                        <div class="divRight" style="width: 600px" id="MaxSeller">
                                            <div class="DivFieldSection">
                                                <div class="Label">تعداد </div>
                                                <asp:TextBox ID="txtMaxSellerCnt" Width="50px" runat="server" />
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="RegularExpressionValidator4" ControlToValidate="txtMaxSellerCnt" ErrorMessage="عدد حداکثر 2 رقمی وارد شود" ValidationExpression="^\d{1,2}$"></asp:RegularExpressionValidator>

                                                <span>ترتیب نمایش در صفحه</span>
                                                <asp:TextBox ID="txtMaxSellerOrder" Width="50px" runat="server">
                                                
                                                </asp:TextBox>
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="RegularExpressionValidator2" ControlToValidate="txtMaxSellerOrder" ErrorMessage="عدد حداکثر1 رقمی وارد شود" ValidationExpression="^\d{1}$"></asp:RegularExpressionValidator>


                                            </div>
                                        </div>

                                    </div>

                                    <br />
                                    <div class="Clear">
                                        <div class="divRight" style="width: 600px">
                                            <div class="DivFieldSection">
                                                <div id="Div4" runat="server" class="Label">نمایش جدیدترین کالاها </div>
                                                <asp:CheckBox ID="chNewer" runat="server" OnClick="CheckChangeNewer();" />(در صورت انتخاب این گزینه در صفحه لیست دسته بندیها جدیدترین کالاها نمایش داده می شود)
                                            </div>
                                        </div>
                                        <div class="divRight" style="width: 600px" id="NewerCnt">
                                            <div class="DivFieldSection">
                                                <div class="Label">تعداد </div>
                                                <asp:TextBox ID="txtNewerCnt" Width="50px" runat="server" />
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="RegularExpressionValidator3" ControlToValidate="txtNewerCnt" ErrorMessage="عدد حداکثر 2 رقمی وارد شود" ValidationExpression="^\d{1,2}$"></asp:RegularExpressionValidator>

                                                <span>ترتیب نمایش در صفحه</span>
                                                <asp:TextBox ID="txtNewerOrder" Width="50px" runat="server">
                                                
                                                </asp:TextBox>
                                                <asp:RegularExpressionValidator runat="server" Display="Dynamic" ForeColor="Red" ID="RegularExpressionValidator5" ControlToValidate="txtNewerOrder" ErrorMessage="عدد حداکثر1 رقمی وارد شود" ValidationExpression="^\d{1}$"></asp:RegularExpressionValidator>

                                            </div>

                                        </div>
                                    </div>

                                    <br />
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </asp:WizardStep>
                </WizardSteps>
            </asp:Wizard>

        </div>
    </form>


    <script type="text/javascript">

        $(document).ready(function () {
            if ($('#<%=chNewer.ClientID %>').is(':checked'))
                $('#NewerCnt').show();
            else
                $('#NewerCnt').hide();


            if ($('#<%=chMaxSeller.ClientID %>').is(':checked'))
                $('#MaxSeller').show();
            else
                $('#MaxSeller').hide();


            if ($('#<%=chFavoritProduct.ClientID %>').is(':checked'))
                $('#FavoritProductCnt').show();
            else
                $('#FavoritProductCnt').hide();
        });
        function CheckChangeNewer() {

            if ($('#<%=chNewer.ClientID %>').is(':checked'))
                $('#NewerCnt').show();
            else
                $('#NewerCnt').hide();
        }

        function CheckChangeMaxSeller() {

            if ($('#<%=chMaxSeller.ClientID %>').is(':checked'))
                $('#MaxSeller').show();
            else
                $('#MaxSeller').hide();
        }

        function CheckChangeFavoritProduct() {

            if ($('#<%=chFavoritProduct.ClientID %>').is(':checked'))
                $('#FavoritProductCnt').show();
            else
                $('#FavoritProductCnt').hide();
        }

    </script>



</body>
</html>
