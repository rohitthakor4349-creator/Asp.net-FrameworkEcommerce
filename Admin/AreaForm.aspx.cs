using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AreaForm : System.Web.UI.Page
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

    // Dropdown Country Funtion Find

    void DropDowncountry()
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

        cmd = new SqlCommand("select * From StateTbl", con);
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

    // DropDown City Funtion Find

    void DropDownCity()
    {
        mycon();

        cmd = new SqlCommand("select * From CityTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropCity.DataSource = ds;
        DropCity.DataTextField = "CityName";
        DropCity.DataValueField = "CityId";
        DropCity.DataBind();
        con.Close();

        DropCity.Items.Insert(0, "---Select City---");
        DropCity.Items[0].Value = "";
    }

    // Edit Function Find

    void Edit()
    {
        mycon();
        if (Request.QueryString["Edit"] != null)
        {
            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

            cmd = new SqlCommand("Select * from AreaTbl where AreaId = @AreaId", con);
            cmd.Parameters.AddWithValue("@AreaId", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {

                TxtArea.Text = ds.Tables[0].Rows[0]["Area"].ToString();
                DropCountry.Text = ds.Tables[0].Rows[0]["CountryId"].ToString();
                DropCity.Text = ds.Tables[0].Rows[0]["CityId"].ToString();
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
            DropDowncountry();
            DropDownState();
            DropDownCity();
            Edit();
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

        cmd = new SqlCommand("select * from AreaTbl where  Area = @Area", con);
        cmd.Parameters.AddWithValue("@Area", TxtArea.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('Area Name  Alredy Exist.')</script>");

        }
        else
        {
            if (Request.QueryString["Edit"] != null)
            {

                mycon();

                cmd = new SqlCommand("update AreaTbl set  CountryId = @CountryId, StateId = @StateId, CityId = @CityId, Area = @Area, Status = @Status where AreaId = @AreaId", con);
                cmd.Parameters.AddWithValue("@CountryId", DropCountry.Text);
                cmd.Parameters.AddWithValue("@StateId", DropState.Text);
                cmd.Parameters.AddWithValue("@CityId", DropCity.Text);
                cmd.Parameters.AddWithValue("@Area", TxtArea.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@AreaId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update Area!')</script>");

                TxtArea.Text = "";
                DropState.SelectedValue = "";
                DropCountry.SelectedValue = "";
                DropCity.SelectedValue = "";
                DropStatus.SelectedIndex = 0;

                con.Close();
            }
            else
            {
                mycon();

                cmd = new SqlCommand("Insert into AreaTbl values(@CountryId, @StateId, @CityId, @Area ,@status)", con);

                cmd.Parameters.AddWithValue("@CountryId", DropCountry.Text);
                cmd.Parameters.AddWithValue("@StateId", DropState.Text);
                cmd.Parameters.AddWithValue("@CityId", DropCity.Text);
                cmd.Parameters.AddWithValue("@Area", TxtArea.Text);
                cmd.Parameters.AddWithValue("@status", DropStatus.Text);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Area insert With us!')</script>");

                TxtArea.Text = "";
                DropCountry.SelectedValue = "";
                DropCity.SelectedValue = "";
                DropState.SelectedValue = "";
                DropStatus.SelectedIndex = 0;


                con.Close(); 
            }
        }

       
    }
}