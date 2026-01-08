using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_SearchNested : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        if (IsForEvent)
            dt = SearchParams.SelectSearchParamValue(null, new object[] { "IsForEvent", true });
        else
            dt = SearchParams.SelectSearchParamValue(null, new object[] { "IsForEvent", false });

        rpPChield.DataSource = dt;
        rpPChield.DataBind();
    }
    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 3)
            {
                CheckBoxList chValueList = (CheckBoxList)e.Item.FindControl("chbl");
                DataTable dt = SearchParams.SearchParamValues_SelectAllClient(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["SearchParamId"].ToString()));
                chValueList.DataSource = dt;
                chValueList.DataTextField = "Title";
                chValueList.DataValueField = "SearchParamValueId";
                chValueList.DataBind();
                chValueList.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["SearchParamId"].ToString());
               
                chValueList.Visible = true;

                if (Request["Search"] != null)
                {
                    if (Request["Search"] != "")
                    {
                        foreach (ListItem item in chValueList.Items)
                        {
                            var node = (from i in Request["Search"].Split('/') where i.Split('_')[1].ToString() == item.Value select new { i });
                            //  Request["Search"].Split('/').Select(i => i).Where(i => i.Split('_')[0].ToString() == item.Value);
                            if (node.Count() > 0)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                                item.Selected = true;
                        }
                    }
                }
            }
            if (Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["Type"].ToString()) == 5)
            {
                DropDownList drpValueList = (DropDownList)e.Item.FindControl("drp");
                DataTable dtdrp = null;

               

                if (dtdrp == null || dtdrp.Rows.Count == 0)
                {
                    dtdrp = SearchParams.SearchParamValues_SelectAllClient(Convert.ToInt32(((System.Data.DataRowView)(e.Item.DataItem)).Row["SearchParamId"].ToString()));
                    drpValueList.DataSource = dtdrp;
                    drpValueList.DataTextField = "Title";
                    drpValueList.DataValueField = "SearchParamValueId";
                    drpValueList.DataBind();
                }

                drpValueList.ID = (((System.Data.DataRowView)(e.Item.DataItem)).Row["SearchParamId"].ToString());
                drpValueList.Visible = true;
                drpValueList.ID = ((System.Data.DataRowView)(e.Item.DataItem)).Row["SearchParamId"].ToString();
                drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, ""));
                if (Request["Search"] != null)
                {
                    if (Request["Search"] != "")
                    {
                        foreach (ListItem item in drpValueList.Items)
                        {
                            var node = (from i in Request["Search"].Split('/') where i.Split('_')[1].ToString() == item.Value select new { i });

                            //  Request["Search"].Split('/').Select(i => i).Where(i => i.Split('_')[0].ToString() == item.Value);
                            if (node.Count() > 0)//اگر در لیست هست چک باکسش باید تیک داشته باشد
                            {
                                item.Selected = true;
                                break;
                            }
                        }
                    }
                }
            }

           
        }


        //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        //{

        //    HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");

        //    switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
        //    {
        //        case 3:
        //        case 5:
                    
        //            Repeater rep = (Repeater)e.Item.FindControl("rpValue");
        //            DataTable dt = SearchParams.SearchParamValues_SelectAllClient(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "SearchParamId")));
        //            rep.DataSource = dt;
        //            rep.DataBind();
        //            break;

        //    }
        //   // dvMain.Visible = true;
        //}

    }

    public bool IsForEvent { get; set; }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string xmlValue = "";

        int count = 0;
        foreach (RepeaterItem ri in rpPChield.Items)
        {
            HiddenField hfAttribute = (HiddenField)ri.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)ri.FindControl("hfType");

            Label lblTitle = (Label)ri.FindControl("lblTitle");

            if (hfType.Value == "5")
            {
                DropDownList drpValueList = (DropDownList)ri.FindControl(hfAttribute.Value);
                if (drpValueList.SelectedValue != "")
                {
                    xmlValue += "<it><Id>" + drpValueList.SelectedValue + "</Id></it>";
                    count++;
                }
            }

            if (hfType.Value == "3")
            {
                CheckBoxList chValueList = (CheckBoxList)ri.FindControl(hfAttribute.Value);

                bool flag = false;
                for (int j = 0; j < chValueList.Items.Count; j++)
                {
                    if (chValueList.Items[j].Selected == true)
                    {
                        xmlValue += "<it><Id>" + chValueList.Items[j].Value + "</Id></it>";
                        if (!flag)
                        {
                            count++;
                            flag = true;
                        }
                    }
                }
            }
          
        }
        HttpCookie myCookie = new HttpCookie("SearchParam");
        myCookie["Search"] = "<root>" + xmlValue + "</root>";
        myCookie["Count"] = count.ToString();
        //Response.Cookies.Add(myCookie);
        Response.Redirect("~/ListConcert.aspx");
       
    }
}