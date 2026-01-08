<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ProductComment.ascx.cs" Inherits="Module_ProductComment" %>

<%@ Register Src="~/Module/Info.ascx" TagName="Info" TagPrefix="Info" %>
<script src="../Themes/Public/Paging/js/jquery.min.js"></script>
<script type="text/javascript">
    $(function () {
        $('#contactFrame').css('width', '100%');
    });
    function SuccessSubmit(Msg) {
        alert(Msg);
    }
    
   </script>
<link href='<%= ResolveUrl("~/Themes/Public/Paging/css/Comment.css")%>' rel="stylesheet" />
 <asp:Label ID="LblTitleModule" runat="server" Text="" ClientIDMode="Static" CssClass="LblTitleContactUs" ClientID="LblTitle">
    <Info:Info  runat="server" ID="Info3" PublicId="11"/>
</asp:Label>
<div class="comment">
    <div class="comment_tiltle"><span></span></div>
      <asp:Repeater ID="repProductCommand" runat="server">
                   <%-- <HeaderTemplate>
                        <table>

                    </HeaderTemplate>--%>
          
                    <ItemTemplate>

                        <div class="comment2_txt">

                           <div class="comment2_txt_top">
                             <asp:Image ID="Image1" runat="server" ImageUrl="~/Themes/Public/Paging/images/018.png"  Width="13" Height="13" />
                              <span class="userN">
                                 <asp:Label ID="LblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                              </span>

                         <%-- <span class="date" style="direction:ltr">1393/09/13
                                <%--     <asp:Label ID="lblDate" runat="server" Text='<%#Eval("CreatDate") %>' ></asp:Label>
                             </span>--%>
                           </div>
                          
                            <p>  <asp:Label ID="lbltext" runat="server"  Text='<%#Eval("Description") %>' ></asp:Label></p>
                       </div> 
                        
                        <%--<tr>
                            <th>نام</th>
                            <td>
                               <asp:Label runat="server" ID="Label1"   Text='<%# Eval("Name") %>' />
                            </td>
                        </tr>
                        <tr>
                           <th>متن</th>
                            <td>
                               <%# Eval("Description") %> <hr />   
                            </td>
                        </tr>--%>
                        
                    </ItemTemplate>
                    <FooterTemplate></table></FooterTemplate>
     </asp:Repeater> 

</div>

  <div class="comment_tiltle"><%=Resources.Resource.OpinionProduct %></div>
  <div class="menu_cont_Module">
   
       <div id="contactModule">
         <div id="contactFrame">
          
               <%--<div class="lblContact1">
                   <asp:Label ID="lblName" runat="server" style="text-align: center" Text=":نام" ></asp:Label>
               </div>--%>

               <div class="txtContactModule" >
                   <div style="float:right;margin-left:10px">
                         <asp:TextBox ID="txtNameModule" runat="server" placeholder="<%$Resources:Resource, LastName %>"  ></asp:TextBox>
                    </div> 
                    <div style="width:10px;position:relative; float:left">    
                         <asp:RequiredFieldValidator ID="vldRqLink0M" runat="server"  ClientIDMode="Static" ControlToValidate="txtNameModule" 
                                                  Display="Dynamic" ErrorMessage="*" ValidationGroup="SaveModule" ForeColor="Red">
                         </asp:RequiredFieldValidator>
                     </div> 
               </div>
               
           


               <div  class="txtContactModule" >
                 <div style="float:right;">
                   <asp:TextBox ID="txtEmailModule" runat="server" placeholder="<%$Resources:Resource, Email %>"  ></asp:TextBox>
                </div>
              </div>
          

        
               
               <div  class="txtContactModule" >
                  <div style="float:right;margin-left:10px">
                    <asp:TextBox ID="txtTitleModule" runat="server" placeholder="<%$Resources:Resource, Subject %>" ></asp:TextBox>
                  </div>
                  <div style="width:10px;position:relative; float:left"> 
                       <asp:RequiredFieldValidator ID="RequiredFieldValidator2M" runat="server"  ClientIDMode="Static" ValidationGroup="SaveModule" 
                           ControlToValidate="txtTitleModule" Display="Dynamic"  ErrorMessage="*" ForeColor="Red">
                       </asp:RequiredFieldValidator>
                   </div>
               </div>
               
          

         
            
               <div class="txtContactModule" style="width:292px; height:127px" >
                  <div style="float:right;margin-left:10px">
                     <asp:TextBox ID="txtContactModule" ClientIDMode="Static" runat="server" Rows="3" TextMode="MultiLine" class="txtContact" placeholder="<%$Resources:Resource, Text %>"   ></asp:TextBox>
                   </div>
                   <div style="width:10px;position:relative; float:left">      
                      <asp:RequiredFieldValidator ID="RequiredFieldValidator3M" runat="server"   ClientIDMode="Static" ValidationGroup="SaveModule"
                          ControlToValidate="txtContactModule" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                   </div>
               </div>
              
           

         
           
               <div  class="txtContactModule">
                   <asp:Button ID="btnSendModule" ClientIDMode="Static" runat="server" Text="<%$Resources:Resource, Save %>" class="btnSendModule" OnClick="btnSend_Click" ValidationGroup="SaveModule" />
               </div>
               
         
       </div>
  </div>
    
  </div>