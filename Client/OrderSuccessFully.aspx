<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMaster.master" AutoEventWireup="true"
    CodeFile="OrderSuccessFully.aspx.cs" Inherits="Client_OrderSuccessFully" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPage" runat="Server">

    <!-- Breadcrumb Section Start -->
    <div class="breadcrumb-section section bg-image mt-170" data-bg="./assets/images/bg/bg-title-shop.jpg"
        style="background-image: url(&quot;./assets/images/bg/bg-title-shop.jpg&quot;);">
        <div class="container">
            <div class="row">
                <div class="col">

                    <div class="breadcrumb-title text-center">
                        <h1>Order SuccessFully</h1>
                        <ul class="page-breadcrumb">
                            <li><a href="index.html">Home</a></li>
                            <li>Order SuccessFully</li>
                        </ul>
                    </div>

                </div>
            </div>
        </div>
    </div>
    <!-- Breadcrumb Section End -->
    <%-- SuccessFully Order --%>
    <div class="container ">
        <div class="row justify-content-center">
            <div class="col">

                <div class="breadcrumb-title text-center">
                    <div class="success-container mx-100">
                        <div class="success-icon">✅</div>
                        <div class="success-title">Order Placed Successfully!</div>
                        <div class="success-message">
                            Thank you for your purchase. Your order has been
                                    successfully processed.
                        </div>
                        <a href="Home.aspx" class="btn-home">Back to Home</a>
                    </div>
                </div>

            </div>
        </div>
    </div>

    <%-- SuccessFully Order End--%>
    <div class="container">

        <div class="row">
            <div class="col-12 col-sm-12 col-md-12 col-lg-8">
                <div class="card">

                    <div class="table-content table-responsive">
                        <table class="table text-center">
                            <thead>
                                <tr>

                                    <th>Image</th>
                                    <th class="text-left">Product</th>
                                    <th>Quantity</th>
                                    <th>Price</th>
                                    <th>Total</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rtpOrderSummary" runat="server">
                                    <ItemTemplate>

                                        <tr>
                                            <td class="product-thumbnail text-left">
                                                <%--<img src="assets/images/product/product03.jpg"
                                                                alt="Product Thumnail">--%>
                                                <asp:Image ImageUrl='<%#Eval("Photo") %>'
                                                    runat="server" />
                                            </td>
                                            <td class="product-name text-left wide-column">
                                                <h3>
                                                    <a href="product-details.html">
                                                        <%#Eval("ProductName") %>
                                                    </a>

                                                </h3>
                                            </td>

                                            <td class="product-quantity ">


                                                <%--<asp:TextBox type="number" class="quantity-input"
                                                                ID="txtqty" value='<%#Eval("Qty") %>'
                                                                runat="server" />--%>
                                                <asp:Label Text='<%#Eval("Quantity") %>' ID="lblqty"
                                                    runat="server" />




                                            </td>
                                            <td class="product-price">
                                                <span class="product-price-wrapper">
                                                    <span id="Price" class="money" runat="server">
                                                        <%#Eval("ProductPrice") %>
                                                    </span>
                                                </span>
                                            </td>

                                            <td class="product-total-price">
                                                <span class="product-price-wrapper">
                                                    <span class="money">
                                                        <%#Eval("Total") %>
                                                    </span>
                                                </span>
                                            </td>
                                        </tr>

                                    </ItemTemplate>
                                </asp:Repeater>

                            </tbody>
                        </table>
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
                    </div>
                </div>

            </div>



            <div class="col-12 col-sm-12 col-md-12 col-lg-4">


                <div class="row mb-5">
                    <div class="card">

                        <div class="card-title mt-3">
                            <h3>Manage Address </h3>

                        </div>
                        <div class="card-body">

                            <asp:Label Text="0" ID="lblName" runat="server" />
                            <asp:Label Text="0" ID="lblPincode" runat="server" />
                            <asp:Label Text="0" ID="lblAddress" runat="server" />
                            <asp:Label Text="0" ID="lbllandmark" runat="server" />
                            <asp:Label Text="0" ID="lblMobile" runat="server" />


                        </div>
                    </div>


                    <div class="card mt-5">
                        <asp:Repeater ID="rtppaymentType" runat="server">
                            <ItemTemplate>
                                <div class="card-title">
                                    <h3>PAYMENT METHOD</h3>
                                </div>
                                <div class="card-body">
                                    <asp:Label Text='<%#Eval("PaymentType") %>' runat="server" />


                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                    </div>

                    <div class="card mt-5">
                        <asp:Repeater ID="rtporderDetail" runat="server">
                            <ItemTemplate>
                                <div class="card-title">
                                    <h3>ORDER DETAIL</h3>
                                </div>
                                <div class="card-body">
                                    <p>
                                        order ID:<span>
                                            <%#Eval("BillNo") %>
                                        </span>
                                    </p>
                                    <p>
                                        Order Date:<span>
                                            <%#Eval("Entrydate") %>
                                        </span>
                                    </p>
                            </ItemTemplate>
                        </asp:Repeater>
                        <p>
                            Order Total:<span>
                                <asp:Label Text="0" ID="lblOrderTotal" runat="server" />
                            </span>
                        </p>
                    </div>
                </div>

            </div>

            <%--<asp:Button Text="Print Order" ID="btnPrintOrder" CssClass="btn" runat="server" />--%>
            <button id="btnPrintOrder" class="btn" onclick="OpenNewWindow()">Print Order</button>

            <script type="">




                function OpenNewWindow() {

                    var qs = new URLSearchParams(window.location.search);
                    if (qs.has("OrderId") == true) {
                        var lid = qs.get("OrderId");
                    }

                    var width = 900;
                    var height = 900;
                    var left = (screen.width - width) / 2;
                    var top = (screen.height - height) / 2;

                    window.open("BillOrderPrint.aspx?OrderDetaileId=" + lid, "",
                        "width=" + width + ",height=" + height + ",top=" + top + ",left=" + left);



                }
            </script>



        </div>


    </div>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJavaScript" runat="Server">
</asp:Content>
