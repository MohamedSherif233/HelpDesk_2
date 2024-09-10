<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="HelpDesk_v1.Login" %>


<script type="text/javascript">
        function onTextBoxFocus(s, e) {
            var textBox = s;
            if (textBox.GetText() === 'Username') {
                textBox.SetText('');
                textBox.SetStyle('color', 'black'); 
            }
        }

        function onTextBoxLostFocus(s, e) {
            var textBox = s;
            if (textBox.GetText() === '') {
                textBox.SetText('Username');
                textBox.SetStyle('color', 'gray'); 
            }
        }

        var textBox = ASPxClientControl.GetControlCollection().GetByName('txtUsername');
        if (textBox.GetText() === '') {
            textBox.SetText('Username');
            textBox.SetStyle('color', 'gray'); 
        }

</script>
    <style>
        @import url('https://fonts.googleapis.com/css?family=Poppins');

        /* BASIC */

/*        html {
            background-color: #56baed;
        }*/

        body {
            font-family: "Poppins", sans-serif;
            height: 100vh;
            background-color: lightseagreen;
        }

        a {
            color: #92badd;
            display: inline-block;
            text-decoration: none;
            font-weight: 400;
        }

        h2 {
            text-align: center;
            font-size: 16px;
            font-weight: 600;
            text-transform: uppercase;
            display: inline-block;
            margin: 40px 8px 10px 8px;
            color: #cccccc;
        }



        /* STRUCTURE */

        .wrapper {
            display: flex;
            align-items: center;
            flex-direction: column;
            justify-content: center;
            width: 100%;
            min-height: 100%;
            padding: 20px;
        }

        #formContent {
            -webkit-border-radius: 10px 10px 10px 10px;
            border-radius: 10px 10px 10px 10px;
            background: #fff;
            padding: 30px;
            width: 90%;
            max-width: 450px;
            position: relative;
            padding: 0px;
            -webkit-box-shadow: 0 30px 60px 0 rgba(0,0,0,0.3);
            box-shadow: 0 30px 60px 0 rgba(0,0,0,0.3);
            text-align: center;
        }

        #formFooter {
            background-color: #f6f6f6;
            border-top: 1px solid #dce8f1;
            padding: 25px;
            text-align: center;
            -webkit-border-radius: 0 0 10px 10px;
            border-radius: 0 0 10px 10px;
        }



        /* TABS */

        h2.inactive {
            color: #cccccc;
        }

        h2.active {
            color: #0d0d0d;
            border-bottom: 2px solid #5fbae9;
        }



        /* FORM TYPOGRAPHY*/

        input[type=button], input[type=submit], input[type=reset] {
            background-color: #56baed;
            border: none;
            color: white;
            padding: 15px 80px;
            text-align: center;
            text-decoration: none;
            display: inline-block;
            text-transform: uppercase;
            font-size: 13px;
            -webkit-box-shadow: 0 10px 30px 0 rgba(95,186,233,0.4);
            box-shadow: 0 10px 30px 0 rgba(95,186,233,0.4);
            -webkit-border-radius: 5px 5px 5px 5px;
            border-radius: 5px 5px 5px 5px;
            margin: 5px 20px 40px 20px;
            -webkit-transition: all 0.3s ease-in-out;
            -moz-transition: all 0.3s ease-in-out;
            -ms-transition: all 0.3s ease-in-out;
            -o-transition: all 0.3s ease-in-out;
            transition: all 0.3s ease-in-out;
        }

            input[type=button]:hover, input[type=submit]:hover, input[type=reset]:hover {
                background-color: #39ace7;
            }

            input[type=button]:active, input[type=submit]:active, input[type=reset]:active {
                -moz-transform: scale(0.95);
                -webkit-transform: scale(0.95);
                -o-transform: scale(0.95);
                -ms-transform: scale(0.95);
                transform: scale(0.95);
            }

        input[type=text] {
            background-color: #f6f6f6;
            border: none;
            color: #0d0d0d;
            padding: 15px 32px;
            text-align: center;
            text-decoration: none;
            display: inline-block;
            font-size: 16px;
            margin: 5px;
            width: 85%;
            border: 2px solid #f6f6f6;
            -webkit-transition: all 0.5s ease-in-out;
            -moz-transition: all 0.5s ease-in-out;
            -ms-transition: all 0.5s ease-in-out;
            -o-transition: all 0.5s ease-in-out;
            transition: all 0.5s ease-in-out;
            -webkit-border-radius: 5px 5px 5px 5px;
            border-radius: 5px 5px 5px 5px;
        }

            input[type=text]:focus {
                background-color: #fff;
                border-bottom: 2px solid #5fbae9;
            }

            input[type=text]:placeholder {
                color: #cccccc;
            }



        /* ANIMATIONS */

        /* Simple CSS3 Fade-in-down Animation */
        .fadeInDown {
            -webkit-animation-name: fadeInDown;
            animation-name: fadeInDown;
            -webkit-animation-duration: 1s;
            animation-duration: 1s;
            -webkit-animation-fill-mode: both;
            animation-fill-mode: both;
        }

        @-webkit-keyframes fadeInDown {
            0% {
                opacity: 0;
                -webkit-transform: translate3d(0, -100%, 0);
                transform: translate3d(0, -100%, 0);
            }

            100% {
                opacity: 1;
                -webkit-transform: none;
                transform: none;
            }
        }

        @keyframes fadeInDown {
            0% {
                opacity: 0;
                -webkit-transform: translate3d(0, -100%, 0);
                transform: translate3d(0, -100%, 0);
            }

            100% {
                opacity: 1;
                -webkit-transform: none;
                transform: none;
            }
        }

        /* Simple CSS3 Fade-in Animation */
        @-webkit-keyframes fadeIn {
            from {
                opacity: 0;
            }

            to {
                opacity: 1;
            }
        }

        @-moz-keyframes fadeIn {
            from {
                opacity: 0;
            }

            to {
                opacity: 1;
            }
        }

        @keyframes fadeIn {
            from {
                opacity: 0;
            }

            to {
                opacity: 1;
            }
        }

        .fadeIn {
            opacity: 0;
            -webkit-animation: fadeIn ease-in 1;
            -moz-animation: fadeIn ease-in 1;
            animation: fadeIn ease-in 1;
            -webkit-animation-fill-mode: forwards;
            -moz-animation-fill-mode: forwards;
            animation-fill-mode: forwards;
            -webkit-animation-duration: 1s;
            -moz-animation-duration: 1s;
            animation-duration: 1s;
        }

            .fadeIn.first {
                -webkit-animation-delay: 0.4s;
                -moz-animation-delay: 0.4s;
                animation-delay: 0.4s;
            }
            /*            ------
*/ .fadeIn.second {
                -webkit-animation-delay: 0.6s;
                -moz-animation-delay: 0.6s;
                animation-delay: 0.6s;
            }

            .fadeIn.third {
                -webkit-animation-delay: 0.8s;
                -moz-animation-delay: 0.8s;
                animation-delay: 0.8s;
            }

            .fadeIn.fourth {
                -webkit-animation-delay: 1s;
                -moz-animation-delay: 1s;
                animation-delay: 1s;
            }

        /* Simple CSS3 Fade-in Animation */
        .underlineHover:after {
            display: block;
            left: 0;
            bottom: -10px;
            width: 0;
            height: 2px;
            background-color: #56baed;
            content: "";
            transition: width 0.2s;
        }

        .underlineHover:hover {
            color: #0d0d0d;
        }

            .underlineHover:hover:after {
                width: 100%;
            }



        /* OTHERS */

        *:focus {
            outline: none;
        }

        #icon {
            width: 35%;
        }

        * {
            box-sizing: border-box;
        }

        .auto-style2 {
            margin-left: 79px;
        }
    </style>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
             <div class="wrapper fadeInDown">
        <div id="formContent">
            <h2 class="active">Log In </h2>
                <div class="fadeIn first">
                <img src= "Content/img/logo.png" id="icon" alt="User Icon" />
                </div>
            <form>
                <br />
                <dx:ASPxLabel ID="Username" runat="server" Text="Username" Font-Size="Small"></dx:ASPxLabel>
                <dx:ASPxTextBox ID="txtUsername" runat="server" CssClass="auto-style2" Height="42px" Width="307px" Font-Size="Small" Font-Bold="true">
                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                        <RequiredField IsRequired="True"></RequiredField>
                    </ValidationSettings>
                </dx:ASPxTextBox>
                <br />
                <dx:ASPxLabel ID="Password" runat="server" Text="Password" Font-Size="Small"></dx:ASPxLabel>
                <dx:ASPxTextBox ID="txtPassword" runat="server" Password="true" CssClass="auto-style2" Font-Size="Small" Font-Bold="true" Height="42px" Width="307px" TextAlign="Center">
                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                        <RequiredField IsRequired="True"></RequiredField>
                    </ValidationSettings>
                </dx:ASPxTextBox>
                <br />
                <dx:ASPxLabel ID="lblError" runat="server" ForeColor="Red" Font-Size="Large"></dx:ASPxLabel>
            <dx:ASPxButton ID="btnLogin" runat="server" Text="Log In" AutoPostBack="false" OnClick="btnLogin_Click" Theme="Metropolis" Font-Bold="true" Font-Size="Larger" Width="242px" Height="34px"></dx:ASPxButton>
        
             
            </form>
         
            <div id="formFooter" style="margin-top:20px">
               <%--<a class="underlineHover" href="#">Forgot Password?</a>--%>
            </div>

        </div>
    </div>

    </form>
</body>
</html>

