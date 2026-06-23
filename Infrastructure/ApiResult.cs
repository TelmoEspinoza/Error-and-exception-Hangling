using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace sample23.Infrastructure
{
    public sealed class ApiResult
    {
        public ProblemDetails? Problem { get; set; }
        public bool IsSuccess => Problem is null;
         public ApiResult()
         {
            
         }
         public ApiResult(ProblemDetails p )
         {
            Problem = p;
         }
         public static ApiResult Success() => new();
         public static implicit operator ApiResult(ProblemDetails p )=>new(p);
    }

     public sealed class ApiResult<T>
    {
        public T? Value { get; set; }
        public ProblemDetails? Problem { get; set; }
        public bool IsSuccess => Problem is null;
         public ApiResult(T value)
         {
            Value = value;
         }
         public ApiResult(ProblemDetails p )
         {
            Problem = p;
         }
         public static implicit operator ApiResult<T>(T value) => new(value);
         public static implicit operator ApiResult<T>(ProblemDetails p )=>new(p);
    }
}