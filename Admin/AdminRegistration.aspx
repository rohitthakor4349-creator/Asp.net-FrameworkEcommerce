<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminRegistration.aspx.cs" Inherits="Admin_AdminRegistration" %>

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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-5">
            <div class="row justify-content-center">
                <div class="col-10">

                    <div class="card ">
                        <div class="card-body">
                            <h2 class="text-center mb-4">REGISTRATION</h2>



                            <div class="mb-3">
                                <label for="txtName" class="form-label">Name</label>
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
                            </div>

                            <div class="mb-3">
                                <label for="txtEmail" class="form-label">Email</label>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                            </div>

                            <div class="mb-3">
                                <label for="txtPassword" class="form-label">Password</label>
                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" />
                            </div>

                            <div class="mb-3">
                                <label for="txtBobile" class="form-label">Mobile</label>
                                <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" TextMode="Number" />
                            </div>
                            <div class="mb-3">
                                <label for="Gender" class="form-label">Gender</label>
                                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem>&nbsp; Male &nbsp;</asp:ListItem>
                                    
                                    <asp:ListItem>&nbsp; Female &nbsp;</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                            <div class="row justify-content-between">

                                <div class="mb-3 col-3">
                                    <label for="dropDownCity" class="form-label">Country:-</label>
                                    <asp:DropDownList ID="DropCountry" AutoPostBack="true" OnSelectedIndexChanged="DropCountry_SelectedIndexChanged" runat="server" Height="35px">
                                        <asp:ListItem Value="0">---Select Country---</asp:ListItem>

                                    </asp:DropDownList>
                                </div>

                                <div class="mb-3 col-3">
                                    <label for="dropDownCity" class="form-label">State:-</label>
                                    <asp:DropDownList ID="DropState" AutoPostBack="true" OnSelectedIndexChanged="DropState_SelectedIndexChanged" runat="server" Height="35px">
                                        <asp:ListItem Value="0">---Select State---</asp:ListItem>


                                    </asp:DropDownList>
                                </div>


                                <div class="mb-3 col-3">
                                    <label for="dropDownCity" class="form-label">City:-</label>
                                    <asp:DropDownList ID="DropCity" runat="server" Height="35px">
                                        <asp:ListItem Value="0">---Select City---</asp:ListItem>

                                    </asp:DropDownList>
                                </div>

                                <div class="mb-3 col-3">
                                    <label for="dropDownCity" class="form-label">Status:-</label>
                                    <asp:DropDownList ID="DropStatus" runat="server" Height="35px">
                                        <asp:ListItem Value="0">---Select Status---</asp:ListItem>
                                        <asp:ListItem Value="True">Active</asp:ListItem>
                                        <asp:ListItem Value="Fales">Deative</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                            </div>




                            <div class="mb-3">
                                <asp:CheckBox Text=" I agree to terms & Policy." ID="CheckBoxs" runat="server" />


                            </div>


                            <div class="text-center">
                                <asp:Button ID="btnSubmit" runat="server" Text="Submit Now" OnClick="btnSubmit_Click" CssClass=" btn btn-primary" />
                            </div>

                            <div class="mt-3 text-center">
                                Already have an account?  <a href="AdminLogin.aspx" class="text-primary">Login Here</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </form>

    Scripts
    ***********************************-->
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
