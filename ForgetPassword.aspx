<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgetPassword.aspx.cs" Inherits="Sample.ForgetPassword" %>

<!DOCTYPE html>

<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Forgot Password</title>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" rel="stylesheet">
        <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://code.jquery.com/jquery-3.5.1.min.js"></script>
    <script src="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.bundle.min.js"></script>
   <script type="text/javascript">
       // Show confirmation modal
       function showConfirmationModal() {
           $('#confirmationModal').modal('show');
       }

       // Trigger backend process after confirmation
       function confirmAction() {
           $('#confirmationModal').modal('hide'); // Close the modal
           document.getElementById('<%= btnsendlink.ClientID %>').click(); // Trigger backend button click
       }
   </script>
        <script>
            function sendRequest() {
                // Disable the button to prevent multiple submissions
                const button = document.getElementById('btnsendlink');
                button.disabled = true;

                // Show the loading spinner
                const loading = document.getElementById('loading');
                loading.style.display = 'block';

                // Simulate backend processing
                setTimeout(() => {
                    // Re-enable the button and hide the spinner after processing
                    button.disabled = false;
                    loading.style.display = 'none';

                    // Display success message
                    alert('The link has been sent successfully!');
                }, 3000); // Simulate a 3-second processing delay
            }
</script>
    <style>
        /* Reset */
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        body, html {
            height: 100%;
            font-family: 'Arial', sans-serif;            
            color: #333;
            display: flex;
            justify-content: center;
            align-items: center;
            overflow: hidden;
        }

        /* Background animation */
        .background {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: linear-gradient(-45deg, #2a5298, #1e3c72, #4c6a92, #2c3e50);
            background-size: 400% 400%;
            animation: gradientMove 10s ease infinite;
            z-index: -1;
        }

        @keyframes gradientMove {
            0% { background-position: 0% 50%; }
            50% { background-position: 100% 50%; }
            100% { background-position: 0% 50%; }
        }

        /* Container for form */
        .form-container {
            background-color: white;
            padding: 40px;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.1);
            width: 400px;
            text-align: center;
            transition: transform 0.3s ease;
        }

        .form-container:hover {
            transform: scale(1.05);
        }

        .form-container h2 {
            font-size: 28px;
            margin-bottom: 20px;
            color: #1e3c72;
        }

        .form-container p {
            font-size: 14px;
            color: #666;
            margin-bottom: 30px;
        }

        .form-container input {
            width: 100%;
            padding: 15px;
            margin-bottom: 20px;
            border: 2px solid #ddd;
            border-radius: 8px;
            font-size: 16px;
            transition: all 0.3s ease;
        }

        .form-container input:focus {
            border-color: #1e3c72;
            outline: none;
            box-shadow: 0 0 10px rgba(30, 60, 114, 0.5);
        }

        .form-container button {
            width: 100%;
            padding: 15px;
            background-color: #1e3c72;
            color: white;
            border: none;
            border-radius: 8px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            transition: background-color 0.3s ease;
        }

        .form-container button:hover {
            background-color: #2a5298;
        }

        .form-container .back-link {
            margin-top: 15px;
            font-size: 14px;
        }

        .form-container .back-link a {
            color: #1e3c72;
            text-decoration: none;
            font-weight: bold;
        }

        .form-container .back-link a:hover {
            color: #2a5298;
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


        button:disabled {
            background-color: #cccccc;
            cursor: not-allowed;
        }

        .loading {
            display: none;
            margin-top: 20px;
        }

        .loading img {
            width: 50px;
            height: 50px;
        }

        .loading span {
            display: block;
            margin-top: 10px;
            font-size: 14px;
            color: #555;
        }

        .uppercase-input {
        text-transform: uppercase;
    }
    </style>
       
</head>
<body>

          <div class="modal fade" id="confirmationModal" tabindex="-1" role="dialog" aria-labelledby="confirmationModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="confirmationModalLabel">Confirm Action</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    Are you sure you want to proceed with this action?
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Cancel</button>
                    <button type="button" class="btn btn-primary" onclick="confirmAction()">Yes, Proceed</button>
                </div>
            </div>
        </div>
    </div>
    <!-- Background -->
    <div class="background"></div>


    <!-- Forgot Password Form -->
    <div class="form-container">
        <h2>Forgot Password?</h2>
        <p>Enter your username  below, and we'll send you a password reset link.</p>
        
        <!-- Form for Username and Email -->
        <form id="forgotPasswordForm" runat="server">
            <asp:Literal ID="alertLiteral" runat="server" Visible="false" />
             <asp:TextBox ID="txtusername"   autocomplete="off" 
                            class="form-control uppercase-input" placeholder="Username"  runat="server"  
                         ></asp:TextBox>
            

              <button type="button" class="submit-btn"   onclick="showConfirmationModal()">Send Reset Link</button>
  <asp:Button ID="btnsendlink" runat="server" Text="Submit Process"  onclick="btnsendlink_Click" style="display:none;" />
            <div id="loading" class="loading">
            <img src="https://i.gifer.com/ZZ5H.gif" alt="Loading...">
            <span>Processing your request, please wait...</span>
        </div>
        </form>

        <!-- Back to Login Link -->
        <div class="back-link">
            <a href="Default.aspx">Back to Login</a>
        </div>
    </div>

</body>
</html>