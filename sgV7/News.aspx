<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="News.aspx.cs" Inherits="News" %>

<%@ Register Src="~/Module/Comments.ascx" TagPrefix="uc1" TagName="Comments" %>

<%@ Register Src="~/Module/Favorites.ascx" TagPrefix="uc2" TagName="Favorites" %>


<asp:content id="Content1" contentplaceholderid="head" runat="Server">
 
      <link href='<%=ResolveUrl("/Themes/Public/Paging/News.css")%>' rel="stylesheet" />
    <script src='<%= ResolveUrl("/Themes/Public/scripts-main/jquery.sticky-kit.min.js")%>' type="text/javascript"></script>
      <%--<script src='<%= ResolveUrl("Themes/Temp222/js/bootstrap.min.js")%>' type="text/javascript"></script>--%>
      
   <%--   <script src='<%= ResolveUrl("/Themes/Temp222/js/jquery-3.6.0.min.js")%>' type="text/javascript"></script>
    <script type="text/javascript">
        function SuccessSubmit(msg) {
            alert(msg);
        }
        $(document).ready(function () {
            function date() {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: "/WebService/date.asmx/datetimeWithName",
                    data: "{}",
                    dataType: "json",
                    success: function (data) {

                        var myArr = JSON.parse(data.d);
                        $(".thisDate").text(myArr[0].date);
                        datetim();


                    },
                    error: function (result) {
                        //  alert("Error");
                    }
                });
            }
            date();

        });

      
   
    </script>--%>

</asp:content>
<%--<asp:content id="Content3" contentplaceholderid="ContentPlaceHolder3" runat="Server">
     
    
    <div id="Div1" runat="server"  data-sticky_column >
        <asp:HiddenField ID="hfCommentHolder3" runat="server" />
        <asp:PlaceHolder ID="plcIdHolder3" runat="server">

           <div class="col-md-10 col-sm-10 col-xs-10 mt-10" runat="server" id="ParentHolder3">
                <asp:HyperLink ID="hfRootHolder3" runat="server"></asp:HyperLink>
              
            </div>
         
            <h1 class="news-title col-md-12 col-sm-12 col-xs-12">
                <asp:Label ID="LblTitleHolder3" ClientID="LblTitle" CssClass="LblTitleNews" ClientIDMode="Static" runat="server"></asp:Label>
            </h1>
            <div class="col-md-12 col-sm-12 col-xs-12">
               
                <asp:Label ID="LblDescriptionHolder3" ClientID="LblDescription" ClientIDMode="Static" runat="server" Text=""></asp:Label>
            </div>
 <asp:PlaceHolder ID="plcKeywordHolder3" runat="server">
                                        
      <div class="keyword col-md-12 col-sm-12 col-xs-12 noPad" style="margin-top:10px">
                            <%=Resources.Resource.keywords %>:

<asp:Repeater ID="rpKeywordHolder3" OnItemDataBound="rpKeywordHolder3_ItemDataBound" runat="server">
    <ItemTemplate>
        <asp:HyperLink ID="UrlHolder3" runat="server"  >
           <h4>
				<%#Eval("Title")%>
			</h4>
        </asp:HyperLink>
    </ItemTemplate>
</asp:Repeater>
                        </div>
  </asp:PlaceHolder>
        </asp:PlaceHolder>
        
             
        <asp:Panel ID="pnlCommentHolder3" runat="server">
    
              <asp:PlaceHolder id="plcCommentHolder3" runat="server"></asp:PlaceHolder>
                  
          
        </asp:Panel>
  
              
    </div>
            



       
