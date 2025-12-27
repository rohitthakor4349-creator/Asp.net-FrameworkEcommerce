<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminLogin.aspx.cs" Inherits="Admin_AdminLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="icon" type="image/png" sizes="16x16" href="./images/favicon.png">
    <link rel="stylesheet" href="./vendor/owl-carousel/css/owl.carousel.min.css">
    <link rel="stylesheet" href="./vendor/owl-carousel/css/owl.theme.default.min.css">
    <link href="./vendor/datatables/css/jquery.dataTables.min.css" rel="stylesheet">

    <link href="./vendor/jqvmap/css/jqvmap.min.css" rel="stylesheet">

    <link href="./css/style.css" rel="stylesheet">

    <style type="text/css">

        .card{

                box-shadow: 2px 31px 72px 0px rgba(26, 57, 64, 1.05) !important;
                border-radius:50px;
        }
        TextBox{

            border-radius:20px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
                        <div class="container mt-5">
                            <div class="row justify-content-center">
                                <div class="col-md-6">

                                    <div class="card ms-5" style="width:400px;">
                                        <div class="card-body">
                                            <h2 class="text-center mb-4">Login</h2>

                                            

                                            <div class="mb-3">
                                                <label for="txtEmail" class="form-label">Email</label>
                                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                                            </div>

                                            <div class="mb-3">
                                                <label for="txtPassword" class="form-label">Password</label>
                                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />

                                           <a href="ForgotPassword.aspx" class="text-primary">Forgot your password?</a>

                                            </div>
                                            

                                            <div class="text-center">
                                                <asp:Button ID="btnSubmit" runat="server" Text="Sign Up" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
                                            </div>

                                            <div class="mt-3 text-center">
                                              Don,t have an account? <a href="AdminRegistration.aspx" class="text-primary">Registration Now</a>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
   
    </form>

     <%--<Scripts
    ***********************************--%>
    <!-- Required vendors -->
    <script src="./vendor/global/global.min.js"></script>
    <script src="./js/quixnav-init.js"></script>
    <script src="./js/custom.min.js"></script>


    <!-- Vectormap -->
    <script src="./vendor/raphael/raphael.min.js"></script>
    <script src="./vendor/morris/morris.min.js"></script>


    <script src="./vendor/circle-progress/circle-progress.min.js"></script>
    <script src="./vendor/chart.js/Chart.bundle.min.js"></script>

    <script src="./vendor/gaugeJS/dist/gauge.min.js"></script>

    <!--  flot-chart js -->
    <script src="./vendor/flot/jquery.flot.js"></script>
    <script src="./vendor/flot/jquery.flot.resize.js"></script>

    <!-- Owl Carousel -->
    <script src="./vendor/owl-carousel/js/owl.carousel.min.js"></script>

    <!-- Counter Up -->
    <script src="./vendor/jqvmap/js/jquery.vmap.min.js"></script>
    <script src="./vendor/jqvmap/js/jquery.vmap.usa.js"></script>
    <script src="./vendor/jquery.counterup/jquery.counterup.min.js"></script>


    <!-- Datatable -->
    <script src="./vendor/datatables/js/jquery.dataTables.min.js"></script>
    <script src="./js/plugins-init/datatables.init.js"></script>

    <script src="./js/dashboard/dashboard-1.js"></script>
</body>
</html>
