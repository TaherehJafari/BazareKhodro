<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FormOrderFollow.ascx.cs" Inherits="Module_FormOrderFollow" %>
<div>
  
    <asp:Panel runat="server" ID="pnlFactor">
        <asp:TextBox runat="server" ID="txtFactorNumber" PlaceHolder="شماره فاکتور را وارد کنید" CssClass="frmfactorn"></asp:TextBox>
        <asp:Button runat="server" ID="BtnConfirm" Text="انجام پیگیری سفارش" OnClick="BtnConfirm_Click" CssClass="btn btn-success" />

    </asp:Panel>
    <asp:Label runat="server" ID="lblmsg"></asp:Label>
    <asp:Panel runat="server" ID="pnlInfo" GroupingText="اطلاعات سفارش شما" Visible="false">
        <div runat="server" id="dvFields"></div>

        <div class="dvFields"><span>تاریخ ثبت سفارش :</span><asp:Label runat="server" ID="lblDate"></asp:Label></div>

        <div class="dvFields"><span>وضعیت :</span><asp:Label runat="server" ID="lblStatusDesc"></asp:Label></div>

        <div class="dvFields">
            <div runat="server" id="dvDescription"></div>
        </div>
        <div class="dvFields">
            <span>هزینه انجام پروژه :</span>
            <asp:Label runat="server" ID="lblPrice"></asp:Label>
        </div>
        <div class="dvFields">
            <span>زمان تحویل :</span>
            <asp:Label runat="server" ID="lblprepareTime"></asp:Label>
        </div>
        <div class="frmbut">
            <asp:Button runat="server" ID="btnPaymnt" Text="پرداخت" OnClick="btnPaymnt_Click" Visible="false" CssClass="frmflw" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="pnlPaymnt" GroupingText="پرداخت" Visible="false">
        <asp:TextBox runat="server" ID="txtpaynum" PlaceHolder="شناسه پرداخت را وارد کنید" CssClass="frmfactorn"></asp:TextBox>
        <asp:Button runat="server" ID="btnConfirmPaymnt" Text="ثبت" OnClick="btnConfirmPaymnt_Click" CssClass="frmflw" />
    </asp:Panel>
    <asp:Panel runat="server" ID="pnlTransfer" GroupingText="نحوه ارسال" Visible="false">
        <asp:GridView ID="grdTransfer" runat="server" DataKeyNames="Id,Price"
            AutoGenerateColumns="false" Font-Names="B Yekan"
            Font-Size="13px" Width="100%" CssClass="descriptiont" BorderWidth="0px" SortedDescendingHeaderStyle-BorderWidth="0px" CellSpacing="10"
            AllowPaging="true">
            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:RadioButton ID="RadioButton1" runat="server"
                            onclick="RadioCheck(this);" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Image ID="ImgImage" Width="70" Height="50" ImageUrl='<%# (Eval("Image").ToString().ToLower().StartsWith("http")) ? Eval("Image") : ("~/Upload/Transfer/Small/"+Eval("Image")) %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Label ID="lblTitle" runat="server" Text='<%#Eval("Title") %>'></asp:Label>
                        <asp:Label ID="lblDesc" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <span class="sendprice">هزینه ارسال : 
                        </span>
                        <asp:Label ID="lblDescription" runat="server" Text='<%# Convert.ToBoolean(Eval("PriceIsDefine"))==true?SplitMoney(Eval("Price").ToString()):Eval("PriceDesc")  %>' CssClass="sendpricedt"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <div style="float: right; width: 100%; padding-top: 10px;">
            <asp:Button runat="server" ID="btnAddTransfer" Text="ادامه" OnClick="btnAddTransfer_Click" CssClass="frmflw" />
        </div>
    </asp:Panel>
    <asp:Panel runat="server" ID="pnlPriceInfo" GroupingText="اطلاعات پرداخت شما" Visible="false">
        <div runat="server" id="dvFieldsPrice"></div>

        <div class="dvFields"><span>تاریخ ثبت سفارش :</span><asp:Label runat="server" ID="lblPriceDate"></asp:Label></div>
        <div class="dvFields">
            <span>هزینه انجام پروژه :</span>
            <asp:Label runat="server" ID="lblorderPrice"></asp:Label>
        </div>
        <div class="dvFields">
            <span>زمان تحویل :</span>
            <asp:Label runat="server" ID="lblpreparetimePrice"></asp:Label>
        </div>
        <div class="dvFields">
            <div runat="server" id="dvTranferPrice">
                <span>هزینه ارسال:</span>
                <asp:Label runat="server" ID="lblTransferPrice"></asp:Label>
            </div>
        </div>
        <div class="dvFields">
            <span>قابل پرداخت : </span>
            <asp:Label runat="server" ID="lblAllPrice"></asp:Label>
        </div>
        <asp:Button runat="server" ID="btnEndPaymnt" Text="پرداخت" OnClick="btnEndPaymnt_Click" CssClass="frmflw" />

        <asp:DropDownList ID="drpPayment" runat="server" DataTextField="Text"
            DataValueField="Id" Font-Size="13px">
        </asp:DropDownList>

        <asp:Label runat="server" ID="lblError" ForeColor="Red"></asp:Label>

    </asp:Panel>
</div>


<script src="../Themes/Admintheme/Module/jquery-1.9.1.min.js"></script>
<script type="text/javascript">

    function RadioCheck(rb) {

        var gv = document.getElementById("<%=grdTransfer.ClientID%>");

        var rbs = gv.getElementsByTagName("input");

        var row = rb.parentNode.parentNode;

        for (var i = 0; i < rbs.length; i++) {

            if (rbs[i].type == "radio") {

                if (rbs[i].checked && rbs[i] != rb) {

                    rbs[i].checked = false;

                    break;

                }

            }

        }

    }

</script>
