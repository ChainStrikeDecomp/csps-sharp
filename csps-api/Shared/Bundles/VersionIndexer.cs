using System.Collections.Generic;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Patch
{
    [Serializable]
    public class VersionIndexer
    {
        public Dictionary<string, string> mVersions;

        public void SerializeToFile(string path)
        {
#pragma warning disable SYSLIB0011
            using var fileStream = new FileStream(path, FileMode.Create);
            var formatter = new BinaryFormatter();
            formatter.Serialize(fileStream, this);
#pragma warning restore SYSLIB0011
        }
    }
}