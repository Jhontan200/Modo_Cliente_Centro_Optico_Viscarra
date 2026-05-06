using System.Web;
using System.Web.Mvc;

namespace Modo_Cliente_Centro_Optico_Viscarra
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
