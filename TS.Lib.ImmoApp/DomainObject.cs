using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.Lib.ImmoApp
{
    [Serializable()]
    public abstract class DomainObject
    {
        public Guid guid { get; set; }

        public DomainObject()
        {
            this.guid = Guid.NewGuid();
        }
    }
}
