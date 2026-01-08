<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Like.ascx.cs" Inherits="Module_Like" %>



<asp:Literal ID="ltScript" runat="server" Visible="false" ></asp:Literal>

<div class="div-like">
    <div style="margin-left: 1px;display: inline-flex;">
    <div  onclick="Like(<%=TableId %>,<%=TableType %>,'2',this)" class="align">
         <i class="far fa-thumbs-down dislike-icon" ></i>
   
        <asp:Label ID="lblDown" runat="server" ClientIDMode="Static" Text="0" CssClass="color-red"></asp:Label> </div>
        &nbsp;
        <div  onclick="Like(<%=TableId %>,<%=TableType %>,'1',this)">
          <i class="far fa-thumbs-up like-icon" ></i>
    
          <asp:Label ID="lblUp" runat="server"  ClientIDMode="Static" Text="0" CssClass="color-green"></asp:Label></div>
    </div>


     
</div>


