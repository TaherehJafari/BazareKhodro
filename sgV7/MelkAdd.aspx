<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MelkAdd.aspx.cs" Inherits="Admin_Melk" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--    <%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v12.1, Version=12.1.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxEditors.v12.1, Version=12.1.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v12.1, Version=12.1.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v12.1" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v12.1" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>--%>


    <link href='<%= ResolveUrl("~/Themes/Admin/Styles/Amlak.css")%>' rel="stylesheet" />
    <script src='<%= ResolveUrl("~/Themes/Admin/Js/jquery.min.js")%>'></script>
    <script src='<%= ResolveUrl("~/Themes/Admin/Js/jquery.blockUI.js")%>'></script>


    <%--  For Domtab--%>
    <script src='<%= ResolveUrl("~/Themes/Public/domtab/domtab.js")%>' type="text/javascript"></script>
    <link href='<%= ResolveUrl("~/Themes/Public/domtab/domtab.css")%>' rel="stylesheet" />

    <script type="text/javascript">
        //function SuccessSubmit() {
        //    location.reload();
        //}
        function fail(Msg) {
            success(Msg);
        }

    </script>
    <script type="text/javascript">
        function checkTemp(source, args) {
            var chkListModules = document.getElementById('<%= chAssignmentType.ClientID %>');
            var chkListinputs = chkListModules.getElementsByTagName("input");
            for (var i = 0; i < chkListinputs.length; i++) {
                if (chkListinputs[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

    <div class="register_title">
        <div class="MessageMelkAdd">
            لطفا فیلدهای ستاره دار را پر نمایید.
        </div>
    </div>
    <div id="MelkAdd">
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>--%>
        <div></div>
        <div class="MessageMelkAdd">
            <asp:Label ID="lblMessage" runat="server" Visible="false" ForeColor="Red"></asp:Label>
        </div>

        <asp:Panel ID="pnlMain" runat="server">


            <div class="domtab">
                <ul class="domtabs">
                    <li><a href="#what">سپردن ملک</a></li>
                    <li><a href="#how">تصویر ملک</a></li>

                </ul>
                <div>
                    <hr style="width: 730px; float: right;" />
                    <h2><a name="what" id="what"></a></h2>
                    <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                             <asp:CheckBox runat="server" Visible="false" ID="chIsSpecial" />
                            <div class="DivFieldsContainerSection">
                             
                                   <div class="divRight" style="width: 225px" id="divright8">
                                    <div class="DivFieldSection">
                                        <div class="Label">
                                            استان <font color="#FF0000">
<strong>*</strong>
</font>:
                                        </div>
                                        <asp:DropDownList ID="drpProvince" runat="server"
                                            Font-Names="Tahoma"
                                            Width="225px" AutoPostBack="true" OnSelectedIndexChanged="drpProvince_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" InitialValue="0" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator5" Display="Dynamic" ControlToValidate="drpProvince" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="divRight" id="divright2"  style="width: 225px">
                                    <div class="DivFieldSection">
                                        <div class="Label">
                                            شهر  <font color="#FF0000">
<strong>*</strong>
</font>:
                                        </div>
                                        <asp:DropDownList ID="drpcity" runat="server"
                                            Font-Names="Tahoma"
                                            Width="225px" AutoPostBack="true" OnSelectedIndexChanged="drpcity_SelectedIndexChanged" Enabled="false">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" InitialValue="0" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator7" Display="Dynamic" ControlToValidate="drpProvince" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="divRight" id="divright3" style="width: 225px">
                                    <div class="DivFieldSection">
                                        <div class="Label">
                                            منطقه  <font color="#FF0000">
<strong>*</strong>
</font>:
                                        </div>
                                        <asp:DropDownList ID="drpRegion" runat="server"
                                            Font-Names="Tahoma"
                                            Width="225px" Enabled="false">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" InitialValue="0" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator4" Display="Dynamic" ControlToValidate="drpRegion" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <br />
                                <br />
                                 <div class="divRight" id="divRight9" style="width: 600px">
                                    <div class="DivFieldSection">
                                      <div class="Label">کد مسکن</div>
                                    <asp:TextBox runat="server" ID="txtcode" Width="100px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                  
                                    </div>
                                </div>
                     <br /><br />
                                <div class="Clear" id="notclear">
                                    <div class="divRight" id="divRight12"  style="width: 600px">
                                        <div class="DivFieldSection">
                                            <div id="divRight11" class="Label">
                                                آدرس <font color="#FF0000">
<strong>*</strong>
</font>
                                            </div>
                                            <asp:TextBox runat="server" ID="txtAddress" Width="600px" Style="font-family: Tahoma; border: 1px solid #000000;" ToolTip="" />
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator1" Display="Dynamic" ControlToValidate="txtAddress" ErrorMessage="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <br />

                                <hr style="width: 100%; float: right;" />


                                <div class="divRight" id="divright4" style="width: 225px">
                                    <div class="DivFieldSection">
                                        <div class="Label">
                                            نوع ملک   <font color="#FF0000">
<strong>*</strong>
</font>
                                        </div>
                                        <asp:DropDownList ID="drpMelkType" runat="server"
                                            Font-Names="Tahoma"
                                            Width="230px">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" InitialValue="0" ForeColor="Red" ClientIDMode="Static" ID="vldRqLastName" Display="Dynamic" ControlToValidate="drpMelkType" ErrorMessage="*"></asp:RequiredFieldValidator>

                                    </div>
                                </div>


                                <div class="divRight" id="divright5" style="width: 225px">
                                    <div class="DivFieldSection">
                                        <div class="Label">نوع کاربری ملک</div>
                                        <asp:DropDownList ID="drpMelkUse" runat="server"
                                            Font-Names="Tahoma"
                                            Width="230px">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="divRight"  id="divright6" style="width: 230px">
                                    <div class="DivFieldSection">
                                        <div class="Label">موقعیت</div>
                                        <asp:DropDownList ID="drpPosition" runat="server"
                                            Font-Names="Tahoma"
                                            Width="230px">
                                        </asp:DropDownList>

                                    </div>
                                </div>
                                <br />
                                <br />

                                <div class="divRight" id="divRight14" style="width: 600px">
                                    <div class="DivFieldSection">
                                        <div class="Label">
                                            نوع واگذاری <font color="#FF0000">
<strong>*</strong>
</font>
                                        </div>
                                        <asp:CheckBoxList ID="chAssignmentType" runat="server" AutoPostBack="True" OnSelectedIndexChanged="chAssignmentType_SelectedIndexChanged" RepeatDirection="Horizontal"></asp:CheckBoxList>
                                        <asp:CustomValidator ID="valcheckBoxTemp" ValidationGroup="SaveMelk" runat="server" ClientValidationFunction="checkTemp" ErrorMessage="*"></asp:CustomValidator>

                                    </div>
                                </div>
                            </div>
                            <hr style="width: 100%; float: right;" />
                            <br />
                            <div class="divRight" style="width: 100%">

                                <div class="DivFieldSection priceparts" style="width: 235px; float: right; margin-left: 5px;">
                                    <div class="Label">قیمت هرمتر</div>
                                    <asp:TextBox runat="server" ID="txtPriceOnemeter" Width="100px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                    <asp:DropDownList ID="drpUnitPrice" runat="server"
                                        Font-Names="Tahoma"
                                        Width="130px">
                                    </asp:DropDownList>
                                </div>



                                <div class="DivFieldSection priceparts" style="width: 235px; float: right; margin-left: 5px;">
                                    <div class="Label">قیمت رهن</div>
                                    <asp:TextBox runat="server" ID="txtPricemortgage" Width="100px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" Enabled="False" />
                                    <asp:DropDownList ID="drpUnitPricemortgage" runat="server"
                                        Font-Names="Tahoma"
                                        Width="120px">
                                    </asp:DropDownList>
                                </div>
                                <div class="DivFieldSection priceparts"  id="divright7" style="width: 235px; float: right;">
                                    <div class="Label">قیمت فروش</div>
                                    <asp:TextBox runat="server" ID="txtAllprice" Width="100px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" Enabled="False" />
                                    <asp:DropDownList ID="drpUnitAllPrice" runat="server"
                                        Font-Names="Tahoma"
                                        Width="120px">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <br />
                            <br />
                            <div style="width: 100%; float: right;">
                                <div class="divRight priceparts" style="width: 350px">
                                    <div class="DivFieldSection">
                                        <div class="Label">قیمت اجاره</div>
                                        <asp:TextBox runat="server" ID="txtPriceRent" Width="130px" Style="font-family: Tahoma; border: 1px solid #000000; float: right;" ToolTip="" Enabled="False" />
                                        <asp:DropDownList ID="drpUnitPriceRent" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="150px">
                                        </asp:DropDownList>
                                    </div>
                                </div>


                                <div class="divRight priceparts" style="width: 348px">
                                    <div class="DivFieldSection">
                                        <div class="Label">قیمت وام</div>
                                        <asp:TextBox runat="server" ID="txtPriceLoan" Width="130px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                        <asp:DropDownList ID="drpUnitPriceLoan" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="150px">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>


                            <hr style="width: 100%; float: right;" />
                            <br />
                            <div style="width: 100%; float: right;">
                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">مساحت</div>
                                        <asp:TextBox runat="server" ID="txtArea" Width="170px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                        متر مربع
                                    </div>
                                </div>
                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">متراژ</div>
                                        <asp:TextBox runat="server" ID="txtMeter" Width="160px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                        متر مربع
                                    </div>
                                </div>
                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">زیربنا</div>
                                        <asp:TextBox runat="server" ID="txtInfrastructure" Width="170px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                        متر مربع 

                                    </div>
                                </div>




                            </div>
                            <br />
                            <br />
                            <div style="width: 100%; float: right;">
                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">تراکم</div>
                                        <asp:DropDownList ID="drpDensity" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="180px">
                                        </asp:DropDownList>

                                    </div>
                                </div>

                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">طول بر</div>
                                        <asp:TextBox runat="server" ID="txtLength" Width="180px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                        متر مربع
                                    </div>
                                </div>

                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">معبر</div>
                                        <asp:DropDownList ID="drpCrossing" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="180px">
                                        </asp:DropDownList>

                                    </div>
                                </div>


                            </div>
                            <br />
                            <br />
                            <div style="width: 100%; float: right;">
                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">متراژ تجاری</div>
                                        <asp:TextBox runat="server" ID="txtCommercialAreas" Width="170px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                        متر مربع
                                    </div>
                                </div>

                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">اصلاحی</div>
                                        <asp:TextBox runat="server" ID="txtCorrective" Width="170px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                        متر مربع
                                    </div>
                                </div>


                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">نما</div>

                                        <asp:DropDownList ID="drpView" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="150px">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <hr style="width: 100%; float: right;" />


                            </div>

                            <div style="width: 100%; float: right;">

                                <div class="divRight infof" style="width: 130px">
                                    <div class="DivFieldSection">
                                        <div class="Label">وضعیت سند</div>
                                        <asp:DropDownList ID="drpStatusDocument" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="140px">
                                        </asp:DropDownList>

                                    </div>
                                </div>

                                <div class="divRight infof1" style="width: 160px">
                                    <div class="DivFieldSection">
                                        <div class="Label">وضعیت سکونت</div>
                                        <asp:CheckBoxList ID="chStatusResidence" runat="server" RepeatDirection="Horizontal"></asp:CheckBoxList>
                                    </div>
                                </div>



                                <div class="divRight infof" style="width: 120px">
                                    <div class="DivFieldSection">
                                        <div class="Label">سن بنا</div>
                                        <asp:DropDownList ID="drpAge" runat="server"
                                            Font-Names="Tahoma" Width="122px">
                                            <asp:ListItem Value="0">انتخاب کنید</asp:ListItem>
                                            <asp:ListItem Value="1">صفر</asp:ListItem>
                                            <asp:ListItem Value="2">1</asp:ListItem>
                                            <asp:ListItem Value="3">2</asp:ListItem>
                                            <asp:ListItem Value="4">3</asp:ListItem>
                                            <asp:ListItem Value="5">4</asp:ListItem>
                                            <asp:ListItem Value="6">5</asp:ListItem>
                                            <asp:ListItem Value="7">6</asp:ListItem>
                                            <asp:ListItem Value="8">7</asp:ListItem>
                                            <asp:ListItem Value="9">8</asp:ListItem>
                                            <asp:ListItem Value="10">9</asp:ListItem>
                                            <asp:ListItem Value="11">10</asp:ListItem>
                                            <asp:ListItem Value="12">11</asp:ListItem>
                                            <asp:ListItem Value="13">12</asp:ListItem>
                                            <asp:ListItem Value="14">13</asp:ListItem>
                                            <asp:ListItem Value="15">14</asp:ListItem>
                                            <asp:ListItem Value="16">15</asp:ListItem>
                                            <asp:ListItem Value="17">16</asp:ListItem>
                                            <asp:ListItem Value="18">17</asp:ListItem>
                                            <asp:ListItem Value="19">18</asp:ListItem>
                                            <asp:ListItem Value="20">19</asp:ListItem>
                                            <asp:ListItem Value="21">20</asp:ListItem>
                                            <asp:ListItem Value="22">21</asp:ListItem>
                                            <asp:ListItem Value="23">22</asp:ListItem>
                                            <asp:ListItem Value="24">23</asp:ListItem>
                                            <asp:ListItem Value="25">24</asp:ListItem>
                                            <asp:ListItem Value="26">25</asp:ListItem>
                                            <asp:ListItem Value="27">قدیمی</asp:ListItem>
                                        </asp:DropDownList>

                                    </div>
                                </div>

                                <div class="divRight infof" style="width: 120px">
                                    <div class="DivFieldSection">
                                        <div class="Label">طبقه</div>
                                        <asp:DropDownList ID="drpFloors" runat="server"
                                            Font-Names="Tahoma"
                                            Width="122px">
                                            <asp:ListItem Value="0">انتخاب کنید</asp:ListItem>
                                            <asp:ListItem Value="1">زیرزمین</asp:ListItem>
                                            <asp:ListItem Value="2">پیلوت</asp:ListItem>
                                            <asp:ListItem Value="3">همکف</asp:ListItem>
                                            <asp:ListItem Value="4">اول</asp:ListItem>
                                            <asp:ListItem Value="5">دوم</asp:ListItem>
                                            <asp:ListItem Value="6">سوم</asp:ListItem>
                                            <asp:ListItem Value="7">چهارم</asp:ListItem>
                                            <asp:ListItem Value="8">پنجم</asp:ListItem>
                                            <asp:ListItem Value="9">ششم</asp:ListItem>
                                            <asp:ListItem Value="10">هفتم</asp:ListItem>
                                            <asp:ListItem Value="11">هشتم</asp:ListItem>
                                            <asp:ListItem Value="12">نهم</asp:ListItem>
                                            <asp:ListItem Value="13">دهم</asp:ListItem>
                                        </asp:DropDownList>

                                    </div>
                                </div>

                                <div class="divRight infof" style="width: 120px">
                                    <div class="DivFieldSection">
                                        <div class="Label">تعداد طبقه</div>

                                        <asp:DropDownList ID="drpNumberFloors" runat="server"
                                            Font-Names="Tahoma"
                                            Width="122px">
                                            <asp:ListItem Value="0">انتخاب کنید</asp:ListItem>
                                            <asp:ListItem Value="1">1</asp:ListItem>
                                            <asp:ListItem Value="2">2</asp:ListItem>
                                            <asp:ListItem Value="3">3</asp:ListItem>
                                            <asp:ListItem Value="4">4</asp:ListItem>
                                            <asp:ListItem Value="5">5</asp:ListItem>
                                            <asp:ListItem Value="6">6</asp:ListItem>
                                            <asp:ListItem Value="7">7</asp:ListItem>
                                            <asp:ListItem Value="8">8</asp:ListItem>
                                            <asp:ListItem Value="9">9</asp:ListItem>
                                            <asp:ListItem Value="10">10و بالاتر</asp:ListItem>

                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div style="width: 100%; float: right;">
                                <div class="divRight infof" style="width: 166px">
                                    <div class="DivFieldSection">
                                        <div class="Label">تعداد واحد</div>

                                        <asp:TextBox runat="server" ID="txtNumberUnits" Width="115px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                        متر مربع
                                    </div>
                                </div>

                                <div class="divRight infof" style="width: 166px">
                                    <div class="DivFieldSection">
                                        <div class="Label">تعداد اتاق خواب</div>

                                        <asp:DropDownList ID="drpNumberBedroom" runat="server"
                                            Font-Names="Tahoma" float="right"
                                            Width="150px">
                                            <asp:ListItem Value="0">انتخاب کنید</asp:ListItem>
                                            <asp:ListItem Value="1">1</asp:ListItem>
                                            <asp:ListItem Value="2">2</asp:ListItem>
                                            <asp:ListItem Value="3">3</asp:ListItem>
                                            <asp:ListItem Value="4">4</asp:ListItem>
                                            <asp:ListItem Value="5">5</asp:ListItem>

                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="divRight infof" style="width: 166px">
                                    <div class="DivFieldSection">
                                        <div class="Label">متراژ تراس</div>
                                        <asp:TextBox runat="server" ID="txtTerraceArea" Width="115px" Style="font-family: Tahoma; float: right; border: 1px solid #000000;" ToolTip="" />
                                        متر مربع
                                    </div>
                                </div>



                                <div class="divRight infof" style="width: 166px">
                                    <div class="DivFieldSection">
                                        <div class="Label">کفپوش</div>
                                        <asp:DropDownList ID="drpFlooring" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="158px">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div style="width: 100%; float: right;">
                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">سرویس آشپزخانه</div>
                                        <asp:DropDownList ID="drpKitchenService" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="200px">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="divRight infof" style="width: 226px">
                                    <div class="DivFieldSection">
                                        <div class="Label">سرویس بهداشتی</div>
                                        <asp:DropDownList ID="drpWcService" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="200px">
                                        </asp:DropDownList>
                                    </div>
                                </div>


                                <div class="divRight infof" style="width: 227px">
                                    <div class="DivFieldSection">
                                        <div class="Label">تلفن</div>
                                        <asp:DropDownList ID="drpTell" runat="server"
                                            Font-Names="Tahoma" Style="float: right"
                                            Width="200px">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>


                            <hr style="width: 100%; float: right;" />
                            <br />
                            <div style="width: 100%; float: right;">
                                <div class="divRight infof" style="width: 350px;">
                                    <div class="DivFieldSection">
                                        <div class="Label">توضیحات: </div>
                                        <asp:TextBox ID="txtDescription" runat="server" Width="100%"></asp:TextBox>
                                        <%-- <dx:aspxhtmleditor id="txtDescription" width="350px" righttoleft="True" runat="server">
                              <SettingsImageUpload UploadImageFolder="~/Upload/MelkAttributes"  />
                            </dx:aspxhtmleditor>--%>
                                    </div>
                                </div>



                                <div class="divRight infof" style="width: 348px;">
                                    <div class="DivFieldSection">
                                        <div class="Label">سایر امکانات: </div>
                                        <asp:TextBox ID="txtOtherFacilities" runat="server" Width="100%"></asp:TextBox>
                                        <%--   <dx:aspxhtmleditor id="txtOtherFacilities" width="350px" righttoleft="True" runat="server">
                              <SettingsImageUpload UploadImageFolder="~/Upload/MelkAttributes"  />
                            </dx:aspxhtmleditor>--%>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="Clear">
                                <div class="divRight infof1" style="width: 300px">
                                    <div class="DivFieldSection">
                                        <div class="Label">امتیازات</div>
                                        <asp:CheckBoxList ID="chFacilities" runat="server" RepeatDirection="Horizontal"></asp:CheckBoxList>

                                    </div>
                                </div>
                            </div>
                            <br />

                            <div style="float: right; width: 100%; direction: rtl; border: 2px solid #808080; margin-top: 40px; font-size: 10px;">
                                <div class="Label">امکانات</div>
                                <asp:CheckBoxList runat="server" ID="chOtherFacilities" RepeatDirection="Horizontal" RepeatColumns="7" Width="100%"></asp:CheckBoxList>
                                <br />

                            </div>
                            <br />
                            <br />
                            <div style="float: right; width: 100%; direction: rtl; border: 2px solid #808080; margin-top: 20px; font-size: 10px;"  >
                                <div class="facilities_list_title">مشخصات شما</div>
                                <div class="facilities_list">

                                    <asp:Label runat="server" ID="lblName" Width="75px">نام:</asp:Label>

                                    <asp:TextBox ID="txtName" runat="server" CssClass="textbox"></asp:TextBox>
                                    <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator3" Display="Dynamic" ControlToValidate="txtName" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                                <div class="facilities_list">
                                    <asp:Label runat="server" ID="Label4" Width="80px">نام خانوادگی:</asp:Label>
                                    <asp:TextBox ID="txtFamily" runat="server" CssClass="textbox"></asp:TextBox>
                                    <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator6" Display="Dynamic" ControlToValidate="txtFamily" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </div>
                                <div class="facilities_list">
                                    <asp:Label runat="server" ID="Label1" Width="75px">ایمیل:</asp:Label>
                                    <asp:TextBox ID="txtEmail" CssClass="textbox" runat="server"></asp:TextBox>
                                </div>

                                <div class="facilities_list">
                                    <asp:Label runat="server" ID="Label2" Width="75px">تلفن ثابت:</asp:Label>
                                    <asp:TextBox ID="txtTell" runat="server" CssClass="textbox"></asp:TextBox>
                                </div>

                                <div class="facilities_list">
                                    <asp:Label runat="server" ID="Label3" Width="75px">تلفن همراه:</asp:Label>
                                    <asp:TextBox ID="txtMobile" runat="server" CssClass="textbox"></asp:TextBox>
                             <%--       <asp:RequiredFieldValidator runat="server" ValidationGroup="SaveMelk" ForeColor="Red" ClientIDMode="Static" ID="RequiredFieldValidator2" Display="Dynamic" ControlToValidate="txtMobile" ErrorMessage="*"></asp:RequiredFieldValidator>
                             --%>   </div>
                            </div>
                            </div>
                   
                        </ContentTemplate>
                        <Triggers>
                            <%--  <asp:PostBackTrigger ControlID="btnSubmit" />--%>
                        </Triggers>
                    </asp:UpdatePanel>

                </div>
                <div>
                    <h2><a name="how" id="how"></a></h2>
                    <asp:HiddenField ID="hfImagename" runat="server" />

                    <div class="Clear">

                        <div class="DivFieldSection" style="direction: rtl">
                            سایز عکس 
                         عرض:
                            <asp:Label ID="lblSizeImageW" runat="server" Style="direction: rtl" Text="600"></asp:Label>px
                        طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction: rtl" Text="600"></asp:Label>px باشد    
                         <asp:HiddenField ID="lblSizeImageSmall" Value="50*50" runat="server" />
                        </div>
                    </div>
                    <br />
                    <div class="DivFieldSection">
                        <div class="DomtabLabel">عکس: </div>
                        <asp:FileUpload ID="FileUpload" runat="server" EnableViewState="true" ViewStateMode="Enabled" CssClass="FileUpload" />
                    </div>

                    <div class="DivFieldSection">
                        <asp:Image ID="ProductImage" Visible="false" Width="50" Height="50" runat="server" />
                    </div>

                    <br />

                    <div class="DivFieldSection">
                        <div class="DomtabLabel">آدرس</div>
                        <asp:TextBox runat="server" ID="txtAdress" CssClass="FileUpload" ToolTip="" />
                    </div>


                    <br />

                    <div class="DivFieldSection">
                        <div class="DomtabLabel">عنوان</div>
                        <asp:TextBox runat="server" ID="txttitle" CssClass="FileUpload" ToolTip="" />

                    </div>
                    <br />


                    <div id="Div1" class="DivFieldSection">
                        <%--<asp:Button ID="Button1" runat="server" Text="ثبت" CssClass="Submit"  onclick="btnSubmit_Click" />--%>
                        <asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false"
                            OnClick="btnDeleteImage_Click1" />
                    </div>

                </div>

            </div>


            <br />
            <div id="Div3" class="DivFieldSection" style="width: 100%; float: right; text-align: center;">
                <asp:Button ID="btnSubmit" runat="server" Text="ثبت" CssClass="Submit" ValidationGroup="SaveMelk" OnClick="btnSubmit_Click" />
            </div>
        </asp:Panel>
    </div>
</asp:Content>

