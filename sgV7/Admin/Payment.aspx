<%@ Page Title="" Language="C#" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="Payment.aspx.cs" Inherits="Admin_PaymentAdd" %>
<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<title>روش پرداخت</title>
    <script src="../Themes/Admintheme/Js/Grid.js" type="text/javascript"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="Add" style="overflow: none; display: none">
    </div>
    <asp:Panel ID="Panel3" GroupingText="روش پرداخت" Style="direction: rtl; font-family: Tahoma"
        runat="server">

      <%--  &nbsp;<asp:Panel ID="Panel1" GroupingText="" Style="direction: rtl" runat="server" >
            <div class="DivFieldSection">
                <asp:ImageButton ID="btnAdd" OnClientClick="OpenPayment('');" ImageUrl="~/Themes/Admintheme/Image/add.png"
                    data-toggle="tooltip" data-original-title="Default tooltip" AlternateText="جدید" ToolTip="جدید"
                    runat="server" />
              
            </div>
        </asp:Panel>--%>
        <asp:Panel ID="Panel4" GroupingText="" Width="100%"   Style="direction: rtl" runat="server" >
<asp:RadioButtonList ID="rdPayment"  RepeatColumns="6"  AutoPostBack="true" Width="100%"  OnSelectedIndexChanged="rdPayment_SelectedIndexChanged" RepeatLayout="Table" runat="server" CssClass="toppay"></asp:RadioButtonList>
</asp:Panel>
    
        <asp:Panel ID="Panel2" GroupingText=" " Style="direction: rtl" runat="server" >
            <asp:UpdatePanel ID="UpdatePanel" runat="server" UpdateMode="Conditional">
                <Triggers>
              
                   <%-- <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
        --%>
                </Triggers>
                <ContentTemplate>
                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <ProgressTemplate>
                            <div>
                                <div class="raDiv">
                                </div>
                                <div class="raTransp">
                                </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>

                            &nbsp;<asp:Panel ID="Panel5" GroupingText="" Style="direction: rtl;float:right;" runat="server" >
                                    <table width="100%" style="float:right;"  class="paymm" >
   
                <tr>

                                        <td>
                  <div class="lbl">     نمایش در سایت
                      </div>
                    
      <div class="payy"> <asp:CheckBox ID="chbActive" runat="server" /></div>
                    </td>

                    </tr>
                                        <tr>
                    <td>
                       <div class="lbl">  توضیحات

</div>  
                        <div class="payy">                 
<asp:TextBox ID="txtdes" Rows="2" TextMode="MultiLine" runat="server"></asp:TextBox>
                            </div>
                    </td>

              
                </tr>
        
            </table>



   


        </asp:Panel>
              

                    <asp:GridView ID="grdBankInfo" runat="server" PagerStyle-CssClass="FooterGrid" AllowPaging="true"
                        PagerSettings-Visible="false" Width="100%" HeaderStyle-CssClass="HeadGrid" AutoGenerateColumns="False"
                        DataKeyNames="Id" CssClass="table-data">
                        <Columns>
                       <asp:TemplateField HeaderText="انتخاب">
                           <ItemTemplate >
                                 <asp:CheckBox ID="ChbActiveBank" Checked='<%#Eval("Active") %>'     runat="server" />

                           </ItemTemplate>
                       </asp:TemplateField>

<asp:BoundField DataField="BankName" HeaderText="بانک" />
<asp:BoundField DataField="AccountOwner" HeaderText="نام صاحب حساب" />
<asp:BoundField DataField="AccountNumber" HeaderText="شماره حساب" />
<asp:BoundField DataField="CardNumber" HeaderText="شماره کارت" />
<asp:BoundField DataField="PinCode" HeaderText="شناسه" />
                        </Columns>
                        <EmptyDataTemplate>
                            تاکنون هیچ اطلاعاتی ثبت نشده است
                        </EmptyDataTemplate>
                        <HeaderStyle CssClass="HeadGrid" />
                        <PagerSettings Position="TopAndBottom" />
                    </asp:GridView>

                     <div class="footer-data">
             
                         </div>
                </ContentTemplate>
            </asp:UpdatePanel>

             <asp:Button ID="btnSave" CssClass="Submit payymentt"  OnClick="btnSave_Click"  runat="server" Text="ثبت"  />


        </asp:Panel>
    </asp:Panel>

        <script type="text/javascript">


            function SuccessSubmit() {
                success('ثبت با موفقیت انجام شد');
            }

            function fail(Msg) {
                success(Msg);
            }


            function OpenPayment(Id) {

                $("#Add").empty();
                $("#Add").append('<iframe id="I1"   onload = "setIframeHeight( this.id )"  style="border: 1px dotted #000000; background-color: White;width:750px;min-height:300px; name="I1" src=PaymentAdd.aspx?Id=' + Id + '&Payment=' + $('#<%= rdPayment.ClientID %> input:checked').val() + '></iframe>');
                $("#Add").dialog('open');
            }
    </script>

<script type="text/javascript">
    $(document).ready(function () {
        $("#Add").dialog({
            autoOpen: false
        , width: 800,
            modal: true
        });
    });
    function pageLoad(sender, args) {
        if (args.get_isPartialLoad()) {
            $("#Add").dialog({
                autoOpen: false,
                width: 800,
                modal: true
            });
        }
    }
</script>
</asp:Content>