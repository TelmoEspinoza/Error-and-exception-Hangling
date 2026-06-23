using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace sample23.Infrastructure
{
    public static class Problems
    {
        public static ProblemDetails NotFound(string detail, string resourceType) => new()
        {
            Status = StatusCodes.Status404NotFound,
            Detail = detail,
            Title = "Resource Not Found",
            Extensions = { ["resourceType"] = resourceType }
        };
        public static ProblemDetails Validation(string detail, Dictionary<string, string[]> errors) => new()
        {
            Status = StatusCodes.Status400BadRequest,
            Detail = detail,
            Title = "One or more validation errros ocurred.",
            Extensions = { ["errors"] = errors }
        };
        public static ProblemDetails Conflict(string detail, object? conflictingValue = null) => new()
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Conflict.",
            Detail = detail,
            Extensions = { ["conflictingValue"] = conflictingValue }

        };
    }
}