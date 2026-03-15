// ============================================================
// 第1份代码：SplashPage（启动加载页）
// 包含三个部分：XAML界面、C#后台逻辑、App入口设置
// 项目：ReadVault - INFT2051 Mobile App Programming
// ============================================================


// ************************************************************
// 文件一：SplashPage.xaml（界面布局文件）
// 新建方法：Visual Studio → 右键项目 → Add → New Item → Content Page
// 命名为 SplashPage.xaml，把下面的内容替换进去
// ************************************************************

// <?xml version="1.0" encoding="utf-8" ?>
// <!-- 启动加载页的界面，进入主页前显示 -->
// <ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
//              xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
//              x:Class="ReadVault.SplashPage"
//              BackgroundColor="#1B1B2F">
//     <!-- 页面背景设为深蓝色 -->
//
//     <!-- 垂直布局，所有元素居中排列 -->
//     <VerticalStackLayout
//         Spacing="20"
//         VerticalOptions="Center"
//         HorizontalOptions="Center"
//         Padding="30">
//
//         <!-- 应用名称，当作Logo用，先设为透明等动画淡入 -->
//         <Label
//             x:Name="LogoLabel"
//             Text="RV"
//             FontSize="72"
//             FontAttributes="Bold"
//             TextColor="#E43F5A"
//             HorizontalOptions="Center"
//             Opacity="0"/>
//
//         <!-- 应用全名 -->
//         <Label
//             x:Name="AppNameLabel"
//             Text="ReadVault"
//             FontSize="28"
//             FontAttributes="Bold"
//             TextColor="White"
//             HorizontalOptions="Center"
//             Opacity="0"/>
//
//         <!-- 标语 -->
//         <Label
//             Text="轻量本地阅读器"
//             FontSize="14"
//             TextColor="#888888"
//             HorizontalOptions="Center"/>
//
//         <!-- 进度条 -->
//         <ProgressBar
//             x:Name="LoadingBar"
//             Progress="0"
//             ProgressColor="#E43F5A"
//             WidthRequest="200"
//             Margin="0,20,0,0"/>
//
//         <!-- 加载提示 -->
//         <Label
//             x:Name="LoadingText"
//             Text="正在加载..."
//             FontSize="12"
//             TextColor="#666666"
//             HorizontalOptions="Center"/>
//
//     </VerticalStackLayout>
// </ContentPage>


// ************************************************************
// 文件二：SplashPage.xaml.cs（后台逻辑）
// 这个文件会自动生成在SplashPage.xaml下面，替换内容即可
// ************************************************************

namespace ReadVault; // 命名空间要和项目名一致

public partial class SplashPage : ContentPage // 继承ContentPage基类
{
    public SplashPage() // 构造函数
    {
        InitializeComponent(); // 加载XAML里定义的控件
    }

    // 页面显示后自动执行
    protected override async void OnAppearing()
    {
        base.OnAppearing(); // 调用父类方法（固定写法）

        // Logo文字用0.8秒淡入显示
        await LogoLabel.FadeTo(1, 800);

        // 应用名用0.5秒淡入显示
        await AppNameLabel.FadeTo(1, 500);

        // 进度条用1.5秒从0涨到满
        await LoadingBar.ProgressTo(1.0, 1500, Easing.CubicInOut);

        // 改提示文字
        LoadingText.Text = "加载完成";

        // 等半秒让用户看到
        await Task.Delay(500);

        // 跳转到主页，替换整个页面（按返回不会回到加载页）
        Application.Current.MainPage = new NavigationPage(new MainPage());
    }
}


// ************************************************************
// 文件三：App.xaml.cs（应用入口，设置启动页）
// 这个文件项目里已经有了，只需要改一行
// ************************************************************

// namespace ReadVault;
//
// public partial class App : Application
// {
//     public App()
//     {
//         InitializeComponent();
//
//         // 把这行改成 SplashPage，应用启动后先显示加载页
//         MainPage = new SplashPage();
//     }
// }
