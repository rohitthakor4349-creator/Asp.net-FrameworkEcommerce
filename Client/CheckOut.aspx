<%@ Page Title="" Language="C#" MasterPageFile="~/Client/ClientMaster.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="CheckOut.aspx.cs" Inherits="Client_CheckOut" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPage" runat="Server">
    <!-- Breadcrumb Section Start -->
    <div class="breadcrumb-section section bg-image mt-170" data-bg="./assets/images/bg/bg-title-shop.jpg" style="background-image: url(&quot;./assets/images/bg/bg-title-shop.jpg&quot;);">
        <div class="container">
            <div class="row">
                <div class="col">

                    <div class="breadcrumb-title text-center">
                        <h1>Checkout</h1>
                        <ul class="page-breadcrumb">
                            <li><a href="index.html">Home</a></li>
                            <li>Checkout</li>
                        </ul>
                    </div>

                </div>
            </div>
        </div>
    </div>
    <!-- Breadcrumb Section End -->
    <!-- Checkout Section Start -->
    <div class="checkout-section section pt-100 pt-lg-80 pt-md-70 pt-sm-60 pt-xs-50 pb-95 pb-lg-75 pb-md-65 pb-sm-60 pb-xs-50">
        <div class="container">
            <div class="customer-zone mb-20">
                <p class="cart-page-title">Have a coupon? <a class="checkout-click3" href="#">Click here to enter your code</a></p>
                <div class="checkout-login-info3">
                    <form action="#">
                        <input type="text" placeholder="Coupon code">
                        <input type="submit" value="Apply Coupon">
                    </form>
                </div>
            </div>
            <div class="checkout-wrap">
                <div class="row">
                    <div class="col-xl-7 col-lg-6">
                        <div class="billing-info-wrap mr-130">

                            <h3>Check Out
                            <asp:LinkButton Text="+ Add a New address" ID="btnAddres" OnClick="btnAddres_Click" CssClass="btn float-end " runat="server" />

                            </h3>

                            <asp:Panel ID="panelAddress" Visible="false" runat="server">
                                <asp:Repeater ID="rptShipping" runat="server">
                                    <ItemTemplate>
                                        <div class="row mb-5">
                                            <div class="card">

                                                <div class="card-title mt-3">
                                                    <h3>Manage Address
                                                        <%--<asp:Button Text="Move Page" ID="btnMove"  CssClass="float-end ms-3 bg-primary text-light border-0 btn" runat="server" />--%>
                                                        <a class="float-end ms-3 bg-primary text-light border-0 btn" id="btnMove" href='CheckOut.aspx?ShippingID=<%#Eval("ShippingId") %>'>Move Order</a>     &nbsp; &nbsp;
                                                           <a class="float-end bg-primary text-light border-0 btn" href='CheckOut.aspx?EditShipping=<%#Eval("ShippingId") %>'>Edit</a>

                                                    </h3>

                                                </div>
                                                <div class="card-body">

                                                    <p><%#Eval("Name") %></p>
                                                    <span><%#Eval("Mobile") %></span>
                                                    <p><%#Eval("Address") %></p>
                                                    <p><%#Eval("LandMark") %></p>
                                                    <span><%#Eval("Pincode") %></span>
                                                    <p><%#Eval("CountryName") %></p>
                                                    <p><%#Eval("StateName") %></p>
                                                    <p><%#Eval("CityName") %></p>



                                                </div>


                                            </div>

                                        </div>

                                    </ItemTemplate>


                                </asp:Repeater>

                            </asp:Panel>

                            <asp:Panel ID="panelShippingform" Visible="false" runat="server">
                                <div class="row">
                                    <div class="card">
                                        <div class="col-lg-12">
                                            <div class="billing-info mb-20">
                                                <label>Name<abbr class="required" title="required">*</abbr></label>
                                                <asp:TextBox ID="txtName" Height="50px" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-lg-12">
                                            <div class="billing-info mb-20">
                                                <label>Mobile<abbr class="required" title="required">*</abbr></label>
                                                <asp:TextBox ID="txtMobile" Height="50px" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-lg-12">
                                            <div class="billing-info mb-20">
                                                <label>AlternateMobile<abbr class="required" title="required">*</abbr></label>
                                                <asp:TextBox ID="txtAltMobile" Height="50px" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-lg-12 ">
                                            <div class="billing-info mb-20">
                                                <label>Address<abbr class="required" title="required">*</abbr></label>
                                                <asp:TextBox ID="txtAdress" Height="60px" runat="server" />

                                            </div>
                                        </div>
                                        <div class="col-lg-12 col-md-12">
                                            <div class="billing-info mb-20">
                                                <label>Locality<abbr class="required" title="required">*</abbr></label>
                                                <asp:TextBox ID="txtLocality" Height="50px" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-lg-12 col-md-12">
                                            <div class="billing-info mb-20">
                                                <label>LandMark<abbr class="required" title="required">*</abbr></label>
                                                <asp:TextBox ID="txtLandmark" Height="50px" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-lg-12 col-md-12">
                                            <div class="billing-info mb-20">
                                                <label>Pincode<abbr class="required" title="required">*</abbr></label>
                                                <asp:TextBox ID="txtPincode" Height="50px" runat="server" />
                                            </div>
                                        </div>
                                        <div class="row">

                                            <div class="col-lg-4 col-md-4">
                                                <div class="billing-info mb-20">
                                                    <label>
                                                        County 
                                        <abbr class="required" title="required">*</abbr></label>
                                                    <asp:DropDownList ID="DropCountry" AutoPostBack="true" OnSelectedIndexChanged="DropCountry_SelectedIndexChanged" Height="50px" runat="server">
                                                        <asp:ListItem Value="0">---Select Country---</asp:ListItem>

                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-lg-4 col-md-4">
                                                <div class="billing-info mb-20">
                                                    <label>State<abbr class="required" title="required">*</abbr></label>
                                                    <asp:DropDownList ID="DropState" AutoPostBack="true" OnSelectedIndexChanged="DropState_SelectedIndexChanged" Height="50px" runat="server">
                                                        <asp:ListItem Value="0">---Select State---</asp:ListItem>

                                                    </asp:DropDownList>

                                                </div>
                                            </div>
                                            <div class="col-lg-4 col-md-4">
                                                <div class="billing-info mb-20">
                                                    <label>City<abbr class="required" title="required">*</abbr></label>
                                                    <asp:DropDownList ID="DropCity" Height="50px" runat="server">
                                                        <asp:ListItem Value="0">---Select City---</asp:ListItem>

                                                    </asp:DropDownList>

                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-lg-12 ">
                                            <div class="billing-info mb-20">
                                                <label>Addresstype<abbr class="required" title="required">*</abbr></label>
                                                <asp:DropDownList ID="DropAddtype" Height="50px" Width="100%" runat="server">
                                                    <asp:ListItem Value="0">---Select Addresstype---</asp:ListItem>
                                                    <asp:ListItem Value="Home">Home</asp:ListItem>
                                                    <asp:ListItem Value="Office">Office</asp:ListItem>


                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <asp:Button Text="Shipping Now" CssClass="btn btn-primary" OnClick="btnShipping_Click" ID="btnShipping" runat="server" />
                                        </div>

                                    </div>

                                </div>

                            </asp:Panel>
                        </div>
                        <%-- <div class="checkout-account mb-25">
                                <input class="checkout-toggle2" type="checkbox">
                                <span>Create an account?</span>
                            </div>
                            <div class="checkout-account-toggle open-toggle2 mb-30">
                                <label>Email Address</label>
                                <input placeholder="Password" type="password">
                            </div>
                            <div class="checkout-account mt-25">
                                <input class="checkout-toggle" type="checkbox">
                                <span>Ship to a different address?</span>
                            </div>
                            <div class="different-address open-toggle mt-30">
                                <div class="row">
                                    <div class="col-lg-6 col-md-6">
                                        <div class="billing-info mb-20">
                                            <label>First Name</label>
                                            <input type="text">
                                        </div>
                                    </div>
                                    <div class="col-lg-6 col-md-6">
                                        <div class="billing-info mb-20">
                                            <label>Last Name</label>
                                            <input type="text">
                                        </div>
                                    </div>
                                    <div class="col-lg-12">
                                        <div class="billing-info mb-20">
                                            <label>Company Name</label>
                                            <input type="text">
                                        </div>
                                    </div>
                                    <div class="col-lg-12">
                                        <div class="billing-select mb-20">
                                            <label>Country</label>
                                            <select class="nice-select wide" style="display: none;">
                                                <option>Select a country</option>
                                                <option>Azerbaijan</option>
                                                <option>Bahamas</option>
                                                <option>Bahrain</option>
                                                <option>Bangladesh</option>
                                                <option>Barbados</option>
                                            </select><div class="nice-select wide" tabindex="0">
                                                <span class="current">Select a country</span><ul class="list">
                                                    <li data-value="Select a country" class="option selected">Select a country</li>
                                                    <li data-value="Azerbaijan" class="option">Azerbaijan</li>
                                                    <li data-value="Bahamas" class="option">Bahamas</li>
                                                    <li data-value="Bahrain" class="option">Bahrain</li>
                                                    <li data-value="Bangladesh" class="option">Bangladesh</li>
                                                    <li data-value="Barbados" class="option">Barbados</li>
                                                </ul>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-lg-12">
                                        <div class="billing-info mb-20">
                                            <label>Street Address</label>
                                            <input class="billing-address" placeholder="House number and street name" type="text">
                                            <input placeholder="Apartment, suite, unit etc." type="text">
                                        </div>
                                    </div>
                                    <div class="col-lg-12">
                                        <div class="billing-info mb-20">
                                            <label>Town / City</label>
                                            <input type="text">
                                        </div>
                                    </div>
                                    <div class="col-lg-6 col-md-6">
                                        <div class="billing-info mb-20">
                                            <label>State / County</label>
                                            <input type="text">
                                        </div>
                                    </div>
                                   

                                </div>
                            </div>--%>
                        <%--  <div class="additional-info-wrap">
                                <label>Order notes</label>
                                <textarea placeholder="Notes about your order, e.g. special notes for delivery. " name="message"></textarea>
                            </div>--%>
                    </div>
                    <div class="col-xl-5 col-lg-6">
                        <div class="your-order-area">
                            <h3>Your order</h3>
                            <div class="your-order-wrap gray-bg-4">

                                <div class="your-order-info-wrap">
                                    <div class="your-order-info">
                                        <ul>
                                            <li class="text-dark">Product <span>Total</span></li>
                                        </ul>
                                    </div>
                                    <asp:Repeater ID="rptorder" runat="server">
                                        <ItemTemplate>
                                            <div class="your-order-middle">

                                                <ul>
                                                    <li><%#Eval("ProductName") %> X <%#Eval("Qty") %> <span><%#Eval("ProductPrice") %> </span></li>
                                                    <%--<li>Product Name X 1 <span>$329 </span></li>--%>
                                                </ul>
                                            </div>

                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <div class="your-order-info order-subtotal">
                                        <ul>
                                            <li>Subtotal <span>
                                                <asp:Label Text="0" ID="lblSubTotal" runat="server" /></span></li>
                                        </ul>
                                    </div>
                                    <div class="your-order-info order-shipping">
                                        <ul>
                                            <li>Shipping
                                                <p>
                                                    Enter your full address to see shipping
                                                    <br>
                                                    costs.
                                                </p>
                                            </li>
                                        </ul>
                                    </div>
                                    <div class="your-order-info order-total">
                                        <ul>
                                            <li>Total Qty <span>
                                                <asp:Label Text="0" ID="lblTotalQty" runat="server" /></span></li>
                                        </ul>
                                    </div>
                                </div>


                             
                       
                                <div class="payment-method">
                                    <asp:DropDownList ID="DropPaymentType"  Width="100%" Height="50px" runat="server">
                                        <asp:ListItem Text="Select Payment Type" Value="" />
                                        <asp:ListItem Text="Cash on Delivery" Value="COD" />
                                        <asp:ListItem Text="Online Payment" Value="Online" />
                                        <asp:ListItem Text="UPI" Value="UPI" />
                                        <asp:ListItem Text="Card (Debit/Credit)" Value="Card" />
                                        <asp:ListItem Text="Net Banking" Value="NetBanking" />
                                        <asp:ListItem Text="Wallet" Value="Wallet" />
                                        <asp:ListItem Text="EMI" Value="EMI" />
                                    </asp:DropDownList>

                                </div>

                            </div>
                            <div class="Place-order text-center mt-70">
                                <%--<a href="#">Place Order</a>--%>
                                <asp:Button Text="place Order" CssClass="btn" ID="btnOrder" OnClick="btnOrder_Click" runat="server" />
                                <asp:Label Text="0" ID="lblOrderId" runat="server" />
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
    </div>
    <!-- Checkout Section End -->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJavaScript" runat="Server">
</asp:Content>

