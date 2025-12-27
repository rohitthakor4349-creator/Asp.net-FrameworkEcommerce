using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_VerifyOTP : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnVerify_Click(object sender, EventArgs e)
    {
        if (Session["OTP"] != null && hiddenOtp.Text == Session["OTP"].ToString())
        {
            Session["User"] = Session["PendingUserId"].ToString();
            Response.Redirect("Dashboard.aspx");
        }
        else
        {
            Response.Write("<script>alert('Invalid OTP!')</script>");
        }


        //    if (Session["OTP"] != null && Session["OTPTime"] != null)
        //    {
        //        DateTime otpTime = (DateTime)Session["OTPTime"];
        //        double minutesPassed = (DateTime.Now - otpTime).TotalMinutes;

        //        if (minutesPassed <= 5) 
        //        {
        //            if (txtOtp.Text == Session["OTP"].ToString())
        //            {

        //                Session["User"] = Session["PendingUserId"].ToString();
        //                Response.Redirect("Dashboard.aspx");
        //            }
        //            else
        //            {
        //                Response.Write("<script>alert('Invalid OTP!')</script>");
        //            }
        //        }
        //        else
        //        {
        //            Response.Write("<script>alert('OTP Expired! Please login again.')</script>");
        //        }
        //    }
        //    else
        //    {
        //        Response.Write("<script>alert('OTP session expired! Please login again.')</script>");
        //    }
    }
    
}