using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AddImageForm : System.Web.UI.Page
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

    // DropDownProduct Fuction Find

    void DropDownProduct()
    {
        mycon();

        cmd = new SqlCommand("select * from ProductTbl", con);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropProduct.DataSource = ds;
        DropProduct.DataTextField = "ProductName";
        DropProduct.DataValueField = "ProductId";
        DropProduct.DataBind();
        con.Close();
        DropProduct.Items.Insert(0, "---Select value---");
        DropProduct.Items[0].Value = "";

    }

    // Edit Fuction Find

    void Edit()
    {

        mycon();

        if (Request.QueryString["Edit"] != null)
        {
            int id = Convert.ToInt32(Request.QueryString["Edit"].ToString());

            cmd = new SqlCommand("select * from AddImageTbl where AddimageId = @AddimageId", con);
            cmd.Parameters.AddWithValue("AddimageId", id);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                DropProduct.Text = ds.Tables[0].Rows[0]["ProductId"].ToString();
                Image2.ImageUrl = ds.Tables[0].Rows[0]["Photo"].ToString();
                DropStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();

            }
            con.Close();
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DropDownProduct();
            Edit();

        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
       String Id = "0";
       if (Request.QueryString["Edit"] != null)
       {
           Id = Request.QueryString["Edit"].ToString();

           string path = "";
           if (Request.QueryString["Edit"] != null)
           {
               mycon();
               cmd = new SqlCommand("update AddImageTbl set ProductId = @ProductId, Photo = @Photo, Status = @Status where AddimageId = @AddimageId", con);
               cmd.Parameters.AddWithValue("@ProductId", DropProduct.Text);
               if (FileUploadImage.HasFile)
               {

                   FileUploadImage.SaveAs(Server.MapPath("~/Img/" + FileUploadImage.FileName));
                   path = "~/Img/" + FileUploadImage.FileName;
               }
               cmd.Parameters.AddWithValue("@Photo", path);
               cmd.Parameters.AddWithValue("@Status", DropStatus.Text);
               cmd.Parameters.AddWithValue("@AddimageId", Id);

               cmd.ExecuteNonQuery();

               Response.Write("<script>alert('Successfully Update Add AddImage Data!')</script>");
               DropProduct.SelectedValue = "";
               DropStatus.SelectedIndex = 0;


               con.Close();
           }
           else
           {
               mycon();

               
               cmd = new SqlCommand("Insert into AddImageTbl values(@ProductId, @img, @st)", con);
               cmd.Parameters.AddWithValue("@ProductId", DropProduct.Text);

               if (FileUploadImage.HasFile)
               {

                   FileUploadImage.SaveAs(Server.MapPath("~/Img/" + FileUploadImage.FileName));
                   path = "~/Img/" + FileUploadImage.FileName;
               }

               cmd.Parameters.AddWithValue("@img", path);
               cmd.Parameters.AddWithValue("@st", DropStatus.Text);

               cmd.ExecuteNonQuery();

               Response.Write("<script>alert('Successfully AddImage Data insert With us!')</script>");



               DropStatus.SelectedIndex = 0;
               DropProduct.SelectedValue = "";


               con.Close();
    
           }
       }
        
      }
}