using DmmdzzAssetStudioMAUI.Core;
using DmmdzzAssetStudioMAUI.Core.Unity;

namespace DmmdzzAssetStudioMAUI.Pages;

public partial class AppListPage : ContentPage
{
    public AppListPage()
    {
        InitializeComponent();
        LogService.OnLog += AppendLog;
    }

    private void AppendLog(string msg)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            LblLog.Text += Environment.NewLine + msg;
        });
    }

    private async void BtnLoadFile_Clicked(object sender, EventArgs e)
    {
        var result = await FilePicker.PickAsync(new PickOptions
        {
            PickerTitle = "选择Unity资源文件"
        });
        if (result == null) return;
        AssetManager.LoadAssetBundleFile(result.FullPath);
    }

    private void BtnClear_Clicked(object sender, EventArgs e)
    {
        AssetManager.ClearAll();
    }
}
