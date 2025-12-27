<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMaster.master" AutoEventWireup="true" CodeFile="MyOrder.aspx.cs" Inherits="Client_MyOrder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPage" runat="Server">
    <!-- Breadcrumb Section Start -->
    <div class="breadcrumb-section section bg-image mt-170" data-bg="./assets/images/bg/bg-title-shop.jpg" style="background-image: url(&quot;./assets/images/bg/bg-title-shop.jpg&quot;);">
        <div class="container">
            <div class="row">
                <div class="col">

                    <div class="breadcrumb-title text-center">
                        <h1>My Order</h1>
                        <ul class="page-breadcrumb">
                            <li><a href="Home.aspx">Home</a></li>
                            <li>MyOrder</li>
                        </ul>
                    </div>

                </div>
            </div>
        </div>
    </div>
    <!-- Breadcrumb Section End -->
    <div class="myOrder">
        <div class="container">
            <div class="row">
                <div class=" col-12">
                    <div class="card">
                        <div class="table-content table-responsive">
                            <table class="table text-center">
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
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptMyOrder" runat="server">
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



                                            </tr>

                                        </ItemTemplate>
                                    </asp:Repeater>

                                </tbody>
                            </table>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJavaScript" runat="Server">
</asp:Content>

