using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_DateWise : System.Web.UI.Page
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

    // order Function

    void Fillorder()
    {

        mycon();

        cmd = new SqlCommand("select ot.*,us.Name from OrderTbl as ot inner join UserTbl as us on ot.UserId=us.UserId", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        rptOrder.DataSource = ds;
        rptOrder.DataBind();

        con.Close();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Fillorder();
        }
    }

    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        string selectedDate = txtDate.Text;

        string[] dateParths = selectedDate.Split('-');
        string Year = dateParths[0];
        string Months = dateParths[1];
        string Day = dateParths[2];
        mycon();

        cmd = new SqlCommand("select * from OrderTbl where convert(date, Entrydate) = @EntryDate", con);
        cmd.Parameters.AddWithValue("@EntryDate", selectedDate);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        rptOrder.DataSource = ds;
        rptOrder.DataBind();
        con.Close();
    }
}