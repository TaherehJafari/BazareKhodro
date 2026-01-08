using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Admin_Concert_HallMapManage : System.Web.UI.Page
{
    List<HallMap> list = null;
    public static DataTable dtAll = null;
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx");

        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["HallId"] != null)
            {
                Panel1.GroupingText = "ایجاد نقشه  " + Request.QueryString["Name"];
                DataTable dt = new DataTable();
                dtAll = Block.SelectAll(null, null, new object[] { "HallId", Int32.Parse(Request.QueryString["HallId"]) });
                gvblock.DataSource = dtAll;
                gvblock.DataBind();
                if (dtAll.Rows[0]["HallImageMap"] != null && dtAll.Rows[0]["HallImageMap"].ToString().Length > 0)
                    BindData();
            }
            GetSizeImage();
        }

    }
    public void GetSizeImage()

    {
        DataTable dt = Portal.Setting.SelectRow(58, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();

            if ((dt.Rows[0]["ImageSmallW"].ToString().Length > 0) || (dt.Rows[0]["ImageSmallH"].ToString().Length > 0))
                lblSizeImageSmall.Text = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();

            if (!string.IsNullOrEmpty(dt.Rows[0]["Color"].ToString()))
                hfColor.Value = dt.Rows[0]["Color"].ToString();

            SizeImage.Visible = true;
        }
        else
        {

            SizeImage.Visible = false;
            lblSizeImageW.Text = "";
            lblSizeImageH.Text = "";
            lblSizeImageSmall.Text = "";
        }
    }
    public void BindData()
    {

        DataTable dt = Hall.SelectRow(Convert.ToInt32(Request.QueryString["HallId"]));
        if (dt.Rows.Count > 0)
            if (dt.Rows[0]["HallImageMap"].ToString().Length > 0)
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(dt.Rows[0]["HallImageMap"].ToString());
                list = null;
                list = new List<HallMap>();
                XmlNodeList itemNodesimg = doc.SelectNodes("//root/item/Img");
                string img = "";
                if (itemNodesimg[0].FirstChild != null)
                {
                    img = itemNodesimg[0].FirstChild.Value;
                    hfImagename.Value = img;
                    HallImage.ImageUrl = "~/Upload/Concert/HallMap/" + img;
                    HallImage.Visible = true;
                    btnDeleteImage.Visible = true;

                }
                else
                {
                    btnDeleteImage.Visible = false;
                    HallImage.Visible = false;
                }


                XmlNodeList itemNodes = doc.SelectNodes("//root/item/Pr/d");
                foreach (XmlNode itemNode in itemNodes)
                {
                    XmlNode BlockNameNode = itemNode.SelectSingleNode("BlockName");
                    XmlNode BlockIdNode = itemNode.SelectSingleNode("BlockId");
                    XmlNode ShapeNode = itemNode.SelectSingleNode("Shape");
                    XmlNode CoordNode = itemNode.SelectSingleNode("Coord");
                    list.Add(new HallMap()
                    {
                        BlockName = BlockNameNode.FirstChild.Value.ToString(),
                        BlockId = Int32.Parse(BlockIdNode != null ? BlockIdNode.FirstChild.Value.ToString() : "0"),
                        coord = string.IsNullOrEmpty(CoordNode.FirstChild.Value) ? "" : CoordNode.FirstChild.Value,
                        Shape = string.IsNullOrEmpty(ShapeNode.FirstChild.Value) ? "" : ShapeNode.FirstChild.Value
                    });


                }
                if (dtAll.Rows.Count > list.Count())
                {
                    
                    for (int i = 0; i < dtAll.Rows.Count; i++)
                    {
                        var result = list.Find(x => x.BlockId == Int32.Parse(dtAll.Rows[i][2].ToString()));
                        if (result!=null)
                            continue;
                        else
                            list.Add(new HallMap()
                            {
                                BlockName = dtAll.Rows[i]["BlockName"].ToString(),
                                BlockId = Int32.Parse(dtAll.Rows[i][2].ToString()),
                                coord = "",
                                Shape = ""
                            });

                    }
                   
                    

                }


                gvblock.DataSource = list;
                gvblock.DataBind();
            }

    }
    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList drpShape = (e.Row.FindControl("drpShape") as DropDownList);
            drpShape.Items.Add(new ListItem("چند ضلعی", "0"));
            drpShape.Items.Add(new ListItem("چهار ضلعی", "1"));
            drpShape.Items.Add(new ListItem("دایره", "2"));
            Label lblBlockName = (e.Row.FindControl("lblBlockName") as Label);

        }

        if (HallImage.ImageUrl != "")
        {
            DropDownList drpShape = (e.Row.FindControl("drpShape") as DropDownList);
            TextBox TextBoxCoordinate = (e.Row.FindControl("TextBoxCoordinate") as TextBox);
            if (e.Row.RowIndex >= 0)
            {
                drpShape.SelectedValue = list[e.Row.RowIndex].Shape;
                TextBoxCoordinate.Text = list[e.Row.RowIndex].coord;
            }

        }




    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {

        try
        {
            string Name = null;

            if (FileUploadHallMap.HasFile)
            {
                if (hfImagename.Value != "")
                    Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
                else
                    Name = DateTime.Now.Ticks.ToString();
                int Save = 0;
                #region SmallImage
                int? Width = null;
                int? Height = null;
                if (lblSizeImageSmall.Text != "")
                {
                    Width = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                    Height = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
                }
                string directory = Server.MapPath(@"~\Upload\Concert\HallMap\");
                Save = ImgeFixSize.SaveImage(ref Name, FileUploadHallMap, directory, Width, Height, null, false);
                if (Save != 0)
                    throw (new Exception(Save.ToString()));
                #endregion SmallImage

            }

            else
            {
                if (hfImagename.Value != "")
                    Name = hfImagename.Value;
            }
            string Xml = "<root><item><Img>" + Name + "</Img><Pr>";
            int k = 0;
            string blockId = "";
            string BlockName = "";
            foreach (GridViewRow item in gvblock.Rows)

            {
                TextBox TextBoxCoordinate = (TextBox)item.FindControl("TextBoxCoordinate");
                if (TextBoxCoordinate.Text.Length == 0)
                {
                    MessageBox.Message = "مختصات ناحیه مربوط به هر بلاک را وارد کنید ";
                    MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
                    MessageBox.Visible = true;
                    return;

                }
                DropDownList drpShape = (DropDownList)item.FindControl("drpShape");
                Label lblBlockName = (Label)item.FindControl("lblBlockName");
                BlockName = lblBlockName.Text;

                Label lblBlockId = (Label)item.FindControl("lblBlockId");
                blockId = lblBlockId.Text;
                if (dtAll.Rows[k].ItemArray[2].ToString() != lblBlockId.Text)
                {
                    blockId = dtAll.Rows[k].ItemArray[2].ToString();
                    BlockName = dtAll.Rows[k].ItemArray[3].ToString();
                }
                Xml += "<d><BlockName>" + BlockName + "</BlockName><BlockId>" + blockId + "</BlockId><Coord>" + TextBoxCoordinate.Text + "</Coord><Shape>" + drpShape.SelectedValue + "</Shape></d>";

                k++;
            }
            Xml += "</Pr></item></root>";
            Hall.UpdateHallImageMap(Int32.Parse(Request.QueryString["HallId"]), Xml, new object[] { });
            Response.Redirect("HallManage.aspx");

        }
        catch (Exception ex)
        {
            if (ex.Message.ToString() == "-1")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "حجم  عکس زیاد می باشد"), true);
            if (ex.Message.ToString() == "-2")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
            return;
        }






        //string imgName = "";
        //    string message = "";
        //    if (FileUploadHallMap.HasFile)
        //    {
        //        FileUploadHallMap.SaveAs(Server.MapPath("~/Upload/Concert/HallMap/" + FileUploadHallMap.FileName));
        //        imgName = FileUploadHallMap.FileName;
        //    }
        //    else if (HallImage.ImageUrl != "")
        //    {
        //        int i = HallImage.ImageUrl.LastIndexOf('/');
        //        string img = HallImage.ImageUrl;
        //        int lenght = img.Length - i;
        //        imgName = img.Substring(i + 1, lenght - 1);
        //    }
        //    else
        //    {
        //        MessageBox.Message = "تصویر سالن را مشخص کنید ";
        //        MessageBox.MessageType = HRaz.MessageBox.MessageType.Error;
        //        MessageBox.Visible = true;
        //        return;
        //    }


    }
    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {

        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Concert\\HallMap\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Concert\\HallMap\" + hfImagename.Value));
        }


        hfImagename.Value = "";
        DataRow Dr_Delete = Portal.Block.DeleteImage(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        HallImage.ImageUrl = "";
        if (Dr_Delete != null)
        {
            if (Convert.ToBoolean(Dr_Delete[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", Dr_Delete[1].ToString()), true);
        }

        btnDeleteImage.Visible = false;
    }
}