</asp:content>--%>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder2" runat="Server">
        

    <div id="News" class="container News News-pg fullPage">


        <div class="col-md-12 col-sm-12 col-xs-12 Top" id="Top" visible="false"  runat="server">
        </div>

       <div class="row"  data-sticky_parent >
          <div  id="Right" runat="server" visible="false" data-sticky_column >
        </div>


        <div class="News-main" id="MainContent" runat="server"  data-sticky_column >
        <asp:HiddenField ID="hfComment" runat="server" />
        <asp:PlaceHolder ID="plcId" runat="server">
           <div class="col-md-10 col-sm-10 col-xs-10 mt-10" runat="server" id="Parent">
                <asp:HyperLink ID="hfRoot" runat="server"></asp:HyperLink>
              
            </div>
             <div class="col-md-2 col-sm-2 col-xs-2 text-left pull-left">
                    <asp:PlaceHolder id="plcFavorite" runat="server"></asp:PlaceHolder>
             </div>
            <h1 class="news-title col-md-12 col-sm-12 col-xs-12">
                <asp:Label ID="LblTitle" ClientID="LblTitle" CssClass="LblTitleNews" ClientIDMode="Static" runat="server"></asp:Label>
            </h1>
            <div class="col-md-12 col-sm-12 col-xs-12">
               
                <asp:Label ID="LblDescription" ClientID="LblDescription" ClientIDMode="Static" runat="server" Text=""></asp:Label>
            </div>
 <asp:PlaceHolder ID="plcKeyword" runat="server">
                                        
      <div class="keyword col-md-12 col-sm-12 col-xs-12 noPad" style="margin-top:10px">
                            <%=Resources.Resource.keywords %>:

<asp:Repeater ID="rpKeyword" OnItemDataBound="rpKeyword_ItemDataBound" runat="server">
    <ItemTemplate>
        <asp:HyperLink ID="Url" runat="server"  >
           <h4>
				<%#Eval("Title")%>
			</h4>
        </asp:HyperLink>
    </ItemTemplate>
</asp:Repeater>
                        </div>
  </asp:PlaceHolder>
        </asp:PlaceHolder>
        
             
        <asp:Panel ID="pnlComment" runat="server">
    
              <asp:PlaceHolder id="plcComment" runat="server"></asp:PlaceHolder>
                  
          
        </asp:Panel>
  
              
    </div>

      <div  id="Left" runat="server" data-sticky_column  visible="false" >
        </div>

           </div>


            <div class="col-md-12 col-sm-12 col-xs-12 Bottom" id="bottom" runat="server" >
        </div>
    </div>



       <script type="text/javascript">
           $(window).load(function () {

               'use strict';

               function activeStickyKit() {
                   $('[data-sticky_column]').stick_in_parent({
                       parent: '[data-sticky_parent]'
                   });

                   // bootstrap col position
                   $('[data-sticky_column]')
                       .on('sticky_kit:bottom', function (e) {
                           $(this).parent().css('position', 'static');
                       })
                       .on('sticky_kit:unbottom', function (e) {
                           $(this).parent().css('position', 'relative');
                       });
               };
               activeStickyKit();

               function detachStickyKit() {
                   $('[data-sticky_column]').trigger("sticky_kit:detach");
               };


               var screen = 768;

               var windowHeight, windowWidth;
               windowWidth = $(window).width();
               if ((windowWidth < screen)) {
                   detachStickyKit();
               } else {
                   activeStickyKit();
               }

               // windowSize
               // window resize
               function windowSize() {
                   windowHeight = window.innerHeight ? window.innerHeight : $(window).height();
                   windowWidth = window.innerWidth ? window.innerWidth : $(window).width();

               }
               windowSize();

               // Returns a function, that, as long as it continues to be invoked, will not
               // be triggered. The function will be called after it stops being called for
               // N milliseconds. If `immediate` is passed, trigger the function on the
               // leading edge, instead of the trailing.
               function debounce(func, wait, immediate) {
                   var timeout;
                   return function () {
                       var context = this, args = arguments;
                       var later = function () {
                           timeout = null;
                           if (!immediate) func.apply(context, args);
                       };
                       var callNow = immediate && !timeout;
                       clearTimeout(timeout);
                       timeout = setTimeout(later, wait);
                       if (callNow) func.apply(context, args);
                   };
               };

               $(window).resize(debounce(function () {
                   windowSize();
                   $(document.body).trigger("sticky_kit:recalc");
                   if (windowWidth < screen) {
                       detachStickyKit();
                   } else {
                       activeStickyKit();
                   }
               }, 250));

           });

    </script>
</asp:content>



