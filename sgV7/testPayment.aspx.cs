using DevExpress.XtraEditors;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class testPayment : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        Session.Add("UserId", "23~129250135,hfhfhfghgfh");

    }
    protected void Page_Load(object sender, EventArgs e)
    {

       // Session.Add("UserId", "23~129250135,hfhfhfghgfh");
        string[] infoSession = { };
        if (Session["UserId"] != null)
            infoSession = Session["UserId"].ToString().Split('~'); 
            //string ddd = Session["UserId"].ToString().Split('~')[0];




        System.Globalization.CultureInfo.CurrentCulture.ClearCachedData();
        TimeZoneInfo.ClearCachedData();

        //DateTime utcTime = DateTime.UtcNow;
        //string zoneID = CurrentUserSession.TimeZoneID;
        //TimeZoneInfo myZone = TimeZoneInfo.FindSystemTimeZoneById(zoneID);
        //DateTime custDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, myZone);

        DateTime dt = DateTime.Now;
        DateTime dt2 = dt.ToUniversalTime();

        DateTime date1 = DateTime.UtcNow;
        //if(!IsPostBack)
        //    PopulateNode(null, null);
    }
    //protected void PopulateNode(Object sender, TreeNodeEventArgs e)
    //{
    //    tvCatPro.Nodes.Clear();
    //    System.Data.DataTable dtCategory = Portal.Product.SelectAllWithCategories(new object[] { "Title", txtSelecedProduct.Text });
    //    if (dtCategory.Rows.Count > 0)
    //    {
    //        BindTree(0, dtCategory, null);
    //        tvCatPro.CollapseAll();
    //        tvCatPro.ExpandAll();
    //    }
    //}
    //private void BindTree(int? catId, DataTable subCategory, TreeNode parentNode)
    //{
    //    var subCategoryResult = subCategory.Select("IdParent=" + catId);
    //    foreach (DataRow category in subCategoryResult)
    //    {
    //        TreeNode newNode = new TreeNode(category["Title"].ToString(), category["Id"].ToString() + "-" + category["IsProduct"].ToString());
    //        if (parentNode == null)
    //        {
    //            tvCatPro.Nodes.Add(newNode);
    //        }
    //        else
    //        {
    //            parentNode.ChildNodes.Add(newNode);
    //        }
    //        newNode.Collapse();
    //        if (catId.ToString() != category["Id"].ToString() && category["IsProduct"].ToString() == "0")
    //            BindTree(Convert.ToInt32(category["Id"].ToString()), subCategory, newNode);
    //    }
    //}
    protected void btnHidden_Click(object sender, EventArgs e)
    {
        //PopulateNode(null, null);
    }
    //protected void tvCatPro_SelectedNodeChanged(object sender, EventArgs e)
    //{
    //    if (tvCatPro.SelectedNode.Value.Split('-')[1].ToString() == "1")
    //    {
    //        txtSelecedProduct.Text = tvCatPro.SelectedNode.Text;
    //    }
    //    else
    //    {
    //        txtSelecedProduct.Text = string.Empty;
    //    }
    //}
    [WebMethod]
    public static string SearchName(string prefixText)
    {
        //TreeInfo[]
        DataTable dtCategory = Portal.Product.SelectAllWithCategories(new object[] { "Title", prefixText });
        List<TreeInfo> lstTInf = new List<TreeInfo>();
        //foreach (DataRow dr in dtCategory.Rows)
        //{
        //    string str = dr["Title"].ToString() + "," + dr["Id"].ToString() + "-" + dr["IsProduct"];
        //    vcName.Add(str);
        //}
        if (dtCategory != null && dtCategory.Rows.Count > 0)
        {
            foreach (DataRow dr in dtCategory.Rows)
            {
                TreeInfo tInf = new TreeInfo();
                //tInf.IsProduct = Convert.ToBoolean(dr["IsProduct"]);
                tInf.Text = dr["Title"].ToString();
                //tInf.Id = Convert.ToInt32(dr["Id"]);
                //if (Convert.ToBoolean(dr["IsProduct"]))
                //    tInf.Level = 3;
                //else if(Convert.ToInt32(dr["IdParent"]) == 0)
                //    tInf.Level = 2;
                //else
                //    tInf.Level = 1;

                lstTInf.Add(tInf);
            }
        }
        JavaScriptSerializer serializer = new JavaScriptSerializer();
        return serializer.Serialize(lstTInf);// lstTInf.ToArray();
    }
    public class TreeInfo
    {
        //public int Id { get; set; }
        public string Text { get; set; }
        //public bool IsProduct { get; set; }
        //public int Level { get; set; }
    }
}