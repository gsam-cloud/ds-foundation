using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.UserMessage
{
    public class UserMessageRepository
    {
        private List<IUserMessageSource> _sources { get; } = new List<IUserMessageSource>();
        public void AddSource(IUserMessageSource source)
        {
            _sources.Add(source);
        }

        public IUserMessage Get(string code)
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
