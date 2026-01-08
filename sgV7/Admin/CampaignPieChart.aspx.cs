using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;

public partial class Admin_CampaignPieChart : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            MembersChart.DataSource = Campaign.MembersPercentage(Request["Id"].ToString());
            MembersChart.Series["Default"].XValueMember = "PrDesc";
            MembersChart.Series["Default"].YValueMembers = "Percentage";
            MembersChart.DataBind();

            Color[] arrColor = new Color[] { Color.LightBlue,  Color.Green};
            for (int pointIndex = 0; pointIndex < MembersChart.Series["Default"].Points.Count; pointIndex++)
                MembersChart.Series["Default"].Points[pointIndex].Color = arrColor[pointIndex];
            MembersChart.Series["Default"].ChartType = SeriesChartType.Pie;
            //MembersChart.Series["Default"]["PieLabelStyle"] = "Disabled";

            MembersChart.Series[0].IsValueShownAsLabel = true;
            MembersChart.Series[0].Label = "#PERCENT";
            MembersChart.Series[0].LegendText = "#AXISLABEL";
            MembersChart.Series[0]["PieDrawingStyle"] = "Concave";

            MembersChart.ChartAreas["ChartArea1"].Area3DStyle.Enable3D = true;
            MembersChart.Legends[0].Enabled = true;
        }
    }
}