using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Admin_FormBuilderDefaultValue : System.Web.UI.Page
{
    protected void Page_Init(object sender, EventArgs e)
    {
        BindDrop();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            BindData();
        }
    }
    private void BindData()
    {
        DataTable dt = FormBuilderFields.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));

        if (!string.IsNullOrEmpty(dt.Rows[0]["DefaultValueType"].ToString()))
        {
            rblDefaultType.SelectedValue = dt.Rows[0]["DefaultValueType"].ToString();
            rblDefaultType_SelectedIndexChanged(null, null);

            if (rblDefaultType.SelectedValue == "2")
                txtValues.Text = dt.Rows[0]["DefaultValue"].ToString();
            else
            {
                string[] multiSelect = { "12", "13", "14", "15" };
                string Type = Request["Type"].ToString();
                if (Array.IndexOf(multiSelect, Type) > -1)
                {
                    drpFileds.SelectedValue = dt.Rows[0]["DefaultValue"].ToString();
                }
                else if (Type == "30" || Type == "31")
                {
                    if (!string.IsNullOrEmpty(dt.Rows[0]["DefaultValue"].ToString()))
                    {
                        DataTable dtParents=new DataTable();
                        string[] Level = dt.Rows[0]["Value2"].ToString().Split(',');
                       
                        if (Type == "30")//category
                        {
                            dtParents = FormBuilderFields.SelectValueParentsCategory(Array.IndexOf(Level, "-1") > -1 ? -1 : 0, Convert.ToInt32(dt.Rows[0]["DefaultValue"]));
                        }
                        else if (Type == "31")//provinc
                        {
                            dtParents = FormBuilderFields.SelectValueParentsProvinc(Convert.ToInt32(dt.Rows[0]["DefaultValue"]));
                        }

                        for (int i = 0; i < Level.Length; i++)
                        {
                            if (Level[i].ToString() != "")
                            {
                                DropDownList drp = (DropDownList)dvLevelFieldsDrp.FindControl("DrpLvl-" + Level[i].ToString());

                                if (i == Level.Length - 1)
                                    drp.SelectedValue = dtParents.Select("Level=" + Level[i].ToString())[0]["Id"].ToString();
                                else
                                {
                                    drp.SelectedValue = dtParents.Select("Level=" + Level[i].ToString())[0]["Id"].ToString();
                                    drp_SelectedIndexChanged(drp, null);
                                }
                            }
                        }
                    }
                }
                else
                    txtValues.Text = dt.Rows[0]["DefaultValue"].ToString();
            }
        }
        else
        {
            rblDefaultType.SelectedValue = "2";
            rblDefaultType_SelectedIndexChanged(null, null);
        }
    }

    public void BindDrop()
    {
        DataTable dtDefaultValue = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FormBuilderDefaultValue" });
        rblDefaultType.DataSource = dtDefaultValue;
        rblDefaultType.DataTextField = "Name";
        rblDefaultType.DataValueField = "Value";
        rblDefaultType.DataBind();

        string Type = Request["Type"].ToString();
        if (Type == "30" || Type == "31")
        {
            DataTable dt = FormBuilderFields.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
            string[] steps=dt.Rows[0]["Value2"].ToString().Split(',');
            if(steps.Length>0)
            {
                steps = steps.Where(w => w != "").ToArray();
                ViewState["steps"] = steps;
                if (Type == "30")
                { 
                    CreateDynamicDrp(Convert.ToInt32(steps[1]),"1");//////////////////////////////////1->0
                }
                else if (Type == "31")
                {
                    CreateDynamicDrp(Convert.ToInt32(steps[1]),"2");
                }  
            }
        }
        else
        {
            drpFileds.DataSource = FormBuilderFields.SelectAllDetailValues(Convert.ToInt32(Request.QueryString["Id"]));
            drpFileds.DataTextField = "Title";
            drpFileds.DataValueField = "Id";
            drpFileds.DataBind();
            drpFileds.SelectedIndex = 0;
        }
    }

    protected void rblDefaultType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblDefaultType.SelectedValue == "1")
        {
            string[] multiSelect = { "12", "13", "14", "15" };
            string Type = Request["Type"].ToString();
            if (Array.IndexOf(multiSelect, Type) > -1)
            {
                dvText.Visible = false;
                dvFields.Visible = true;
                dvLevelFields.Visible = false;
                //BindDrop();
            }
            else if (Type == "30" || Type == "31")
            {
                dvText.Visible = false;
                txtValues.Text = "";
                dvFields.Visible = false;
                dvLevelFields.Visible = true;
            }
            else
            {
                dvText.Visible = true;
                txtValues.Text = "";
                dvFields.Visible = false;
                dvLevelFields.Visible = false;
            }
        }
        else
        {
            txtValues.Text = "";
            dvText.Visible = true;
            dvLevelFields.Visible = false;
            dvFields.Visible = false;              
        }
    }

    protected void btnAddValue_Click(object sender, EventArgs e)
    {
        string[] multiSelect = { "12", "13", "14", "15" };
        string Type = Request["Type"].ToString();

        string value = rblDefaultType.SelectedValue == "2" ? txtValues.Text : (Array.IndexOf(multiSelect, Type) > -1 ? drpFileds.SelectedValue : txtValues.Text);

        if (Type == "30" || Type == "31")
        {
            foreach (Control c in dvLevelFieldsDrp.Controls)
            {
                if (c.GetType() == typeof(DropDownList))
                {
                    DropDownList drp = (DropDownList)c;
                    if (drp.Attributes["ls"] != null)
                        value = drp.SelectedValue;
                }
            }
        }
        DataRow Dr_Save = FormBuilderFields.UpdateDefaultValue(Convert.ToInt32(Request.QueryString["Id"]), Convert.ToInt16(rblDefaultType.SelectedValue), value);

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }


    protected void drp_SelectedIndexChanged(object sender, EventArgs e) 
    {
        // string[] steps = (string[])ViewState["steps"];
        DropDownList drp = (DropDownList)sender;
        string[] steps = (string[])ViewState["steps"];
       // level = drp.Attributes["l"];
        DataTable dt = new DataTable();

        int Level = Convert.ToInt32(drp.Attributes["l"]);
        int ParentId = Convert.ToInt32(drp.SelectedValue);

        if (drp.Attributes["t"] == "2")
            dt = FormBuilderFields.SelectLevelValprovinc(Level, ParentId);
        else if (drp.Attributes["t"] == "1")
        {
            dt = FormBuilderFields.SelectLevelValCategory(Level, ParentId);
        }
        for (int i = 0; i < steps.Length; i++)
        {
            try
            {
                if (Array.IndexOf(steps, Level.ToString()) < i)
                {
                    DropDownList drpRecycle = (DropDownList)drp.Parent.FindControl("DrpLvl-" + steps[i].ToString());
                    if (drpRecycle != null)
                        drpRecycle.Visible = false;
                }
            }
            catch { }
        }
        DropDownList drp2 = (DropDownList)drp.Parent.FindControl("DrpLvl-" + Level.ToString());
        if (drp2 != null)
        {
            if (dt.Rows.Count > 0)
            {
                drp2.Visible = true;
                drp2.DataTextField = "Title";
                drp2.DataValueField = "Id";
                drp2.DataSource = dt;
                drp2.DataBind();
                drp2.Items.Insert(0, new ListItem("انتخاب کنید", ""));
                drp2.SelectedIndex = 0;
                drp.Attributes.Remove("ls");
                //if (Array.IndexOf(steps, Level) == steps.Length - 1)
                //{
                //    drp2.Attributes.Add("ls", "1");
                //}
            }
            else
            {//agar meqdar nadasht check mishe 


                if (drp.Attributes["t"] == "1")
                {
                    if (Array.IndexOf(steps, "-1") > -1)
                    {
                       drp2.Attributes.Add("l", "-1");

                        dt = FormBuilderFields.SelectLevelValCategory(-1, ParentId);
                        drp2.Visible = true;
                        drp2.DataTextField = "Title";
                        drp2.DataValueField = "Id";
                        drp2.DataSource = dt;
                        drp2.DataBind();
                        drp2.Items.Insert(0, new ListItem("انتخاب کنید", "")); 
                        drp2.Attributes.Add("ls", "1");

                    }
                    else
                    { 
                        drp2.Visible = false;
                        drp.Attributes.Add("ls", "1");
                    }

                }
                 
                // drp2.Visible = false;
                  if (drp.Attributes["t"] == "2")
                  {
                      drp2.Items.Insert(0, new ListItem("انتخاب کنید", ""));
                      drp2.SelectedIndex = 0;
                      drp2.Visible = true;
                      drp2.Attributes.Add("ls", "1");
                  }
                        
            }
        }
        //if (drp.SelectedValue!="")
        //   CreateDynamicDrp(Convert.ToInt32(drp.Attributes["l"]), Convert.ToInt32(drp.SelectedValue), drp.Attributes["t"]);
    }
    private void CreateDynamicDrp(int Level, string type)
    {
        string[] steps = (string[])ViewState["steps"];
        
        for (int i = 0; i < steps.Length; i++)
        {
            if (steps[i] != "")
            {                 
                Level = Convert.ToInt32(steps[i]);
                DropDownList drp = new DropDownList();

                drp.Visible = false;////////////////////////////0->1
                drp.ID = "DrpLvl-" + Level.ToString();
                
                RequiredFieldValidator rq = new RequiredFieldValidator();
                rq.InitialValue = "";
                rq.ErrorMessage = "*";
                rq.ForeColor = Color.Red;
                rq.ControlToValidate = drp.ID;
                rq.ValidationGroup = "a";
                if (i == 1)
                 {
                    DataTable dt = new DataTable();

                    if (type == "2")
                        dt = FormBuilderFields.SelectLevelValprovinc(Level, 0);
                    else if (type == "1")
                    {
                        dt = FormBuilderFields.SelectLevelValCategory(Level, 0);
                    }
                    drp.DataTextField = "Title";
                    drp.DataValueField = "Id";
                    drp.DataSource = dt;
                    drp.DataBind();
                    drp.Items.Insert(0, new ListItem("انتخاب کنید", ""));
                    drp.SelectedIndex = 0;
                    drp.Visible = true;
                }

                drp.Attributes.Add("t", type);
                if (Array.IndexOf(steps, Level.ToString()) != steps.Length - 1)
                {
                    drp.AutoPostBack = true;
                    drp.SelectedIndexChanged += new EventHandler(drp_SelectedIndexChanged);
                    drp.Attributes.Add("l", steps[Array.IndexOf(steps, Level.ToString()) + 1].ToString());
                    //drp.Attributes.Add("l", Level.ToString());

                   // CreateDynamicDrp(Convert.ToInt32(steps[Array.IndexOf(steps, Level.ToString()) + 1]), null, type);
                }
                else
                { drp.Attributes.Add("ls", "1"); }

                dvLevelFieldsDrp.Controls.Add(rq);
                dvLevelFieldsDrp.Controls.Add(drp);

            }
        }
           
    }
   

    //protected void drp_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //   // string[] steps = (string[])ViewState["steps"];
    //    DropDownList drp = (DropDownList)sender;
    //    string[] steps = (string[])ViewState["steps"];

    //    DataTable dt = new DataTable();

    //    int Level = Convert.ToInt32(drp.Attributes["l"]);
    //    int ParentId = Convert.ToInt32(drp.SelectedValue);

    //    if (drp.Attributes["t"] == "2")
    //        dt = FormBuilderFields.SelectLevelValprovinc(Level, ParentId);
    //    else if (drp.Attributes["t"] == "1")
    //    {
    //        dt = FormBuilderFields.SelectLevelValCategory(Level, ParentId);
    //    }

    //    DropDownList drp2 = new DropDownList();
    //    drp2.DataTextField = "Title";
    //    drp2.DataValueField = "Id";
    //    drp2.DataSource = dt;
    //    drp2.DataBind();
    //    drp2.Items.Insert(0, new ListItem("انتخاب کنید", ""));
    //    drp2.SelectedIndex = 0;
    //    drp2.Attributes.Add("l", steps[Array.IndexOf(steps, Level.ToString()) + 1].ToString());
    //    drp2.Attributes.Add("t", drp.Attributes["t"]);
    //    if (Array.IndexOf(steps, Level) != steps.Length - 1)
    //    {
    //        drp2.AutoPostBack = true;
    //        drp2.SelectedIndexChanged += new EventHandler(drp_SelectedIndexChanged);
    //        // CreateDynamicDrp(Convert.ToInt32(steps[Array.IndexOf(steps, Level.ToString()) + 1]), parentId, type);
    //    }
    //    else
    //    { drp2.Attributes.Add("ls", "1"); }
    //    dvLevelFieldsDrp.Controls.Add(drp2);

    //    //if (drp.SelectedValue!="")
    //    //   CreateDynamicDrp(Convert.ToInt32(drp.Attributes["l"]), Convert.ToInt32(drp.SelectedValue), drp.Attributes["t"]);
    //}
    //private void CreateDynamicDrp(int Level, int parentId,string type)
    //{
    //    string[] steps = (string[])ViewState["steps"];
        
    //    //if (dt.Rows.Count > 0)
    //    //{

    //        if (parentId == 0)
    //        {
    //            DataTable dt = new DataTable();

    //            if (type == "2")
    //                dt = FormBuilderFields.SelectLevelValprovinc(Level, parentId);
    //            else if (type == "1")
    //            {
    //                dt = FormBuilderFields.SelectLevelValCategory(Level, parentId);
    //            }
    //            DropDownList drp = new DropDownList();
    //            drp.DataTextField = "Title";
    //            drp.DataValueField = "Id";
    //            drp.DataSource = dt;
    //            drp.DataBind();
    //            drp.Items.Insert(0, new ListItem("انتخاب کنید", ""));
    //            drp.SelectedIndex = 0;
    //            drp.Attributes.Add("l", steps[Array.IndexOf(steps, Level.ToString()) + 1].ToString());
    //            drp.Attributes.Add("t", type);
    //            if (Array.IndexOf(steps, Level) != steps.Length - 1)
    //            {
    //                drp.AutoPostBack = true;
    //                drp.SelectedIndexChanged += new EventHandler(drp_SelectedIndexChanged);
    //                // CreateDynamicDrp(Convert.ToInt32(steps[Array.IndexOf(steps, Level.ToString()) + 1]), parentId, type);
    //            }
    //            else
    //            { drp.Attributes.Add("ls", "1"); }

    //            dvLevelFieldsDrp.Controls.Add(drp);
    //        }
            
    //    //}
    //    //else
    //    //    CreateDynamicDrp(Convert.ToInt32(steps[Array.IndexOf(steps, Level.ToString()) + 1]), parentId, type);

    //}
   

}