using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_MyOrder : System.Web.UI.Page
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

    // MyOrder Function

    void FillMyOrder()
    {
        if (Session["User"] != null)
        {
            string UserId = Session["User"].ToString();

            mycon();

            cmd = new SqlCommand("select * from OrderTbl where UserId=@userid", con);
            cmd.Parameters.AddWithValue("@userid", UserId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rptMyOrder.DataSource = ds;
            rptMyOrder.DataBind();
            con.Close();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillMyOrder();
        }
    }
}