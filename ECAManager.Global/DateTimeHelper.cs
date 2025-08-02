
using System.Globalization;

namespace ECAManager.Global
{
    public class DateTimeHelper
    {       
        public DateTime BuildDateTime(string dateTimeString)
        {
            var dte = DateTime.ParseExact(dateTimeString, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            return dte;
        }
    }
}
