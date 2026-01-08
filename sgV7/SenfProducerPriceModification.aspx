<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfProducerPriceModification.aspx.cs" Inherits="SenfProducerPriceModification" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:content id="Content1" contentplaceholderid="head" runat="Server">
    <style>
        legend {
            color: #665f5f !important;
            font-size: 18px !important;
            margin-bottom: 12px !important;
            width: 100% !important;
            padding-bottom: 10px;
        }
    </style>
    <script type="text/javascript">
        function showProductPopup() {
            var input = $("#<%=txtSelecedProduct.ClientID %>");
            input.focus();
            var val = input.val();
            input.val('');
            input.val(val);
        }
        function LoadNewTree(searchString) {
            $("#<%= btnHidden.ClientID %>").click();
        }
        function SetHeight() {
            return "150px";
        }
        function SetWidth() {
            return "300px";
        }
        function SetMarginRight() {
            return "200px";
        }
        function SetLeft() {
            return "auto !important";
        }
        function SetScroll() {
            return "scroll";
        }
        function fail(Msg) {
            alert(Msg);
        }
    </script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnHidden" EventName="Click" />
            <asp:PostBackTrigger ControlID="btnSubmitSearch"  />
            <asp:PostBackTrigger ControlID="btnUpload"   />
        </Triggers>
        <ContentTemplate>
            <asp:Panel ID="Panel3" GroupingText="ثبت قیمت و اصلاح دسته جمعی قیمت گذاری روی محصولات" CssClass="col-lg-12 col-xs-12 col-sm-12" Style="direction: rtl; 
padding: 15px;" runat="server">
                <div style="margin-bottom: 1%;margin-top:1%;text-align: justify;line-height:2.5" class="col-md-12 col-sm-12 col-xs-12">این ماژول این امکان را در اختیار تامین کننده و فروشنده کالا قرار میدهد که بتواند با صرف کمترین زمان ، قیمت گذاری روی محصولات سایت را انجام دهد و فروشگاه خود را به مخاطبین سایت معرفی کنید . همچنین میتواند قیمت های قبلی ثبت شده را ویرایش نماید</div>
                <asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server">
                    <asp:Panel ID="pnlSearch" Style="direction: rtl;" CssClass="innerserchdiv" runat="server">

                        <div style="padding: 12px; text-align: right;">
                            <span class="col-lg-12 col-xs-12 col-sm-12" style="font-weight: bold; font-size: 16px;background-color: #bcc6d3;
