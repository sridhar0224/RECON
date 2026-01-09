<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="Sample.Error" %>


<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Error</title>
    <link href="https://fonts.googleapis.com/css2?family=Roboto:wght@400;500;700&display=swap" rel="stylesheet"> <!-- Google Font -->
    <style>
        /* Global reset and box-sizing */
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Roboto', sans-serif;
            background: #f4f7fc;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            padding: 20px;
            overflow: hidden;
        }

        .error-container {
            background: #ffffff;
            border-radius: 12px;
            padding: 50px 40px;
            width: 100%;
            max-width: 700px;
            box-shadow: 0 15px 40px rgba(0, 0, 0, 0.1);
            text-align: center;
            animation: slideIn 1s ease-out;
        }

        @keyframes slideIn {
            from {
                opacity: 0;
                transform: translateY(20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        h1 {
            font-size: 120px;
            font-weight: 700;
            color: #e74c3c;
            margin-bottom: 20px;
            animation: fadeInText 0.8s ease-out;
        }

        @keyframes fadeInText {
            from {
                opacity: 0;
            }
            to {
                opacity: 1;
            }
        }

        .error-type {
            font-size: 24px;
            font-weight: 500;
            color: #333;
            margin-bottom: 15px;
        }

        .error-message {
            font-size: 18px;
            color: #7f8c8d;
            line-height: 1.6;
            margin-bottom: 30px;
        }

        .error-details {
            font-size: 16px;
            color: #95a5a6;
            background-color: #f4f6f9;
            padding: 12px;
            border-radius: 8px;
            max-height: 200px;
            overflow-y: auto;
            margin-bottom: 30px;
            display: block;
            text-align: left;
        }

        .cta {
            margin-top: 30px;
        }

        .cta a {
            display: inline-block;
            background-color: #3498db;
            color: #ffffff;
            font-size: 18px;
            padding: 12px 30px;
            text-decoration: none;
            border-radius: 6px;
            font-weight: 500;
            transition: background-color 0.3s ease, transform 0.2s ease;
        }

        .cta a:hover {
            background-color: #2980b9;
            transform: translateY(-3px);
        }

        .cta a:active {
            transform: translateY(2px);
        }

        /* Responsive Design */
        @media (max-width: 600px) {
            .error-container {
                padding: 40px 30px;
                font-size: 16px;
            }

            h1 {
                font-size: 90px;
            }

            .error-type {
                font-size: 20px;
            }

            .error-message {
                font-size: 16px;
            }

            .cta a {
                font-size: 16px;
                padding: 12px 25px;
            }
        }
    </style>
</head>
<body>
    <div class="error-container">
        <h1>Oops!</h1>
        <div class="error-type">
            <%= ViewState["ErrorType"] %>
        </div>
        <div class="error-message">
            <%= ViewState["ErrorMessage"] %>
        </div>
        <div class="error-details">
            <%= ViewState["ErrorDetails"] %>
        </div>
        <div class="cta">
            <a href="/">Back to Homepage</a>
        </div>
    </div>
</body>
</html>
