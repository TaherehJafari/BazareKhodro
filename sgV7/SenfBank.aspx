<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="SenfBank.aspx.cs" Inherits="SenfBank" %>

<asp:content id="Content1" contentplaceholderid="head" runat="Server">
<script src="Themes/Public/scripts-main/jquery-3.2.1.min.js"></script>
</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
</asp:content>
<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder1" runat="Server">
</asp:content>
<asp:content id="Content4" contentplaceholderid="ContentPlaceHolder3" runat="Server">
    <div class="senfpayp">
        <h4>دانلودها</h4>
        <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        <style>
            #ContentDiv {
                min-width: 70%;
                text-align: center;
                min-height: 250px;
            }

            .downloadlink {
                color: green !important;
                display: block;
                margin-bottom: 5px;
                font-size: 13px;
            }
        </style>
        <asp:HiddenField runat="server" ID="hfValues"></asp:HiddenField>
                <asp:LinkButton ID="lbdownload"  OnClick="lbdownload_Click"
                      runat="server" CssClass="downloadlink">
                    <img alt="" src="Themes/Temp75/Images/excel-xls-icon.png" />
                </asp:LinkButton>
                <asp:Label ID="lblCallAdmin" visible="false"
                    runat="server" ForeColor="#003399" Font-Bold="true" Text="برای دانلود بانک اطلاعاتی با مدیریت تماس بگیرید"></asp:Label>
    </div>
</asp:content>

