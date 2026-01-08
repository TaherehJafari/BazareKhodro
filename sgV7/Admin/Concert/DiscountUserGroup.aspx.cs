using DevExpress.Web.ASPxTreeList;
using DevExpress.Web.ASPxTreeList.Internal;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Admin_DiscountUserGroup: System.Web.UI.Page
{
    private static int check = 0;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
       
            Response.Redirect("~/Admin/Login.aspx");
          
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        //ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        //sm.RegisterAsyncPostBackControl(btnRefresh);
       
        
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 86))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 86);
                    ViewState.Add("Permission", dtpermisson);
                   // btnAdd.Visible = Check(3);


                }
            }
            if (Request.QueryString["DiscountId"] == null)
                Response.Redirect("DiscountManage.aspx");


            Panel1.GroupingText = "دسترسی های تعریف شده برای کد تخفیف " + Request.QueryString["DiscountName"].ToString();
            btnBack.PostBackUrl = "~/Admin/Concert/DiscountManage.aspx?PageIndex=" + Request.QueryString["PageIndex"];
           
        }
      
        BindTreeList();
        
    }
   
    public void BindTreeList()
    {

        DataTable dt = UserGroups.SelectAllUserGroupParent(new object[] { "Name", txtTitle.Text });
        groupList.DataSource = dt;
        groupList.DataBind();
        groupList.ExpandAll();

        check++;
        DataTable dtSelect = UserGroups.DiscountUserGroupSelectAll(null, null, new object[] { "DiscountId", Function.GetIntegerValue(Request.QueryString["DiscountId"]) });
        if(check==1)
            SelectCheck(groupList.Nodes, dtSelect);
       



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
       
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        BindTreeList();
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindTreeList();
    }

    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

            if (item.HasChildren)
            {

                category = SelectNode(item.ChildNodes, category);

            }
            else
            {

                string UserGroupId = item["UserGroupId"].ToString();
                if (item.Selected)
                {

                    category.Append("<Item><UserGroupId>" + item["UserGroupId"] + "</UserGroupId></Item>");
          
                }
            }



        }
        return category;
    }

    
    
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, DataTable dt)
    {


        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

          
            string p = item.GetValue("UserGroupId").ToString();

            if (dt.Rows.Count > 0)
            {
                DataRow[] foundAuthors = dt.Select("UserGroupId = '" + item.GetValue("UserGroupId").ToString() + "'");
                if (foundAuthors.Length != 0)
                {
                    item.Selected = true;


                    if (item.HasChildren)
                    {
                        SelectCheck(item.ChildNodes, dt);

                    }

                }
                else
                {
                    item.Selected = false;
                   // item.AllowSelect = false;
                    if (item.HasChildren)
                    {
                        SelectCheck(item.ChildNodes, dt);

                    }
                }

            }
            else
            {
                item.Selected = false;
                item.AllowSelect = false;

            }
        }




    }

    protected void btnInsPermission_Click(object sender, EventArgs e)
    {
        int DiscountId;
        if (Request.QueryString["DiscountId"] != null)
        {
            DiscountId = Int32.Parse(Request.QueryString["DiscountId"]);

            
            StringBuilder product = new StringBuilder();

            product.Append("<root>");
            SelectNode(groupList.Nodes, product);
            product.Append("</root>");
            UserGroups.UserGroupAccessDeleteRow(DiscountId);
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(product.ToString());
                XmlNodeList itemNodes = doc.SelectNodes("//root/Item");
                foreach (XmlNode itemNode in itemNodes)
                {
                    XmlNode UserGroupId = itemNode.SelectSingleNode("UserGroupId");
                    UserGroups.DiscountUserGroupInsertRow(DiscountId, Int32.Parse(UserGroupId.FirstChild.Value.ToString()) );
                    check = 0;


                }
             
            }
            catch (Exception ex)
            {

            }

        }
    }

    

}