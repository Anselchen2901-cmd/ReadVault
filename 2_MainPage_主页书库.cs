// ============================================================
// 第2份代码：MainPage（主页/书库）
// 包含三个部分：XAML界面、C#后台逻辑、Book数据模型
// 项目：ReadVault - INFT2051 Mobile App Programming
// ============================================================


// ************************************************************
// 文件一：Book.cs（书籍数据模型）
// 新建方法：右键项目 → Add → Class → 命名为 Book.cs
// ************************************************************

// namespace ReadVault;
//
// public class Book // 一本书的数据
// {
//     public string Title { get; set; }        // 书名
//     public double Progress { get; set; }     // 阅读进度（0到1）
//     public string LastReadTime { get; set; } // 最近阅读时间
//     public string Source { get; set; }       // 来源（内置/导入）
//     public string FilePath { get; set; }     // 文件路径
//
//     // 把进度转成显示用的文字，比如0.45会变成"已读 45%"
//     public string ProgressText => $"已读 {(int)(Progress * 100)}%";
// }


// ************************************************************
// 文件二：MainPage.xaml（书库界面布局）
// 项目自带MainPage.xaml，替换里面的内容即可
// ************************************************************

// <?xml version="1.0" encoding="utf-8" ?>
// <!-- 主页：书库列表 -->
// <ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
//              xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
//              x:Class="ReadVault.MainPage"
//              Title="我的书库"
//              BackgroundColor="#F5F5F5">
//
//     <!-- Grid分两行：上面放列表，下面放按钮 -->
//     <Grid RowDefinitions="*,Auto" Padding="15">
//
//         <!-- 书籍列表 -->
//         <ListView
//             x:Name="BookListView"
//             Grid.Row="0"
//             ItemSelected="OnBookSelected"
//             SeparatorColor="#E0E0E0"
//             HasUnevenRows="True">
//
//             <!-- 每一行的样式模板 -->
//             <ListView.ItemTemplate>
//                 <DataTemplate>
//                     <ViewCell>
//                         <!-- 左右两列：左边书名信息，右边进度 -->
//                         <Grid Padding="10" ColumnDefinitions="*,Auto">
//
//                             <!-- 左侧竖排：书名、时间、来源 -->
//                             <VerticalStackLayout Grid.Column="0" Spacing="4">
//                                 <Label Text="{Binding Title}"
//                                        FontSize="16"
//                                        FontAttributes="Bold"
//                                        TextColor="#333333"/>
//                                 <Label Text="{Binding LastReadTime}"
//                                        FontSize="12"
//                                        TextColor="#999999"/>
//                                 <Label Text="{Binding Source}"
//                                        FontSize="11"
//                                        TextColor="#AAAAAA"/>
//                             </VerticalStackLayout>
//
//                             <!-- 右侧：进度百分比 -->
//                             <Label Grid.Column="1"
//                                    Text="{Binding ProgressText}"
//                                    FontSize="14"
//                                    TextColor="#E43F5A"
//                                    VerticalOptions="Center"/>
//
//                         </Grid>
//                     </ViewCell>
//                 </DataTemplate>
//             </ListView.ItemTemplate>
//         </ListView>
//
//         <!-- 底部导入按钮 -->
//         <Button
//             x:Name="ImportButton"
//             Grid.Row="1"
//             Text="导入 TXT 文件"
//             FontSize="16"
//             BackgroundColor="#1B1B2F"
//             TextColor="White"
//             CornerRadius="10"
//             Margin="0,10,0,0"
//             HeightRequest="50"
//             Clicked="OnImportClicked"/>
//
//     </Grid>
// </ContentPage>


// ************************************************************
// 文件三：MainPage.xaml.cs（书库后台逻辑）
// 替换项目自带的MainPage.xaml.cs内容
// ************************************************************

namespace ReadVault; // 命名空间

public partial class MainPage : ContentPage // 主页类
{
    private List<Book> _books; // 存所有书的列表

    public MainPage() // 构造函数
    {
        InitializeComponent(); // 加载XAML控件
        LoadBooks();           // 加载书籍数据
    }

    // 加载书籍列表
    private void LoadBooks()
    {
        // 写死几本示例书，方便演示用
        _books = new List<Book>
        {
            new Book
            {
                Title = "三国演义",           // 书名
                Progress = 0.35,              // 读了35%
                LastReadTime = "2026-03-14",  // 上次阅读日期
                Source = "内置",              // 内置书籍
                FilePath = "sanguoyanyi.txt"  // 文件名
            },
            new Book
            {
                Title = "西游记",
                Progress = 0.80,
                LastReadTime = "2026-03-13",
                Source = "内置",
                FilePath = "xiyouji.txt"
            },
            new Book
            {
                Title = "课程讲义笔记",
                Progress = 0.10,
                LastReadTime = "2026-03-10",
                Source = "导入",
                FilePath = "notes.txt"
            }
        };

        // 绑定数据到列表控件，界面就会自动显示
        BookListView.ItemsSource = _books;
    }

    // 点击某本书时触发
    private async void OnBookSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem == null) // 没选中就不处理
            return;

        var book = e.SelectedItem as Book; // 拿到选中的书

        // 弹提示框（实际项目这里应该跳到阅读页）
        await DisplayAlert("打开书籍", $"即将打开：{book.Title}", "确定");

        BookListView.SelectedItem = null; // 取消高亮
    }

    // 点击导入按钮时触发
    private async void OnImportClicked(object sender, EventArgs e)
    {
        try
        {
            // 打开系统文件选择器，只显示txt文件
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "选择一个TXT文件", // 选择器标题
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.Android, new[] { "text/plain" } }, // 安卓用MIME类型过滤
                    { DevicePlatform.WinUI, new[] { ".txt" } }         // Windows用扩展名过滤
                })
            });

            if (result != null) // 用户选了文件（没按取消）
            {
                // 创建新书对象
                var newBook = new Book
                {
                    Title = result.FileName,                            // 文件名当书名
                    Progress = 0,                                       // 新书进度为0
                    LastReadTime = DateTime.Now.ToString("yyyy-MM-dd"), // 今天的日期
                    Source = "导入",                                    // 标记为导入
                    FilePath = result.FullPath                          // 文件路径
                };

                _books.Add(newBook); // 加到列表里

                // 刷新界面显示
                BookListView.ItemsSource = null;   // 先清空
                BookListView.ItemsSource = _books;  // 重新绑定

                // 提示导入成功
                await DisplayAlert("导入成功", $"已添加：{result.FileName}", "确定");
            }
        }
        catch (Exception ex) // 出错了
        {
            await DisplayAlert("导入失败", $"出错了：{ex.Message}", "确定");
        }
    }
}
