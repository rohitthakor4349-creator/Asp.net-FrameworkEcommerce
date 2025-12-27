<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMaster.master" AutoEventWireup="true" CodeFile="Cart.aspx.cs" EnableEventValidation="false" Inherits="Client_Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPage" runat="Server">

    <!-- Breadcrumb Section Start -->
    <div class="breadcrumb-section section bg-image mt-170" data-bg="./assets/images/bg/bg-title-shop.jpg" style="background-image: url(&quot;./assets/images/bg/bg-title-shop.jpg&quot;);">
        <div class="container">
            <div class="row">
                <div class="col">

                    <div class="breadcrumb-title text-center">
                        <h1>Cart</h1>
                        <ul class="page-breadcrumb">
                            <li><a href="index.html">Home</a></li>
                            <li>Cart</li>
                        </ul>
                    </div>

                </div>
            </div>
        </div>
    </div>
    <!-- Breadcrumb Section End -->
    <!-- Cart Section Start -->
    <div class="cart-section section pt-100 pt-lg-80 pt-md-70 pt-sm-60 pt-xs-50 pb-100 pb-lg-80 pb-md-70 pb-sm-60 pb-xs-50">
        <div class="container">
            <div class="row mb--96 mb-md--57">
                <div class="col-12">
                    <form class="cart-form" action="#">
                        <div class="row">
                            <div class="col-lg-9">
                                <div class="table-content table-responsive">
                                    <table class="table text-center">
                                        <thead>
                                            <tr>
                                                <th>Checked</th>
                                                <th>Update</th>
                                                <th>Delete</th>
                                                <th>Image</th>
                                                <th class="text-left">Product</th>
                                                <th>Price</th>
                                                <th>Quantity</th>
                                                <th>Total</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:Repeater ID="rtpViewCart" OnItemCommand="rtpViewCart_ItemCommand" runat="server">
                                                <ItemTemplate>

                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="Checkboxcart" runat="server" />
                                                            <asp:HiddenField ID="CartId" Value='<%#Eval("CartId") %>' runat="server" />

                                                             
                                                        </td>
                                                           
                                                        <td>

                                                            <asp:LinkButton Text="Update" CssClass="bg-primary rounded-1" Height="35px" Width="70px" CommandName="UpdateCartProduct" CommandArgument='<%#Eval("CartId") %>' runat="server" />
                                                        </td>
                                                        <td class="product-remove text-left">
                                                            <asp:LinkButton CssClass="remove" Height="35px" Width="70px" CommandName="DeleteCartDate" CommandArgument='<%#Eval("CartId") %>' runat="server" />
                                                        </td>
                                                        <td class="product-thumbnail text-left">
                                                            <%--<img src="assets/images/product/product03.jpg" alt="Product Thumnail">--%>
                                                            <asp:Image ImageUrl='<%#Eval("Photo") %>' runat="server" />
                                                        </td>
                                                        <td class="product-name text-left wide-column">
                                                            <h3>
                                                                <a href="product-details.html"><%#Eval("ProductName") %></a>

                                                            </h3>
                                                        </td>
                                                        <td class="product-price">
                                                            <span class="product-price-wrapper">
                                                                <span id="Price" class="money" runat="server"><%#Eval("ProductPrice") %></span>
                                                            </span>
                                                        </td>
                                                        <td class="product-quantity ">
                                                            <div class="quantity quantity--2">
                                                                <%--<input type="text" class="quantity-input" name="qty" id="qty-1" value="1">--%>
                                                                <asp:TextBox type="number" class="quantity-input" ID="txtqty" value='<%#Eval("Qty") %>' runat="server" />


                                                            </div>
                                                            <%-- <div class="dec qtybutton">-</div><div class="inc qtybutton">+</div></div>--%>
                                                        </td>

                                                        <td class="product-total-price">
                                                            <span class="product-price-wrapper">
                                                                <span class="money"><%#Eval("Total") %></span>
                                                            </span>
                                                        </td>
                                                    </tr>

                                                </ItemTemplate>
                                            </asp:Repeater>
                                        
                                        </tbody>
                                    </table>
                                </div>
                                <div class="row pt-30">
                                   
                                    <div class="col-lg-6 col-sm-12 text-sm-right">
                                      
                                        <asp:Button Text="DeleteAllCart" ID="btnDeleteCart" Height="35px" Width="150px" CssClass="rounded-3 bg-danger border-0 text-light" OnClick="btnDeleteCart_Click" runat="server" />
                                     
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <div class="cart-totals">
                                    <div class="cart-calculator">
                                        <h2>Cart totals</h2>
                                        <div class="cart-calculator__item">
                                            <div class="cart-calculator__item--head">
                                                <span>Subtotal</span>
                                            </div>
                                            <div class="cart-calculator__item--value">
                                                <asp:Label Text="0" ID="lblSubTotal" runat="server" />
                                            </div>
                                        </div>
                                        <div class="cart-calculator__item order-total">
                                            <div class="cart-calculator__item--head">
                                                <span>Text</span>
                                            </div>
                                            <div class="cart-calculator__item--value">
                                                <asp:Label Text="0" ID="lbltext" runat="server" />

                                            </div>
                                        </div>
                                         <div class="cart-calculator__item order-total">
                                            <div class="cart-calculator__item--head">
                                                <span>Discount</span>
                                            </div>
                                            <div class="cart-calculator__item--value">
                                                <asp:Label Text="0" ID="lblDiscount" runat="server" />

                                            </div>
                                        </div>
                                        <div class="cart-calculator__item order-total">
                                            <div class="cart-calculator__item--head">
                                                <span>FinalTotal</span>
                                            </div>
                                            <div class="cart-calculator__item--value">
                                                <asp:Label Text="0" ID="lblFinalTotal" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                    <a href="CheckOut.aspx" class="checkout-btn">Proceed to checkout</a>
                                </div>
                            </div>


                        </div>
                    </form>
                </div>
            </div>
        </div>
    </div>
    <!-- Cart Section End -->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJavaScript" runat="Server">
</asp:Content>

