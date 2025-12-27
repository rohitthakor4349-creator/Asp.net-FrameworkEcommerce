using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Third_Category : System.Web.UI.Page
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

        cmd = new SqlCommand("select tc.*,ct.Category, sc.SubCategory from ThirdCategoryTbl as tc inner join CategoryTbl as ct on tc.CategoryId = ct.CategoryId inner join SubCategoryTbl as sc on tc.SubCategoryId = sc.SubCategoryId", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewThirCategory.DataSource = ds;
        GridViewThirCategory.DataBind();
        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        FillGrid();
        mycon();


    }
    protected void GridViewThirCategory_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "ThirdCategoryDelete")
        {
            string ThirdCatId = e.CommandArgument.ToString();

            mycon();

            cmd = new SqlCommand("delete from ThirdCategoryTbl where ThirdCategoryId = @ThirdCategoryId", con);
            cmd.Parameters.AddWithValue("@ThirdCategoryId", ThirdCatId);
            da = new SqlDataAdapter (cmd);
            ds = new DataSet ();
            da.Fill(ds);

            con.Close();
            da.Dispose();
            ds.Dispose();
            FillGrid();
        }
    }
    protected void GridViewThirCategory_RowDataBound(object sender, GridViewRowEventArgs e)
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