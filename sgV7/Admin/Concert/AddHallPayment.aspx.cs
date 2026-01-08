using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Text;
using DevExpress.Web.ASPxHtmlEditor;
using System.Linq;
using System.Collections.Generic;
using System.Web;
using DevExpress.Web;
using System.Web.Services;

public partial class Admin_Concert_AddHallPayment : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static int HallAccessId = 0;
    private static bool IsForDiscount = false;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }


        if (!IsPostBack)
        {
            if (Request.QueryString["HallAccessId"] == null)
                Response.Redirect("HallManage.aspx");
            IsForDiscount =(bool) Function.GetBooleanValue(Request.QueryString["ISForDiscount"]);
            if (!IsForDiscount)
            {
                pnlUserGroup.GroupingText = "پرداخت اقساطی برای گروه های کاربری";
                Panel3.GroupingText = "تعیین دسترسی پرداخت اقساطی ، برای  " + Server.UrlDecode(Convert.ToString(Request.QueryString["Name"]));
            }
            else
            {
                pnlUserGroup.GroupingText = "دسترسی کد تخفیف برای گروه های کاربری";
                Panel3.GroupingText = " تعیین دسترسی کد تخفیف ، برای گروه کاربری  " + Server.UrlDecode(Convert.ToString(Request.QueryString["Name"]));
            }
            HallAccessId = Int32.Parse(Request.QueryString["HallAccessId"]);
            BindDropDownHall();

            if (Request.QueryString["Id"] != null && Request.QueryString["Id"] != "0")
            {
                hfId.Value = Request.QueryString["Id"];
                BindData();
            }

        }
        
    }
    public void BindData()
    {
        DataSet ds = null;
        if (!IsForDiscount)
            ds = Portal.InstallmentPayment.InstallmentPayment_SelectRow(Int32.Parse(Request.QueryString["Id"]));
        else
            ds = Portal.Discount.DiscountAccess_SelectRow(Int32.Parse(Request.QueryString["Id"]));
        DataTable dtUserGroup = ds.Tables[0];
        ddNodes.Text = dtUserGroup.Rows[0]["Title"].ToString();
        ddNodes.KeyValue = dtUserGroup.Rows[0]["UserGroupId"].ToString();
        pnlUserGroup.Style.Clear();
        pnlUserGroup.Attributes.Add("style", "margin-top: 14px; padding: 15px; background-color: #80808026; display: block");
        divNationList.Style.Clear();
        divNationList.Attributes.Add("style", "margin-bottom: 10px; display: block; padding: 10px; border: 1px solid white; background-color: gainsboro;");
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "CheckBoxListBind", string.Format("OnCheckBoxListBind(" + ddNodes.KeyValue.ToString() + ");"), true);




        // }


    }
    public void BindDropDownHall()
    {
        //if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        // {
        //DataTable dtCategory = UserGroups.SelectAllUserGroupParent();
        DataTable dtCategory = UserGroups.SelectAllUserGroupWithAccessId(Int32.Parse(Request.QueryString["HallAccessId"]));
        if (dtCategory.Rows.Count > 0)
        {
            ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
            CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
            //tvNodes.ExpandAll();

        }
        //}
    }
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {

        for (int i = 0; i < table.Rows.Count; i++)
        {

            if (table.Rows[i]["IdParent"].ToString() == parentID)
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Title"].ToString(), table.Rows[i]["UserGroupId"].ToString());
                nodesCollection.Add(node);
                CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
            }
        }
    }
    protected bool Check(DataTable dtpermisson, int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        string CategoryID = Request["IdParent"].ToString();
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString() && ((Int32)x["CategoryId"]).ToString() == CategoryID) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }




    protected void btnSave_Click(object sender, EventArgs e)
    {

        try
        {
            if (Request.Form["UserInGroupId"] != null)
            {
                string[] UserInGroupIdList = Request.Form["UserInGroupId"].Split(',');



                StringBuilder list = new StringBuilder();
                list.Append("<root>");
                int CountSelect = 0;
                for (int i = 0; i < UserInGroupIdList.Length; i++)
                {
                    list.Append("<Item><UserInGroupId>" + UserInGroupIdList[i] + "</UserInGroupId></Item>");
                    CountSelect++;
                }
                list.Append("</root>");
                if (!IsForDiscount)
                    InstallmentPayment.InstallmentPaymentSave(Int32.Parse(Request.QueryString["HallAccessId"]), Int32.Parse(ddNodes.KeyValue.ToString()), CountSelect, new object[] { "UserInGroups", list.ToString(), "Id", Request.QueryString["Id"] });
                else
                    Portal.Discount.DiscountAccessSave(Int32.Parse(Request.QueryString["HallAccessId"]), Int32.Parse(ddNodes.KeyValue.ToString()), CountSelect, Int32.Parse(Request.QueryString["DiscountId"]), new object[] { "UserInGroups", list.ToString(), "Id", Request.QueryString["Id"] });
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("SuccessSubmit('{0}')", "ثبت اطلاعات با موفقیت انجام شد"), true);
            }
            else
            {
                ddNodes.Value = null;
               // HallAccessId = Int32.Parse(Request.QueryString["HallAccessId"]);
                //BindDropDownHall();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", "کاربر گرامی ، کد ملی های مورد نظر را انتخاب کنید"), true);
            }
        }
        catch (Exception)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", "دوباره تلاش کنید"), true);
        }



    }




    [WebMethod]
    public static bool CheckChild(int UserGroupId)
    {
        DataRow dr = UserGroups.CheckChild(new object[] { "UserGroupId", UserGroupId });
        return (dr[0].ToString() == "0") ? false : true;

    }
    [WebMethod]
    public static List<ListItem> GetUserGroup(int UserGroupId) //GetData function
    {
        List<DetailsClass> Detail = new List<DetailsClass>();
        List<ListItem> UserGroup = new List<ListItem>();
        DataTable dtUserAccess = UserGroups.SelectAllUsers(null, null, new object[] { "UserGroupId", UserGroupId, "HallAccessId", HallAccessId });
        foreach (DataRow dtRow in dtUserAccess.Rows)
        {
            UserGroup.Add(new ListItem
            {
                Text = dtRow["NationCode"].ToString(),
                Value = dtRow["UserInGroupId"].ToString()
            });
        }

        return UserGroup;
    }
    [WebMethod]

    public static List<CheckedItem> GetSelectUserGroup(int UserGroupId) //GetData function
    {

        List<CheckedItem> item = new List<CheckedItem>();
        List<ListItem> UserGroup = new List<ListItem>();
        List<int> lstUsergroup = new List<int>();
        DataSet ds = null;
        if (!IsForDiscount)
            ds = UserGroups.SelectAllInstallmentPaymentAccess(UserGroupId, HallAccessId);
        else
            ds = Portal.Discount.SelectAllDiscountHallAccess(UserGroupId, HallAccessId);
        DataTable dtUserAccess = ds.Tables[0];
        DataTable dtSelected = ds.Tables[1];
        foreach (DataRow dtRow in dtUserAccess.Rows)
        {
            UserGroup.Add(new ListItem
            {
                Text = dtRow["NationCode"].ToString(),
                Value = dtRow["UserInGroupId"].ToString()
            });

            //if(bool.Parse(dtRow["HasInstallmentPayment"].ToString()))


        }
        foreach (DataRow dtRow in dtSelected.Rows)
        {
            lstUsergroup.Add(Int32.Parse(dtRow["UserInGroupId"].ToString()));
        }

        item.Add(new CheckedItem
        {
            UserGrouplst = UserGroup,
            UserGroupIdlst = lstUsergroup


        });
        return item;
    }

    public class DetailsClass //Class for binding data
    {
        public string NationCode { get; set; }
        public int UserInGroupId { get; set; }


    }
    public class CheckedItem //Class for binding data
    {
        public List<ListItem> UserGrouplst { get; set; }
        public List<int> UserGroupIdlst { get; set; }


    }

    protected void chType_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (chType.Items[1].Selected)
        //{
        //    pnlUserGroup.Attributes.Add("style", "margin-top: 14px;background-color:#80808026;display:block");
        //    pnlNation.Attributes.Add("style", "display:none");
        //    pnlUserGroup.Visible = true;
        //    BindDropDownHall();
        //}
        //else if (chType.Items[2].Selected)
        //{
        //    pnlNation.Attributes.Add("style", "margin-top: 14px;background-color:#80808026;display:block");
        //    pnlUserGroup.Attributes.Add("style", "display:none");
        //    pnlNation.Visible = true;
        //    BindDropDownHall();

        //}
    }


}