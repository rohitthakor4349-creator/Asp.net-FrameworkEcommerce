using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Admin_Country_Form : System.Web.UI.Page
{

    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet ds;

   void mycon()
    {
        con = new SqlConnection (@"Data Source=(LocalDB)\v11.0;AttachDbFilename=|DataDirectory|\AdminDataBase.mdf;Integrated Security=True");
        con.Open();
    }

    void Edit()
   {
       mycon();
       if (Request.QueryString["Edit"] != null)
       {
           int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

           cmd = new SqlCommand("Select * from CountryTbl where CountryId = @CountryId", con);
           cmd.Parameters.AddWithValue("@CountryId", id);
           da = new SqlDataAdapter(cmd);
           ds = new DataSet();
           da.Fill(ds);
           if (ds.Tables[0].Rows.Count > 0)
           {

               TxtCountry.Text = ds.Tables[0].Rows[0]["CountryName"].ToString();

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

        cmd = new SqlCommand("select * from CountryTbl where  CountryName = @CountryName", con);
        cmd.Parameters.AddWithValue("@CountryName", TxtCountry.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('Country Alredy Exist.')</script>");

        }
        else
        {
            if (Request.QueryString["Edit"] != null)
            {

                mycon();

                cmd = new SqlCommand("update CountryTbl set CountryName = @CountryName, Status = @Status where CountryId = @CountryId", con);
                cmd.Parameters.AddWithValue("@CountryName", TxtCountry.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@CountryId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update Country!')</script>");

                TxtCountry.Text = "";
                DropStatus.SelectedIndex = 0;

                con.Close();
            }
            else
            {
                mycon();

                cmd = new SqlCommand("Insert into CountryTbl values(@CM,@status)", con);

                cmd.Parameters.AddWithValue("@CM", TxtCountry.Text);
                cmd.Parameters.AddWithValue("@status", DropStatus.Text);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Country insert With us!')</script>");

                TxtCountry.Text = "";
                DropStatus.SelectedIndex = 0;


                con.Close();
            }
        }
       
        
      


    }
}