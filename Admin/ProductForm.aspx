<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Adminmaster.master" AutoEventWireup="true" CodeFile="ProductForm.aspx.cs" Inherits="Admin_Product_Form" %>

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
        <asp:HyperLink ID="HyperLink1" NavigateUrl="Product.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light " runat="server">< Back</asp:HyperLink>

        <div class="clear"></div>
        <!-- row -->
        <div class="row">
            <div class="col-xl-6 col-xxl-12">
                <div class="card">
                    <div class="card-header">
                        <h4 class="card-title fs-5">Product Form</h4>
                    </div>
                    <div class="card-body">
                        <div class="basic-form">

                            <asp:ScriptManager ID="ScriptManager1" runat="server">
                            </asp:ScriptManager>
                            <asp:UpdatePanel runat="server">
                                <ContentTemplate>
                                    <div class="mb-3">
                                        <label for="exampleInputPassword1" class="form-label fs-6">Category</label>
                                        <br />

                                        <asp:DropDownList ID="DropCategory" AutoPostBack="true" OnSelectedIndexChanged="DropCategory_SelectedIndexChanged" Height="35px" Width="100%" runat="server">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="mb-3">
                                        <label for="exampleInputEmail1" class="form-label fs-6">Sub-Category</label>
                                        <asp:DropDownList ID="DropSubCategory" AutoPostBack="true" OnSelectedIndexChanged="DropSubCategory_SelectedIndexChanged" Height="35px" Width="100%" runat="server">
                                        </asp:DropDownList>

                                    </div>
                                    <div class="mb-3">
                                        <label for="exampleInputEmail1" class="form-label fs-6">Third-Category</label>
                                        <asp:DropDownList ID="DropThirdCategory" Height="35px" Width="100%" runat="server">
                                        </asp:DropDownList>

                                    </div>

                                    <div class="mb-3">
                                        <label for="exampleInputPassword1" class="form-label fs-6">Brand</label>
                                        <br />

                                        <asp:DropDownList ID="DropBrand" Height="35px" Width="100%" runat="server">
                                        </asp:DropDownList>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <div class="mb-3">
                                <label for="exampleInputEmail1" class="form-label fs-6">Pruduct Name</label>
                                <asp:TextBox Height="35px" Width="100%" ID="TxtProduct" runat="server" />

                            </div>
                            <div class="mb-3">
                                <label for="exampleInputEmail1" class="form-label fs-6">Product Price</label>
                                <asp:TextBox Height="35px" Width="100%" ID="TxtPrice" runat="server" />

                            </div>
                            <div class="mb-3">
                                <label for="exampleInputEmail1" class="form-label fs-6">Product image</label>
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                                &nbsp;
                                <asp:Image ID="Image1" Width="50px" Height="50px" runat="server" />

                            </div>
                            <div class="mb-3">
                                <label for="exampleInputEmail1" class="form-label fs-6">Description</label>
                                <asp:TextBox Height="35px" Width="100%" ID="TxtDescription" runat="server" />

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

                                <asp:Button Text="Save" CssClass="btn text-light  bg-primary" OnClick="btnSave_Click" runat="server" ID="btnSave" />&nbsp; &nbsp;
                                    
                                    <button type="reset" class="btn text-light  bg-danger" id="btnCancle">Cancle</button>


                            </div>

                        </div>
                    </div>
                </div>

                <asp:Panel ID="Panel1" runat="server">
                    <div>
                        <asp:HyperLink ID="HyperLink2" NavigateUrl="SpecificationAddForm.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light " Width="100px" runat="server">Add Specification</asp:HyperLink>

                    </div>
                    <br />
                    <br />
                    <br />
                    <br />

                </asp:Panel>
                <div class="card">

                    <h1 class="ms-3">Specification</h1>
                    <div class="card-header">
                        <h4 class="card-title fs-5">Product List</h4>
                    </div>

                    <br />


                    <asp:Panel ID="Panel2" runat="server">
                        <div class="card-body">
                            <asp:GridView ID="GridViewSpecificationAdd" Width="900px" CssClass="text-center text-dark bg-light border-primary" OnRowCommand="GridViewSpecificationAdd_RowCommand" AutoGenerateColumns="False" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Id">
                                        <ItemTemplate>
                                            <%#Eval("SpecificationId") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Specification Type">
                                        <ItemTemplate>
                                            <%#Eval("SpecificationTypeId") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Specification Value">
                                        <ItemTemplate>
                                            <%#Eval("SpecificationValue") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <%#Eval("Status") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <a class="btn btn-primary w-80" href='SpecificationAddForm.aspx?Edit=<%#Eval("SpecificationId") %>'>Edit</a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton Text="Delete" CssClass="btn btn-danger my-3" CommandName="DeleteAddSpeCification" CommandArgument='<%#Eval("SpecificationId") %>' runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                        </div>
                        <br />
                        <br />
                    </asp:Panel>
                </div>

                <br />



                <asp:Panel ID="Panel3" runat="server">
                    <div>
                        <asp:HyperLink ID="HyperLink3" NavigateUrl="AddImageForm.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light " Width="100px" runat="server">Add Image</asp:HyperLink>

                    </div>
                    <br />
                    <br />
                    <br />


                </asp:Panel>
                <div class="card">

                    <h1 class="ms-3">Specification</h1>
                    <div class="card-header">
                        <h4 class="card-title fs-5">Product List</h4>
                    </div>




                    <asp:Panel ID="Panel4" runat="server">
                        <div class="card-body">
                            <asp:GridView ID="GridViewAddImage" Width="900px" CssClass="text-center text-dark bg-light border-primary" OnRowCommand="GridViewAddImage_RowCommand" AutoGenerateColumns="False" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Id">
                                        <ItemTemplate>
                                            <%#Eval("AddimageId") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ProductId">
                                        <ItemTemplate>
                                            <%#Eval("ProductId") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Image">
                                        <ItemTemplate>
                                            <%#Eval("Photo") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <%#Eval("Status") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit">
                                        <ItemTemplate>
                                            <a class="btn btn-primary w-80" href='AddImageForm.aspx?Edit=<%#Eval("AddimageId") %>'>Edit</a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton Text="Delete" CssClass="btn btn-danger my-3" CommandName="DeleteAddImage" CommandArgument='<%#Eval("AddimageId") %>' runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                        </div>
                    </asp:Panel>


                </div>
            </div>
        </div>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">
</asp:Content>

