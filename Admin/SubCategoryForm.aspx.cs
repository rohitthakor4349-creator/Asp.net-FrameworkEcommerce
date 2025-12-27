using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Admin_Sub_CategoryForm : System.Web.UI.Page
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
        DropCategory.Items.Insert(0, "---Select Vlaue-----");
        DropCategory.Items[0].Value = "";

    }
    void Edit()
    {

      

            mycon();

            if (Request.QueryString["Edit"] != null)
            {
                int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

                cmd = new SqlCommand("Select * from SubCategoryTbl where SubCategoryId = @SubCategoryId", con);
                cmd.Parameters.AddWithValue("@SubCategoryId", id);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {

                    DropCategory.Text = ds.Tables[0].Rows[0]["CategoryId"].ToString();
                    TxtSubCategory.Text = ds.Tables[0].Rows[0]["SubCategory"].ToString();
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

        cmd = new SqlCommand("select * from SubCategoryTbl where SubCategory = @SubCategory", con);
        cmd.Parameters.AddWithValue("@SubCategory", TxtSubCategory.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('SubCategory Alredy Entered.')</script>");

        }

        else
        {
            if (Request.QueryString["Edit"] != null)
            {
                mycon();


                cmd = new SqlCommand("update SubCategoryTbl set CategoryId = @CategoryId, SubCategory = @SubCategory, Status = @Status where SubCategoryId = @SubCategoryId", con);
                cmd.Parameters.AddWithValue("@CategoryId", DropCategory.Text);
                cmd.Parameters.AddWithValue("@SubCategory", TxtSubCategory.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@SubCategoryId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update SubCategory Data!')</script>");

                DropCategory.SelectedValue = "";
                TxtSubCategory.Text = "";
               
                con.Close();


            }

            else
            {

                mycon();

                cmd = new SqlCommand("Insert into SubCategoryTbl values(@CatId,@SubCat,@St,@ed)", con);
                cmd.Parameters.AddWithValue("@CatId", DropCategory.Text);
                cmd.Parameters.AddWithValue("@SubCat", TxtSubCategory.Text);
                cmd.Parameters.AddWithValue("@St", DropStatus.Text);
                cmd.Parameters.AddWithValue("@ed", System.DateTime.Now);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully SubCategory Data insert With us!')</script>");


                TxtSubCategory.Text = "";
                DropStatus.SelectedIndex = 0;
                DropCategory.SelectedValue = "";

                con.Close();
            }
        }
        con.Close();


    }

}