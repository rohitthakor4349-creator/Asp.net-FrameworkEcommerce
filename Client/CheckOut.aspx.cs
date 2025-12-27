using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Client_CheckOut : System.Web.UI.Page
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

    // DropDownCountry Function Find

    void DropDownCountry()
    {
        mycon();

        cmd = new SqlCommand("select * from CountryTbl", con);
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

    // dropDownState Function Find

    void DropDownState()
    {
        mycon();

        cmd = new SqlCommand("select * from StateTbl where CountryId=@countryId", con);
        cmd.Parameters.AddWithValue("@countryId", DropCountry.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropState.DataSource = ds;
        DropState.DataTextField = "StateName";
        DropState.DataValueField = "StateId";
        DropState.DataBind();
        con.Close();
        DropState.Items.Insert(0, "---select State---");
        DropState.Items[0].Value = "";
    }

    // dropDown City Function Find 

    void DropDownCity()
    {
        mycon();

        cmd = new SqlCommand("select * from CityTbl where StateId=@stateId", con);
        cmd.Parameters.AddWithValue("@stateId", DropState.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);
        DropCity.DataSource = ds;
        DropCity.DataTextField = "CityName";
        DropCity.DataValueField = "CityId";
        DropCity.DataBind();
        con.Close();
        DropCity.Items.Insert(0, "---select City---");
        DropCity.Items[0].Value = "";
    }

    // loadAddress

    void FiilShipping()
    {
        if (Session["User"] != null)
        {
            panelAddress.Visible = true;
            string UserId = Session["User"].ToString();

            mycon();

            cmd = new SqlCommand("select St.*,Ct.CountryName,Sta.StateName,Cit.CityName from ShippingTbl as St inner join CountryTbl as Ct on St.CountryId = Ct.CountryId inner join StateTbl as Sta on St.StateId = Sta.StateId inner join CityTbl as Cit on St.CityId = Cit.CityId where UserId=@userId", con);
            cmd.Parameters.AddWithValue("@userId", UserId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rptShipping.DataSource = ds;
            rptShipping.DataBind();
            con.Close();
        }
    }

    // Repeater Fillorder Function Find

    void FillOrder()
    {
        if (Session["User"] != null)
        {
            string UserID = Session["User"].ToString();
            mycon();

            cmd = new SqlCommand("SELECT  ct.Qty, pt.ProductName,  pt.ProductPrice,(pt.ProductPrice * ct.Qty) AS Total FROM CartTbl AS ct INNER JOIN ProductTbl AS pt ON ct.ProductId = pt.ProductId WHERE UserId =@userId", con);
            cmd.Parameters.AddWithValue("@userId", UserID);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            rptorder.DataSource = ds;
            rptorder.DataBind();

            int SubTotal = 0;
            int TotalQty = 0;
            if (ds.Tables[0].Rows.Count > 0)
            {
                int rowcount = ds.Tables[0].Rows.Count;
                for (int i = 0; i < rowcount; i++)
                {

                    SubTotal += Convert.ToInt32(ds.Tables[0].Rows[i]["Total"]);
                    TotalQty += Convert.ToInt32(ds.Tables[0].Rows[i]["Qty"]);

                    lblSubTotal.Text = SubTotal.ToString();
                    lblTotalQty.Text = TotalQty.ToString();
                }
            }
            con.Close();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            DropDownCountry();
            FiilShipping();

            // Edit Sipping

            if (Session["User"] != null)
            {

                if (Request.QueryString["EditShipping"] != null)
                {
                    panelShippingform.Visible = true;
                    panelAddress.Visible = false;

                    string EditShipping = Request.QueryString["EditShipping"].ToString();
                    mycon();

                    cmd = new SqlCommand("select * from ShippingTbl where ShippingId=@shippingId", con);
                    cmd.Parameters.AddWithValue("@shippingId", EditShipping);
                    da = new SqlDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txtName.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                        txtMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                        txtAltMobile.Text = ds.Tables[0].Rows[0]["AlternateMobile"].ToString();
                        txtAdress.Text = ds.Tables[0].Rows[0]["Address"].ToString();
                        txtLocality.Text = ds.Tables[0].Rows[0]["Locality"].ToString();
                        txtLandmark.Text = ds.Tables[0].Rows[0]["LandMark"].ToString();
                        txtPincode.Text = ds.Tables[0].Rows[0]["Pincode"].ToString();
                        DropCountry.Text = ds.Tables[0].Rows[0]["CountryId"].ToString();
                        string state = ds.Tables[0].Rows[0]["StateId"].ToString();
                        string City = ds.Tables[0].Rows[0]["CityId"].ToString();
                        DropAddtype.Text = ds.Tables[0].Rows[0]["Addresstype"].ToString();
                        DropState.Text = state;
                        DropCity.Text = City;
                        DropDownState();
                        DropDownCity();



                    }
                    con.Close();
                }


            }
            FillOrder();
        }
        if (Session["User"] == null)
        {
            panelShippingform.Visible = true;
        }
    }
    protected void DropCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownState();
    }
    protected void DropState_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownCity();
    }



    protected void btnShipping_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["EditShipping"] != null)
        {
            string EditShippingId = Request.QueryString["EditShipping"].ToString();

            mycon();

            cmd = new SqlCommand("update ShippingTbl set Name=@name, Mobile=@mobile, AlternateMobile=@altmobile, Address=@address, Locality=@locality, LandMark=@lanmaek, Pincode=@pincode, CountryId=@Country, StateId=@State, CityId=@City, Addresstype=@Adtype where ShippingId=@shippingId", con);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@mobile", txtMobile.Text);
            cmd.Parameters.AddWithValue("@altmobile", txtAltMobile.Text);
            cmd.Parameters.AddWithValue("@address", txtAdress.Text);
            cmd.Parameters.AddWithValue("@locality", txtLocality.Text);
            cmd.Parameters.AddWithValue("@lanmaek", txtLandmark.Text);
            cmd.Parameters.AddWithValue("@pincode", txtPincode.Text);
            cmd.Parameters.AddWithValue("@Country", DropCountry.Text);
            cmd.Parameters.AddWithValue("@State", DropState.Text);
            cmd.Parameters.AddWithValue("@City", DropCity.Text);
            cmd.Parameters.AddWithValue("@Adtype", DropAddtype.Text);
            cmd.Parameters.AddWithValue("@shippingId", EditShippingId);

            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Successfully Shipping Date Update  With us!')</script>");

            txtName.Text = "";
            txtMobile.Text = "";
            txtAltMobile.Text = "";
            txtAdress.Text = "";
            txtLocality.Text = "";
            txtLandmark.Text = "";
            txtPincode.Text = "";
            DropCity.SelectedIndex = 0;
            DropCountry.SelectedIndex = 0;
            DropState.SelectedIndex = 0;
            DropAddtype.SelectedIndex = 0;

            con.Close();
            FiilShipping();
        }
        else
        {
            if (Session["User"] != null)
            {
                string UserId = Session["User"].ToString();
                mycon();

                cmd = new SqlCommand("INSERT INTO ShippingTbl VALUES(@userId, @Name, @Mobile, @AltMobile, @Address, @Locality, @Landmark, @Pincode, @Country, @State, @City, @AddType, @Status, @EntryDate)", con);
                cmd.Parameters.AddWithValue("@userId", UserId);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text);
                cmd.Parameters.AddWithValue("@AltMobile", txtAltMobile.Text);
                cmd.Parameters.AddWithValue("@Address", txtAdress.Text);
                cmd.Parameters.AddWithValue("@Locality", txtLocality.Text);
                cmd.Parameters.AddWithValue("@Landmark", txtLandmark.Text);
                cmd.Parameters.AddWithValue("@Pincode", txtPincode.Text);
                cmd.Parameters.AddWithValue("@Country", DropCountry.Text);
                cmd.Parameters.AddWithValue("@State", DropState.Text);
                cmd.Parameters.AddWithValue("@City", DropCity.Text);
                cmd.Parameters.AddWithValue("@AddType", DropAddtype.Text);
                cmd.Parameters.AddWithValue("@Status", "Active");
                cmd.Parameters.AddWithValue("@EntryDate", System.DateTime.Now);

                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Successfully Shipping Date INSRT  With us!')</script>");

                txtName.Text = "";
                txtMobile.Text = "";
                txtAltMobile.Text = "";
                txtAdress.Text = "";
                txtLocality.Text = "";
                txtLandmark.Text = "";
                txtPincode.Text = "";
                DropCity.SelectedIndex = 0;
                DropCountry.SelectedIndex = 0;
                DropState.SelectedIndex = 0;
                DropAddtype.SelectedIndex = 0;


                con.Close();
                FiilShipping();

            }
        }

        panelShippingform.Visible = false;
        panelAddress.Visible = true;


    }
    protected void btnAddres_Click(object sender, EventArgs e)
    {
        panelAddress.Visible = false;
        panelShippingform.Visible = true;
    }


    protected void btnOrder_Click(object sender, EventArgs e)
    {

        if (Session["User"] != null)
        {

            string lastOrderId = "";
            string UserId = Session["User"].ToString();


            string BillId = System.DateTime.Now.ToString("yyyyMMddHHmmssff");


            mycon();

            cmd = new SqlCommand("select * from CartTbl where UserId=@userid", con);
            cmd.Parameters.AddWithValue("@userid", UserId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (Request.QueryString["ShippingID"] != null)
                {
                    string ShippingId = Request.QueryString["ShippingID"].ToString();
                    mycon();

                    cmd = new SqlCommand("insert into OrderTbl values(@BillNo, @ShippingId, @userId, @TotalAmount, @TotalQuantity, @Status, @OrderStatus, @PaymentStatus, @PaymentType, @EntryDate)", con);
                    cmd.Parameters.AddWithValue("@BillNo", BillId.ToString());
                    cmd.Parameters.AddWithValue("@ShippingId", ShippingId);
                    cmd.Parameters.AddWithValue("@userId", UserId);
                    cmd.Parameters.AddWithValue("@TotalAmount", lblSubTotal.Text);
                    cmd.Parameters.AddWithValue("@TotalQuantity", lblTotalQty.Text);
                    cmd.Parameters.AddWithValue("@Status", "Active");
                    cmd.Parameters.AddWithValue("@OrderStatus", "pendding");
                    cmd.Parameters.AddWithValue("@PaymentStatus", "pending");
                    cmd.Parameters.AddWithValue("@PaymentType", DropPaymentType.Text);
                    cmd.Parameters.AddWithValue("@EntryDate", System.DateTime.Now);
                    cmd.ExecuteNonQuery();
                
                    DropPaymentType.SelectedIndex = 0;
                    con.Close();
                    mycon();
                    cmd = new SqlCommand("select max(OrderId) as LastOrder from OrderTbl", con);
                    da = new SqlDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        lastOrderId = ds.Tables[0].Rows[0]["LastOrder"].ToString();

                        mycon();

                        cmd = new SqlCommand("select ct.Qty,ct.ProductId,pt.ProductPrice,(pt.ProductPrice * ct.Qty) AS Total from CartTbl as ct inner join ProductTbl as pt on ct.ProductId=pt.ProductId where UserId=@useriD", con);
                        cmd.Parameters.AddWithValue("@useriD", UserId);
                        da = new SqlDataAdapter(cmd);
                        ds = new DataSet();
                        da.Fill(ds);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                mycon();
                                cmd = new SqlCommand("insert into OrderDetailTbl values(@OrderId, @ProductId, @Price, @Quantity, @Total)", con);
                                cmd.Parameters.AddWithValue("@OrderId", lastOrderId);
                                cmd.Parameters.AddWithValue("@ProductId", ds.Tables[0].Rows[i]["ProductId"].ToString());
                                cmd.Parameters.AddWithValue("@Price", ds.Tables[0].Rows[i]["ProductPrice"].ToString());
                                cmd.Parameters.AddWithValue("@Quantity", ds.Tables[0].Rows[i]["Qty"].ToString());
                                cmd.Parameters.AddWithValue("@Total", ds.Tables[0].Rows[i]["Total"].ToString());

                                cmd.ExecuteNonQuery();
                                con.Close();
                            }
                        }
                        con.Close();
                    }

                    mycon();

                    cmd = new SqlCommand("delete from CartTbl where UserId=@userId", con);
                    cmd.Parameters.AddWithValue("@userId", UserId);
                    da = new SqlDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    Response.Redirect("OrderSuccessFully.aspx?OrderId=" + lastOrderId);

                }
            }
            con.Close();

           


        }
    }
}