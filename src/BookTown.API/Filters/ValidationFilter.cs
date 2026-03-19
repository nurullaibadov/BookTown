using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookTown.API.Filters;

/// <summary>
/// Action çalışmadan önce FluentValidation çalıştırır.
/// Hata varsa 400 döner, action'a hiç girmez.
/// </summary>
public class ValidationFilter<T> : IAsyncActionFilter where T : class
{
    private readonly IValidator<T> _validator;

    public ValidationFilter(IValidator<T> validator)
    {
        _validator = validator;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var argument = context.ActionArguments.Values.OfType<T>().FirstOrDefault();

        if (argument != null)
        {
            var result = await _validator.ValidateAsync(argument);
            if (!result.IsValid)
            {
                var errors = result.Errors.Select(e => e.ErrorMessage).ToList();
                context.Result = new BadRequestObjectResult(new
                {
                    success = false,
                    errors
                });
                return;
            }
        }

        await next();
    }
}
