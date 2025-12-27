using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Dashboard : System.Web.UI.Page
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

    // TodayEarnings Function

    void FillTodayEarnings()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT ISNULL(SUM(TotalAmount), 0) AS TodayEarnings FROM OrderTbl WHERE CAST(Entrydate AS DATE) = CAST(GETDATE() AS DATE);", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTodayTotal.Text = ds.Tables[0].Rows[0]["TodayEarnings"].ToString();
            }


            con.Close();
        }
    }
    // Today OrderCount Function

    void FillTodayOrder()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT COUNT(*) AS TodayOrders FROM OrderTbl WHERE CAST(Entrydate AS DATE) = CAST(GETDATE() AS DATE);", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTodayOredr.Text = ds.Tables[0].Rows[0]["TodayOrders"].ToString();
            }

            con.Close();
        }

    }

    // Today User Function

    void FillTodayUser()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT COUNT(*) AS TodayLogins FROM UserTbl WHERE CAST(EntryDate AS DATE) = CAST(GETDATE() AS DATE)", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTodayUser.Text = ds.Tables[0].Rows[0]["TodayLogins"].ToString();
            }
            con.Close();
        }
     
    }

    // Month Earnings Function

    void FillMonthEarnings()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT  FORMAT(Entrydate, 'MMMM yyyy') AS MonthName, SUM(TotalAmount) AS MonthlyEarnings FROM OrderTbl GROUP BY FORMAT(Entrydate, 'MMMM yyyy') ORDER BY MIN(Entrydate)", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblMonthEarnings.Text = ds.Tables[0].Rows[0]["MonthlyEarnings"].ToString();
            }
            con.Close();
        }
       
    }

    // Month Order Function 
    void FillMonthOrder()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT COUNT(*) AS MonthOrder FROM OrderTbl GROUP BY FORMAT(Entrydate, 'MMMM yyyy') ORDER BY MIN(Entrydate);", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblMonthorder.Text = ds.Tables[0].Rows[0]["MonthOrder"].ToString();
            }
            con.Close();
        }

    }

    // Month User Function

    void FillMonthUser()
    {

        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT COUNT(*) AS MonthUser FROM UserTbl GROUP BY FORMAT(EntryDate, 'MMMM yyyy') ORDER BY MIN(EntryDate)", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblMonthUser.Text = ds.Tables[0].Rows[0]["MonthUser"].ToString();
            }
            con.Close();
        }
    
    }

    // Year Earnings Function

    void FillYearEarnings()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT SUM(TotalAmount) AS YearlyEarnings FROM OrderTbl GROUP BY YEAR(Entrydate)", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblYearEarnings.Text = ds.Tables[0].Rows[0]["YearlyEarnings"].ToString();
            }
            con.Close();
        }
    }

    // YearOrder Function

    void FillYearOrder()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT COUNT(*) AS YearlyOrderCount FROM OrderTbl GROUP BY YEAR(Entrydate)", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblYearOrder.Text = ds.Tables[0].Rows[0]["YearlyOrderCount"].ToString();
            }
            con.Close();
        }
    }

    // year User Function

    void FillYearUser()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT COUNT(*) AS YearlyUserCount FROM UserTbl GROUP BY YEAR(EntryDate) ", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblYearUser.Text = ds.Tables[0].Rows[0]["YearlyUserCount"].ToString();
            }
            con.Close();
        }
    }

    // Finacial Year Earnings

    void FillFinacialYearEarnings()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT  CASE WHEN MONTH(Entrydate) >= 4 THEN CONCAT(YEAR(Entrydate), '-', YEAR(Entrydate) + 1) ELSE CONCAT(YEAR(Entrydate) - 1, '-', YEAR(Entrydate)) END AS FinancialYear, SUM(TotalAmount) AS Earnings FROM OrderTbl GROUP BY  CASE  WHEN MONTH(Entrydate) >= 4  THEN CONCAT(YEAR(Entrydate), '-', YEAR(Entrydate) + 1) ELSE CONCAT(YEAR(Entrydate) - 1, '-', YEAR(Entrydate)) END ORDER BY FinancialYear;", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblFinacialYearEarnings.Text = ds.Tables[0].Rows[0]["Earnings"].ToString();
            }
            con.Close();
        }
    }

    // Finacial Year Order Function

    void FillFincialYearOrder()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT CASE WHEN MONTH(Entrydate) >= 4 THEN CONCAT(YEAR(Entrydate), '-', YEAR(Entrydate) + 1) ELSE CONCAT(YEAR(Entrydate) - 1, '-', YEAR(Entrydate)) END AS FinancialYear, COUNT(*) AS OrderCount FROM OrderTbl GROUP BY  CASE  WHEN MONTH(Entrydate) >= 4  THEN CONCAT(YEAR(Entrydate), '-', YEAR(Entrydate) + 1) ELSE CONCAT(YEAR(Entrydate) - 1, '-', YEAR(Entrydate)) END ORDER BY FinancialYear;", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblFincialYearOrder.Text = ds.Tables[0].Rows[0]["OrderCount"].ToString();
            }
            con.Close();
        }
    }

    // Finacial Year User Function
    void FillFinacialYearUser()
    {
        if (Session["User"] != null)
        {
            mycon();

            cmd = new SqlCommand("SELECT CASE WHEN MONTH(EntryDate) >= 4 THEN CONCAT(YEAR(EntryDate), '-', YEAR(EntryDate) + 1) ELSE CONCAT(YEAR(EntryDate) - 1, '-', YEAR(EntryDate)) END AS FinancialYear, COUNT(*) AS UserCount FROM UserTbl GROUP BY CASE  WHEN MONTH(EntryDate) >= 4  THEN CONCAT(YEAR(EntryDate), '-', YEAR(EntryDate) + 1) ELSE CONCAT(YEAR(EntryDate) - 1, '-', YEAR(EntryDate)) END ORDER BY FinancialYear;", con);
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblFinacialUser.Text = ds.Tables[0].Rows[0]["UserCount"].ToString();
            }
            con.Close();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            FillTodayEarnings();
            FillTodayOrder();
            FillTodayUser();
            FillMonthEarnings();
            FillMonthOrder();
            FillMonthUser();
            FillYearEarnings();
            FillYearOrder();
            FillYearUser();
            FillFinacialYearEarnings();
            FillFincialYearOrder();
            FillFinacialYearUser();
            
        }
     
    }
}