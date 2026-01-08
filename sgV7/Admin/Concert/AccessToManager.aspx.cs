using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Admin_Concert_AccessToManager : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
       
            Response.Redirect("~/Admin/Login.aspx", true);
       
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        MessageBox.Visible = false;
       
            if ((Request.QueryString["Id"] == null)&&(Request.QueryString["Type"].ToString() == "0"))
                 Response.Redirect("EventManage.aspx");

            else if((Request.QueryString["Id"] == null) && (Request.QueryString["Type"].ToString() == "1" || Request.QueryString["Type"].ToString() == "3" || Request.QueryString["Type"].ToString() == "4"))
                Response.Redirect("HallManage.aspx");
        if (!IsPostBack)
        {
            if(Request.QueryString["Type"].ToString() == "0" || Request.QueryString["Type"].ToString() == "2") //0 concert 2 estakhr
                 btnBack.PostBackUrl = "~/Admin/Concert/EventManage.aspx";
            else
                btnBack.PostBackUrl = "~/Admin/Concert/HallManage.aspx"; //Ejtemaat sport counsellingCenter

            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 95))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 95);
                    ViewState.Add("Permission", dtpermisson);
                    btnSave.Visible = Check(67);


                }
            }
        }
        
        BindTree();
          
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        BindTree();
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
    public void BindTree()
    {
        int? EventId = null;
        int? HallId = null;
        if ((bool)Function.GetBooleanValue(Request.QueryString["Type"]))
            HallId = Function.GetIntegerValue(Request.QueryString["Id"]); //type=1 سالن های ورزشی و اجتماعات
        else
            EventId= Function.GetIntegerValue(Request.QueryString["Id"]); //type=0  برنامه های کنسرت و همایش واستخر

        DataSet dsinfo = Portal.User.SelectAllForManager(null, null, new object[] { "IdParent", Int32.Parse(Session["Admin"].ToString()), "EventId",EventId,"HallId",HallId, "FullName",Function.GetNullString(txtManager.Text),"Type",Request.QueryString["HallType"] });
       // DataView dv = new DataView(dt);
        //dv.RowFilter = "(Id <> '" + Session["Admin"] + "' )";
        DataTable dt = dsinfo.Tables[1];
        Panel3.GroupingText = " تهیه کننده گان  " + dsinfo.Tables[0].Rows[0][0].ToString();
        treeList.DataSource = dt;
        treeList.DataBind();
        if (!IsPostBack)
        {
            DataTable dtManager = Manager.SelectAll(EventId,HallId);
            SelectCheck(treeList.Nodes, dtManager);
        }

    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtManager.Text = "";
       BindTree();
    }
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, DataTable dtManager)
    {
      

          

            foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
            {


             
                if (item.HasChildren)
                {
                    SelectCheck(item.ChildNodes, dtManager);

                }
                    
                    DataRow[] foundAuthors = dtManager.Select("UserId = '" + item.GetValue("Id").ToString() + "'");
                    if (foundAuthors.Length != 0)
                    {
                        item.Selected = true;
                        

                    }
                    else

                        item.Selected = false;



               


            }
        




    }
    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

            if (item.HasChildren)
            {

                category = SelectNode(item.ChildNodes, category);

            }
            string chairtypeId = item["Id"].ToString();
            if (item.Selected)
            {
                category.Append("<Item><UserId>" + item["Id"] + "</UserId></Item>");
            }




        }




        return category;
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
       
        StringBuilder product = new StringBuilder();
        product.Append("<root>");
        SelectNode(treeList.Nodes, product);
        product.Append("</root>");
       
        try
        {
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(product.ToString());
            XmlNodeList itemNodes = doc.SelectNodes("//root/Item");
            if (itemNodes.Count > 1)
            {
                MessageBox.Message = "امکان تعریف بیش از یک برگزارکننده وجود ندارد";
                MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                MessageBox.Visible = true;
                return;
            
            }
            int? EventId = null;
            int? HallId = null;
            if (Request.QueryString["Type"] == "0")
                EventId = Function.GetIntegerValue(Request.QueryString["Id"]);
            else
                HallId= Function.GetIntegerValue(Request.QueryString["Id"]);
            Manager.DeleteRow(EventId,HallId);
            foreach (XmlNode itemNode in itemNodes)
            {
                XmlNode UserIdNode = itemNode.SelectSingleNode("UserId");
                Manager.InsertRow(EventId,HallId, Int32.Parse(UserIdNode.FirstChild.Value.ToString()));



            }
            BindTree();
            MessageBox.Message = "عملیات تعریف ،برگزارکننده با موفقیت انجام شد";
            MessageBox.MessageType = HRaz.MessageBox.MessageType.Submit;
            MessageBox.Visible = true;
            return;
          
        }
        catch (Exception ex)
        {

        }
    }
}