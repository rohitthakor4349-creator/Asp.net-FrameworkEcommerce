using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_Login : System.Web.UI.Page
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["User"] != null)
        {
            string UserId = Session["User"].ToString();

            mycon();

            cmd = new SqlCommand("SELECT * FROM UserTbl WHERE UserId=@UId", con);
            cmd.Parameters.AddWithValue("@UId",UserId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                txtPassword.Text = ds.Tables[0].Rows[0]["Password"].ToString();
            }
            con.Close();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
      
        
        mycon();

        cmd = new SqlCommand("SELECT * FROM UserTbl WHERE Email=@em And Password=@ps", con);
        cmd.Parameters.AddWithValue("@em", txtEmail.Text);
        cmd.Parameters.AddWithValue("@ps", txtPassword.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Session["User"] = ds.Tables[0].Rows[0]["UserId"].ToString();
            if (Request.QueryString["ProductId"] != null)
            {
                string productId = Request.QueryString["ProductId"];
                Response.Redirect("ProductDetails.aspx?ProductId=" + productId);
            }
            else
            {
                Response.Redirect("Home.aspx");

            }
        }
        else
        {
            Response.Write("<Script>alert('Email is wWong Please Correct Email Enter And Password')</Script>");
        }

        con.Close();
    }
}   