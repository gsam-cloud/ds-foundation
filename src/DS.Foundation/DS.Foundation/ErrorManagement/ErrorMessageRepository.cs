using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.ErrorManagement
{
    public class ErrorMessageRepository
    {
        private static List<IErrorMessageSource> _sources { get; } = new List<IErrorMessageSource>();
        public static void AddSource(IErrorMessageSource source)
        {
            _sources.Add(source);
        }

        public static IErrorMessage Get(string code)
        {
            foreach (var source in _sources)
            {
                if (source.ContainsKey(code))
                {
                    return source[code];
                }

            }
            throw new KeyNotFoundException();
        }
    }
}
