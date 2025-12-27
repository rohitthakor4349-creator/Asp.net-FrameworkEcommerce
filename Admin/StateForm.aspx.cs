using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_State_From : System.Web.UI.Page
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

    // DropDown Country Function Find
    void DropDownCountry()
    {
        mycon();
        cmd = new SqlCommand("select * from CountryTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropCountry.DataSource = ds;
        DropCountry.DataTextField = "CountryName";
        DropCountry.DataValueField = "CountryId";
        DropCountry.DataBind();

        con.Close();
        DropCountry.Items.Insert(0, "---Select Country---");
        DropCountry.Items[0].Value = "";
    }

    //Edit Functio Find

    void Edit()
    {

        mycon();
        if (Request.QueryString["Edit"] != null)
        {
            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

            cmd = new SqlCommand("Select * from StateTbl where StateId = @StateId", con);
            cmd.Parameters.AddWithValue("@StateId", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {

                TxtState.Text = ds.Tables[0].Rows[0]["StateName"].ToString();
                DropCountry.Text = ds.Tables[0].Rows[0]["CountryId"].ToString();
                DropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
            }
        }

        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DropDownCountry();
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

        cmd = new SqlCommand("select * from StateTbl where  StateName = @StateName", con);
        cmd.Parameters.AddWithValue("@StateName", TxtState.Text);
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

                cmd = new SqlCommand("update StateTbl set StateName = @StateName, CountryId = @CountryId, Status = @Status where StateId = @StateId", con);
                cmd.Parameters.AddWithValue("@StateName", TxtState.Text);
                cmd.Parameters.AddWithValue("@CountryId", DropCountry.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@StateId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update State!')</script>");

                TxtState.Text = "";
                DropCountry.SelectedValue = "";
                DropStatus.SelectedIndex = 0;

                con.Close();
            }
            else
            {
                mycon();

                cmd = new SqlCommand("Insert into StateTbl values(@Sn, @ConId, @status)", con);

                cmd.Parameters.AddWithValue("@Sn", TxtState.Text);
                cmd.Parameters.AddWithValue("@ConId", DropCountry.Text);
                cmd.Parameters.AddWithValue("@status", DropStatus.Text);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Country insert With us!')</script>");

                TxtState.Text = "";
                DropCountry.SelectedValue = "";
                DropStatus.SelectedIndex = 0;


                con.Close();   
            }
        }

       
    }
}