# Angular 21 + Asp.Net Core with Exception and error hangling.
## Resources
- Infrastructure
  - GlobalExceptionHandler.cs
  - ApiResult.cs
  - ApiResultExtensions.cs

# GlobalExceptionHandler
  Implements IExceptionHandler
# ApiResult
  Success carries the value whereas ProblemDetails payload carries the failure.
# ApiResultExtensions
  It is a bridge between IActionResult and ApiResult<T>
  
  
