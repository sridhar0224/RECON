<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="Sample.ChangePassword" %>

<!DOCTYPE html>
<html lang="en">
<head>
<link href="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.min.css" rel="stylesheet">
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Change Password</title>
    <link rel="stylesheet" type="text/css" href="styles.css" />

    <style type="text/css">
     /* General Styles */
/* General Styles */
/* General Styles */
/* General Styles */
/* General Styles */
body {
    font-family: 'Helvetica Neue', Arial, sans-serif;
    background-color: #f7f9fc;
    margin: 0;
    padding: 0;
    display: flex;
    justify-content: center;
    align-items: center;
    height: 100vh;
    color: #333;
}

/* Container Styling */
.container {
    width: 400px;
    background-color: #ffffff;
    padding: 40px;
    border-radius: 12px;
    box-shadow: 0 15px 30px rgba(0, 0, 0, 0.1);
    text-align: center;
    position: relative;
    overflow: hidden;
    border-top: 8px solid #3498db;
}

/* Header */
h2 {
    font-size: 32px;
    font-weight: 700;
    color: #2c3e50;
    margin-bottom: 20px;
    text-transform: uppercase;
    letter-spacing: 1px;
}

/* Form Group */
.form-group {
    margin-bottom: 20px;
    text-align: left;
}

/* Label */
label {
    font-size: 14px;
    font-weight: 500;
    margin-bottom: 8px;
    color: #7f8c8d;
}

/* Input Fields */
.form-control {
    width: 100%;
    padding: 14px 18px;
    border: 1px solid #dfe4ea;
    border-radius: 8px;
    font-size: 16px;
    background-color: #f8f9fa;
    transition: all 0.3s ease;
    box-shadow: inset 0 2px 5px rgba(0, 0, 0, 0.1);
}

.form-control:focus {
    border-color: #3498db;
    outline: none;
    background-color: #ffffff;
    box-shadow: 0 0 8px rgba(52, 152, 219, 0.2);
}

/* Button */
.btn {
    background-color: #3498db;
    color: #ffffff;
    border: none;
    padding: 14px 25px;
    border-radius: 8px;
    font-size: 16px;
    font-weight: 600;
    cursor: pointer;
    width: 100%;
    transition: all 0.3s ease;
    letter-spacing: 1px;
    text-transform: uppercase;
}

.btn:hover {
    background-color: #2980b9;
    box-shadow: 0 6px 15px rgba(0, 0, 0, 0.1);
    transform: translateY(-3px);
}

.btn:active {
    background-color: #1d6fa5;
    transform: translateY(0);
}

/* Decorative Bar */
.container::before {
    content: "";
    width: 60px;
    height: 5px;
    background-color: #3498db;
    margin: 0 auto;
    display: block;
    border-radius: 10px;
    margin-bottom: 25px;
}

/* Background Overlay */
.container::after {
    content: "";
    position: absolute;
    top: -20%;
    left: -20%;
    width: 200%;
    height: 200%;
    background: radial-gradient(circle, rgba(52, 152, 219, 0.15), transparent 70%);
    z-index: -1;
    animation: rotatePattern 30s infinite linear;
}

/* Animations */
@keyframes rotatePattern {
    from {
        transform: rotate(0deg);
    }
    to {
        transform: rotate(360deg);
    }
}

/* Responsive Design */
@media (max-width: 480px) {
    .container {
        width: 85%;
        padding: 25px;
    }

    h2 {
        font-size: 28px;
    }
}

                /* Success Alert Style */
.alert-success {
    background: linear-gradient(145deg, #6fca6f, #4caf50);
    color: white;
}

/* Error Alert Style */
.alert-danger {
    background: linear-gradient(145deg, #f44336, #e53935);
    color: white;
}

/* Warning Alert Style */
.alert-warning {
    background: linear-gradient(145deg, #ffeb3b, #ff9800);
    color: black;
}

/* Info Alert Style */
.alert-info {
    background: linear-gradient(145deg, #03a9f4, #0288d1);
    color: white;
}


    </style>
</head>
<body>
    <div class="container">
        <h2>Change Password</h2>

        <form id="changePasswordForm" runat="server">
            <div class="form-group">
                 <asp:Literal ID="alertLiteral" runat="server" Visible="false" />
                <label for="currentPassword">Current Password:</label>
                <asp:TextBox ID="txtCurrentPassword" runat="server" AutoCompleteType="Disabled" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="newPassword">New Password:</label>
                <asp:TextBox ID="txtNewPassword" runat="server" AutoCompleteType="Disabled" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="confirmPassword">Confirm Password:</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server" AutoCompleteType="Disabled" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>
            <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" OnClick="btnChangePassword_Click" CssClass="btn btn-primary"  />
        </form>
    </div>
</body>
</html>
