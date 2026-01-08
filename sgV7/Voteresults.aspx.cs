using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;

public partial class Voteresults : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp222Master")
            //{
            //    this.Master.FindControl("PanelChild").Visible = true;
            //    this.Master.FindControl("PanelMain").Visible = false;
            //    this.Master.FindControl("PanelFooter").Visible = false;
            //    DataTable dt = PollDetail.SelectAll(Convert.ToInt32(Request.QueryString["Id"]), null, null, new object[] { });
            //    Chart1Holder3.DataSource = dt;
            //    Chart1Holder3.DataBind();
            //    // Set series chart type
            //    Chart1Holder3.Series["Series1"].LegendText = Resources.Resource.Results;
            //    //Chart1.Series["Series1"].ChartType = SeriesChartType.Bar;
            //    Chart1Holder3.Series["Series1"].BorderColor = System.Drawing.Color.DarkBlue;
            //    Chart1Holder3.Series["Series1"].BorderWidth = 8;

            //    Chart1Holder3.Series["Series1"].Color = System.Drawing.Color.DarkBlue;
            //    Chart1Holder3.Series["Series1"].Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
            //    Chart1Holder3.Series["Series1"].Points[0].Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
            //    Chart1Holder3.Series["Series1"].LabelBackColor = System.Drawing.Color.LightBlue;
            //    Chart1Holder3.Series["Series1"].LabelBorderColor = System.Drawing.Color.Black;
            //    Chart1Holder3.Series["Series1"].LabelBorderWidth = 2;
            //    Chart1Holder3.Series["Series1"].ShadowColor = System.Drawing.Color.Black;

            //    Chart1Holder3.Series["Series1"].IsValueShownAsLabel = true;
            //    Chart1Holder3.ChartAreas["ChartArea1"].AxisX.IsMarginVisible = true;
            //    Chart1Holder3.ChartAreas["ChartArea1"].AxisX.TitleFont = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
            //    Chart1Holder3.ChartAreas["ChartArea1"].AxisY.TitleFont = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
            //    Chart1Holder3.ChartAreas["ChartArea1"].AxisX.Interval = 1;
            //    Chart1Holder3.ChartAreas["ChartArea1"].AxisX.LabelStyle.Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
            //    Chart1Holder3.ChartAreas["ChartArea1"].AxisY.LabelStyle.Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
            //    // Enable 3D, and show data point marker lines
            //    Chart1Holder3.ChartAreas["ChartArea1"].Area3DStyle.Enable3D = false;
            //    Chart1Holder3.ChartAreas["ChartArea1"].BackColor = System.Drawing.Color.Khaki;
            //    Chart1Holder3.ChartAreas["ChartArea1"].BackGradientStyle = GradientStyle.LeftRight;
            //    Chart1Holder3.ChartAreas["ChartArea1"].BorderDashStyle = ChartDashStyle.Solid;
            //    Chart1Holder3.ChartAreas["ChartArea1"].BorderWidth = 1;
            //    Chart1Holder3.ChartAreas["ChartArea1"].ShadowColor = System.Drawing.Color.Black;
            //    Chart1Holder3.ChartAreas["ChartArea1"].ShadowOffset = 10;
            //    //Chart1.Legends[0].Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
            //    //Chart1.Legends[0].TitleFont = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);

            //    Chart1Holder3.Series[0].LabelForeColor = System.Drawing.Color.Navy;
            //    Chart1Holder3.Series["Series1"]["ShowMarkerLines"] = "True";
            //}
            //else
            //{
            //    this.Master.FindControl("ContentPlaceHolder3").Visible = false;
                DataTable dt = PollDetail.SelectAll(Convert.ToInt32(Request.QueryString["Id"]), null, null, new object[] { });
                Chart1.DataSource = dt;
                Chart1.DataBind();
                // Set series chart type
                Chart1.Series["Series1"].LegendText = Resources.Resource.Results;
                //Chart1.Series["Series1"].ChartType = SeriesChartType.Bar;
                Chart1.Series["Series1"].BorderColor = System.Drawing.Color.DarkBlue;
                Chart1.Series["Series1"].BorderWidth = 8;

                Chart1.Series["Series1"].Color = System.Drawing.Color.DarkBlue;
                Chart1.Series["Series1"].Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
                Chart1.Series["Series1"].Points[0].Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
                Chart1.Series["Series1"].LabelBackColor = System.Drawing.Color.LightBlue;
                Chart1.Series["Series1"].LabelBorderColor = System.Drawing.Color.Black;
                Chart1.Series["Series1"].LabelBorderWidth = 2;
                Chart1.Series["Series1"].ShadowColor = System.Drawing.Color.Black;

                Chart1.Series["Series1"].IsValueShownAsLabel = true;
                Chart1.ChartAreas["ChartArea1"].AxisX.IsMarginVisible = true;
                Chart1.ChartAreas["ChartArea1"].AxisX.TitleFont = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
                Chart1.ChartAreas["ChartArea1"].AxisY.TitleFont = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
                Chart1.ChartAreas["ChartArea1"].AxisX.Interval = 1;
                Chart1.ChartAreas["ChartArea1"].AxisX.LabelStyle.Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
                Chart1.ChartAreas["ChartArea1"].AxisY.LabelStyle.Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
                // Enable 3D, and show data point marker lines
                Chart1.ChartAreas["ChartArea1"].Area3DStyle.Enable3D = false;
                Chart1.ChartAreas["ChartArea1"].BackColor = System.Drawing.Color.Khaki;
                Chart1.ChartAreas["ChartArea1"].BackGradientStyle = GradientStyle.LeftRight;
                Chart1.ChartAreas["ChartArea1"].BorderDashStyle = ChartDashStyle.Solid;
                Chart1.ChartAreas["ChartArea1"].BorderWidth = 1;
                Chart1.ChartAreas["ChartArea1"].ShadowColor = System.Drawing.Color.Black;
                Chart1.ChartAreas["ChartArea1"].ShadowOffset = 10;
                //Chart1.Legends[0].Font = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);
                //Chart1.Legends[0].TitleFont = new System.Drawing.Font("Tahoma", 9, System.Drawing.FontStyle.Regular);

                Chart1.Series[0].LabelForeColor = System.Drawing.Color.Navy;
                Chart1.Series["Series1"]["ShowMarkerLines"] = "True";
           // }
            
        }
    }
}