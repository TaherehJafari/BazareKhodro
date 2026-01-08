<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Admin_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<link href="../Themes/Admintheme/Styles/Login.css" rel="stylesheet" type="text/css" />--%>

</head>
<body id="login" >
     <link href='<%=ResolveUrl("../Themes/Admintheme/Styles/"+CssName)%>' rel="stylesheet" />
		<%--<div id="wrappertop"></div>--%>
			<div id="wrapper">
					<div id="content">
						<%--<div id="header">
							<h1><a href=""></a></h1>
						</div>--%>
						<div id="darkbanner" class="banner320">
							<h2>ورود</h2>
						</div>
						<%--<div id="darkbannerwrap">
						</div>--%>
					 <form id="form1" runat="server">
						<fieldset class="form">
                        	        <p class="toperror" style="padding-bottom:10px;text-align:right; font-family:Yekan;">
                           
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2"  CssClass="validate"  ControlToValidate="user_name" runat="server" ErrorMessage="نام کاربری را وارد کنید"></asp:RequiredFieldValidator>	
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="validate"  style="padding-right:5px"  ControlToValidate="user_password" runat="server" ErrorMessage="رمز عبور را وارد کنید"></asp:RequiredFieldValidator>	
                                    
                                     </p>                                                                               <p>
					 <p></p><p>                                                                                 <p>
								<label for="user_name">نام کاربری</label>
                                     
                                <asp:TextBox ID="user_name"   runat="server"></asp:TextBox>
								
							</p>
							<p>
								<label for="user_password">رمز عبور</label>
                                <asp:TextBox ID="user_password"  TextMode="Password"  runat="server"></asp:TextBox>
							</p>

                            <asp:Button ID="Submit"  
                                        style=" font-size:18px ;font-weight: bold;line-height:0; font-family:yekan, Lucida Grande,Tahoma,Arial,Verdana,sans-serif; padding-top:10px;"  
                                        CssClass="positive" Width="225px" Height="30px"  runat="server" Text="ورود" 
                                        onclick="Submit_Click" />
                           <div style="clear:both; text-align:right;">
                                     <asp:Label ID="lblEroor" CssClass="validate" style="color:Red;"  runat="server" Text=""></asp:Label>
                           </div>
							
                            						</fieldset>
                            						
						
						
					
                    </form>
                    </div>
				</div>   

<div id="wrapperbottom_branding"><div id="wrapperbottom_branding_text"></div></div>
   
</body>
</html>
