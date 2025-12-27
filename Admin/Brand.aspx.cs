using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Brand : System.Web.UI.Page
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

    // Show GridView Data function

    void FillGrid()
    {
        mycon();

        cmd = new SqlCommand("select * from BrandTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        gridViewBrand.DataSource = ds;
        gridViewBrand.DataBind();

        con.Close();
    }
      
    protected void Page_Load(object sender, EventArgs e)
    {
        FillGrid();
        mycon();
    }
  
    protected void gridViewBrand_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "BrandDelete")
        {
            string BraId = e.CommandArgument.ToString();


            mycon();

            cmd = new SqlCommand("delete from BrandTbl where BrandId = @BrandId", con);
            cmd.Parameters.AddWithValue("@BrandId", BraId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Response.Write("<script>alert('Successfully Delete Brand !')</script>");
            }

            con.Close();
            da.Dispose();
            ds.Dispose();
            FillGrid();
        }
    }
    protected void gridViewBrand_RowDataBound(object sender, GridViewRowEventArgs e)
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