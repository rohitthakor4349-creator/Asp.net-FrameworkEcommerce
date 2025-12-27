using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_Registration : System.Web.UI.Page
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

    // DropDownCity Function Find

    void DropDownCity()
    {
        mycon();

        cmd = new SqlCommand("select * From CityTbl where StateId=@StaId", con);
        cmd.Parameters.AddWithValue("@StaId", DropState.Text);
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

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DropDownCountry();
         
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        mycon();

        cmd = new SqlCommand("INSERT INTO UserTbl values(@UserId, @name, @email, @password, @mobile, @gander, @city, @State, @Country, @Isverified, @otp, @status, @Ed)", con);
        cmd.Parameters.AddWithValue("@UserId", "Client");
        cmd.Parameters.AddWithValue("@name", txtName.Text);
        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
        cmd.Parameters.AddWithValue("@password", txtPassword.Text);
        cmd.Parameters.AddWithValue("@mobile", txtMobile.Text);
        cmd.Parameters.AddWithValue("@gander", RadioButtonList1.Text);
        cmd.Parameters.AddWithValue("@city", DropCity.Text);
        cmd.Parameters.AddWithValue("@State", DropState.Text);
        cmd.Parameters.AddWithValue("@Country", DropCountry.Text);
        cmd.Parameters.AddWithValue("@Isverified","0");
        cmd.Parameters.AddWithValue("@otp","0");                                                                                                                                                           
        cmd.Parameters.AddWithValue("@status", DropStatus.Text);
        cmd.Parameters.AddWithValue("@Ed", System.DateTime.Now);    


        cmd.ExecuteNonQuery();

        Response.Write("<script>alert('Successfully Registration  With us!')</script>");

        txtName.Text = "";
        txtEmail.Text = "";
        txtPassword.Text = "";
        txtMobile.Text = "";
       
        RadioButtonList1.SelectedIndex = -1;
        DropCity.SelectedValue = "";
        DropState.SelectedValue = "";
        DropCountry.SelectedValue = "";

        con.Close();



    }
    protected void DropCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownState();
    }
    protected void DropState_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownCity();
    }
}