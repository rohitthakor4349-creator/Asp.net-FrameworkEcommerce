using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Client_ClientMaster : System.Web.UI.MasterPage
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
    void Fillcate()
    {
        mycon();
        cmd = new SqlCommand("Select * from  CategoryTbl",con);
        da = new SqlDataAdapter(cmd);   
        ds = new DataSet();
        da.Fill(ds);
        Repeater1.DataSource = ds;
        Repeater1.DataBind();
        con.Close();
    }
 
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["User"] != null)
        {
            panelUserName.Visible = true;
            panelLogOut.Visible = true;
           

            mycon();

            cmd = new SqlCommand("select * from UserTbl", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblUserName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
            }
            con.Close();
        }
        else
        {
            panelLogin.Visible = true;
        }

        if (!IsPostBack)
        {
            Fillcate();
        }
    }

    protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        Repeater rtpSCat = e.Item.FindControl("rtpSubCat") as Repeater;
        HiddenField HCat = e.Item.FindControl("hidCatId") as HiddenField;
        mycon();
        cmd = new SqlCommand("Select * from SubCategoryTbl Where CategoryId=@cid", con);
        cmd.Parameters.AddWithValue("@cid", HCat.Value);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        rtpSCat.DataSource = ds;
        rtpSCat.DataBind();
        con.Close();
    }

    protected void rtpSubCat_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        Repeater rtpTCat = e.Item.FindControl("rtpThiCat") as Repeater;
        HiddenField HtCat = e.Item.FindControl("hidThibId") as HiddenField;
        mycon();
        cmd = new SqlCommand("Select * from ThirdCategoryTbl Where SubCategoryId=@cid", con);
        cmd.Parameters.AddWithValue("@cid", HtCat.Value);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        rtpTCat.DataSource = ds;
        rtpTCat.DataBind();
        con.Close();
    }
    protected void btnLogOut_Click(object sender, EventArgs e)
    {
        if (Session["User"] != null)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}
