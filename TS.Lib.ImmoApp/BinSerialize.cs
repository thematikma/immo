using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization.Formatters.Binary;
using TS.Lib.ImmoApp;
using System.IO;

namespace TS.Lib.ImmoApp
{
    [Serializable()]
    public class BinSerialize : ISerialize
    {
        public ImmoList Deserialize(string path)
        {
            FileStream stream = null;

            try
            {
                stream = new FileStream(path, FileMode.Open);
                BinaryFormatter formatter = new BinaryFormatter();
                return (ImmoList)formatter.Deserialize(stream);
            }
            
            finally
            {
                if (stream != null)
                {
                    stream.Close();
                }
            }
        }

        public void Serialize(string path, ImmoList imList)
        {
            FileStream stream;
            stream = new FileStream(path, FileMode.Create);
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(stream, imList);
            stream.Close();
        }
    }
}
