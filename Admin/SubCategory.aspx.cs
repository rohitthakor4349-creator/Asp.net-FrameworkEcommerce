using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Admin_Sub_Category : System.Web.UI.Page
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

        cmd = new SqlCommand("select st.*,ct.Category from SubCategoryTbl as st inner join CategoryTbl as ct on st.CategoryId=ct.CategoryId", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewSubCategory.DataSource = ds;
        GridViewSubCategory.DataBind();

        con.Close();

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        FillGrid();
        mycon();
    }
    protected void GridViewSubCategory_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "SubCategoryDelete")
        {
            string SubCateId = e.CommandArgument.ToString();
            //Response.Write(SubCateId);
            mycon();

            cmd = new SqlCommand("delete from SubCategoryTbl where SubCategoryId = @SubCategoryId", con);
            cmd.Parameters.AddWithValue("@SubCategoryId", SubCateId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            
            con.Close();
            da.Dispose();
            ds.Dispose();
            FillGrid();

        }
    }
    protected void GridViewSubCategory_RowDataBound(object sender, GridViewRowEventArgs e)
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