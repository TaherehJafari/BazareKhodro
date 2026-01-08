<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Wallet.aspx.cs" Inherits="Wallet" %>

<%@ Register Src="~/Admin/Pager.ascx" TagPrefix="custom" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="/Themes/Public/bootstrap/bootstrap-jalali-datepicker-master/bootstrap-datepicker.css" rel="stylesheet" />
    <style>
        /* ← همان فایل قبلی ولی با Media Query */
        body {
            background: #f5f5f5;
        }

        /* کادر در دسکتاپ */
        .wallet-container {
            max-width: 960px;
            margin: 30px auto;
        }
        /* کادر در موبایلِ خیلی کوچک (زیر 480px) */
        @media (max-width: 480px) {
            .wallet-container {
                max-width: 100% !important;
                margin: 10px;
            }
        }

        /* کادر سفید */
        .panel-white {
            background: #fff;
            border: 1px solid #ddd;
            border-radius: 4px;
            padding: 35px;
        }

        /* عناصر فرم شارژ در موبایل باید خطی نشوند */
        @media (max-width: 480px) {
            .form-inline .form-control,
            .form-inline .btn {
                width: 100% !important;
                margin-top: 6px;
            }
        }

        .wallet-label {
            font-weight: bold;
            margin-left: 10px;
        }

        .form-inline {
            display: flex;
            flex-wrap: wrap; /* در عرض کوچک بشکند */
            align-items: flex-start; /* تراز رأس */
        }

            .form-inline .input-group {
                width: 200px; /* یا auto, min-width */
                margin-left: 8px; /* فاصله افقی */
            }

            .form-inline .btn {
                margin-left: 8px;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="Server">
    <!-- کادر سفید کیف پول -->
    <div class="wallet-container">
        <div class="panel-white">

            <!-- عنوان -->
            <h3 class="text-center">کیف پول من</h3>
            <hr />

            <!-- موجودی فعلی -->
            <div class="form-group">
                <span class="wallet-label">موجودی فعلی:</span>
                <asp:Label ID="lblBalance" runat="server" CssClass="label label-success" />
            </div>

            <hr />

            <!-- شارژ کیف پول -->
            <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                <ContentTemplate>
                    <div class="form-inline">

                        <span id="errAmount" class="text-danger" style="display: none; margin-left: 12px;">*</span>

                        <!-- تکس‌باکس با شناسهٔ ثابت تا راحت در JS پیدا شود -->
                        <asp:TextBox ID="txtTopUpAmount" runat="server"
                            onkeypress="return allowOnlyNumbers(event);"
                            onpaste="handlePaste(event);"
                            oninput="formatNumber(this)"
                            onblur="removeCommasBeforeSubmit()"
                            CssClass="form-control"
                            ClientIDMode="Static"
                            placeholder="مبلغ (ریال)" />

                        <!-- ستارهٔ خطا؛ ابتدا مخفی است -->

                        <!-- دکمه: جلوی PostBack ناخواسته را با return validate() می‌گیریم -->
                        <asp:Button ID="btnTopUp" runat="server"
                            ClientIDMode="Static"
                            CssClass="btn btn-primary"
                            Text="شارژ کیف پول"
                            CausesValidation="false"
                            ValidationGroup="btnTopUp"
                            OnClientClick="removeCommasBeforeSubmit(); return startTopUpAjax();" OnClick="btnTopUp_Click" />

                        <!-- اعتبارسنجی -->
                        <asp:RequiredFieldValidator runat="server" ValidationGroup="btnTopUp" ControlToValidate="txtTopUpAmount"
                            ErrorMessage="*" CssClass="text-danger" Display="Dynamic" />
                        <%-- <asp:RangeValidator runat="server" ControlToValidate="txtTopUpAmount" ValidationGroup="btnTopUp"
                            MinimumValue="10000" MaximumValue="100000000" Type="Integer"
                            ErrorMessage="حداقل ۱۰٬۰۰۰ و حداکثر ۱۰۰٬۰۰۰٬۰۰۰ ریال"
                            CssClass="text-danger" Display="Dynamic" />--%>
                        <asp:CustomValidator ID="cvAmount" runat="server"
                            ControlToValidate="txtTopUpAmount"
                            ClientValidationFunction="validateAmount"
                            ValidationGroup="btnTopUp"
                            ErrorMessage="مبلغ باید بین ۱۰٬۰۰۰ تا ۱۰۰٬۰۰۰٬۰۰۰ ریال باشد."
                            CssClass="text-danger"
                            Display="Dynamic" />

                    </div>
                    <div class="form-group" style="margin-top: 12px; margin-bottom: 12px;" id="divBank" runat="server" clientidmode="static">
                        <div class="col-md-12 col-sm-6 col-xs-12 form-inline form-group ">

                            <asp:RadioButtonList CssClass="col-md-12 col-sm-12 col-xs-12" Style="display: block;" ID="rdPayment" runat="server" DataTextField="Text" ClientIDMode="Static" RepeatColumns="5" RepeatLayout="Table" RepeatDirection="Horizontal"
                                DataValueField="Id">
                            </asp:RadioButtonList>
                        </div>
                        <asp:Label ID="lblTopUpMessage" ClientIDMode="Static" runat="server" CssClass="text-danger" />
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>

            <hr />

            <!-- تراکنش‌های اخیر -->
            <asp:UpdatePanel runat="server" ID="UpdatePanel2">
                <ContentTemplate>

                    <h4>تراکنش‌های اخیر</h4>

                    <!-- فیلتر تاریخ -->
                    <div class="form-inline" style="margin-bottom: 15px;">
                        <div class="input-group">
                            <asp:TextBox ID="txtFrom" ClientIDMode="Static" runat="server" CssClass="form-control" placeholder="از تاریخ" />
                            <span class="input-group-addon"><i class="glyphicon glyphicon-calendar"></i></span>
                        </div>

                        <div class="input-group">
                            <asp:TextBox ID="txtTo" ClientIDMode="Static" runat="server" CssClass="form-control" placeholder="تا تاریخ" />
                            <span class="input-group-addon"><i class="glyphicon glyphicon-calendar"></i></span>
                        </div>

                        <asp:Button ID="btnFilter" runat="server" Text="فیلتر"
                            CssClass="btn btn-default" OnClick="btnFilter_Click" />
                        <asp:Button ID="btnRefresh" runat="server" Text="بروزرسانی"
                            CssClass="btn btn-default" OnClick="btnRefresh_Click" />
                    </div>




                    <!-- جدول -->
                    <div class="table-responsive">
                        <asp:GridView ID="gvTransactions" runat="server"
                            CssClass="table table-bordered table-striped"
                            AutoGenerateColumns="False"
                            AllowPaging="True" PageSize="10"
                            OnPageIndexChanging="gvTransactions_PageIndexChanging">
                            <Columns>
                                <asp:BoundField DataField="CreatedAt" HeaderText="تاریخ"
                                    DataFormatString="{0:yyyy/MM/dd HH:mm}" />
                                <asp:BoundField DataField="Description" HeaderText="شرح" />
                                <asp:BoundField DataField="Amount" HeaderText="مبلغ"
                                    DataFormatString="{0:N0}" />
                                <asp:BoundField DataField="BalanceAfter" HeaderText="مانده بعد"
                                    DataFormatString="{0:N0}" />
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="alert alert-info text-center" style="margin: 0;">
                                    هیچ تراکنشی برای بازهٔ انتخابی یافت نشد.
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                        <asp:PlaceHolder ID="Pg" runat="server">
                            <custom:Pager ID="custPager" runat="server" OnPageChanged="custPager_PageChanged" />
                        </asp:PlaceHolder>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
        <!-- /.panel-white -->
    </div>
    <!-- /.wallet-container -->

    <script src="/Themes/Public/bootstrap/bootstrap-jalali-datepicker-master/bootstrap-datepicker.min.js"></script>
    <script src="/Themes/Public/bootstrap/bootstrap-jalali-datepicker-master/bootstrap-datepicker.fa.min.js"></script>
    <script src="/Themes/Concert/script/wallet_js.js"></script>


</asp:Content>
