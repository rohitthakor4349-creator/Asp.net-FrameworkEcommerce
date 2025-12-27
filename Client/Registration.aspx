<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMaster.master" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="Client_Registration" %>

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
                    <div>

                        <div class="container mt-5">
                            <div class="row justify-content-center">
                                <div class="col-md-8">

                                    <div class="card">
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
                                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"/>
                                            </div>

                                            <div class="mb-3">
                                                <label for="txtBobile" class="form-label">Mobile</label>
                                                <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" TextMode="Number" />
                                            </div>
                                            <div class="mb-3">
                                                <label for="Gender" class="form-label">Gender</label>
                                                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem>Male</asp:ListItem>
                                                    <asp:ListItem>Female</asp:ListItem>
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
                                               
                                               
                                            </div>
                                            <div class="mb-3 col-3">
                                                    <label for="dropDownCity" class="form-label">Status:-</label>
                                                    <asp:DropDownList ID="DropStatus" runat="server" Height="35px">
                                                        <asp:ListItem Value="0">---Select Status---</asp:ListItem>
                                                        <asp:ListItem Value="True">Active</asp:ListItem>
                                                        <asp:ListItem Value="Fales">Deative</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            
                                            


                                            <div class="mb-3">
                                                <asp:CheckBox Text="  I agree to terms & Policy." ID="CheckBoxs" runat="server" />


                                            </div>


                                            <div class="d-grid gap-2">
                                                <asp:Button ID="btnSubmit" runat="server" Text="Submit Now" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
                                            </div>

                                            <div class="mt-3 text-center">
                                                Already have an account?  <a href="Login.aspx" class="text-primary">Login Here</a>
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

