using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Patch
{
    [Serializable]
    public class Information
    {
        public List<Form> files = new();

        public Form this[int index] { get => files[index]; }
        public int Count { get => files.Count; }
        public long TotalBytes
        {
            get
            {
                long sum = 0;
                foreach (var file in files)
                {
                    sum += file.mSize;
                }
                return sum;
            }
        }
        public bool HasPatchFiles { get => Count > 0; }

        public static Information DeserializeFromFile(string path)
        {
            using var fileStream = new FileStream(path, FileMode.Open);
            if (fileStream == null) return null;

#pragma warning disable SYSLIB0011
            var binaryFormatter = new BinaryFormatter();
            var deserialized = binaryFormatter.Deserialize(fileStream) as Information;
            return deserialized;
#pragma warning restore SYSLIB0011
        }

        public void AddFileInfo(FileInfo info, string version, string hash)
        {
            var newForm = new Form(info, version, hash);
            files.Add(newForm);
        }

        public void AddForm(Form newForm) => files.Add(newForm);

        public void Remove(string formName)
        {
            for (var index = 0; index < files.Count; index++)
            {
                if (files[index].mName.CompareTo(formName) == 0)
                {
                    files.RemoveAt(index);
                    break;
                }
            }
        }

        public Form GetForm(string formName)
        {
            foreach (var form in files)
            {
                if (form.mName == formName) return form;
            }
            return null;
        }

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