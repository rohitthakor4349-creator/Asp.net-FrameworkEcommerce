<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VerifyOTP.aspx.cs" Inherits="Admin_VerifyOTP" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--     <style>
        body {
            font-family: 'Segoe UI', sans-serif;
            background: linear-gradient(to right, #4facfe, #00f2fe);
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        .otp-container {
            background: #fff;
            padding: 30px 40px;
            border-radius: 15px;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.1);
            width: 100%;
            max-width: 400px;
            text-align: center;
        }

        .otp-container h2 {
            margin-bottom: 20px;
            color: #333;
        }

        input[type="text"] {
            width: 100%;
            padding: 12px 15px;
            margin: 15px 0;
            border: 1px solid #ccc;
            border-radius: 8px;
            font-size: 16px;
        }

        .btn {
            background-color: #4facfe;
            color: white;
            border: none;
            padding: 12px 20px;
            border-radius: 8px;
            font-size: 16px;
            cursor: pointer;
            width: 100%;
            transition: background-color 0.3s;
        }

        .btn:hover {
            background-color: #00c2ff;
        }

        @media (max-width: 480px) {
            .otp-container {
                padding: 20px;
            }

            input[type="text"], .btn {
                font-size: 14px;
            }
        }
    </style>--%>

    <style type="text/css">
        body {
            font-family: 'Segoe UI', sans-serif;
            background: linear-gradient(to right, #4facfe, #00f2fe);
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        .otp-container {
            background: #fff;
            padding: 30px 40px;
            border-radius: 15px;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.1);
            width: 100%;
            max-width: 400px;
            text-align: center;
        }

            .otp-container h2 {
                margin-bottom: 20px;
                color: #333;
            }

        .otp-input-group {
            display: flex;
            justify-content: space-between;
            margin-bottom: 20px;
        }

        .otp-box {
            width: 45px;
            height: 50px;
            font-size: 24px;
            text-align: center;
            border: 1px solid #ccc;
            border-radius: 8px;
        }

        .btn {
            background-color: #4facfe;
            color: white;
            border: none;
            padding: 12px 20px;
            border-radius: 8px;
            font-size: 16px;
            cursor: pointer;
            width: 100%;
            transition: background-color 0.3s;
        }

            .btn:hover {
                background-color: #00c2ff;
            }

        @media (max-width: 480px) {
            .otp-container {
                padding: 20px;
            }

            .otp-box {
                width: 40px;
                height: 45px;
                font-size: 20px;
            }

            .btn {
                font-size: 14px;
            }
        }
    </style>

    <script type="text/javascript">
        function moveNext(current, nextFieldID) {
            var currentBox = document.getElementById(current);
            if (currentBox.value.length === 1) {
                var nextBox = document.getElementById(nextFieldID);
                if (nextBox) nextBox.focus();
            }
        }

        function getOtp() {
            var otp = "";
            for (var i = 1; i <= 6; i++) {
                otp += document.getElementById("txtOtp" + i).value;
            }
            document.getElementById('<%= hiddenOtp.ClientID %>').value = otp;
        }
    </script>
</head>
<body>
    <%--  <form id="form1" runat="server">
        <div class="otp-container">
            <h2>Verify OTP</h2>
            <asp:TextBox ID="txtOtp" runat="server" Placeholder="Enter OTP" CssClass="input-box" MaxLength="6"></asp:TextBox>
            <asp:Button ID="btnVerify" runat="server" Text="Verify" CssClass="btn" OnClick="btnVerify_Click" />
        </div>
    </form>--%>

    <form id="form1" runat="server" onsubmit="getOtp()">
        <div class="otp-container">
            <h2>Verify OTP</h2>

            <div class="otp-input-group">
                <asp:TextBox ID="txtOtp1" runat="server" MaxLength="1" CssClass="otp-box" onkeyup="moveNext('txtOtp1','txtOtp2')"></asp:TextBox>
                <asp:TextBox ID="txtOtp2" runat="server" MaxLength="1" CssClass="otp-box" onkeyup="moveNext('txtOtp2','txtOtp3')"></asp:TextBox>
                <asp:TextBox ID="txtOtp3" runat="server" MaxLength="1" CssClass="otp-box" onkeyup="moveNext('txtOtp3','txtOtp4')"></asp:TextBox>
                <asp:TextBox ID="txtOtp4" runat="server" MaxLength="1" CssClass="otp-box" onkeyup="moveNext('txtOtp4','txtOtp5')"></asp:TextBox>
                <asp:TextBox ID="txtOtp5" runat="server" MaxLength="1" CssClass="otp-box" onkeyup="moveNext('txtOtp5','txtOtp6')"></asp:TextBox>
                <asp:TextBox ID="txtOtp6" runat="server" MaxLength="1" CssClass="otp-box"></asp:TextBox>
            </div>

            <!-- Hidden TextBox to collect full OTP before submit -->
            <asp:TextBox ID="hiddenOtp" runat="server" CssClass="hidden" Style="display: none;"></asp:TextBox>

            <asp:Button ID="btnVerify" runat="server" Text="Verify" CssClass="btn" OnClick="btnVerify_Click" />
        </div>
    </form>
</body>
</html>
