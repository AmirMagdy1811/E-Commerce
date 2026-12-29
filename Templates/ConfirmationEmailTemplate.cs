namespace E_Commerce.Templates
{
    public static class ConfirmationEmailTemplate
    {
        public static string Subject()
        {
            return "Confirm Your Email Address";
        }
        public static string GetBody(string userName, string confirmationCode)

        {
            return $"""
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset="UTF-8">
                <title>Confirm Your Email</title>
            </head>

            <body style="font-family: Arial, sans-serif; line-height: 1.6;">

                <h2>Hello {userName},</h2>

                <p>
                    Thank you for registering with our E-Commerce application.
                </p>

                <p>
                    Please use the following confirmation code
                    to verify your email address:
                </p>

                <div style="
                    background-color: #f4f4f4;
                    padding: 15px;
                    margin: 20px 0;
                    text-align: center;
                    font-size: 24px;
                    font-weight: bold;
                    letter-spacing: 3px;">
                    
                    {confirmationCode}

                </div>

                <p>
                    If you did not create an account,
                    you can safely ignore this email.
                </p>

                <p>
                    Best regards,<br>
                    E-Commerce Team
                </p>

            </body>
            </html>
         """;
        }

    }
}



    





