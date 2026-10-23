using System;
using System.Collections.Generic;

[Serializable]
public class BundleDatas
{
    public List<BundleDatasAsset> asset_list = new();
    public List<BundleDatasScene> scene_list = new();

    [Serializable]
    public class BundleDatasAsset
    {
        public string path;
        public string bundle_name;
    }

    [Serializable]
    public class BundleDatasScene
    {

    }
}