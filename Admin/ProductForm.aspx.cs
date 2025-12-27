using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Admin_Product_Form : System.Web.UI.Page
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
    //DropDownCategory Function Find
    void DropDownCategory()
    {
        mycon();

        cmd = new SqlCommand("select * from CategoryTbl", con);
        
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropCategory.DataSource = ds;
        DropCategory.DataTextField = "Category";
        DropCategory.DataValueField = "CategoryId";
        DropCategory.DataBind();

        con.Close();
        DropCategory.Items.Insert(0, "----Select Value---");
        DropCategory.Items[0].Value = "";
    }
    //DropDownSubCategory Function Find
    void DropDownSubCategory()
    {
        mycon();

        cmd = new SqlCommand("select * from SubCategoryTbl where CategoryId = @Cid", con);
        cmd.Parameters.AddWithValue("@Cid",DropCategory.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropSubCategory.DataSource = ds;
        DropSubCategory.DataTextField = "SubCategory";
        DropSubCategory.DataValueField = "SubCategoryId";
        DropSubCategory.DataBind();

        con.Close();

        DropSubCategory.Items.Insert(0, "---Select Value---");
        DropSubCategory.Items[0].Value = "";
    }

    //DropDown ThirdCategory Funtion Find
    void DropDownThirdCategory()
    {
        mycon();

        cmd = new SqlCommand("select * from ThirdCategoryTbl where SubCategoryId = @SubCId", con);
        cmd.Parameters.AddWithValue("@SubCId", DropSubCategory.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropThirdCategory.DataSource = ds;
        DropThirdCategory.DataTextField = "ThirdCategory";
        DropThirdCategory.DataValueField = "ThirdCategoryId";
        DropThirdCategory.DataBind();

        con.Close();

        DropThirdCategory.Items.Insert(0, "---Select Value---");
        DropThirdCategory.Items[0].Value = "";
    }

    //DropDownBrand Function Find 

    void DropDownBrand()
    {
        mycon();

        cmd = new SqlCommand("select * from BrandTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropBrand.DataSource = ds;
        DropBrand.DataTextField = "Brand";
        DropBrand.DataValueField = "BrandId";
        DropBrand.DataBind();

        con.Close();

        DropBrand.Items.Insert(0, "---Select Value---");
        DropBrand.Items[0].Value = "";
    }

    //Edit Function find

    void Edit()
    {
        mycon();
        

        if (Request.QueryString["Edit"] != null)
        {
            Panel2.Visible = true;
            Panel1.Visible = true;
            Panel3.Visible = true;
            Panel4.Visible = true;

            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

            cmd = new SqlCommand("select * from ProductTbl where ProductId = @ProductId", con);
            cmd.Parameters.AddWithValue("@ProductId", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropCategory.Text = ds.Tables[0].Rows[0]["CategoryId"].ToString();
                DropSubCategory.Text = ds.Tables[0].Rows[0]["SubCategoryId"].ToString();
                DropThirdCategory.Text = ds.Tables[0].Rows[0]["ThirdCategoryId"].ToString();
                DropBrand.Text = ds.Tables[0].Rows[0]["BrandId"].ToString();
                TxtProduct.Text = ds.Tables[0].Rows[0]["ProductName"].ToString();
                TxtPrice.Text = ds.Tables[0].Rows[0]["ProductPrice"].ToString();
                Image1.ImageUrl = ds.Tables[0].Rows[0]["Photo"].ToString();
                TxtDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                DropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString(); 

            }


        }
        con.Close();

    }

    // Add Specification FillGrid Function Find

    void AddSpeFillGrid()
    {
        mycon();

        cmd = new SqlCommand("select * from SpecificationAddTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewSpecificationAdd.DataSource = ds;
        GridViewSpecificationAdd.DataBind();
        con.Close();
    }

    // AddImage FillGrid Function Find

    void FillGridAdImg()
    {
        mycon();

        cmd = new SqlCommand("select * from AddImageTbl",con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        GridViewAddImage.DataSource = ds;
        GridViewAddImage.DataBind(); 
        con.Close();

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        AddSpeFillGrid();
        FillGridAdImg();
        mycon();
        if (!IsPostBack)
        {
            Panel2.Visible = false;
            Panel1.Visible = false;
            Panel3.Visible = false;     
            Panel4.Visible = false;
            DropDownCategory();
            
            DropDownBrand();
            Edit();

            if (Session["UserType"] != null)
            {
                if (Session["UserType"].ToString() == "SubAdmin")
                {
                    btnSave.Visible = false;
                }
                else
                {
                    btnSave.Visible = true;
                }
            }

        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string Id = "0";

        if (Request.QueryString["Edit"] != null)
        {
            Id = Request.QueryString["Edit"].ToString();
        }

        mycon();

        cmd = new SqlCommand("select * from ProductTbl where ProductName = @ProductName", con);
        cmd.Parameters.AddWithValue("@ProductName", TxtProduct.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('Product Name  Alredy Exist.')</script>");

        }
        else
        {
            string path = "";
            if (Request.QueryString["Edit"] != null)
            {
                mycon();


                cmd = new SqlCommand("update ProductTbl set CategoryId = @CategoryId, SubCategoryId = @SubCategoryId, ThirdCategoryId = @ThirdCategoryId, BrandId = @BrandId, ProductName = @ProductName, ProductPrice = @ProductPrice, Photo = @Photo, Description = @Description, Status = @Status where ProductId = @ProductId", con);
                cmd.Parameters.AddWithValue("@CategoryId", DropCategory.Text);
                cmd.Parameters.AddWithValue("@SubCategoryId", DropSubCategory.Text);
                cmd.Parameters.AddWithValue("@ThirdCategoryId", DropThirdCategory.Text);
                cmd.Parameters.AddWithValue("@BrandId", DropBrand.Text);
                cmd.Parameters.AddWithValue("@ProductName", TxtProduct.Text);
                cmd.Parameters.AddWithValue("@ProductPrice", TxtPrice.Text);
                if (FileUpload1.HasFile)
                {

                    FileUpload1.SaveAs(Server.MapPath("~/Img/" + FileUpload1.FileName));
                    path = "~/Img/" + FileUpload1.FileName;
                }
                cmd.Parameters.AddWithValue("@Photo", path);
                cmd.Parameters.AddWithValue("@Description", TxtDescription.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@ProductId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update Product Data!')</script>");

                DropCategory.SelectedValue = "";
                DropSubCategory.SelectedValue = "";
                DropThirdCategory.SelectedValue = "";
                DropBrand.SelectedValue = "";
                TxtProduct.Text = "";
                TxtPrice.Text = "";
                Image1.ImageUrl = "";
                TxtDescription.Text = "";
                DropStatus.SelectedIndex = 0;

                con.Close();


            }
            else
            {

                mycon();

                cmd = new SqlCommand("Insert into ProductTbl values(@ProductName, @pp, @CatId, @SubCatId, @ThirdCatId, @BrandId,  @img, @dst, @st, @ed)", con);
                cmd.Parameters.AddWithValue("@ProductName", TxtProduct.Text);
                cmd.Parameters.AddWithValue("@pp", TxtPrice.Text);
                cmd.Parameters.AddWithValue("@CatId", DropCategory.Text);
                cmd.Parameters.AddWithValue("@SubCatId", DropSubCategory.Text);
                cmd.Parameters.AddWithValue("@ThirdCatId", DropThirdCategory.Text);
                cmd.Parameters.AddWithValue("@BrandId", DropBrand.Text);
                if (FileUpload1.HasFile)
                {

                    FileUpload1.SaveAs(Server.MapPath("~/Img/" + FileUpload1.FileName));
                    path = "~/Img/" + FileUpload1.FileName;
                }

                cmd.Parameters.AddWithValue("@img", path);
                cmd.Parameters.AddWithValue("@dst", TxtDescription.Text);
                cmd.Parameters.AddWithValue("@st", DropStatus.Text);
                cmd.Parameters.AddWithValue("@ed", System.DateTime.Now);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Product Data insert With us!')</script>");


                TxtPrice.Text = "";
                TxtProduct.Text = "";
                TxtDescription.Text = "";
                DropBrand.SelectedValue = "";
                DropStatus.SelectedIndex = 0;
                DropCategory.SelectedValue = "";
                DropSubCategory.SelectedValue = "";
                DropThirdCategory.SelectedValue = "";

                con.Close();
            }
        }





    }
    protected void GridViewSpecificationAdd_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAddSpeCification")
        {
            string AddSpeId = e.CommandArgument.ToString();

            mycon();

            cmd = new SqlCommand("delete from SpecificationAddTbl where  SpecificationId = @SpecificationId", con);
            cmd.Parameters.AddWithValue("@SpecificationId", AddSpeId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);

            con.Close();
            da.Dispose();
            ds.Dispose();
            AddSpeFillGrid();
        }
    }
    protected void GridViewAddImage_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAddImage")
        {
            string AddImId = e.CommandArgument.ToString();

            mycon();

            cmd = new SqlCommand("delete From AddImageTbl where AddimageId = @AddimageId", con);
            cmd.Parameters.AddWithValue("@AddimageId", AddImId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);

            con.Close();
            da.Dispose();
            ds.Dispose();
            FillGridAdImg();
            
        }
    }


    protected void DropCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownSubCategory();
    }
    protected void DropSubCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownThirdCategory();
    }
}