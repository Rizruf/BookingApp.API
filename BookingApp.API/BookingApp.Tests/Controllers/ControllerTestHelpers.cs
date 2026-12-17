using Microsoft.AspNetCore.Mvc;

namespace BookingApp.Tests.Controllers
{
    internal static class ControllerTestHelpers
    {
        public static T AssertOkResult<T>(ActionResult<T> actionResult) where T : class
        {
            if (actionResult.Result is OkObjectResult ok)
            {
                return Assert.IsType<T>(ok.Value);
            }

            return Assert.IsType<T>(actionResult.Value);
        }
    }
}