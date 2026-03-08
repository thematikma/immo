using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.Lib.ImmoApp
{
    public interface ISerialize
    {
        void Serialize(string path, ImmoList imList);

        ImmoList Deserialize(string path);
    }
}
