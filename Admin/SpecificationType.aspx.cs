using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SpecificationType : System.Web.UI.Page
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

    // FillGrid Function Find

    void FillGrid()
    {
        mycon();

        cmd = new SqlCommand("select * from SpecificationsTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewSpecification.DataSource = ds;
        GridViewSpecification.DataBind();

        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        FillGrid();
        mycon();
    }
    protected void GridViewSpecification_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteSpecificationType")
        {
            string SpeId = e.CommandArgument.ToString();

            mycon();

            cmd = new SqlCommand("delete from SpecificationsTbl where SpecificationsId = @SpecificationsId", con);
            cmd.Parameters.AddWithValue("@SpecificationsId", SpeId);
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