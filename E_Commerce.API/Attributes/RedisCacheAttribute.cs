using E.Commerce.Application.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;
namespace E_Commerce.API.Attributes
{
    public class RedisCacheAttribute(int timeInSec) : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
           
            //Get Cache From DI
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICachService>();
            //Check if the Cached data exists

           var cachekey = CreateCacheKey(context.HttpContext.Request);
           var value =  await cacheService.GetAsynce(cachekey);

            if (!string.IsNullOrEmpty(value))
            {
                //return response from cache
                context.Result = new ContentResult()
                {
                    Content = value,
                    StatusCode = 200,
                    ContentType = "application/json"
                };
                return;

            }
            else
            {
                //call api method and cache the result
              var excuted =await next.Invoke();
               if(excuted.Result is OkObjectResult oKResult)
               {
                    await cacheService.SetAsynce(cachekey, oKResult.Value, TimeSpan.FromSeconds(100));
               }
            }
                //if exists, return the Cached data
                //else , Execute the action and cache the result

               return;
        }

        private static string CreateCacheKey (HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);

            foreach (var items in request.Query)
            {
               key.Append($"{items.Key} | {items.Value}");
            }
            return key.ToString();
        }
    }
}
