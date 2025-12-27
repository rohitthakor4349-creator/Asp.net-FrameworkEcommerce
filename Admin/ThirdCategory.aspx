<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Adminmaster.master" AutoEventWireup="true" CodeFile="ThirdCategory.aspx.cs" Inherits="Admin_Third_Category" %>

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



        <asp:HyperLink ID="HyperLink1" NavigateUrl="ThirdCategoryForm.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light " runat="server">+Add</asp:HyperLink>


        <div class="clear"></div>

        <!-- row -->


        <div class="row">

            <div class="col-12">
                <div class="card">
                    <div class="card-header">
                        <h4 class="card-title text-primary" style="font-size: 30px">ThirdCategory List</h4>
                    </div>
                    <div class="card-body">
                        <asp:GridView ID="GridViewThirCategory" OnRowDataBound="GridViewThirCategory_RowDataBound" CssClass="text-center  text-dark" Width="900px" OnRowCommand="GridViewThirCategory_RowCommand" AutoGenerateColumns="False" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="Id">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CategoryId">
                                    <ItemTemplate>
                                        <%#Eval("Category") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SubCategoryId">
                                    <ItemTemplate>
                                        <%#Eval("SubCategory") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ThirdCategory">
                                    <ItemTemplate>
                                        <%#Eval("ThirdCategory") %>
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
                                        <a class="btn btn-primary d-flex justify-content-center mx-3 my-3 " href='ThirdCategoryForm.aspx?Edit=<%#Eval("ThirdCategoryId") %>'>Edit</a>

                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton Text="Delete" CssClass="btn text-light bg-danger  d-flex justify-content-center mx-3 my-3" CommandName="ThirdCategoryDelete" CommandArgument='<%#Eval("ThirdCategoryId") %>' ID="btnDelete" runat="server" />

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

