using FluentValidation;

namespace Clinic.WebApi.Middleware;

/// <summary>
/// Middleware to validate incoming requests using FluentValidation.
/// </summary>
public class ValidationMiddleware<T> where T : class
{
    private readonly RequestDelegate _next;

    public ValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IValidator<T> validator)
    {
        if (context.Request.Method is "POST" or "PUT" or "PATCH")
        {
            context.Request.EnableBuffering();

            try
            {
                var model = await context.Request.ReadFromJsonAsync<T>();
                if (model != null)
                {
                    var validationResult = await validator.ValidateAsync(model);
                    if (!validationResult.IsValid)
                    {
                        throw new ValidationException(validationResult.Errors);
                    }
                }

                context.Request.Body.Position = 0;
            }
            catch (ValidationException)
            {
                throw;
            }
            catch
            {
                // Body reading failed, let the endpoint handle it
                context.Request.Body.Position = 0;
            }
        }

        await _next(context);
    }
}
