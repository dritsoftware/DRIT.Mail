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
    /// Provides resource helper functionality.
    /// </summary>
    internal static class ResourceHelper
    {
        /// <summary>
        /// Reads the string.
        /// </summary>
        /// <param name="resourceName">The resource name used by the operation.</param>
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
        /// Reads the string lines.
        /// </summary>
        /// <param name="resourceName">The resource name used by the operation.</param>
        /// <param name="assembly">Specifies the assembly value.</param>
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
