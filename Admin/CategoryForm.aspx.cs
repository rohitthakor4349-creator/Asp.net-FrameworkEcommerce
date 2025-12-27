using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Admin_CategoryForm : System.Web.UI.Page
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

    void Edit()
    {
        mycon();
        if (Request.QueryString["Edit"] != null)
        {
            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

            cmd = new SqlCommand("Select * from CategoryTbl where CategoryId = @CategoryId", con);
            cmd.Parameters.AddWithValue("@CategoryId", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {

                TxtCategory.Text = ds.Tables[0].Rows[0]["Category"].ToString();

                DropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
            }
        }

        con.Close();

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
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

        cmd = new SqlCommand("select * from CategoryTbl where  Category = @Category", con);
        cmd.Parameters.AddWithValue("@Category", TxtCategory.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('SubCategory Alredy Exist.')</script>");

        }
        else
        {

            if (Request.QueryString["Edit"] != null)
            {

                mycon();

                cmd = new SqlCommand("update CategoryTbl set Category = @Category, Status = @Status where CategoryId = @CategoryId", con);
                cmd.Parameters.AddWithValue("@Category", TxtCategory.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@CategoryId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update Category!')</script>");

                TxtCategory.Text = "";
                DropStatus.SelectedIndex = 0;

                con.Close();

            }
            else
            {
                mycon();

                cmd = new SqlCommand("Insert into CategoryTbl values(@ct,@status,@ed)", con);

                cmd.Parameters.AddWithValue("@ct", TxtCategory.Text);
                cmd.Parameters.AddWithValue("@status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@ed", System.DateTime.Now);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Category insert With us!')</script>");

                TxtCategory.Text = "";
                DropStatus.SelectedIndex = 0;


                con.Close();
            }
        }

    }


}