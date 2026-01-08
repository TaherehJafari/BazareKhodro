<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeFile="PaymentPage.aspx.cs" Inherits="PaymentPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
    <style>
       

             .finall  {
  background: #f7fff7 none repeat scroll 0 0;
  border-radius: 6px;
  -o-border-radius: 6px;
  -ms-border-radius: 6px;
  -moz-border-radius: 6px;
  -webkit-border-radius: 6px;
  box-shadow: 0 0 3px #c0f0c1 inset !important;
  color: #4caf50 !important;
  font-size: 18px;
  height:auto;
  padding: 14px 20px !important;
  position: relative;
  top: 5px;
  padding:10px 0;
  margin:30px auto;
  font-family:Byekan;
  width:80%;
}
        .paymentp {
        height:auto;
        min-height:420px;
        padding-top:10px;
        float:right;
        width:100%;
        }
      
    </style>

    <div class="menuouter">
    <div class="menuinner">
        <div class="menuinnercontent">
    <div class="paymentp">
    <div dir="rtl" align="center" 
        class="finall">
  
       <asp:Label ID="lblMessage"  Width="100%"  Font-Size="15px"   runat="server" Text=" "></asp:Label>

        <div runat="server" id="dvInfo" visible="true" >
            <div>
                <%--<span>شماره رهگیری پرداخت : </span>--%><asp:Label ID="lbltracking" runat="server" Text=" "></asp:Label>
            </div>
             <div>
                <span>مبلغ پروژه : </span><asp:Label ID="lblprice"  runat="server" Text=" "></asp:Label>
            </div>
            <div>
                <span>تاریخ ثبت پروژه : </span><asp:Label ID="lbldate" runat="server" Text=" "></asp:Label>
            </div>
             <div>
                <span>تاریخ ثبت رسمی پروژه : </span><asp:Label ID="lblpaymnt"  runat="server" Text=" "></asp:Label>
            </div>
            <div>
                <span>تاریخ تحویل پروژه : </span><asp:Label ID="lblprepareDate" runat="server" Text=" "></asp:Label>
            </div>
        </div>

 </div>

        </div>
        </div>
        </div></div>
 </asp:Content>
