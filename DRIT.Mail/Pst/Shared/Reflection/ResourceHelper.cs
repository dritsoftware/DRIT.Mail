using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Reflection
{
    /// <summary>
    /// Represents the ResourceHelper class.
    /// </summary>
    internal static class ResourceHelper
    {
        /// <summary>
        /// The ReadString method.
        /// </summary>
        public static string ReadString(string resourceName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            using (var reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }

        /// <summary>
        /// The ReadStringLines method.
        /// </summary>
        public static IEnumerable<string> ReadStringLines(string resourceName, Assembly assembly)
        {
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            using (var reader = new StreamReader(stream))
            {
                string line = String.Empty;
                while ((line = reader.ReadLine()) != null)
                {
                    yield return line;
                }
            }
        }
    }
}
