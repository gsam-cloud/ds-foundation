using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.UI
{
    public interface ISelectableElement
    {
        Guid Id { get; }
        object ValueMember { get; }
        string DisplayMember { get; }
    }
}
