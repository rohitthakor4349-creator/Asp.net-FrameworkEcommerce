<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Adminmaster.master" AutoEventWireup="true" CodeFile="AreaForm.aspx.cs" Inherits="Admin_AreaForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">
    <div class="container-fluid">
        <div class="row page-titles mx-0">
            <div class="col-sm-6 p-md-0">
                <div class="welcome-text">
                    <h4>Hi, welcome back!</h4>
                    <span class="ml-1">Element</span>
                </div>
            </div>
            <div class="col-sm-6 p-md-0 justify-content-sm-end mt-2 mt-sm-0 d-flex">
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="javascript:void(0)">Form</a></li>
                    <li class="breadcrumb-item active"><a href="javascript:void(0)">Element</a></li>
                </ol>
            </div>
        </div>
        <asp:HyperLink ID="HyperLink1" NavigateUrl="Area.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light " runat="server">< Back</asp:HyperLink>

        <div class="clear"></div>
        <!-- row -->
        <div class="row">
            <div class="col-xl-6 col-xxl-12">
                <div class="card">
                    <div class="card-header">
                        <h4 class="card-title fs-5">Area Form</h4>
                    </div>
                    <div class="card-body">
                        <div class="basic-form">

                             <div class="mb-3">
                                <label for="exampleInputPassword1" class="form-label fs-6">Country</label>
                                <br />

                                <asp:DropDownList ID="DropCountry" Height="35px" Width="100%" runat="server">
                                   
                                </asp:DropDownList>
                            </div>

                            <div class="mb-3">
                                <label for="exampleInputPassword1" class="form-label fs-6">State</label>
                                <br />

                                <asp:DropDownList ID="DropState" Height="35px" Width="100%" runat="server">
                                   
                                </asp:DropDownList>
                            </div>
                            <div class="mb-3">
                                <label for="exampleInputEmail1" class="form-label fs-6">City</label>
                                <asp:DropDownList ID="DropCity" Height="35px" Width="100%"  runat="server">
                                   
                                </asp:DropDownList>
                            </div>
                            <div class="mb-3">
                                <label for="exampleInputEmail1" class="form-label fs-6">Area</label>
                                <asp:TextBox Height="35px" Width="100%" ID="TxtArea" runat="server" />

                            </div>
                            <div class="mb-3">
                                <label for="exampleInputPassword1" class="form-label fs-6">Status</label>
                                <br />
                                <asp:DropDownList ID="DropStatus" Height="35px" Width="100%" runat="server">
                                    <asp:ListItem>-----Select Status------</asp:ListItem>
                                    <asp:ListItem Value="True">Active</asp:ListItem>
                                    <asp:ListItem Value="False">Deactive</asp:ListItem>

                                </asp:DropDownList>
                            </div>

                            <div class="d-flex justify-content-center">


                                <asp:Button Text="Save" CssClass="btn text-light  bg-primary" runat="server" OnClick="btnSave_Click" ID="btnSave" />&nbsp; &nbsp;
                                    
                                    <button type="reset" class="btn text-light  bg-danger" id="btnCancle">Cancle</button>


                            </div>

                        </div>
                    </div>
                </div>






            </div>
        </div>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">
</asp:Content>

