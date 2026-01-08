<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="HallMapManage.aspx.cs" Inherits="Admin_Concert_HallMapManage" %>
<%@ Register Assembly="HRaz.MessageBox" Namespace="HRaz.MessageBox" TagPrefix="MSG" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="Panel1" GroupingText="مدیریت برنامه ها" Style="direction: rtl; background-color: white;" runat="server">
         <asp:HiddenField ID="hfImagename" runat="server" />
        <div style="text-align: left;">
            <asp:ImageButton ID="btnBack" ImageUrl="~/Themes/Admintheme/Image/back.png" PostBackUrl="~/Admin/Concert/HallManage.aspx"
                data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="بازگشت" ToolTip="بازگشت"
                runat="server" />
        </div>
        <hr />
        <div id="divStep0" runat="server">
            <div style="direction: rtl; color: blue; text-align: right">
                <h4>راهنمایی :</h4>
                <span style="color: green; font-weight: bold;">شکل هندسی ناحیه :</span><br />
                در این قسمت شکل هندسی جایگاه را مشخص می کنید(جندضلعی نا منظم/4 ضلعی(مربع-مستطیل)/دایره-بیضی)
                <br />
                <div dir="rtl">

                    <span style="color: green; font-weight: bold;">مختصات ناحیه :</span>
                    <br />
                    در چند ضلعی باید تک تک نقاط مرزی مشخص شود.هر نقطه با دومقدار و به وسیله یک ویرگول از هم جدا میشوند و همچنین هر دو نقطه هم با یک ویرگول از هم جدا میشوند.مثال(159,193,170,197,186,199)
                    <br />
                    در چهارضلعی باید دو نقطه رو مشخص کنیم اول نقطه بالا سمت چپ و بعدش نقطه پایین سمت راست که در مجموع 4 عدد باید نوشته شود.
                    <br />
                    در دایره باید سه عدد را وارد کنید که دو عدد اول نشان دهنده مرکز دایره و عدد سوم نشان دهنده شعاع دایره است.
                    <br />
                    <span style="color: red">برای بدست آوردن نقاط مرزی میتوانید تصویر سالن را بااستفاده از نرم افزار</span>Paint<span style="color: red">باز کرده و بانگه داشتن اشاره گر موس بر روی تصویر، نقاط داده شده را بدست آورید</span>
                </div>

                <br />

                <asp:GridView ID="gvblock" runat="server" AutoGenerateColumns="False" Width="100%" CellPadding="3" OnRowDataBound="OnRowDataBound" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px">
                    <Columns>
                         
                        <asp:TemplateField HeaderText="جایگاه" ItemStyle-Width="10%">
                            <ItemTemplate>
                                <asp:Label ID="lblBlockName" runat="server" Text=<%#Eval("BlockName").ToString() %>></asp:Label>
                                <asp:Label ID="lblBlockId" runat="server"  Visible="false" Text='<%#Eval("BlockId") %>'></asp:Label>
                            </ItemTemplate>

                            <HeaderStyle CssClass="gridHeader" />

                            <ItemStyle CssClass="gridCell" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="شکل هندسی ناحیه" ItemStyle-Width="10%">
                            <ItemTemplate>
                                <asp:DropDownList ID="drpShape" runat="server"></asp:DropDownList>

                            </ItemTemplate>

                            <HeaderStyle CssClass="gridHeader" />

                            <ItemStyle CssClass="gridCell" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="مختصات ناحیه" ItemStyle-Width="80%">
                            <ItemTemplate>
                                <asp:TextBox ID="TextBoxCoordinate" runat="server" CssClass="textboxx"
                                    ReadOnly="false" Style="text-align: center;" Width="100%"></asp:TextBox>

                            </ItemTemplate>

                            <HeaderStyle CssClass="gridHeader" />

                            <ItemStyle CssClass="gridCell" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                    <RowStyle ForeColor="#000066" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                </asp:GridView>
                <br />
                <table>

                    <tr>
                        <td>تصویر :
                        </td>
                        <td>
                            <asp:FileUpload ID="FileUploadHallMap" runat="server" />
                            <asp:Image ID="HallImage" Visible="false" runat="server" Width="50px" />
                            <div class="DivFieldSection" style="direction: rtl" runat="server" id="SizeImage">
                                    سایز عکس 
                                   عرض: <asp:Label ID="lblSizeImageW" runat="server" Style="direction: rtl"></asp:Label>px
                                    طول:<asp:Label ID="lblSizeImageH" runat="server" Style="direction: rtl"></asp:Label>px باشد    
                                    <asp:Label ID="lblSizeImageSmall" runat="server" Style="direction: rtl"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hfColor" Value="#ffffff" />
                                </div>
                                <br />
                        </td>

                    </tr>

                    <tr>
                        <td></td>
                        <td>&nbsp;</td>
                    </tr>


                </table>
                <asp:Button ID="btnsubmit" runat="server" ValidationGroup="btnsubmit" Text="ثبت نقشه سالن" CssClass="btn btn-info" OnClick="btnsubmit_Click" />
                  <asp:Button ID="btnDeleteImage" runat="server" Text="حذف عکس" CssClass="Submit" Visible="false"
                            OnClick="btnDeleteImage_Click1" />
                <br />
                 <MSG:MessageBox ID="MessageBox" runat="server" CloseMessage="بستن" Message="خطا."
                                    MessageType="Submit" Visible="False" />
            </div>
        </div>


    </asp:Panel>
</asp:Content>


