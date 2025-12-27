using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_State : System.Web.UI.Page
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

    void FillGrid()
    {
        mycon();

        cmd = new SqlCommand("select * from StateTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewState.DataSource = ds;
        GridViewState.DataBind();

        con.Close();
        
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        FillGrid();
        mycon();
    }
    protected void GridViewState_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteState")
        {
            string StaId = e.CommandArgument.ToString();

            mycon();

            cmd = new SqlCommand("delete from  StateTbl where StateId = @StateId", con);
            cmd.Parameters.AddWithValue("@StateId", StaId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);

            con.Close();
            da.Dispose();
            ds.Dispose();
            FillGrid();
        }
    }

    protected void GridViewState_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");

            if (btnDelete != null && Session["UserType"] != null)
            {
                if (Session["UserType"].ToString() == "SubAdmin")
                {
                    btnDelete.Visible = false;
                }
                else
                {
                    btnDelete.Visible = true;
                }
            }
        }
    }
}