<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Adminmaster.master" AutoEventWireup="true" CodeFile="SubCategory.aspx.cs" Inherits="Admin_Sub_Category" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">
    <div class="container-fluid">
        <div class="row page-titles mx-0">
            <div class="col-sm-6 p-md-0">
                <div class="welcome-text">
                    <h4>Hi, welcome back!</h4>
                    <span class="ml-1">Datatable</span>
                </div>
            </div>
            <div class="col-sm-6 p-md-0 justify-content-sm-end mt-2 mt-sm-0 d-flex">
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="javascript:void(0)">Table</a></li>
                    <li class="breadcrumb-item active"><a href="javascript:void(0)">Datatable</a></li>
                </ol>
            </div>
        </div>

        <asp:HyperLink ID="HyperLink1" NavigateUrl="SubCategoryForm.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light " runat="server">+Add</asp:HyperLink>

        <div class="clear"></div>
        <!-- row -->


        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-header">
                        <h4 class="card-title fs-5">Sub CategoryList</h4>
                    </div>
                    <div class="card-body">

                        <asp:GridView ID="GridViewSubCategory" OnRowDataBound="GridViewSubCategory_RowDataBound" CssClass="text-center  text-dark " OnRowCommand="GridViewSubCategory_RowCommand" Width="900px"  AutoGenerateColumns="false"  runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="Id">
                                    <ItemTemplate>
                                        <%#Eval("SubCategoryId") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="CategoryId">
                                    <ItemTemplate>
                                        <%#Eval("Category") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SubCategoryName">
                                    <ItemTemplate>
                                        <%#Eval("SubCategory") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <%#Eval("Status") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="EntryDate">
                                    <ItemTemplate>
                                        <%#Eval("EntryDate") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit">
                                    <ItemTemplate>
                                        <a class="btn btn-primary d-flex justify-content-center mx-3 my-3 " href='SubCategoryForm.aspx?Edit=<%#Eval("SubCategoryId") %>'>Edit</a>

                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <%--<a class="btn text-light bg-danger  d-flex justify-content-center mx-3 my-3 " href="SubCategoryForm.aspx?Delete=<%#Eval("SubCategoryId") %>">Delete</a>--%>
                                        <asp:LinkButton  Text="Delete" CssClass="btn text-light bg-danger  d-flex justify-content-center mx-3 my-3" CommandName="SubCategoryDelete" CommandArgument='<%#Eval("SubCategoryId") %>' Id="btnDelete" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">
</asp:Content>

