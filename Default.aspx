<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Sample.Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<!DOCTYPE html>
<!-- Created By CodingNepal -->
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>RECON</title>
    <style>
        /* Global Reset */
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body, html {
            height: 100%;
            font-family: 'Arial', sans-serif;          
            color: #fff;
            display: flex;
            justify-content: center;
            align-items: center;
            overflow: hidden;
        }

        /* Animated Background */
        .background-animation {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: linear-gradient(-45deg, #1e3c72, #2a5298, #4c6a92, #2c3e50);
            background-size: 400% 400%;
            animation: gradientAnimation 15s ease infinite;
            z-index: -1;
        }

        @keyframes gradientAnimation {
            0% {
                background-position: 0% 50%;
            }
            50% {
                background-position: 100% 50%;
            }
            100% {
                background-position: 0% 50%;
            }
        }

        /* Floating Particles */
        .particle {
            position: absolute;
            width: 10px;
            height: 10px;
            background-color: rgba(255, 255, 255, 0.7);
            border-radius: 50%;
            animation: floatParticles 15s ease-in-out infinite;
        }

        @keyframes floatParticles {
            0% {
                transform: translateY(0) translateX(0);
            }
            25% {
                transform: translateY(-50px) translateX(30px);
            }
            50% {
                transform: translateY(0) translateX(60px);
            }
            75% {
                transform: translateY(-50px) translateX(90px);
            }
            100% {
                transform: translateY(0) translateX(120px);
            }
        }

        /* Random Particle Animation */
        .particle:nth-child(1) { top: 10%; left: 5%; width: 8px; height: 8px; animation-duration: 12s; }
        .particle:nth-child(2) { top: 20%; left: 30%; width: 12px; height: 12px; animation-duration: 15s; }
        .particle:nth-child(3) { top: 50%; left: 60%; width: 6px; height: 6px; animation-duration: 10s; }
        .particle:nth-child(4) { top: 70%; left: 75%; width: 14px; height: 14px; animation-duration: 18s; }
        .particle:nth-child(5) { top: 90%; left: 90%; width: 10px; height: 10px; animation-duration: 14s; }

        /* Login Form */
        .login-container {
            position: relative;
            background: rgba(255, 255, 255, 0.8);
            width: 400px;
            padding: 40px;
            border-radius: 12px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.3);
            text-align: center;
            opacity: 0;
            animation: fadeIn 1s ease-in-out forwards;
        }

        @keyframes fadeIn {
            0% { opacity: 0; transform: translateY(-50px); }
            100% { opacity: 1; transform: translateY(0); }
        }

        .login-container h1 {
            font-size: 30px;
            color: #1e3c72;
            margin-bottom: 10px;
            animation: fadeInText 1s ease-out forwards;
        }

        .login-container p {
            font-size: 16px;
            color: #555;
            margin-bottom: 25px;
            animation: fadeInText 1s ease-out 0.5s forwards;
        }

        @keyframes fadeInText {
            0% { opacity: 0; transform: translateY(10px); }
            100% { opacity: 1; transform: translateY(0); }
        }

        .form-control {
            width: 100%;
            padding: 12px;
            margin-bottom: 18px;
            border-radius: 8px;
            border: 1px solid #ddd;
            font-size: 16px;
            transition: border-color 0.3s ease;
            animation: fadeInField 1s ease-out 1s forwards;
        }

        @keyframes fadeInField {
            0% { opacity: 0; transform: translateY(10px); }
            100% { opacity: 1; transform: translateY(0); }
        }

        .form-control:focus {
            border-color: #1e3c72;
            outline: none;
        }

        .btn-login {
            width: 100%;
            padding: 12px;
            background-color: #1e3c72;
            color: white;
            border: none;
            font-size: 16px;
            font-weight: bold;
            border-radius: 8px;
            cursor: pointer;
            transition: background-color 0.3s ease;
            animation: fadeInButton 1s ease-out 1.5s forwards;
        }

        @keyframes fadeInButton {
            0% { opacity: 0; transform: translateY(10px); }
            100% { opacity: 1; transform: translateY(0); }
        }

        .btn-login:hover {
            background-color: #2a5298;
        }

        .forgot-password {
            margin-top: 15px;
            font-size: 14px;
        }

        .forgot-password a {
            color: #1e3c72;
            text-decoration: none;
        }

        .forgot-password a:hover {
            color: #2a5298;
        }

        /* Responsive Design */
        @media (max-width: 480px) {
            .login-container {
                width: 90%;
                padding: 20px;
            }

            .login-container h1 {
                font-size: 24px;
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
.uppercase-input {
        text-transform: uppercase;
    }

    </style>

</head>
<body>
    <!-- Animated Background -->
    <div class="background-animation"></div>

    <!-- Floating Particles -->
    <div class="particle"></div>
    <div class="particle"></div>
    <div class="particle"></div>
    <div class="particle"></div>
    <div class="particle"></div>

    <!-- Login Form -->
    <div class="login-container">
        <h1>NexRECON</h1>
        <p>The Enterprise Reconciliation Hub</p>
        <form runat="server">
            <!-- Username -->
            <asp:Literal ID="alertLiteral" runat="server" Visible="false" />
            <asp:TextBox ID="txtusername"   autocomplete="off" 
                                       class="form-control uppercase-input" placeholder="Username"   runat="server" 
                                    ></asp:TextBox>
 
            <asp:TextBox ID="txtpassword"  autocomplete="off"
                           class="form-control" placeholder="PASSWORD"  TextMode="Password"  runat="server" 
                        ></asp:TextBox>
            <!-- Password -->
           

        

            <!-- Login Button -->
            <asp:Button ID="btnLogin" runat="server" Text="Login" TabIndex="6"  class="btn-login"
                                                        onclick="btnLogin_Click" ></asp:Button>
            

            <!-- Forgot Password -->
            <div class="forgot-password">
                <a href="ForgetPassword.aspx">Forgot your password?</a>
            </div>
        </form>
    </div>
</body>
</html>