using DmmdzzAssetStudioMAUI.Core;

namespace DmmdzzAssetStudioMAUI.Core.Unity;

public static class AssetManager
{
    public static List<SerializedFile> LoadedFiles { get; } = new();

    public static void LoadAssetBundleFile(string filePath)
    {
        try
        {
            var sf = new SerializedFile();
            sf.Load(filePath);
            LoadedFiles.Add(sf);
            LogService.Log($"成功加载: {Path.GetFileName(filePath)}");
        }
        catch (Exception ex)
        {
            LogService.Log($"加载失败: {ex.Message}");
        }
    }

    public static void ClearAll()
    {
        LoadedFiles.Clear();
        LogService.Log("已清空全部资源");
    }
}
