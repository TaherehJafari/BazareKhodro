using ConnLibrary;
using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AddNationAccess : System.Web.UI.Page
{
    private static int pageindex = 0;
    private static int UGroupId = 0;
  
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx");

        }
        
        if (!IsPostBack)
        {

            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 135))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 135);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");

                }
            }
            hfHasSans.Value = "0";
            BindDropDownUserGroup();
           

        }
    }
    

    [WebMethod]
    public static DetailsClass[] GetData(int UserGroupId) //GetData function
    {
        List<DetailsClass> Detail = new List<DetailsClass>();

        DataTable dtUserAccess = UserGroups.SelectAllUsers(null, null, new object[] { "UserGroupId", UserGroupId });
        foreach (DataRow dtRow in dtUserAccess.Rows)
        {
            DetailsClass DataObj = new DetailsClass();
            DataObj.NationCode = dtRow["NationCode"].ToString();
            DataObj.UserInGroupId = Int32.Parse(dtRow["UserInGroupId"].ToString());
            
            Detail.Add(DataObj);
        }

        return Detail.ToArray();
    }

    [WebMethod]
    public static List<ListItem> GetUserGroup(int UserGroupId) //GetData function
    {
        List<DetailsClass> Detail = new List<DetailsClass>();
        List<ListItem> UserGroup = new List<ListItem>();
        DataTable dtUserAccess = UserGroups.SelectAllUsers(null, null, new object[] { "UserGroupId", UserGroupId });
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
   

    public class DetailsClass //Class for binding data
    {
        public string NationCode { get; set; }
        public int UserInGroupId { get; set; }
      

    }
     
    public void BindDropDownUserGroup()
    {
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {
            DataTable dtCategory = UserGroups.SelectAllUserGroupParent();
            if (dtCategory.Rows.Count > 0)
            {
                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
                //tvNodes.ExpandAll();

            }
        }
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

    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }



    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Request.Form["UserInGroupId"] != null)
        {
            string[] UserInGroupIdList = Request.Form["UserInGroupId"].Split(',');


            StringBuilder list = new StringBuilder();
            list.Append("<root>");

            for (int i = 0; i < UserInGroupIdList.Length; i++)
            {
                list.Append("<Item><UserInGroupId>" + UserInGroupIdList[i] + "</UserInGroupId></Item>");

            }
            list.Append("</root>");
            DataRow Dr_Save = null;
            if((Request.QueryString["AccessId"]!=null)&& Request.QueryString["Type"]=="1")
                 Dr_Save = UserGroups.InsertRow_UserGroupAccessLevel(Int32.Parse(Request.QueryString["AccessId"]), list.ToString());
            else
                Dr_Save = UserGroups.InsertRow_EventAccessUserGroup(Int32.Parse(Request.QueryString["AccessId"]), list.ToString());
            if (Dr_Save != null)
            {

                if (Convert.ToBoolean(Dr_Save[0]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت اطلاعات با موفقیت انجام شد"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت اطلاعات با مشکل مواجه شده است"), true);
        }

        else
        {
            ddNodes.Value = null;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  کاربر گرامی ، کد ملی های مورد نظر را انتخاب کنید"), true);
        }
           

    }
      

    [WebMethod]
    public static bool CheckChild(int UserGroupId)
    {
        DataRow dr = UserGroups.CheckChild(new object[] { "UserGroupId", UserGroupId });
        return (dr[0].ToString() == "0") ? false : true;

    }
  
  
    protected void Submit(object sender, EventArgs e)
    {
        string fruitIds = Request.Form["UserInGroupId"];
        string fruitNames = Request.Form["NationCode"];
        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Id: " + fruitIds + "\\nText: " + fruitNames + "');", true);
    }
    
}

