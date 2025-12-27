using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Adminmaster : System.Web.UI.MasterPage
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

        if (Session["User"] == null)
        {
            Response.Redirect("AdminLogin.aspx");
        }
        if (Session["User"] != null)
        {
            panelUser.Visible = true;
            panelLogOut.Visible = true;

            string UserId = Session["User"].ToString();

            mycon();

            cmd = new SqlCommand("select * from UserTbl where UserId=@userId", con);
            cmd.Parameters.AddWithValue("@userId", UserId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lbladminuser.Text = ds.Tables[0].Rows[0]["Name"].ToString();
            }
            con.Close();

        }
        else
        {
            panellogin.Visible = true;

        }

       
    }
    protected void btnLogOut_Click(object sender, EventArgs e)
    {
        if (Session["User"] != null)
        {
            Session.Clear();
            Response.Redirect("AdminLogin.aspx");
        }
    }
}
