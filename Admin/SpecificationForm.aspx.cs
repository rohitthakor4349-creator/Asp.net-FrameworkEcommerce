using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SpecificationForm : System.Web.UI.Page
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

    // Edit Function find

    void Edit()
    {
        mycon();
        if (Request.QueryString["Edit"] != null)
        {
            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

            cmd = new SqlCommand("Select * from SpecificationsTbl where SpecificationsId = @SpecificationsId", con);
            cmd.Parameters.AddWithValue("@SpecificationsId", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {

                TxtSpecification.Text = ds.Tables[0].Rows[0]["SpecificationName"].ToString();
                DropType.Text = ds.Tables[0].Rows[0]["SpecificationType"].ToString();
                DropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
            }
        }

        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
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

        cmd = new SqlCommand("select * from SpecificationsTbl where  SpecificationName = @SpecificationName", con);
        cmd.Parameters.AddWithValue("@SpecificationName", TxtSpecification.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        if (ds.Tables[0].Rows.Count > 0)
        {
            Response.Write("<script>alert('SpecificationName   Alredy Exist.')</script>");

        }
        else
        {

            if (Request.QueryString["Edit"] != null)
            {

                mycon();

                cmd = new SqlCommand("update SpecificationsTbl set SpecificationName = @SpecificationName, SpecificationType = @SpecificationType, Status = @Status where SpecificationsId = @SpecificationsId", con);
                cmd.Parameters.AddWithValue("@SpecificationName", TxtSpecification.Text);
                cmd.Parameters.AddWithValue("@SpecificationType", DropType.Text);
                cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@SpecificationsId", Id);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Update City!')</script>");

                TxtSpecification.Text = "";
                DropType.SelectedIndex = 0;
                DropStatus.SelectedIndex = 0;

                con.Close();
            }
            else
            {
                mycon();

                cmd = new SqlCommand("Insert into SpecificationsTbl values(@Sn, @St, @status, @ed)", con);

                cmd.Parameters.AddWithValue("@Sn", TxtSpecification.Text);
                cmd.Parameters.AddWithValue("@St", DropType.Text);
                cmd.Parameters.AddWithValue("@status", DropStatus.Text);
                cmd.Parameters.AddWithValue("@ed", System.DateTime.Now);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Specification Type insert With us!')</script>");

                TxtSpecification.Text = "";
                DropType.SelectedIndex = 0;
                DropStatus.SelectedIndex = 0;


                con.Close();
            }
        }
      
    }
}