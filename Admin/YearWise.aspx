<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Adminmaster.master" AutoEventWireup="true" CodeFile="YearWise.aspx.cs" Inherits="Admin_YearWise" %>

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
        <!-- row -->


        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-header">
                        <h4 class="card-title">Order data</h4>
                        <h4>
                            <asp:TextBox type="Year" ID="txtYear" AutoPostBack="true" OnTextChanged="txtYear_TextChanged" runat="server" /></h4>
                    </div>
                    <div class="card-body">
                        <div class="table-responsive">
                            <table id="example" class="display">
                                <thead>
                                    <tr>
                                        <th>OrderId</th>
                                        <th>BillNo</th>
                                        <th>ShippingId</th>
                                        <th>UserId</th>
                                        <th>TotalAmount</th>
                                        <th>TotalQuantity</th>
                                        <th>Status</th>
                                        <th>OrderStatus</th>
                                        <th>PaymentStatus</th>
                                        <th>PaymentType</th>
                                        <th>EntryDate</th>
                                        <th>View</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <asp:Repeater ID="rptOrder" runat="server">
                                            <ItemTemplate>

                                                <tr>
                                                    <td class="product-thumbnail text-left">

                                                        <asp:Label Text='<%#Eval("OrderId") %>' ID="lblqty"
                                                            runat="server" />

                                                    </td>
                                                    <td class="product-price">
                                                        <span class="product-price-wrapper">
                                                            <span id="Price" class="money" runat="server">
                                                                <%#Eval("BillNo") %>
                                                            </span>
                                                        </span>
                                                    </td>

                                                    <td class="product-total-price">
                                                        <span class="product-price-wrapper">
                                                            <span class="money">
                                                                <%#Eval("ShippingId") %>
                                                            </span>
                                                        </span>
                                                    </td>
                                                    <td><%#Eval("UserId") %></td>
                                                    <td><%#Eval("TotalAmount") %></td>
                                                    <td><%#Eval("TotalQuantity") %></td>
                                                    <td><%#Eval("Status") %></td>
                                                    <td><%#Eval("OrderStatus") %></td>
                                                    <td><%#Eval("PaymentStatus") %></td>
                                                    <td><%#Eval("PaymentType") %></td>
                                                    <td><%#Eval("Entrydate") %></td>
                                                    <td>


                                                        <button id="btnPrintOrder" class=" btn btn-primary" onclick='OpenNewWindow(<%#Eval("OrderId") %>)'>ViewBill</button>



                                                    </td>




                                                </tr>

                                            </ItemTemplate>
                                        </asp:Repeater>

                                    </tr>

                                </tbody>

                            </table>
                        </div>


                    </div>
                </div>
            </div>

        </div>


    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceJavaScript" runat="Server">
        <script type="">




            function OpenNewWindow(Id) {

                window.open("ViewBill.aspx?OrderId=" + Id, "", "width=900" + ",height=900");
            }
    </script>
</asp:Content>

