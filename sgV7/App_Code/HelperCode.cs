using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for Helper
/// </summary
/// >
/// 
namespace Portal
{
    public class HelperCode
    {
        public static void AddScript(string path, Page page, string NameScript)
        {
            Boolean cssAlrealyIncluded = false;
             Literal LiteralAtual;
            foreach (Control ctrl in page.Header.Controls)
            {
            
                if (ctrl.GetType() == typeof(Literal))
                {
                    LiteralAtual = (Literal)ctrl;

                    if (LiteralAtual.Text.Contains(NameScript))
                    {
                        cssAlrealyIncluded = true;
                    }
                }

            }




            if (!cssAlrealyIncluded)
            {
                Literal ScriptFile = new Literal() { Text = @"<script src=""" + page.ResolveUrl(path) + @""" type=""text/javascript""   />" };
                if (!page.Header.Controls.Contains(ScriptFile))
                    page.Header.Controls.Add(ScriptFile);

            }

      

        }

        public static void AddCss(string path, Page page,string NameCss)
        {
            Boolean cssAlrealyIncluded = false;
            HtmlLink linkAtual;
            Literal LiteralAtual;
            if (page.Header != null)
            {
                foreach (Control ctrl in page.Header.Controls)
                {
                    if (ctrl.GetType() == typeof(HtmlLink))
                    {
                        linkAtual = (HtmlLink)ctrl;

                        if (linkAtual!=null && linkAtual.Attributes["href"]!=null &&  linkAtual.Attributes["href"].Contains(NameCss))
                        {
                            cssAlrealyIncluded = true;
                        }
                    }

                    if (ctrl.GetType() == typeof(Literal))
                    {
                        LiteralAtual = (Literal)ctrl;

                        if (LiteralAtual.Text.Contains(NameCss))
                        {
                            cssAlrealyIncluded = true;
                        }
                    }

                }
            }




            if (!cssAlrealyIncluded)
            {
                if (page.Header != null)
                {
                    Literal cssFile = new Literal() { Text = @"<link href=""" + page.ResolveUrl(path) + @""" type=""text/css""  Id=""as"" rel=""stylesheet"" />" };
                    if (!page.Header.Controls.Contains(cssFile))
                        page.Header.Controls.Add(cssFile);
                }
   
            }


       
        }
    }
}
