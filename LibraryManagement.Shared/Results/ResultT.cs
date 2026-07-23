using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Results
{
    public  class Result<T>:Result
    {
        public T? Value { get; }

        public Result(T? value, bool isSuccess, Error error):base(isSuccess,error){

            Value = value;
        }
        public static Result<T> Success(T value)
        {

            return new(value, true, Error.None);
        }
        public static new Result<T> Failure(Error error)
        {
            return new Result<T>(default, false, error);

        }






    }
}
