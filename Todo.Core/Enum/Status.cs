using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo.Core.Enum
{
    public enum Status
    {
        /// <summary>
        /// Estado pendiente
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Estado completado
        /// </summary>
        Completed = 1,

        /// <summary>
        /// Estado borrado
        /// </summary>
        Deleted =2

    }
}
