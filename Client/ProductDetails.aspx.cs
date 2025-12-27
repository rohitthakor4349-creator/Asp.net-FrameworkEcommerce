using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_assets_ProductDetails : System.Web.UI.Page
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

    // ProductDetailsShow Function Declare
    void LoadProductDetail()
    {

        if (Request.QueryString["ProductId"] != null)
        {
            string productId = Request.QueryString["ProductId"].ToString();

            mycon();

            cmd = new SqlCommand("SELECT * FROM ProductTbl WHERE ProductId = @ProductId", con);
            cmd.Parameters.AddWithValue("@ProductId", productId);

            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {
                ImgProduct.ImageUrl = ds.Tables[0].Rows[0]["Photo"].ToString();
                lblProductName.Text = ds.Tables[0].Rows[0]["ProductName"].ToString();
                lblProductPrice.Text = ds.Tables[0].Rows[0]["ProductPrice"].ToString();
                Description.Text = ds.Tables[0].Rows[0]["Description"].ToString();



            }

            con.Close();
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadProductDetail();
        }
        //if (Request.Cookies["CartUID"] != null)
        //{
        //    String StoragUID = Request.Cookies["CartUID"].Value;
        //  lblUniqueID.Text = StoragUID;
        //}
    }



    protected void btnAddToCart_Click(object sender, EventArgs e)
    {
        
        if (Session["User"] == null)
        {

            Response.Redirect("Login.aspx?ProductId=" + Request.QueryString["ProductID"].ToString());

        }
        else
        {
            if (Request.Cookies["CartUID"] == null)
            {
                string uid = System.DateTime.Now.ToString("yyyyMMddHHmmss");

                lblUniqueID.Text = uid;

                HttpCookie cookie = new HttpCookie("CartUID");
                cookie.Value = uid;
                cookie.Expires = DateTime.Now.AddMinutes(15);
                Response.Cookies.Add(cookie);
            }
            else
            {
                string existingUID = Request.Cookies["CartUID"].Value;
                lblUniqueID.Text = existingUID;
            }

            if (Request.QueryString["ProductId"] != null)
            {
                string ProId = Request.QueryString["ProductId"].ToString();
                if (Session["User"] != null)
                {
                    string userid = Session["User"].ToString();



                    mycon();

                    cmd = new SqlCommand("select count (*) from CartTbl where UserId=@userid And ProductId=@proId", con);
                    cmd.Parameters.AddWithValue("@userid", userid);
                    cmd.Parameters.AddWithValue("@proId", ProId);

                    int Count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (Count > 0)
                    {
                        mycon();


                        cmd = new SqlCommand("update CartTbl set Qty = @qty where ProductId=@proId and UserId=@useiD", con);

                        cmd.Parameters.AddWithValue("@qty", txtqty.Text);
                        cmd.Parameters.AddWithValue("@proId", ProId);
                        cmd.Parameters.AddWithValue("@useiD", userid);


                        cmd.ExecuteNonQuery();

                        Response.Write("<script>alert('Successfully Update Cart Data!')</script>");

                        con.Close();

                    }
                    else
                    {


                        cmd = new SqlCommand("INSERT INTO CartTbl values(@UniqId, @UserId, @ProductId, @Qty, @EntryDate)", con);

                        cmd.Parameters.AddWithValue("@UniqId", lblUniqueID.Text);
                        cmd.Parameters.AddWithValue("@UserId", userid);
                        cmd.Parameters.AddWithValue("@ProductId", ProId);
                        cmd.Parameters.AddWithValue("@Qty", txtqty.Text);
                        cmd.Parameters.AddWithValue("@EntryDate", System.DateTime.Now);



                        cmd.ExecuteNonQuery();

                        Response.Write("<script>alert('Successfully Card Date INSRT  With us!')</script>");
                        con.Close();
                    }



                    con.Close();
                }


            }
        }




    }
}