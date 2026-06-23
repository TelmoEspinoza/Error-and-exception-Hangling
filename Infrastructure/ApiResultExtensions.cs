using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace sample23.Infrastructure;

public static class ApiResultExtensions
{
    private static IActionResult Problem(this ControllerBase controller, ProblemDetails problem) =>
    controller.StatusCode(problem.Status ?? 500, problem);
    public static IActionResult ToActionResult(this ApiResult result, ControllerBase controller) =>
    result.IsSuccess ? controller.NoContent() : controller.Problem(result.Problem!);
    public static IActionResult ToActionResult<T>(this ApiResult<T> result, ControllerBase controller) =>
        result.IsSuccess ? controller.Ok(result.Value) : controller.Problem(result.Problem!);
    public static IActionResult ToCreateResult<T>(
    this ApiResult<T> result,
    ControllerBase controller, string actionName, Func<T, object> routeValues) =>
    result.IsSuccess
    ? controller.CreatedAtAction(actionName, routeValues(result.Value!), result.Value) : controller.Problem(result.Problem!);

}