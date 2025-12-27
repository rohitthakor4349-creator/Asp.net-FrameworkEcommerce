using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;


public partial class Admin_Third_CategoryForm : System.Web.UI.Page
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

    //Category DropDown Function Define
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

    //SubCategory DropDown Function Define
    void DropDownSubCategory()
    {
        mycon();

        cmd = new SqlCommand("select * from SubCategoryTbl where CategoryId=@cid", con);
        cmd.Parameters.AddWithValue("@cid", DropCategory.Text);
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

    // Edit Funtion Define

    void Edit()
    {
        mycon();

        if (Request.QueryString["Edit"] != null)
        {
            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

            cmd = new SqlCommand("select * from ThirdCategoryTbl where ThirdCategoryId = @ThirdCategoryId", con);
            cmd.Parameters.AddWithValue("@ThirdCategoryId", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropCategory.Text = ds.Tables[0].Rows[0]["CategoryId"].ToString();
                DropSubCategory.Text = ds.Tables[0].Rows[0]["SubCategoryId"].ToString();
                TxtThirdCategory.Text = ds.Tables[0].Rows[0]["ThirdCategory"].ToString();
                DropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();

            }


        }
        con.Close();

    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DropDownCategory();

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

        cmd = new SqlCommand("select * from ThirdCategoryTbl where ThirdCategory = @ThirdCategory", con);
        cmd.Parameters.AddWithValue("@ThirdCategory", TxtThirdCategory.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('ThirdCategory Alredy Entered.')</script>");

        }
        else
        {
            if (Request.QueryString["Edit"] != null)
            {
                mycon();


                cmd = new SqlCommand("update ThirdCategoryTbl set CategoryId = @CategoryId, SubCategoryId = @SubCategoryId,ThirdCategory = @ThirdCategory,  Status = @Status where ThirdCategoryId = @ThirdCategoryId", con);
                cmd.Parameters.AddWithValue("@CategoryId", DropCategory.Text);
                cmd.Parameters.AddWithValue("@SubCategoryId",DropSubCategory.Text);
                cmd.Parameters.AddWithValue("@ThirdCategory", TxtThirdCategory.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@ThirdCategoryId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update ThirdCategory Data!')</script>");

                DropCategory.SelectedValue = "";
                DropSubCategory.SelectedValue = "";
                TxtThirdCategory.Text = "";
                DropStatus.SelectedIndex = 0;

                con.Close();


            }
            else
            {
                mycon();

                cmd = new SqlCommand("Insert into ThirdCategoryTbl values(@SubCatId, @CatId, @TCatId, @St, @ed)", con);
                cmd.Parameters.AddWithValue("@SubCatId", DropSubCategory.Text);
                cmd.Parameters.AddWithValue("@CatId", DropCategory.Text);
                cmd.Parameters.AddWithValue("@TCatId", TxtThirdCategory.Text);
                cmd.Parameters.AddWithValue("@St", DropStatus.Text);
                cmd.Parameters.AddWithValue("@ed", System.DateTime.Now);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully SubCategory Data insert With us!')</script>");


                TxtThirdCategory.Text = "";
                DropStatus.SelectedIndex = 0;
                DropCategory.SelectedValue = "";
                DropSubCategory.SelectedValue = ""; 

                con.Close();
            }
        }


    }
    protected void DropCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownSubCategory();
    }
}