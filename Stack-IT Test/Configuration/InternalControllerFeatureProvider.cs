using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using System.Reflection;

namespace Stack_IT_Test.Configuration
{
    /// <summary>
    /// Обнаружить контроллеры
    /// </summary>
    public class InternalControllerFeatureProvider : ControllerFeatureProvider
    {
        /// <summary>
        /// Определить, является ли указанный тип контроллером
        /// </summary>
        protected override bool IsController(TypeInfo typeInfo)
        {
            return typeof(ControllerBase).IsAssignableFrom(typeInfo);
        }
    }
}
