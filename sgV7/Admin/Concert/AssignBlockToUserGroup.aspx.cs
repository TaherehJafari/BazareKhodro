using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AssignBlockToUserGroup : System.Web.UI.Page
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;

        }
        if (!IsPostBack)
        {
            if (Request.QueryString["UserGroupId"] != null && Request.QueryString["UserGroupId"] != "0")
                      BindDrp();
            
            
            else
                Response.Redirect("/Admin/Concert/UserCategoryManage.aspx");
                

        }
    }

    private void BindDrp()
    {
        DataTable Dt_Category = Hall.SelectAllHallWithParent(0);
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "Name";
        drpCategory.ValueField = "HallId";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem(Resources.Resource.Select, null));


    }


    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (drpCategory.Value != null)
        {

            BindDrpBlock(Int32.Parse(drpCategory.Value.ToString()));
            divHallBlock.Visible = true;
            DataTable dtexists = UserGroups.SelectAll_UserGroupAccessBlock(new object[] { "UserGroupId", Request.QueryString["UserGroupId"] });
            for (int i = 0; i < chBlock.Items.Count; i++)
            {
                var expression = "BlockId = '"+ chBlock.Items[i].Value + "' and UserGroupId=1042";
                var dValue = from row in dtexists.AsEnumerable()
                             where row.Field<int>("UserGroupId") == Int32.Parse(Request.QueryString["UserGroupId"])
                                   && row.Field<int>("BlockId") == Int32.Parse(chBlock.Items[i].Value.ToString())
                             select row;
                              ;
                if (dValue.Count() > 0)
                {
                    chBlock.Items[i].Selected = true;
                }
           
            }
                
               
        }

    }
    private void BindDrpBlock(int HallId)
    {
        DataTable Dt_Category = Block.SelectAllByHallId(new object[] { "HallId", HallId });
         chBlock.DataSource = Dt_Category;
        chBlock.TextField = "BlockName";
        chBlock.ValueField = "BlockID";
        chBlock.DataBind();

    }


   
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        StringBuilder listBlock = new StringBuilder();
        listBlock.Append("<root>");
        for (int i = 0; i < chBlock.Items.Count; i++)
        {
            if (chBlock.Items[i].Selected)
                listBlock.Append("<Item><BlockId>" + chBlock.Items[i].Value.ToString() + "</BlockId></Item>");

        }
        listBlock.Append("</root>");

        DataRow Dr_Save = UserGroups.InsertRow_UserGroupAccessBlock(new object[] { "UserGroupId", Request.QueryString["UserGroupId"], "xml", listBlock.ToString() });
        //if (Dr_Save != null)
        //{
        //    if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
        //    else
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        //}
        //else
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

    }

}

  