padding: 10px;margin-bottom:1%;border-radius: 4px;">1-دریافت فایل اکسل</span>
                           
                            <div  style="line-height: 2.5;text-align: justify;">تامین کننده  گرامی : برای ثبت قیمت و یا اصلاح قیمت های قبلی ثبت شده میتوانید گروه محصول مورد نظر خود را انتخاب و در صورت نیاز ، پارامترهای جستجویی که شما را به کالاهای هدفتان نزدیک تر میکند را انتخاب نمایید و سپس دکمه دریافت فایل اکسل محصولات را کلیک نمایید
                         
              <br />
                            پس از دریافت فایل اکسل ، میتوانید در ستون های زیر تغییرات مورد نظر خود را اعمال و فایل تغییر یافته را در قسمت بارگذاری فایل ، آپلود کنید .
                            </div>
                      
                        </div>
                        <br />
                        <div class="Search" style="margin-bottom: 12px;margin-top: -34px;">
                            <div>
                                <span class="col-lg-12 col-xs-12 col-sm-12" style="" >دسته بندی محصولات
                                </span>
                                <div class="col-lg-3 col-sm-3 col-xs-12">
                                    <asp:Button ID="btnHidden" Style="display: none" runat="server" OnClick="btnHidden_Click" />
                                    <asp:TextBox ID="txtSelecedProduct" AutoCompleteType="Disabled" runat="server" CssClass="form-control" onkeyup="LoadNewTree(this.value)"  />
                                    <ajaxToolkit:PopupControlExtender ID="popProduct" runat="server" BehaviorID="ProdPopBehave"
                                        TargetControlID="txtSelecedProduct" PopupControlID="tvCatPro" Position="Bottom">
                                        <Animations>
                                          <OnShow>
                                            <Sequence>
                                                <StyleAction Attribute="width" ValueScript="SetWidth();"/>  
                                                <StyleAction Attribute="height" ValueScript="SetHeight();"/>   
                                                <StyleAction Attribute="overflow" ValueScript="SetScroll();"/>   
                                                <StyleAction Attribute="left" ValueScript="SetLeft();"/>   
                                                <StyleAction Attribute="margin-right" ValueScript="SetMarginRight();"/>  
                                                <HideAction Visible="true" />   
                                                <FadeIn duration="0.2" fps="20"></FadeIn> 
                                            </Sequence>
                                         </OnShow>
                                        </Animations>
                                    </ajaxToolkit:PopupControlExtender>
                                    <asp:TreeView ID="tvCatPro" runat="server" ShowLines="true" OnSelectedNodeChanged="tvCatPro_SelectedNodeChanged"
                                        BackColor="White" PopulateNodesFromClient="true" CssClass="tree " OnTreeNodePopulate="PopulateNode" EnableClientScript="true">
                                    </asp:TreeView>

                  
                                    <asp:Repeater ID="repProductDetail" runat="server" EnableViewState="true" OnItemDataBound="repProductDetail_ItemDataBound">
                                        <HeaderTemplate>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                             <div class="CategoryTypeLiteralDiv" style="margin-bottom:10px">
                                                 <div class="product_titlesearch">
                                                    <asp:CheckBox EnableViewState="false" runat="server" ID="chb" Visible="false" />
                                                    <asp:Label runat="server" ID="lblTitle" Text='<%#Eval("Title")%>'></asp:Label>
                                                 </div>
                                                 <div class="scroll " style="max-height: 210px; overflow-y: auto;">
                                                    <asp:HiddenField runat="server" ID="hfAttribute" Value='<%#Eval("Id")%>' />
                                                    <asp:HiddenField runat="server" ID="hfType" Value='<%#Eval("Type")%>' />
                                                    <asp:HiddenField runat="server" ID="hfDependenceId" />
                                                    <asp:CheckBoxList EnableViewState="false" ClientIDMode="AutoID" CssClass="CategoryTypeLiteralDiv_ch" runat="server" ID="chbl" Visible="false"></asp:CheckBoxList>
                                                    <asp:DropDownList EnableViewState="false" ClientIDMode="AutoID" CssClass="CategoryTypeLiteralDiv_ch selectpicker form-control" runat="server" ID="drp" data-live-search="true" title="Nothing selected" Visible="false"></asp:DropDownList>
                                                 </div>
                                                 <div class="details">
                                                 </div>
                                              </div>
                                            </ItemTemplate>
                                           </asp:Repeater>
                                    <asp:Label ID="Label1" ForeColor="Red" Visible="false" runat="server">امکان انتخاب گروه کالاها وجود ندارد</asp:Label>
                                    <asp:HiddenField ID="hfCatId" runat="server" />
                                         </div>
                                <br />
                                <div class="col-lg-12 col-sm-12 col-xs-12" style="margin-bottom: 17px;">
                                    <asp:Button ID="btnSubmitSearch" class="col-lg-2 col-sm-2" CssClass="Submit" runat="server" Text="دریافت فایل اکسل محصولات" OnClick="btnSubmitSearch_Click" />
                                </div>
                            </div>
                        </div>
                        <hr />
                        <div style="padding: 12px;  text-align: right;" class="col-lg-12 col-xs-12 col-sm-12">
                            <span class="col-lg-12 col-xs-12 col-sm-12" style="font-weight: bold; font-size: 16px;background-color: #bcc6d3;
padding: 10px;margin-bottom:1%;border-radius: 4px;">2-بارگذاری فایل اکسل</span>
                       
                            <div style="line-height:2.5;text-align: justify;"><span style="font-weight:600">ستون قیمت پیشنهادی شما به تومان :</span> در این ستون میتوانید قیمت کالا را به صورت عددی وارد نمایید مثلا 12000
                                <br />
<span style="font-weight:600">ستون قیمت پیشنهادی به صورت متنی :</span> میتوانید مثلا عبارات زیر را قرار دهید ، به علت نوسانات قیمت استعلام بگیرید و یا در واتساپ پیام دهید . در صورتی که ستون بالا را پرکرده اید نیازی به وارد کردن این ستون نمی باشد 
                                 <br />
<span style="font-weight:600">ستون توضیح اصلی کالا :</span> این ستون اجباری نیست . میتوانید نام کالا را قید نمایید
                                 <br />
<span style="font-weight:600">ستون توضیحات فرعی کالا :</span> این ستون اجباری نیست ، میتوانید توضیح در مورد محصول بنویسید مثلا داراری گارنتی 1 ساله
   <br />
                           فایل اکسل تغییر یافته را در قسمت زیر بارگذاری کنید.(دقت کنید فرمت ذخیره سازی فایل xls , xlsxیا همان Excel WorkBook  باشد)
                            </div>
                            <br />
                 
                            <asp:FileUpload ID="FileUpload1" CssClass="Submit" runat="server" />
                            <asp:Button ID="btnUpload" Text="بارگذاری فایل اکسل و ذخیره تغییرات" OnClick="btnUpload_Click" CssClass="Submit" runat="server" />
                        </div>
                    </asp:Panel>
                </asp:Panel>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder1" runat="Server">
</asp:content>
<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">
</asp:content>

