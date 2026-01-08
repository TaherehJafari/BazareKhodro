using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_ShowPrice : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ApplyColor(tbcolor);
    }
    protected void ApplyColor(Table tbcolor)
    {
        DataTable dtchairType = new DataTable();
        DataSet dsinfo=ChairType.SelectAll(null, null, new object[] { "EventId", Int32.Parse(Request.QueryString["Id"]) });
        dtchairType = dsinfo.Tables[0];
        TableRow t = new TableRow();
        foreach (DataRow itemTypeTicket in dtchairType.Rows)
        {

            TableCell c1 = new TableCell();
            TableCell c2 = new TableCell();
            t.Cells.Add(c1);
            t.Cells.Add(c2);
            c1.Text = itemTypeTicket["ChairTypeName"].ToString() + "\n" + "(" + itemTypeTicket["ChairTypePrice"].ToString() + ")";
            string color = "";
            if (itemTypeTicket["ColorNumber"].ToString().Length > 0)
                color = "#" + itemTypeTicket["ColorNumber"].ToString();
            else
                color = "";
            c2.BackColor = System.Drawing.ColorTranslator.FromHtml(color);
            c2.Width = 20;
            tbcolor.Rows.Add(t);
        }
        TableCell ct1 = new TableCell();
        TableCell ct2 = new TableCell();
        TableCell ct3 = new TableCell();
        TableCell ct4 = new TableCell();
        t.Cells.Add(ct1);
        t.Cells.Add(ct2);
        t.Cells.Add(ct3);
        t.Cells.Add(ct4);
        ct1.Text = "بلاک شده";
        ct2.BackColor = System.Drawing.ColorTranslator.FromHtml("#bbbbbb");
        ct2.Width = 20;
        tbcolor.Rows.Add(t);
        ct3.Text = "تعیین نوع نشده";
        ct4.BackColor = System.Drawing.ColorTranslator.FromHtml("#F90C3B");
        ct4.Width = 20;
        tbcolor.Rows.Add(t);
        //پایان تعیین نقشه رنگ
    }
}