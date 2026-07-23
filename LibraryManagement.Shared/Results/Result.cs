using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Shared.Results
{
    public class Result
    {

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error { get; }
        protected Result(bool isSuccess, Error error) {

            if (isSuccess && error != Error.None)
                throw new ArgumentException("Success cannot have error");

            if (!isSuccess && error == Error.None)
                throw new ArgumentException("Error should have error");
            IsSuccess = isSuccess;
            Error = error;

        }

        public static  Result Success(){
            return new(true,Error.None);
            }
        public static Result Failure(Error error)
        {
            return new(false,error);
        }



    }
}
