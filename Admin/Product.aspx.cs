using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Product : System.Web.UI.Page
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

        cmd = new SqlCommand("select pi.*,ct.Category, sc.SubCategory, Tc.ThirdCategory, bd.Brand from ProductTbl as pi inner join CategoryTbl as ct on pi.CategoryId = ct.CategoryId inner join SubCategoryTbl as sc on pi.SubCategoryId = sc.SubCategoryId inner join ThirdCategoryTbl as Tc on pi.ThirdCategoryId = Tc.ThirdCategoryId inner join BrandTbl as bd on pi.BrandId = bd.BrandId", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewProduct.DataSource = ds;
        GridViewProduct.DataBind();
        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        FillGrid();
        mycon();
    }
    protected void GridViewProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteProduct")
        {
            string ProId = e.CommandArgument.ToString();

            mycon();

            cmd = new SqlCommand("delete from ProductTbl where ProductId = @ProductId", con);
            cmd.Parameters.AddWithValue("@ProductId", ProId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);

            con.Close();
            da.Dispose();
            ds.Dispose();
            FillGrid();
        }
    }
    protected void GridViewProduct_RowDataBound(object sender, GridViewRowEventArgs e)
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