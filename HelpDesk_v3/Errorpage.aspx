<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Errorpage.aspx.cs" Inherits="HelpDesk_v1.Errorpage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        * {
            -webkit-box-sizing: border-box;
            box-sizing: border-box;
        }

        body {
            background-color: black;
            padding: 0;
            margin: 0;
        }

        #notfound {
            position: relative;
            height: 100vh;
        }

            #notfound .notfound {
                position: absolute;
                left: 50%;
                top: 50%;
                -webkit-transform: translate(-50%, -50%);
                -ms-transform: translate(-50%, -50%);
                transform: translate(-50%, -50%);
            }

        .notfound {
            max-width: 520px;
            width: 100%;
            line-height: 1.4;
            text-align: center;
        }

            .notfound .notfound-404 {
                position: relative;
                height: 200px;
                margin: 0px auto 20px;
                z-index: -1;
            }

                .notfound .notfound-404 h1 {
                    font-family: 'Montserrat', sans-serif;
                    font-size: 236px;
                    font-weight: 200;
                    margin: 0px;
                    color: #211b19;
                    text-transform: uppercase;
                    position: absolute;
                    left: 50%;
                    top: 2%;
                    -webkit-transform: translate(-50%, -50%);
                    -ms-transform: translate(-50%, -50%);
                    transform: translate(-50%, -50%);
                }

                .notfound .notfound-404 h2 {
                    font-family: 'Montserrat', sans-serif;
                    font-size: 28px;
                    font-weight: 400;
                    //text-transform: uppercase;
                    color: rgba(255, 255, 255, 0.7);
                    padding: 10px 5px;
                    margin: auto;
                    display: inline-block;
                    position: absolute;
                    top: calc(50% + 100px); 
                    left: 0;
                    right: 0;
                }

            .notfound a {
                font-family: 'Montserrat', sans-serif;
                display: inline-block;
                font-weight: 700;
                text-decoration: none;
                color: #fff;
                text-transform: uppercase;
                padding: 13px 23px;
                background: #ff6300;
                font-size: 18px;
                -webkit-transition: 0.2s all;
                transition: 0.2s all;
            }

                .notfound a:hover {
                    color: #ff6300;
                    background: #211b19;
                }

        @media only screen and (max-width: 767px) {
            .notfound .notfound-404 h1 {
                font-size: 148px;
            }
        }

        @media only screen and (max-width: 480px) {
            .notfound .notfound-404 {
                height: 148px;
                margin: 0px auto 10px;
            }

                .notfound .notfound-404 h1 {
                    font-size: 86px;
                }

                .notfound .notfound-404 h2 {
                    font-size: 16px;
                }

            .notfound a {
                padding: 7px 15px;
                font-size: 14px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div id="notfound">
            <img src="Content/img/logo2.png" />
            <div class="notfound">

                <div class="notfound-404">

                    <h1>Oops!</h1>

                    <h2>An error occurred. Please refer to  Digital Transformation Department or contact Application support</h2>
                </div>
            </div>
        </div>
    </form>
</body>
</html>