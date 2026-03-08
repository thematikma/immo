using System;
using System.IO;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.Lib.ImmoApp
{
    [Serializable()]
    public class XmlSerialize : ISerialize
    {
        public ImmoList Deserialize(string path)
        {
            XmlSerializer xSeri = new XmlSerializer(typeof(ImmoList));

            using (FileStream stream = new FileStream(path, FileMode.Open))
            {
                return (ImmoList)xSeri.Deserialize(stream);
            }
        }

        public void Serialize(string path, ImmoList imList)
        {
            XmlSerializer xSeri = new XmlSerializer(typeof(ImmoList));

            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                xSeri.Serialize(stream, imList);
            }
        }
    }
}
