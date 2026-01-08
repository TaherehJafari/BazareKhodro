<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Rating.ascx.cs" Inherits="Module_Rating" %>

<script src="../Themes/ModuleJs/jquery-1.7.1.js"></script>


<style>
   
</style>

<asp:Literal ID="ltScript" runat="server" Visible="false" ></asp:Literal>

<div class="rating-star-black">
    <div style="margin-left: 1px;" id=<%=IdPrefix+TableId %> >
         <input type="hidden"  class="TableId" value='<%=TableId %>'/>
         <input type="hidden"  class="TableType" value='<%=TableType %>'/>
        <div>
             <span>امتیاز فعلی :  </span><span class="CurrentScore"><%=Score %></span>
               
        </div>
    
          <span class="YourScore">امتیاز شما :</span>
          <a class="star outline" href="#" rating="1" title="1 امتیاز" >V1 </a>
          <a class="star outline" href="#" rating="2" title="2 امتیاز" >V2 </a>
          <a class="star outline" href="#" rating="3" title="3 امتیاز" >V3 </a>
          <a class="star outline" href="#" rating="4" title="4 امتیاز" >V4</a>
          <a class="star outline" href="#" rating="5" title="امتیاز 5" >V5 </a>
       
       
  
     
</div>
    </div>


