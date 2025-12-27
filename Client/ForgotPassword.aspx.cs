using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_ForgotPassword : System.Web.UI.Page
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

    }
    protected void btnForgot_Click(object sender, EventArgs e)
    {
        mycon();

        cmd = new SqlCommand("select * from UserTbl where Email=@Email", con);
        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            panelForgot.Visible = false;
            panelNewPassword.Visible = true;
        }
        else
        {
            Response.Write("<script>alert('Data Not Macth')</script>");

        }
        con.Close();
    }
    protected void btnConPassword_Click(object sender, EventArgs e)
    {
        mycon();

        cmd = new SqlCommand("update UserTbl set Password = @ps where Email = @em", con);
        cmd.Parameters.AddWithValue("@ps", txtNewPassword.Text);
        cmd.Parameters.AddWithValue("@em", txtEmail.Text);

        cmd.ExecuteNonQuery();
        Response.Write("<script>alert('SuccessFully Chenge Password')</script>");
        txtNewPassword.Text = "";
        txtConfirmPassword.Text = "";
    }
}