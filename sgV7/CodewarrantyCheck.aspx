<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="CodewarrantyCheck.aspx.cs" Inherits="News" %>

<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>
<%@ Register Assembly="Heidarpour.WebControlUI" Namespace="Heidarpour.WebControlUI" TagPrefix="rhp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href='<%=ResolveUrl("Themes/Public/Paging/News.css")%>' rel="stylesheet" />
    <script type="text/javascript">
        function SuccessSubmit(msg) {
            alert(msg);
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">

    <div class="container News News-pg fullPage">
        <div class="col-md-12 col-sm-12 col-xs-12 News-main">

            <asp:PlaceHolder ID="plcId" runat="server">

                <h1 class="news-title col-md-12">فعال کردن کد گارانتی محصول
                </h1>

            </asp:PlaceHolder>
            <asp:Panel ID="pnlComment" runat="server">

                <div class="col-md-12 col-sm-12 col-xs-12 noPad">

                    <div id="divComment">
                        <div class="col-md-12 col-sm-12 col-xs-12 noPad" id="tblComment">
                            <div class="form-group col-sm-4 col-xs-12">
                                کد گارانتی
                                <asp:TextBox ID="txtBarcode" runat="server" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                                    ControlToValidate="txtBarcode" Display="Dynamic" ErrorMessage="*"
                                    ForeColor="Red" ValidationGroup="SaveBarcode">
                                </asp:RequiredFieldValidator>
                            </div>

                            <div class="form-group col-sm-4 col-xs-12" style="margin-top: 1.3vw;">
                                <asp:Button ID="BtnSave" ValidationGroup="SaveBarcode" CssClass="btn btn-primary" ClientIDMode="Static" runat="server" Text="بررسی کد" class="btnSendModule" OnClick="BtnSave_Click" />
                            </div>
                        </div>
                    </div>

                </div>
                <br />
                <div class="col-md-6 col-sm-6 col-xs-12">
                    <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                        MessageType="Submit" Visible="False" />
                </div>
                <div id="divDetail" runat="server" visible="false" class="col-md-7 col-sm-12 col-xs-12">
                    <div class="panel panel-success">
                        <div class="panel-heading">
                            <span class="panel-title">اطلاعات کد گارانتی</span>
                        </div>
                        <div class="panel-body">
                            <asp:DetailsView ID="dvCodewarranty" runat="server" Width="100%" AutoGenerateRows="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="4" ForeColor="Black" GridLines="none">
                                <EditRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
                                <Fields>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            عنوان کالا :
                                            <asp:Label ID="LblName" runat="server" Text='<%#Eval("ProductName") %>'></asp:Label>
                                            <br />
                                            نام نماینده :
                                            <asp:Label ID="lblAdminName" runat="server" Text='<%#Eval("AdminName") %>'></asp:Label>
                                            <br />
                                            تاریخ انقضاء  :
                                            <asp:Label ID="lblExipreDate" runat="server" Text='<%#Function.ConvertToShamsi(DateTime.Parse(Eval("ExpireDate").ToString())) %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Fields>

                                <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                                <HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />

                            </asp:DetailsView>

                        </div>

                    </div>
                    <div class="form-group col-sm-12 col-xs-12">
                        <asp:LinkButton ID="btnActiceCode" class="btnSendModule" CssClass="btn btn-success pull-left" runat="server" OnClick="btnActiceCode_Click">فعال کردن کد گارانتی </asp:LinkButton>

                    </div>

                </div>

                <div id="divshowInfo" runat="server" visible="false" class="col-md-7 col-sm-12 col-xs-12">
                    <div class="panel panel-success">
                        <div class="panel-heading">
                            <span class="panel-title">مشخصات  </span>

                        </div>
                        <div class="panel-body">
                            <asp:DetailsView ID="DetailsViewInfo" runat="server" Width="100%" AutoGenerateRows="False" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="4" ForeColor="Black" GridLines="none">
                                <EditRowStyle BackColor="#CC3333" Font-Bold="True" ForeColor="White" />
                                <Fields>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            نام و نام خانوادگی :
                                            <asp:Label ID="LblName" runat="server" Text='<%#Eval("FullName") %>'></asp:Label>
                                            <br />
                                            کد ملی :
                                            <asp:Label ID="lblAdminName" runat="server" Text='<%#Eval("NationalCode") %>'></asp:Label>
                                            <br />
                                            موبایل   :
                                            <asp:Label ID="lblExipreDate" runat="server" Text='<%#Eval("Mobile") %>'></asp:Label>
                                              <br />
                                            تاریخ تولد   :
                                            <asp:Label ID="Label1" runat="server" Text='<%#Eval("BrithDayDate").ToString().Length==0?"": Eval("BrithDayDate").ToString() %>'></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Fields>

                                <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                                <HeaderStyle BackColor="#333333" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
                            </asp:DetailsView>
                        </div>
                    </div>
                </div>

                <div id="divInsertInfo" runat="server" visible="false" class="col-md-7 col-sm-12 col-xs-12">
                    <div class="panel panel-success">
                        <div class="panel-heading">
                            <span class="panel-title">ورود مشخصات  </span>

                        </div>
                        <div class="panel-body">
                            <div>
                                <div class="col-md-12 noPad">
                                    <div class="form-group col-sm-7">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                            ControlToValidate="txtName" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="SaveInfo">
                                        </asp:RequiredFieldValidator>
                                        <span>نام</span>
                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                                        
                                    </div>
                                    <div class="form-group col-sm-7">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                            ControlToValidate="txtFamily" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="SaveInfo">
                                        </asp:RequiredFieldValidator>
                                        <span>نام خانوادگی </span>
                                        <asp:TextBox ID="txtFamily" runat="server" CssClass="form-control"></asp:TextBox>
                                        
                                    </div>
                                    <div class="form-group col-sm-7">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                                            ControlToValidate="txtCodeMeli" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="SaveInfo">
                                        </asp:RequiredFieldValidator>
                                        <span>کد ملی </span>
                                        <asp:TextBox ID="txtCodeMeli" runat="server" CssClass="form-control"></asp:TextBox>
                                        
                                         <asp:RegularExpressionValidator ValidationGroup="SaveInfo" ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtCodeMeli" Display="Dynamic" ForeColor="Red"
                                    ErrorMessage="کد ملی وارد شده صحیح نیست" ValidationExpression="^\d{10}"> </asp:RegularExpressionValidator>
                                    </div>
                                    <div class="form-group col-sm-7">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                                            ControlToValidate="txtMobile" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="SaveInfo">
                                        </asp:RequiredFieldValidator>
                                        <span>موبایل</span>
                                        <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control"></asp:TextBox>
                                        
                                           <asp:RegularExpressionValidator ValidationGroup="SaveInfo" ID="RgMobile"  runat="server" ControlToValidate="txtMobile" Display="Dynamic" ForeColor="Red"
                                    ErrorMessage="تلفن همراه وارد شده صحیح نیست" ValidationExpression="^\d{11}"> </asp:RegularExpressionValidator>
                                    </div>
                                     <div class="form-group col-sm-7">
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server"
                                            ControlToValidate="txtWeight" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="SaveInfo">
                                        </asp:RequiredFieldValidator>
                                        <span>وزن</span>
                                        <asp:TextBox ID="txtWeight" runat="server" CssClass="form-control"></asp:TextBox>
                                      
                                        
                                    </div>
                                    <div class="form-group col-sm-7">
                                         <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server"
                                            ControlToValidate="txtBrithDayDate" Display="Dynamic" ErrorMessage="*"
                                            ForeColor="Red" ValidationGroup="SaveInfo">
                                        </asp:RequiredFieldValidator>
                                        <span>تاریخ تولد</span>                           
                                        <br />
                                         <rhp:DatePicker ID="txtBrithDayDate" runat="server" DatePersian="" LabelText=""
                                             lang="fa-IR" MaxLength="10" placeholder="آیکون را کلیک نمایید" ShowOthers="False"
                                             ShowWeekNumbers="False" ToolTip="برای انتخاب روی آیکون کلیک نمایید"></rhp:DatePicker>
                                       
                                    </div>
                                    <div class="form-group col-sm-7 col-xs-12">
                                        <asp:Button ID="btnsaveInfo" ValidationGroup="SaveInfo" CssClass="btn btn-primary pull-left" ClientIDMode="Static" runat="server" Text="ثبت مشخصات" class="btnSendModule" OnClick="btnsaveInfo_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </div>


    </div>
</asp:Content>


