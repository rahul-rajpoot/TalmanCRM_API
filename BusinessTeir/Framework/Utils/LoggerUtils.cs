using System;
using log4net;

namespace BusinessTeir.framework.util
{
    public class LoggerUtils
    {
       public static ILog GetLogger (Type type)
       {
           return LogManager.GetLogger(type);
       }
    }
}