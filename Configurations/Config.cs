using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HamburgueriaApi.Configurations
{
    public static class Config
    {
        public static string GetConnection()
        {
            return GetConnection("HamburgueriaApi");
        }

        public static string GetConnection(string name)
        {
            return System.Configuration.ConfigurationManager.ConnectionStrings[name].ConnectionString;
        }


    }
}