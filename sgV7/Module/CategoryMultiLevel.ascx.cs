using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_CategoryMultiLevel : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            DataTable dt = Portal.Category.SelectListChildParent(null);
            DataTable dtp = dt.Clone();
            repListCategory.DataSource = GetDataTable(dt.Select("IdParent=0"), dtp);
            repListCategory.DataBind();


            foreach (RepeaterItem itemEquipment in repListCategory.Items)
            {
                HiddenField hfid = (HiddenField)itemEquipment.FindControl("hfId");
                //to get the dropdown of each line
                Repeater rp = (Repeater)itemEquipment.FindControl("repListCategoryChild");
                dtp.Clear();
                rp.DataSource = GetDataTable(dt.Select("IdParent="+ hfid.Value), dtp);
                rp.DataBind();
            }

        }

    }

    private DataTable GetDataTable(DataRow[] Dr,DataTable Dt)
    {


        foreach (DataRow thisRow in Dr)
        {
            Dt.Rows.Add(thisRow.ItemArray);
        }
        Dt.AcceptChanges();
        return Dt;
    }
}