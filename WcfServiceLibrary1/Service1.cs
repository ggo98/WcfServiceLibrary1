using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace WcfServiceLibrary1
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    public class Service1 : IService1
    {
        const string CndDriverDataAccessDriverKey = @"SOFTWARE\DataSet\CnD Data Access Driver";

        const string CnDLogPortEntry = @"CnDLogPort";

        public static void WriteCnDLogPort(int? port)
        {
            RegistryKey key = Registry.LocalMachine.CreateSubKey(CndDriverDataAccessDriverKey, true);
            if (null != port)
                key.SetValue(CnDLogPortEntry, port.Value, RegistryValueKind.DWord);
            else
                key.DeleteValue(CnDLogPortEntry, false);
        }

        public static int? ReadCnDLogPort()
        {
            RegistryKey key = Registry.LocalMachine.OpenSubKey(CndDriverDataAccessDriverKey, false);
            if (null != key)
            {
                object value = key.GetValue(CnDLogPortEntry);
                if (null != value)
                    return (int)value;
            }
            return null;
        }

        #region IService1

        public string MyMethod(int value)
        {
            return string.Format("You entered: {0}", value);
        }

        public string GetData(int value)
        {
            return string.Format("You entered: {0}", value);
        }

        public CompositeType GetDataUsingDataContract(CompositeType composite)
        {
            if (composite == null)
            {
                throw new ArgumentNullException("composite");
            }
            if (composite.BoolValue)
            {
                composite.StringValue += "Suffix";
            }
            return composite;
        }

        #endregion
    }
}
