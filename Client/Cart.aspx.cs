using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_Cart : System.Web.UI.Page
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


    void FillViewCart()
    {

        if (Session["User"] != null)
        {
            string useID = Session["User"].ToString();
            mycon();

            cmd = new SqlCommand("SELECT  ct.*, pt.Photo, pt.ProductName,  pt.ProductPrice,(pt.ProductPrice * ct.Qty) AS Total FROM CartTbl AS ct INNER JOIN ProductTbl AS pt ON ct.ProductId = pt.ProductId WHERE UserId = @userid", con);
            cmd.Parameters.AddWithValue("@userid", useID);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rtpViewCart.DataSource = ds;
            rtpViewCart.DataBind();

            //mycon();
            //cmd = new SqlCommand("SELECT  SUM(pt.ProductPrice * ct.Qty) AS SubTotal FROM  CartTbl AS ct  INNER JOIN ProductTbl AS pt ON ct.ProductId = pt.ProductId  WHERE ct.UserId = @userid", con);
            //cmd.Parameters.AddWithValue("@userid", useID);
            //da = new SqlDataAdapter(cmd);
            //ds = new DataSet();
            //da.Fill(ds);

            int SubTotal = 0;
            if (ds.Tables[0].Rows.Count > 0)
            {
                int rowcount = ds.Tables[0].Rows.Count;
                for (int i = 0; i < rowcount; i++)
                {

                    SubTotal += Convert.ToInt32(ds.Tables[0].Rows[i]["Total"]);
                    lblSubTotal.Text = SubTotal.ToString();

                    if (SubTotal > 15000)
                    {
                        lblDiscount.Text = "0";
                        int text = SubTotal * 15 / 100;
                        lbltext.Text = text.ToString();

                        lblFinalTotal.Text = Convert.ToString(Convert.ToInt32(lblSubTotal.Text) + Convert.ToInt32(lbltext.Text));
                    }
                    if (SubTotal < 15000)
                    {
                        lbltext.Text = "0";
                        int DisCount = SubTotal * 5 / 100;
                        lblDiscount.Text = DisCount.ToString();

                        lblFinalTotal.Text = Convert.ToString(Convert.ToInt32(lblSubTotal.Text) - Convert.ToInt32(lblDiscount.Text));
                    }
                }

            }
            else
            {
                lblSubTotal.Text = "0";
                lblDiscount.Text = "0";
                lblFinalTotal.Text = "0";
                lbltext.Text = "0";
            }
            cmd.ExecuteNonQuery();
            con.Close();


        }

    }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["User"] == null)
            {
                Response.Redirect("Login.aspx");

                
            }
            else
            {
                FillViewCart();

            }


        }

    }



    protected void rtpViewCart_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "UpdateCartProduct")
        {
            TextBox txtqty = e.Item.FindControl("txtqty") as TextBox;
            string CartID = e.CommandArgument.ToString();
            mycon();

            cmd = new SqlCommand("update CartTbl set Qty=@qty where CartId=@cartId", con);
            cmd.Parameters.AddWithValue("@qty", txtqty.Text);
            cmd.Parameters.AddWithValue("@cartId", CartID);

            cmd.ExecuteNonQuery();

            Response.Write("<script>alert('Successfully Update Cart Date')</script>");
            con.Close();
            FillViewCart();
        }

        if (e.CommandName == "DeleteCartDate")
        {
            string CartId = e.CommandArgument.ToString();

            mycon();

            cmd = new SqlCommand("Delete CartTbl where CartId=@cardid", con);


            cmd.Parameters.AddWithValue("@cardid", CartId);

            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Successfully Delete Cart Date')</script>");
            con.Close();
            FillViewCart();

        }
    }

    protected void btnDeleteCart_Click(object sender, EventArgs e)
    {



        if (Session["User"] != null)
        {
            string useID = Session["User"].ToString();

            mycon();
            string CartdId = "";
            string selectedCartIds = "";
            foreach (RepeaterItem item in rtpViewCart.Items)
            {
                CheckBox checkCart = item.FindControl("Checkboxcart") as CheckBox;
                HiddenField hdnCartdId = item.FindControl("CartId") as HiddenField;


                if (checkCart != null && checkCart.Checked)
                {
                    CartdId = hdnCartdId.Value;
                    selectedCartIds += CartdId + ",";

                   


                }
                if (!string.IsNullOrEmpty(selectedCartIds))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM CartTbl WHERE CartId = @CartId ", con);
                    cmd.Parameters.AddWithValue("@CartId", CartdId);

                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('selected CartId:" + selectedCartIds + "')</script>");
                }
          
            }
           
               
             
         

            con.Close();
           
        }
        FillViewCart();
       
    }

}
