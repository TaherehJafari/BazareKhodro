<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="ShopIndex.aspx.cs" Inherits="ShopIndex" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

   <script src='<%= ResolveUrl("Themes/Shop/js/jquery.min.js")%>'  type="text/javascript"></script>  
   <script type="text/javascript">
       $(document).ready(function () {
           //$('.product a').wrap(' <div class="prod"></div>');

       });
   </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <div id="product">
     <%--<div class="product_title_top"></div>--%>
    
   <div class="productSet">
          <div class="productHeaderimg">
              <asp:Image ID="productHeaderimg" runat="server" ImageUrl="~/images/MostPopular.gif" />
          </div>
          <div class="product">
          <asp:HyperLink ID="HyperLink7" runat="server" NavigateUrl="categories.aspx" >
              <asp:Image ID="Image4" runat="server" ImageUrl="~/images/Hydrangeas.jpg" />            
              <div class="product_title">  كتالوج المنتجات</div>
          </asp:HyperLink>
          <div class="details">
              <div class="product_details">25,000 ریال</div>
              <asp:HyperLink ID="HyperLink1" runat="server" onclick="return add2c(this,3000,5,12)" CssClass="product_details1"  href="product.aspx" Text="خرید" ></asp:HyperLink>
          </div>        
      </div>

          <div class="product">
          <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="product.aspx" >
              <asp:Image ID="Image1" runat="server" ImageUrl="~/images/Hydrangeas.jpg" />            
              <div class="product_title">  كتالوج المنتجات</div>
          </asp:HyperLink>
          <div class="details">
              <div class="product_details">25,000 ریال</div>
              <asp:HyperLink ID="HyperLink4" runat="server" onclick="return add2c(this,3000,5,12)" CssClass="product_details1"  href="product.aspx" Text="خرید" ></asp:HyperLink>
          </div>        
      </div>

          <div class="product">
          <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="product.aspx" >
              <asp:Image ID="Image2" runat="server" ImageUrl="~/images/Hydrangeas.jpg" />            
              <div class="product_title"> كتالوج المنتجات</div>
          </asp:HyperLink>
          <div class="details">
              <div class="product_details">25,000 ریال</div>
              <asp:HyperLink ID="HyperLink5" runat="server" onclick="return add2c(this,3000,5,12)" CssClass="product_details1"  href="product.aspx" Text="خرید" ></asp:HyperLink>
          </div>        
      </div>

          <div class="product">
          <asp:HyperLink ID="HyperLink6" runat="server" NavigateUrl="product.aspx" >
              <asp:Image ID="Image3" runat="server" ImageUrl="~/images/Hydrangeas.jpg" />            
              <div class="product_title"> كتالوج المنتجات</div>
          </asp:HyperLink>
          <div class="details">
              <div class="product_details">25,000 ریال</div>
              <asp:HyperLink ID="HyperLink8" runat="server" onclick="return add2c(this,3000,5,12)" CssClass="product_details1"  href="product.aspx" Text="خرید" ></asp:HyperLink>
          </div>        
      </div>
   </div>

      <div class="productSet">
          <div class="productHeaderimg">
              <asp:Image ID="Image5" runat="server" ClientIDMode="Static" ImageUrl="~/images/MostPopular.gif" />
          </div>
          <div class="product">
          <asp:HyperLink ID="HyperLink9" runat="server" NavigateUrl="categories.aspx" >
              <asp:Image ID="Image6" runat="server" ImageUrl="~/images/Hydrangeas.jpg" />            
              <div class="product_title">  كتالوج المنتجات</div>
          </asp:HyperLink>
          <div class="details">
              <div class="product_details">25,000 ریال</div>
              <asp:HyperLink ID="HyperLink10" runat="server" onclick="return add2c(this,3000,5,12)" CssClass="product_details1"  href="product.aspx" Text="خرید" ></asp:HyperLink>
          </div>        
      </div>

          <div class="product">
          <asp:HyperLink ID="HyperLink11" runat="server" NavigateUrl="product.aspx" >
              <asp:Image ID="Image7" runat="server" ImageUrl="~/images/Hydrangeas.jpg" />            
              <div class="product_title">  كتالوج المنتجات</div>
          </asp:HyperLink>
          <div class="details">
              <div class="product_details">25,000 ریال</div>
              <asp:HyperLink ID="HyperLink12" runat="server" onclick="return add2c(this,3000,5,12)" CssClass="product_details1"  href="product.aspx" Text="خرید" ></asp:HyperLink>
          </div>        
      </div>
        

          <div class="product">
          <asp:HyperLink ID="HyperLink14" runat="server" NavigateUrl="product.aspx" >
              <asp:Image ID="Image9" runat="server" ImageUrl="~/images/Hydrangeas.jpg" />            
              <div class="product_title">  كتالوج المنتجات</div>
          </asp:HyperLink>
          <div class="details">
              <div class="product_details">25,000 ریال</div>
              <asp:HyperLink ID="HyperLink15" runat="server" onclick="return add2c(this,3000,5,12)" CssClass="product_details1"  href="product.aspx" Text="خرید" ></asp:HyperLink>
          </div>        
      </div>
   </div>

  </div>

<div class="iefix" id="darkPan">
 
<input id="hfId" type="hidden" />
	<div style=
        "display:none;line-height:16px;" id="panTab1">
	<!--<div style="margin-top:8px;"><img src="i/lsm.gif" width="50" height="39" hspace="5"></div>-->
	<div style="height:26px;"></div>
	<div class="bigPrice" style="text-align:center;margin-bottom:8px;"><span id="add2cPrice"></span> ریال</div>
	سلتي
	<div style="padding:10px 0;text-align:center"><table cellspacing="0" cellpadding="0" border="0" align="center">
	  <tbody><tr>
	    <td style="padding-left:5px">
        <button class="up" onclick="return upto('quentity',1)"></button>

        </td>
	    <td><input  style="text-align:center;font:13px Tahoma;padding:4px;" value="1" dir="ltr" size="1" class="inpt" id="quentity" name="quentity"></td>
	    <td style="padding-right:5px">
        <button class="down" onclick="return upto('quentity',0)"></button>

        
        </td>
	  </tr>
	</tbody></table></div>	
	يتم إضافة هذا المنتج إلى وحدة
	<div style="margin-top:15px;">
        <input id="btnSubmit" type="button"   class="content_btn"    value="تاکید" />
<%--	  <input type="submit" id="btnSubmit"  class="content_btn"   value="تایید">--%>
	  <input type="button" class="content_btn" onclick="add2c()" class="but2" value="نصح بالعدول">
	</div>
	</div>
    <div id="panTab2">
        <div style="padding:10px 10px;text-align:center;line-height:18px;font-family:Tahoma;font-size:8pt">
            <img width="32" vspace="10" height="32" src="images/app.gif"><br> وأضاف المنتج بنجاح الى عربة التسوق
            <div style="text-align:center;padding-top:10px;"><a href="ProductOrder.aspx">سلة التسوق</a> | <a href="ProductOrder.aspx">وضع اللمسات الأخيرة ترتيب</a></div></div></div>

</div>
   
     <script src="Themes/Shop/js/Custom.js" type="text/javascript"></script>
</asp:Content>

