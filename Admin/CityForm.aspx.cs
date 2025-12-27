using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_CityForm : System.Web.UI.Page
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

    //DropDown Country Function Find

    void DropDownCountry()
    {
        mycon();

        cmd = new SqlCommand("select * From CountryTbl", con);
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
    // DropDown State Function Find

    void DropDownState()
    {
        mycon();

        cmd = new SqlCommand("select * From StateTbl where CountryId=@CouId", con);
        cmd.Parameters.AddWithValue("@CouId", DropCountry.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropState.DataSource = ds;
        DropState.DataTextField = "StateName";
        DropState.DataValueField = "StateId";
        DropState.DataBind();
        con.Close();

        DropState.Items.Insert(0, "---Select State---");
        DropState.Items[0].Value = "";

    }

    // Edit Function Find

    void Edit()
    {
        mycon();
        if (Request.QueryString["Edit"] != null)
        {
            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

            cmd = new SqlCommand("Select * from CityTbl where CityId = @CityId", con);
            cmd.Parameters.AddWithValue("@CityId", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {

                TxtCity.Text = ds.Tables[0].Rows[0]["CityName"].ToString();
                DropState.Text = ds.Tables[0].Rows[0]["StateId"].ToString();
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

        cmd = new SqlCommand("select * from CityTbl where  CityName = @CityName", con);
        cmd.Parameters.AddWithValue("@CityName", TxtCity.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('City Name  Alredy Exist.')</script>");

        }
        else
        {
            if (Request.QueryString["Edit"] != null)
            {

                mycon();

                cmd = new SqlCommand("update CityTbl set CountryId=@Country, StateId = @StateId, CityName = @CityName, Status = @Status where CityId = @CityId", con);
                cmd.Parameters.AddWithValue("@Country", DropCountry.Text);

                cmd.Parameters.AddWithValue("@StateId", DropState.Text);
                cmd.Parameters.AddWithValue("@CityName", TxtCity.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@CityId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update City!')</script>");

                TxtCity.Text = "";
                DropCountry.SelectedValue = "";
                DropState.SelectedValue = "";
                DropStatus.SelectedIndex = 0;

                con.Close();
            }
            else
            {
                mycon();

                cmd = new SqlCommand("Insert into CityTbl values(@Country, @StateId, @Cn ,@status)", con);

                cmd.Parameters.AddWithValue("@Country", DropCountry.Text);

                cmd.Parameters.AddWithValue("@StateId", DropState.Text);
                cmd.Parameters.AddWithValue("@Cn", TxtCity.Text);
                cmd.Parameters.AddWithValue("@status", DropStatus.Text);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully City insert With us!')</script>");

                TxtCity.Text = "";
                DropCountry.SelectedValue = "";
                DropState.SelectedValue = "";
                DropStatus.SelectedIndex = 0;


                con.Close();
            }
        }
       
    }
    protected void DropCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownState();
        
    }
}