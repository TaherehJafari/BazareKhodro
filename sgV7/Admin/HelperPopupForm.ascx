<%@ Control Language="C#" AutoEventWireup="true" CodeFile="HelperPopupForm.ascx.cs" Inherits="Admin_HelperPopupForm" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<style>
    .dxpcLite{
        top:0 !important
    }
    .dxhe-unselectablePopup{
        height:200px;
       
    }
</style>
<dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" ClientInstanceName="loadingPanel">
</dx:ASPxLoadingPanel>
<div style="margin-top: 10px">
    نام کاربری : {0}
    <br />
     <br />
    رمز عبور : {1}
    <br />
     <br />
    موجودی حساب : {2}
     <br />
     <br />
    نام : {3}
     <br />
     <br />
    نام خانوادگی : {4}
    </div>