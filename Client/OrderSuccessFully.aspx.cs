using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_OrderSuccessFully : System.Web.UI.Page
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

    //FillOrderSummary Function
    void FillOrderSummary()
    {
        if (Request.QueryString["OrderId"] != null)
        {
            string OrderID = Request.QueryString["OrderId"].ToString();

            mycon();

            cmd = new SqlCommand("select odt.*, pt.Photo, pt.ProductName, pt.ProductPrice,(pt.ProductPrice * odt.Quantity) AS Total from OrderDetailTbl as odt inner join ProductTbl as pt on odt.ProductId=pt.ProductId where OrderId=@orderId", con);
            cmd.Parameters.AddWithValue("@orderId", OrderID);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rtpOrderSummary.DataSource = ds;
            rtpOrderSummary.DataBind();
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

    // FillShippingAddress Function

    void FillShippingAddress()
    {
        if (Request.QueryString["OrderId"]!= null)
        {
            string OrderId = Request.QueryString["OrderId"].ToString();

            mycon();

            cmd = new SqlCommand("select ot.*,sp.Name, sp.Pincode, sp.Address, sp.LandMark,sp.Mobile from OrderTbl as ot inner join ShippingTbl as sp on ot.ShippingId=sp.ShippingId  where OrderId=@orderId", con);
            cmd.Parameters.AddWithValue("@orderId", OrderId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                lblPincode.Text = ds.Tables[0].Rows[0]["Pincode"].ToString();
                lblAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
                lbllandmark.Text = ds.Tables[0].Rows[0]["LandMark"].ToString();
                lblMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();

            }

            con.Close();
        }
    }

    // FillPaymentType function
    void FillPaymentType()
    {
        if (Request.QueryString["OrderId"]!= null)
        {
            string OrderId = Request.QueryString["OrderId"].ToString();

            mycon();

            cmd = new SqlCommand("select PaymentType from OrderTbl where OrderId=@orderId", con);
            cmd.Parameters.AddWithValue("@orderId", OrderId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rtppaymentType.DataSource = ds;
            rtppaymentType.DataBind();
            con.Close();
        }
    }

    // FillOrderDetail Function

    void FillOrderDetail()
    {
        if (Request.QueryString["OrderId"]!= null)
        {
            string OrderId = Request.QueryString["OrderId"].ToString();

            mycon();

            cmd = new SqlCommand("select BillNo,Entrydate,TotalAmount from OrderTbl where OrderId =@orderId", con);
            cmd.Parameters.AddWithValue("@orderId", OrderId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rtporderDetail.DataSource = ds;
            rtporderDetail.DataBind();
         
  
            if (ds.Tables[0].Rows.Count > 0)
            {
                //int rowcount = ds.Tables[0].Rows.Count;
                //for (int i = 0; i < rowcount; i++)
                //{

                    lblOrderTotal.Text += Convert.ToInt32(ds.Tables[0].Rows[0]["TotalAmount"]);
                  

               
                 
                //}
            }
            con.Close();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillOrderSummary();
            FillShippingAddress();
            FillPaymentType();
            FillOrderDetail();
        }
    }
}