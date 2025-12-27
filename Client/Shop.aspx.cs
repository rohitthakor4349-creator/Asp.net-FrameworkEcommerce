using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_Shop : System.Web.UI.Page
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

    void FillSubCatSbar()
    {

        if (Request.QueryString["CatId"] != null && Request.QueryString["SubCatId"] != null)
        {
            PanelThirdCat.Visible = true;
            PanelSubCat.Visible = false;

            string catId = Request.QueryString["CatId"].ToString();
            string scatId = Request.QueryString["SubCatId"].ToString();

            mycon();
            cmd = new SqlCommand("select * from ThirdCategoryTbl where CategoryId=@SCat And SubCategoryId=@SCatId", con);
            cmd.Parameters.AddWithValue("@SCat", catId);
            cmd.Parameters.AddWithValue("@SCatId", scatId);

            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rtpThidsbar.DataSource = ds;
            rtpThidsbar.DataBind();
            con.Close();
        }
        else if (Request.QueryString["CatId"] != null)
        {
            PanelSubCat.Visible = true;
            PanelThirdCat.Visible = true;

            string catId = Request.QueryString["CatId"].ToString();

            mycon();
            cmd = new SqlCommand("select * from SubCategoryTbl where CategoryId=@SCat", con);
            cmd.Parameters.AddWithValue("@SCat", catId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rptSubCatSbar.DataSource = ds;
            rptSubCatSbar.DataBind();


            mycon();
            cmd = new SqlCommand("select * from ThirdCategoryTbl where CategoryId=@SCat", con);
            cmd.Parameters.AddWithValue("@SCat", catId);

            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rtpThidsbar.DataSource = ds;
            rtpThidsbar.DataBind();

            con.Close();
        }
    }
    void FillAllcate()
    {
        mycon();
        cmd = new SqlCommand("select pn.*,ct.Category, sc.SubCategory, tc.ThirdCategory, bd.Brand from ProductTbl as pn inner join CategoryTbl as ct on pn.CategoryId = ct.CategoryId inner join SubCategoryTbl as sc on pn.SubCategoryId = sc.SubCategoryId inner join ThirdCategoryTbl as tc on pn.ThirdCategoryId = tc.ThirdCategoryId inner join BrandTbl as bd on pn.BrandId = bd.BrandId", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        rptCat.DataSource = ds;
        rptCat.DataBind();
        con.Close();
    }

    void FillCat()
    {
        if (Request.QueryString["CatId"] != null && Request.QueryString["SubCatId"] != null && Request.QueryString["ThiCatId"] != null)
        {
            string Cat = Request.QueryString["CatId"].ToString();
            string SubCat = Request.QueryString["SubCatId"].ToString();
            string ThidCatID = Request.QueryString["ThiCatId"].ToString();


            mycon();

            cmd = new SqlCommand("select * from ProductTbl where CategoryId=@cId And SubCategoryId=@SubId And ThirdCategoryId=@ThidCatiD", con);
            cmd.Parameters.AddWithValue("@cId", Cat);
            cmd.Parameters.AddWithValue("@SubId", SubCat);
            cmd.Parameters.AddWithValue("@ThidCatiD", ThidCatID);


            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rptCat.DataSource = ds;
            rptCat.DataBind();
            con.Close();

        }
       else if (Request.QueryString["CatId"] != null && Request.QueryString["SubCatId"] != null )
        {
            string Cat = Request.QueryString["CatId"].ToString();
            string SubCat = Request.QueryString["SubCatId"].ToString();
          
            mycon();

            cmd = new SqlCommand("select * from ProductTbl where CategoryId=@cId And SubCategoryId=@SubId ", con);
            cmd.Parameters.AddWithValue("@cId", Cat);
            cmd.Parameters.AddWithValue("@SubId", SubCat);
     
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rptCat.DataSource = ds;
            rptCat.DataBind();
            con.Close();

        }
        else if (Request.QueryString["CatId"] != null)
        {
            string Cat = Request.QueryString["CatId"].ToString();

            mycon();

            cmd = new SqlCommand("select * from ProductTbl where CategoryId=@cId ", con);
            cmd.Parameters.AddWithValue("@cId", Cat);

            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rptCat.DataSource = ds;
            rptCat.DataBind();
            con.Close();

        }
        else
        {
            mycon();
            cmd = new SqlCommand("Select * from ProductTbl", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rptCat.DataSource = ds;
            rptCat.DataBind();
            con.Close();
        }

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillAllcate();
            FillCat();
            FillSubCatSbar();

        }
    }

}