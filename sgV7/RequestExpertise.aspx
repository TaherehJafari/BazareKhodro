<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="RequestExpertise.aspx.cs" Inherits="RequestExpertise" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>درخواست کارشناسی</title>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
<div class="container">

    <h3 class="text-center">درخواست کارشناسی خودرو</h3>
    <hr />

    <!-- 🔹 مشخصات کاربر -->
    <div class="panel panel-default">
        <div class="panel-heading">مشخصات کاربر</div>
        <div class="panel-body">
            <div class="row">
                <div class="col-md-4">
                    <strong>نام:</strong>
                    <asp:Label ID="lblName" runat="server" />
                </div>
                <div class="col-md-4">
                    <strong>موبایل:</strong>
                    <asp:Label ID="lblMobile" runat="server" />
                </div>
                <div class="col-md-4">
                    <strong>کد ملی:</strong>
                    <asp:Label ID="lblcodeMeli" runat="server" />
                </div>
            </div>
        </div>
    </div>

    <!-- 🔹 انتخاب ماشین -->
    <div class="panel panel-info">
        <div class="panel-heading">انتخاب خودرو</div>
        <div class="panel-body">
            <asp:DropDownList ID="ddlCars" runat="server"
                CssClass="form-control"
                DataTextField="CarTitle"
                DataValueField="Id">
            </asp:DropDownList>
        </div>
    </div>

    <!-- 🔹 انتخاب کارشناسی -->
    <div class="panel panel-success">
        <div class="panel-heading">انتخاب نوع کارشناسی</div>
        <div class="panel-body">

            <asp:Repeater ID="rptExpertises" runat="server">
                <ItemTemplate>
                    <div class="checkbox">
                        <label>
                            <input type="checkbox"
                                   class="chkExpertise"
                                   data-price='<%# Eval("BasePrice") %>' />
                            <strong><%# Eval("Title") %></strong>
                            - <%# Eval("Description") %>
                            (<%# Eval("BasePrice", "{0:N0}") %> <%# Eval("priceType") %>)
                        </label>

                        <asp:HiddenField ID="hfExpertiseId" runat="server"
                            Value='<%# Eval("ExpertiseId") %>' />
                    </div>
                </ItemTemplate>
            </asp:Repeater>

        </div>
    </div>

    <!--  مبلغ -->
    <div class="alert alert-warning">
        مبلغ قابل پرداخت:
        <strong>
          <asp:Label ID="lblTotalPrice" runat="server" Text="0"></asp:Label>
        </strong>
        تومان
    </div>
    <!--  روش پرداخت -->
    <div id="PlcPayment" runat="server" clientidmode="static">
        <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group">
            <span class="block"></span>
            <span id="lblPaymentType" class="w-label"><strong>روش پرداخت:</strong></span>
            <asp:RadioButtonList
                CssClass="col-md-12 col-sm-12 col-xs-12 alert alert-warning"
                Style="display: block;"
                ID="rdPeymentType"
                runat="server"
                ClientIDMode="Static"
                RepeatColumns="5"
                RepeatLayout="Table"
                RepeatDirection="Horizontal"
                DataValueField="Id"
                DataTextField="Title">
            </asp:RadioButtonList>
        </div>
    </div>
    <!--  انتخاب بانک (در صورت پرداخت آنلاین) -->
    <div id="divBank" runat="server" clientidmode="static" style="display:none;">
        <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group">
            <span class="block"></span>
            <span id="lblBank" class="w-label"><strong>بانک:</strong></span>
            <asp:RadioButtonList
                CssClass="col-md-12 col-sm-12 col-xs-12 alert alert-info"
                Style="display: block;"
                ID="rdPayment"
                runat="server"
                DataTextField="Text"
                ClientIDMode="Static"
                RepeatColumns="5"
                RepeatLayout="Table"
                RepeatDirection="Horizontal"
                DataValueField="Id">
            </asp:RadioButtonList>
        </div>
    </div>
    <!-- 🔹 دکمه پرداخت -->
    <div class="text-center">
       <button type="button" id="btnPay" class="btn btn-primary btn-lg">پرداخت و ثبت درخواست</button>
       
    </div>

</div>
    <script>
        window.ExpertisePageConfig = {
            lblTotalPriceId: "<%= lblTotalPrice.ClientID %>",
        ddlCarsId: "<%= ddlCars.ClientID %>",
        rdPeymentTypeName: "<%= rdPeymentType.UniqueID %>",
        rdPaymentName: "<%= rdPayment.UniqueID %>",
        startPaymentUrl: "<%= ResolveUrl("/ExpertiseOp.asmx/StartExpertisePayment") %>",
        userId: <%= (Session["UserId"] != null ? Session["UserId"].ToString().Split('~')[0] : "0") %>,

        };
    </script>
    

<script src="Themes/Concert/script/Expertisejs.js"></script>


   


</asp:Content>
