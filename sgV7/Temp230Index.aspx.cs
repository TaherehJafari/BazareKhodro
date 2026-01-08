using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;


public partial class Temp230Index : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
           
            DataTable dtImage = Portal.Image.SelectAllClient(80,null,null,null, true);
            if (dtImage != null && dtImage.Rows.Count > 0)
                Section2.Visible = true;
            else
                Section2.Visible = false;

            DataTable dtinfo3 = Info.SelectRow(61, true);
            if (dtinfo3 != null && dtinfo3.Rows.Count > 0)
                features.Visible = true;
            else
                features.Visible = false;

            DataTable dtImage4 = Portal.Image.SelectAllClient(82, null, null, null, true);
            if (dtImage4 != null && dtImage4.Rows.Count > 0)
                Section4.Visible = true;
            else
                Section4.Visible = false;

            DataTable dtblog= Portal.BlogPosts.SelectAll(null,null);
            if (dtblog != null && dtblog.Rows.Count > 0)
                SectionBlog.Visible = true;
            else
                SectionBlog.Visible = false;


            DataTable dtImage5 = Portal.Image.SelectAllClient(83, null, null, null, true);
            if (dtImage5 != null && dtImage5.Rows.Count > 0)
                Section5.Visible = true;
            else
                Section5.Visible = false;

        }

    }
  

   


}