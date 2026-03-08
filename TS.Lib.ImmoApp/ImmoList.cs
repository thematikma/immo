using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.Lib.ImmoApp
{
    [Serializable()]
    public class ImmoList : List<Immo>
    {
        private ISerialize link = null;
        
        public void Serialize (string path, ImmoList imList)
        {
            link.Serialize(path, imList);
        }

        public ImmoList Deserialize (string path)
        {
            return (ImmoList)link.Deserialize(path);
        }

        public void Connect (ISerialize serialize)
        {
            this.link = serialize;
        }

    }
}
