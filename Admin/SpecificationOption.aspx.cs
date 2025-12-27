using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SpecificationOption : System.Web.UI.Page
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

    //  FillGrid Function Find

    void FillGrid()
    {
        mycon();

        cmd = new SqlCommand("select * From SpecificationsOptionTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewSpecificationOption.DataSource = ds;
        GridViewSpecificationOption.DataBind();

        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        FillGrid();
        mycon();
    }
    protected void GridViewSpecificationOption_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteSpecificationOption")
        {
            string SpeOpId = e.CommandArgument.ToString();

            mycon();

            cmd = new SqlCommand("delete from SpecificationsOptionTbl where SpecificationsOptionId = @SpecificationsOptionId", con);
            cmd.Parameters.AddWithValue("@SpecificationsOptionId", SpeOpId);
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