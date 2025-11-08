using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Response
{
    public record Response<T> (T? result, string? ErrorMessage, bool HavingError)
    {
    }
}
