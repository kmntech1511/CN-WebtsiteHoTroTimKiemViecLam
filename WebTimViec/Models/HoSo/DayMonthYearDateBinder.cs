using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebTimViec.Models.HoSo;

public sealed class DayMonthYearDateBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext context)
    {
        var value = context.ValueProvider.GetValue(context.ModelName);
        if (value != ValueProviderResult.None)
        {
            context.ModelState.SetModelValue(context.ModelName, value);
        }

        var input = value.FirstValue?.Trim();
        if (string.IsNullOrEmpty(input) && context.ModelType == typeof(DateOnly?))
        {
            context.Result = ModelBindingResult.Success(null);
        }
        else if (DateOnly.TryParseExact(input, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            context.Result = ModelBindingResult.Success(date);
        }
        else
        {
            context.ModelState.TryAddModelError(context.ModelName, "Vui lòng nhập ngày hợp lệ theo định dạng dd/mm/yyyy.");
        }

        return Task.CompletedTask;
    }
}
