<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMaster.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Client_Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPage" runat="Server">
    <!-- Breadcrumb Section Start -->
    <div class="breadcrumb-section mt-170 section bg-image" data-bg="./assets/images/bg/bg-title-shop.jpg" style="background-image: url(&quot;./assets/images/bg/bg-title-shop.jpg&quot;);">
        <div class="container">
            <div class="row">
                <div class="col">

                    <div class="breadcrumb-title text-center">
                        <h1>My Account</h1>
                        <ul class="page-breadcrumb">
                            <li><a href="index.html">Home</a></li>
                            <li>My Account</li>
                        </ul>
                    </div>

                </div>
            </div>
        </div>
    </div>
    <!-- Breadcrumb Section End -->
    <div class="my-account-section section pt-90 pt-lg-70 pt-md-60 pt-sm-50 pt-xs-40 pb-95 pb-lg-75 pb-md-65 pb-sm-55 pb-xs-45 bg-secondary">
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                    <div >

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
                                            

                                            <div class="d-grid gap-2">
                                                <asp:Button ID="btnSubmit" runat="server" Text="Sign Up" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
                                            </div>

                                            <div class="mt-3 text-center">
                                              Don,t have an account? <a href="Registration.aspx" class="text-primary">Registration Now</a>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- My Account Section Start -->

    <!-- My Account Section End -->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJavaScript" runat="Server">
</asp:Content>

