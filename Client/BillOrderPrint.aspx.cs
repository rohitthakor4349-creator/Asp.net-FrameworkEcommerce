using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_BillOrderPrint : System.Web.UI.Page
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

    // OrderAddress Function Find

        void FillOrderAdsress()
    {
        if (Request.QueryString["OrderDetaileId"] != null)
        {
            string OrderId = Request.QueryString["OrderDetaileId"].ToString();

            mycon();

            cmd = new SqlCommand("select ot.*, sp.Name,sp.Mobile,ut.Email from OrderTbl as ot inner join ShippingTbl as sp on ot.ShippingId=sp.ShippingId inner join UserTbl as ut on ot.UserId=ut.UserId where OrderId=@orderId", con);
            cmd.Parameters.AddWithValue("@orderId", OrderId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblOrderId.Text = ds.Tables[0].Rows[0]["BillNo"].ToString();
                lblCustomerName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                lblMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                lblEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            }
            con.Close();
        }
    }

    // loadOrderItem Function

    void FillOrderItem()
    {
        if (Request.QueryString["OrderDetaileId"] != null)
        {
            string OrderId = Request.QueryString["OrderDetaileId"].ToString();

            mycon();

            cmd = new SqlCommand("select  pt.ProductName, pt.ProductPrice, odt.Quantity, (pt.ProductPrice * odt.Quantity) AS Total from OrderDetailTbl as odt inner join ProductTbl as pt on odt.ProductId=pt.ProductId where OrderId=@orderId", con);
            cmd.Parameters.AddWithValue("@orderId", OrderId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rptOrderItems.DataSource = ds;
            rptOrderItems.DataBind();
            con.Close();
        }
    }
    // SubTotal Function
    void FillSubTotal()
    {
        if (Request.QueryString["OrderDetaileId"]!= null)
        {
            string OrderId = Request.QueryString["OrderDetaileId"].ToString();
            mycon();

            cmd = new SqlCommand("select pt.ProductPrice, odt.Quantity, (pt.ProductPrice * odt.Quantity) AS Total from OrderDetailTbl as odt inner join ProductTbl as pt on odt.ProductId=pt.ProductId where OrderId=@orderId ", con);
            cmd.Parameters.AddWithValue("@orderId", OrderId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            int SubTotal = 0;
            if (ds.Tables[0].Rows.Count > 0)
            {
               int rowcount = ds.Tables[0].Rows.Count;
                for (int i = 0; i < rowcount; i++)
                {

                    SubTotal += Convert.ToInt32(ds.Tables[0].Rows[i]["Total"]);
              

                    lblGrandTotal.Text = SubTotal.ToString();
                    
                }
            }
            con.Close();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillOrderAdsress();
            FillOrderItem();
            FillSubTotal();
        }
    }
   
}