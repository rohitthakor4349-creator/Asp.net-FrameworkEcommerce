using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdminLogin : System.Web.UI.Page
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["User"] != null)
        {
            string UserId = Session["User"].ToString();

            mycon();

            cmd = new SqlCommand("SELECT * FROM UserTbl WHERE UserId=@UId", con);
            cmd.Parameters.AddWithValue("@UId", UserId);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
                txtPassword.Text = ds.Tables[0].Rows[0]["Password"].ToString();
            }
            con.Close();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        //mycon(); 


        //cmd = new SqlCommand("SELECT * FROM UserTbl WHERE Email = @em", con);
        //cmd.Parameters.AddWithValue("@em", txtEmail.Text);
        //da = new SqlDataAdapter(cmd);
        //ds = new DataSet();
        //da.Fill(ds);

        //if (ds.Tables[0].Rows.Count > 0)
        //{

        //    string dbPassword = ds.Tables[0].Rows[0]["Password"].ToString();

        //    if (dbPassword == txtPassword.Text) 
        //    {

        //        Session["User"] = ds.Tables[0].Rows[0]["UserId"].ToString();
        //        Response.Redirect("Dashboard.aspx");
        //    }
        //    else
        //    {

        //        Response.Write("<script>alert('Incorrect Password!')</script>");
        //    }
        //}
        //else
        //{

        //    Response.Write("<script>alert('Email is Wrong!')</script>");
        //}

        //con.Close();



        //mycon();

        //cmd = new SqlCommand("SELECT * FROM UserTbl WHERE Email = @em", con);
        //cmd.Parameters.AddWithValue("@em", txtEmail.Text);
        //da = new SqlDataAdapter(cmd);
        //ds = new DataSet();
        //da.Fill(ds);

        //if (ds.Tables[0].Rows.Count > 0)
        //{
        //    string dbPassword = ds.Tables[0].Rows[0]["Password"].ToString();
        //    string isverify = ds.Tables[0].Rows[0]["Isverified"].ToString();

        //    if (dbPassword == txtPassword.Text)
        //    {
        //        if (isverify == "0")
        //        {
        //            Random rnd = new Random();
        //            string otp = rnd.Next(100000, 999999).ToString();
        //            string body = string.Empty;
        //            StreamReader file = new StreamReader(Server.MapPath("~/Templete/Email.html"));
        //            body = file.ReadToEnd();
        //            body = body.Replace("{Otp}", otp);
        //            body = body.Replace("{current_date}", System.DateTime.UtcNow.ToString());
        //            body = body.Replace("{Year}", System.DateTime.Now.DayOfYear.ToString());
        //            body = body.Replace("{clint}", ds.Tables[0].Rows[0]["Name"].ToString());

        //            bool isSent = GmailSender.SendMail(
        //                "rohitthakor4349@gmail.com",
        //                "mnhz nbwo gymc oorq",
        //                txtEmail.Text,
        //                "Your OTP for Login",
        //                body
        //            );

        //            if (isSent)
        //            {

        //                Session["PendingUserId"] = ds.Tables[0].Rows[0]["UserId"].ToString();
        //                Session["PendingUserEmail"] = txtEmail.Text;
        //                Session["OTP"] = otp;


        //                Response.Redirect("VerifyOTP.aspx");
        //            }
        //            else
        //            {
        //                Response.Write("<script>alert('OTP sending failed!')</script>");
        //            }
        //        }
        //        else
        //        {
        //            Response.Write("<script>alert('User already verified! Please login directly.')</script>");
        //        }
               
        //    }
        //    else
        //    {
        //        Response.Write("<script>alert('Incorrect Password!')</script>");
        //    }
        //}
        //else
        //{
        //    Response.Write("<script>alert('Email is Wrong!')</script>");
        //}

        //con.Close();


        mycon();

        cmd = new SqlCommand("SELECT * FROM UserTbl WHERE Email = @em", con);
        cmd.Parameters.AddWithValue("@em", txtEmail.Text);
        da = new SqlDataAdapter(cmd);
        ds = new DataSet();
        da.Fill(ds);

        if (ds.Tables[0].Rows.Count > 0)
        {
            string dbPassword = ds.Tables[0].Rows[0]["Password"].ToString();
            string isverify = ds.Tables[0].Rows[0]["Isverified"].ToString();
            string userType = ds.Tables[0].Rows[0]["UserType"].ToString();

            if (dbPassword == txtPassword.Text)
            {
                if (isverify == "0")
                {
                    Random rnd = new Random();
                    string otp = rnd.Next(100000, 999999).ToString();
                    string body = string.Empty;
                    StreamReader file = new StreamReader(Server.MapPath("~/Templete/Email.html"));
                    body = file.ReadToEnd();
                    body = body.Replace("{Otp}", otp);
                    body = body.Replace("{current_date}", System.DateTime.UtcNow.ToString());
                    body = body.Replace("{Year}", System.DateTime.Now.DayOfYear.ToString());
                    body = body.Replace("{clint}", ds.Tables[0].Rows[0]["Name"].ToString());

                    bool isSent = GmailSender.SendMail(
                        "thakorkiran0426@gmail.com",
                        "xwrd bxzv hanr zcgu",
                        txtEmail.Text,
                        "Your OTP for Login",
                        body
                    );

                    if (isSent)
                    {

                        Session["PendingUserId"] = ds.Tables[0].Rows[0]["UserId"].ToString();
                        Session["PendingUserEmail"] = txtEmail.Text;
                        Session["OTP"] = otp;
                        Session["UserType"] = userType;

                       
                            Response.Redirect("VerifyOTP.aspx");
                            
                     

                    }
                    else
                    {
                        Response.Write("<script>alert('OTP sending failed!')</script>");
                    }
                }
                else
                {
                    //Response.Write("<script>alert('User already verified! Please login directly.')</script>");


                }

            }
            else
            {
                Response.Write("<script>alert('Incorrect Password!')</script>");
            }
        }
        else
        {
            Response.Write("<script>alert('Email is Wrong!')</script>");
        }

        con.Close();

    }
}