namespace E_Commerce.Errors
{
    public record UserError
    {
        public static readonly Error InvalidCredintial =
           new Error("Error.InvalidCredintial", "Invalid Credintial", StatusCodes.Status401Unauthorized);

        public static readonly Error UserNotFound =
           new Error("User.UserNotFound", "User Not Found", StatusCodes.Status401Unauthorized);

        public static readonly Error DuplicatedEmail =
          new Error("User.DuplicatedEmail", "Duplicated Email", StatusCodes.Status409Conflict);

        public static readonly Error EmailNotConfirmed =
        new Error("User.EmailNotConfirmed", "Email Not Confirmed", StatusCodes.Status401Unauthorized);

        public static readonly Error InvalidCode =
         new Error("Error.InvalidCode", "InvalidCode", StatusCodes.Status401Unauthorized);

        public static readonly Error DuplicatedConfirmation =
        new Error("Error.DuplicatedConfirmation", "the email is alrady confirmed ", StatusCodes.Status401Unauthorized);


    }
}

