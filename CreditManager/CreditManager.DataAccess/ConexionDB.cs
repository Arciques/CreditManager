using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditManager.DataAccess
{
    public static class ConexionDB
    {
        public static string DevolverRuta(string nombreDB)
        {
            string rutaDB = string.Empty;

            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                rutaDB = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                rutaDB = Path.Combine(rutaDB, nombreDB);
            }
            else if (DeviceInfo.Platform == DevicePlatform.WinUI)
            {
                rutaDB = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                rutaDB = Path.Combine(rutaDB, nombreDB);
            }

            return rutaDB;
        }
    }
}
