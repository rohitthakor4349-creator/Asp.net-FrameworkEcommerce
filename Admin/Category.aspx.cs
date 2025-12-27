using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Admin_Category : System.Web.UI.Page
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
        cmd = new SqlCommand("select * from CategoryTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewCategory.DataSource = ds;
        GridViewCategory.DataBind();

        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        FillGrid();
        mycon();

        //if (!IsPostBack)
        //{
        //    if (Session["UserType"] != null && Session["UserType"].ToString() == "SubAdmin")
        //    {

        //    }
        //}


    }
    protected void GridViewCategory_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "SubCategoryDelete")
        {
            string CateId = e.CommandArgument.ToString();
            mycon();

            cmd = new SqlCommand("delete from  CategoryTbl where CategoryId = @CategoryId", con);
            cmd.Parameters.AddWithValue("@CategoryId", CateId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);

            con.Close();
            da.Dispose();
            ds.Dispose();
            FillGrid();
        }
    }

    protected void GridViewCategory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");

        //   if (Session["UserType"] != null && Session["UserType"].ToString() == "SubAdmin")
        //    {
        //        btnDelete.Visible = false;
        //    }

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