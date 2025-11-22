using System.Web;
using System.Web.Mvc;

namespace Administración_de_Configuración_de_Software__ACS_
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
