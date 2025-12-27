<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BillOrderPrint.aspx.cs" Inherits="Client_BillOrderPrint" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order Bill</title>
    <style type="text/css">
        body {
            font-family: Arial, sans-serif;
            padding: 20px;
        }

        .bill-container {
            width: 700px;
            margin: auto;
            border: 1px solid #333;
            padding: 20px;
        }

        .header {
            text-align: center;
            margin-bottom: 30px;
        }

            .header h2 {
                margin: 0;
            }

        .details {
            margin-bottom: 20px;
        }

            .details table {
                width: 100%;
            }

            .details td {
                padding: 5px;
            }

        .item-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

            .item-table th,
            .item-table td {
                border: 1px solid #aaa;
                padding: 10px;
                text-align: center;
            }

        .total {
            margin-top: 20px;
            text-align: right;
            font-weight: bold;
        }

        .print-btn {
            text-align: center;
            margin-top: 30px;
        }

        .noprint {
            display: block;
        }

        @media print {
            .noprint {
                display: none;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="bill-container" id="invoice">
            <div class="header">
                <h2>Order Invoice</h2>
                <p><strong>Date:</strong> <%= DateTime.Now.ToString("dd/MM/yyyy") %></p>
            </div>

            <div class="details">
                <table>
                    <tr>
                        <td><strong>Order ID:</strong>
                            <asp:Label ID="lblOrderId" runat="server" /></td>
                        <td><strong>Customer Name:</strong>
                            <asp:Label ID="lblCustomerName" runat="server" /></td>
                    </tr>
                    <tr>
                        <td><strong>Mobile:</strong>
                            <asp:Label ID="lblMobile" runat="server" /></td>
                        <td><strong>Email:</strong>
                            <asp:Label ID="lblEmail" runat="server" /></td>
                    </tr>
                </table>
            </div>

            <asp:Repeater ID="rptOrderItems" runat="server">
                <HeaderTemplate>
                    <table class="item-table">
                        <thead>
                            <tr>
                                <th>Product Name</th>
                                <th>Price</th>
                                <th>Qty</th>
                                <th>Total</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("ProductName") %></td>
                        <td>₹ <%# Eval("ProductPrice") %></td>
                        <td><%# Eval("Quantity") %></td>
                        <td>₹ <%# Eval("Total") %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>

                <div class="total">
                Grand Total: ₹
                <asp:Label ID="lblGrandTotal" runat="server" />
            </div>

            <div class="print-btn noprint">
                <button type="button" onclick="window.print();">🖨️ Print Bill</button>
                <button type="button" onclick="DownloadBill()">DownloadBill</button>

                <!-- Include Libraries -->
                <script src="https://cdnjs.cloudflare.com/ajax/libs/html2canvas/1.4.1/html2canvas.min.js"></script>
                <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js"></script>

                <!-- Script -->
                <script>
                    function DownloadBill() {
                        const { jsPDF } = window.jspdf;

                 
                    const invoiceElement = document.getElementById("invoice");

                    html2canvas(invoiceElement).then(canvas => {
                        const imgData = canvas.toDataURL("image/png");

                    const pdf = new jsPDF("p", "mm", "a4");
                    const pdfWidth = pdf.internal.pageSize.getWidth();
                    const pdfHeight = pdf.internal.pageSize.getHeight();

                    const imgProps = pdf.getImageProperties(imgData);
                    const imgHeight = (imgProps.height * pdfWidth) / imgProps.width;

                    pdf.addImage(imgData, 'PNG', 0, 0, pdfWidth, imgHeight);
                    pdf.save("Order_Invoice.pdf");
                    });
                    }
                    
                </script>



            </div>
        </div>
    </form>
</body>
</html>
