using UnityEngine;
using UnityEditor.AssetImporters;

namespace LDtkUnity.Editor
{
    [ScriptedImporter(LDtkImporterConsts.CONFIG_VERSION, LDtkImporterConsts.CONFIG_EXT, LDtkImporterConsts.CONFIG_ORDER, AllowCaching = true)]
    internal sealed class LDtkConfigImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            LDtkConfigData data = LDtkConfigData.ReadJson(assetPath);

            LDtkConfig obj = ScriptableObject.CreateInstance<LDtkConfig>();
            obj._data = data;
            
            ctx.AddObjectToAsset("main", obj, LDtkIconUtility.LoadListIcon());
            ctx.SetMainObject(obj);
        }
    }
}