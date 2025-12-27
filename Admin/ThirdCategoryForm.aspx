<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Adminmaster.master" AutoEventWireup="true" CodeFile="ThirdCategoryForm.aspx.cs" Inherits="Admin_Third_CategoryForm" %>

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


        <asp:HyperLink ID="HyperLink1" NavigateUrl="ThirdCategory.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light " runat="server">< Back</asp:HyperLink>

        <div class="clear"></div>
        <!-- row -->
        <div class="row">
            <div class="col-xl-6 col-xxl-12">
                <div class="card">
                    <div class="card-header">
                        <h4 class="card-title fs-5">Third-Category Type</h4>
                    </div>
                    <div class="card-body">
                        <div class="basic-form">
                            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <div class="mb-3">
                                        <label for="exampleInputPassword1" class="form-label fs-6">Category</label>
                                        <br />
                                        <asp:DropDownList ID="DropCategory" AutoPostBack="true" OnSelectedIndexChanged="DropCategory_SelectedIndexChanged" Height="35px" Width="100%" runat="server">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="mb-3">
                                        <label for="exampleInputEmail1" class="form-label fs-6">Sub-Category</label>
                                        <asp:DropDownList ID="DropSubCategory" Height="35px" Width="100%" runat="server">
                                        </asp:DropDownList>

                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            <div class="mb-3">
                                <label for="exampleInputEmail1" class="form-label fs-6">Third-Category</label>
                                <asp:TextBox Height="35px" Width="100%" ID="TxtThirdCategory" runat="server" />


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

                                <asp:Button Text="Save" OnClick="btnSave_Click" CssClass="btn text-light  bg-primary" runat="server" ID="btnSave" />&nbsp; &nbsp;
                                    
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

