<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Adminmaster.master" AutoEventWireup="true" CodeFile="SpecificationOption.aspx.cs" Inherits="Admin_SpecificationOption" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceRight" runat="Server">
    <style>
        tr th
        {
            height:35px !important;
            font-size:15px !important;
        }
    </style>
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

        <asp:HyperLink ID="HyperLink1" NavigateUrl="SpecificationOptionForm.aspx" CssClass="fs-6 btnadd text-center btn  btn-primary text-light " runat="server">+Add</asp:HyperLink>

        <div class="clear"></div>
        <!-- row -->


        <div class="row">

            <div class="col-12">
                <div class="card">
                    <div class="card-header bg-subtle">
                        <h4 class="card-title text-primary" style="font-size: 25px;">Specification Option List</h4>
                    </div>
                    <div class="card-body">
                        <asp:GridView ID="GridViewSpecificationOption"   CssClass="text-center text-dark border-primary bg-light" Width="900px" OnRowCommand="GridViewSpecificationOption_RowCommand" AutoGenerateColumns="False" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="Id" >
                                    <ItemTemplate>
                                        <%#Eval("SpecificationsOptionId") %>
                                    </ItemTemplate> 
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SpecificationId">
                                    <ItemTemplate>
                                        <%#Eval("SpecificationsId") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SpecificationOptionName">
                                    <ItemTemplate>
                                        <%#Eval("SpecificationOptionName") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <%#Eval("Status") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Entry Date">
                                    <ItemTemplate>
                                        <%#Eval("EntryDate") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit">
                                    <ItemTemplate>
                                        <a class="btn btn-primary w-80" href='SpecificationOptionForm.aspx?Edit=<%#Eval("SpecificationsOptionId") %>'>Edit</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton Text="Delete" CssClass="btn btn-danger my-3" CommandName="DeleteSpecificationOption" CommandArgument='<%#Eval("SpecificationsOptionId") %>' runat="server" />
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

