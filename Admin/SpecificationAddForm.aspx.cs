using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SpecificationAddForm : System.Web.UI.Page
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

    // Specification Type DropDown Function Find

    void DropDownSpeType()
    {
        mycon();

        cmd = new SqlCommand("select * from SpecificationsTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropSpecification.DataSource = ds;
        DropSpecification.DataTextField = "SpecificationName";
        DropSpecification.DataValueField = "SpecificationsId";
        DropSpecification.DataBind();
        con.Close();
        DropSpecification.Items.Insert(0, "---Select value---");
        DropSpecification.Items[0].Value = "";
    }

    // Specification Option DropDown Function Find

    void DropDownSpeOption()
    {
        mycon();

        cmd = new SqlCommand("select * from SpecificationsOptionTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropSpecificationOption.DataSource = ds;
        DropSpecificationOption.DataTextField = "SpecificationOptionName";
        DropSpecificationOption.DataValueField = "SpecificationsOptionId";
        DropSpecificationOption.DataBind();
        con.Close();
        DropSpecificationOption.Items.Insert(0, "---Select Value---");
        DropSpecificationOption.Items[0].Value = "";
    }

    //Edit Function Find

    void Edit()
    {
        mycon();

        if (Request.QueryString["Edit"] != null)
        {
            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

             cmd=  new SqlCommand ("select * from SpecificationAddTbl where SpecificationId = @SpecificationId",con);
             cmd.Parameters.AddWithValue("SpecificationId", id);
             da = new SqlDataAdapter(cmd);
             ds = new DataSet();
             da.Fill(ds);
             if (ds.Tables[0].Rows.Count > 0)
             {
                 DropSpecification.Text = ds.Tables[0].Rows[0]["SpecificationTypeId"].ToString();
                 DropSpecificationOption.Text = ds.Tables[0].Rows[0]["SpecificationValue"].ToString();
                 DropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();

             }
             con.Close();
        }
       
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DropDownSpeType();
            DropDownSpeOption();
            Edit();
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        String Id = "0";
        if (Request.QueryString["Edit"] != null)
        {
            Id = Request.QueryString["Edit"].ToString();

            if (Request.QueryString["Edit"] != null)
            {
                mycon();
                cmd = new SqlCommand("update SpecificationAddTbl set SpecificationTypeId = @SpecificationTypeId, SpecificationValue = @SpecificationValue, Status = @Status where SpecificationId = @SpecificationId", con);
                cmd.Parameters.AddWithValue("@SpecificationTypeId", DropSpecification.Text);
                cmd.Parameters.AddWithValue("@SpecificationValue", DropSpecificationOption.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@SpecificationId", Id);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update Add Specification Data!')</script>");
                DropSpecification.SelectedValue = "";
                DropSpecificationOption.SelectedValue = "";
                DropStatus.SelectedIndex = 0;


                con.Close();
            }
            else
            {
                mycon();

                cmd = new SqlCommand("Insert into SpecificationAddTbl values(@SpeTyId, @SpevalpId, @status)", con);

                cmd.Parameters.AddWithValue("@SpeTyId", DropSpecification.Text);
                cmd.Parameters.AddWithValue("@SpevalpId", DropSpecificationOption.Text);
                cmd.Parameters.AddWithValue("@status", DropStatus.Text);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Add Specification  insert With us!')</script>");

                DropSpecification.SelectedValue = "";
                DropSpecificationOption.SelectedValue = "";
                DropStatus.SelectedIndex = 0;


                con.Close();
            }

        }
       
           
       

    }
}