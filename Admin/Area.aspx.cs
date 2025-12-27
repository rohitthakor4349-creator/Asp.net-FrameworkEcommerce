using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Area : System.Web.UI.Page
{

    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

    void mycon()
    {
        con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\AdminDataBase.mdf;Integrated Security=True");
        con.Open();
    }

    // FiilGrid Funtion Find

    void FillGrid()
    {

        mycon();

        cmd = new SqlCommand("select * from AreaTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewArea.DataSource = ds;
        GridViewArea.DataBind();

        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        FillGrid();
        mycon();
    }
    protected void GridViewCity_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteArea")
        {
            string AreId = e.CommandArgument.ToString();

            mycon();

            cmd = new SqlCommand("delete  from AreaTbl where AreaId = @AreaId", con);
            cmd.Parameters.AddWithValue("@AreaId", AreId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);

            con.Close();
            da.Dispose();
            ds.Dispose();
            FillGrid();
        }
    }
}