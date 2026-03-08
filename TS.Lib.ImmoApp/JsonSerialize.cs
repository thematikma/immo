using System;
using System.IO;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.Lib.ImmoApp
{
    [Serializable()]
    public class JsonSerialize : ISerialize
    {
        public ImmoList Deserialize(string path)
        {
            string jString = File.ReadAllText(path);
            JavaScriptSerializer jSeri = new JavaScriptSerializer();
            var jList = jSeri.Deserialize<List<Immo>>(jString);
            ImmoList imList = new ImmoList();
            imList.AddRange(jList);
            return imList;
        }

        public void Serialize(string path, ImmoList imList)
        {
            JavaScriptSerializer jSeri = new JavaScriptSerializer();
            string jString = jSeri.Serialize(imList);
            File.WriteAllText(path, jString);

        }
    }
}
