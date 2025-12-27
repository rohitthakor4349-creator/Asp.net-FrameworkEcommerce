using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SpecificationOptionForm : System.Web.UI.Page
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

    // DropDown Specification Function Find

    void DropDownSpecification()
    {


        mycon();

        cmd = new SqlCommand("select * from SpecificationsTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropSpeCification.DataSource = ds;
        DropSpeCification.DataTextField = "SpecificationName";
        DropSpeCification.DataValueField = "SpecificationsId";
        DropSpeCification.DataBind();
        con.Close();
        DropSpeCification.Items.Insert(0, "---Select value---");
        DropSpeCification.Items[0].Value = "";
    }

    // Edit Function Find

    void Edit()
    {
        mycon();
        if (Request.QueryString["Edit"] != null)
        {
            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());
            cmd = new SqlCommand("select * from SpecificationsOptionTbl where SpecificationsOptionId = @SpecificationsOptionId", con);
            cmd.Parameters.AddWithValue("@SpecificationsOptionId", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropSpeCification.Text = ds.Tables[0].Rows[0]["SpecificationsId"].ToString();
                TxtValue.Text = ds.Tables[0].Rows[0]["SpecificationOptionName"].ToString();
                DropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();

            }
        }

        con.Close();
    }
   
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DropDownSpecification();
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

        cmd = new SqlCommand("select * from SpecificationsOptionTbl where  SpecificationOptionName = @SpecificationOptionName", con);
        cmd.Parameters.AddWithValue("@SpecificationOptionName", TxtValue.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('SpecificationOptionName   Alredy Exist.')</script>");

        }
        else
        {
            if (Request.QueryString["Edit"] != null)
            {

                mycon();

                cmd = new SqlCommand("update SpecificationsOptionTbl set  SpecificationsId = @SpecificationsId, SpecificationOptionName = @SpecificationOptionName, Status = @Status where SpecificationsOptionId = @SpecificationsOptionId", con);
                cmd.Parameters.AddWithValue("@SpecificationsId", DropSpeCification.Text);
                cmd.Parameters.AddWithValue("@SpecificationOptionName", TxtValue.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@SpecificationsOptionId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update SpecificationsOption!')</script>");

                TxtValue.Text = "";
                DropSpeCification.SelectedIndex = 0;
                DropStatus.SelectedIndex = 0;

                con.Close();
            }
            else
            {
                mycon();

                cmd = new SqlCommand("Insert into SpecificationsOptionTbl values(@SpeId, @SpeOpName, @status, @ed)", con);

                cmd.Parameters.AddWithValue("@SpeId", DropSpeCification.Text);
                cmd.Parameters.AddWithValue("@SpeOpName", TxtValue.Text);
                cmd.Parameters.AddWithValue("@status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@ed", System.DateTime.Now);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Specification Option insert With us!')</script>");

                TxtValue.Text = "";
                DropSpeCification.SelectedValue = "";
                DropStatus.SelectedIndex = 0;


                con.Close();
            }
        }

       
    }
}