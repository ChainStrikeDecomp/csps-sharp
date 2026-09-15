using System;
using System.IO;
using System.Security.Cryptography;

namespace Patch
{
    [Serializable]
    public class Form
    {
        public string mName;
        public string mVersion;
        public string mHash;
        public long mSize;
        public bool mIsCompressed;
        public string mHash128;

        public Form(FileInfo fileInfo, string version, string hash)
        {
            mSize = fileInfo.Length;
            mName = fileInfo.Name;
            mVersion = version;
            mHash128 = hash;

            if (fileInfo.Extension.ToLower().Equals(".zip")) mIsCompressed = true;
            if (fileInfo.Exists)
            {
                using var fileStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read);
                using var md5 = MD5.Create();
                var computedHash = md5.ComputeHash(fileStream);
                mHash = BitConverter.ToString(computedHash).ToUpper().Replace("-", ""); // wrong?
            }
        }

        public bool Equals(Form other)
        {
            if (mHash.CompareTo(other.mHash) == 0) return true;
            if (!string.IsNullOrEmpty(mHash128) && !string.IsNullOrEmpty(other.mHash128) && mHash128.CompareTo(other.mHash128) == 0) return true;
            return false;
        }
    }
}