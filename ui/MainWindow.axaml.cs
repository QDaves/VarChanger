using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using System.Diagnostics;
using System.Text.Json;
using VarChanger.Core;

namespace VarChanger.ui;

public partial class MainWindow : Window
{
    private readonly Extension ext;
    private readonly string configpath;
    private bool isunity;

    public MainWindow(Extension extension)
    {
        InitializeComponent();
        configpath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VarChanger", "config.json");
        ext = extension;
        loadconfig();
        updatemode();
    }

    private void minimize_click(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void close_click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void titlebar_press(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        BeginMoveDrag(e);
    }

    private void flash_click(object? sender, RoutedEventArgs e)
    {
        isunity = false;
        ext.setmode(false);
        updatemode();
        saveconfig();
    }

    private void unity_click(object? sender, RoutedEventArgs e)
    {
        isunity = true;
        ext.setmode(true);
        updatemode();
        saveconfig();
    }

    private void updatemode()
    {
        if (btn_flash != null && btn_unity != null)
        {
            if (isunity)
            {
                btn_flash.Background = new SolidColorBrush(Color.Parse("#2D2D30"));
                btn_unity.Background = new SolidColorBrush(Color.Parse("#007ACC"));
            }
            else
            {
                btn_flash.Background = new SolidColorBrush(Color.Parse("#007ACC"));
                btn_unity.Background = new SolidColorBrush(Color.Parse("#2D2D30"));
            }
        }
    }

    private void loadconfig()
    {
        try
        {
            if (File.Exists(configpath))
            {
                var json = File.ReadAllText(configpath);
                var config = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

                if (config != null)
                {
                    if (config.ContainsKey("mode"))
                    {
                        isunity = config["mode"] == "unity";
                        ext.setmode(isunity);
                    }
                    if (config.ContainsKey("external_variables"))
                    {
                        txt_extvars.Text = config["external_variables"];
                        ext.setgamedata("external_variables", config["external_variables"]);
                    }
                    if (config.ContainsKey("furnidata"))
                    {
                        txt_furnidata.Text = config["furnidata"];
                        ext.setgamedata("furnidata", config["furnidata"]);
                    }
                    if (config.ContainsKey("productdata"))
                    {
                        txt_productdata.Text = config["productdata"];
                        ext.setgamedata("productdata", config["productdata"]);
                    }
                    if (config.ContainsKey("external_texts"))
                    {
                        txt_externaltexts.Text = config["external_texts"];
                        ext.setgamedata("external_texts", config["external_texts"]);
                    }
                    if (config.ContainsKey("figurepartlist"))
                    {
                        txt_figurepartlist.Text = config["figurepartlist"];
                        ext.setgamedata("figurepartlist", config["figurepartlist"]);
                    }
                }
            }
        }
        catch
        {
        }
    }

    private void saveconfig()
    {
        try
        {
            var config = new Dictionary<string, string>
            {
                ["mode"] = isunity ? "unity" : "flash"
            };

            if (!string.IsNullOrEmpty(txt_extvars.Text))
                config["external_variables"] = txt_extvars.Text;
            if (!string.IsNullOrEmpty(txt_furnidata.Text))
                config["furnidata"] = txt_furnidata.Text;
            if (!string.IsNullOrEmpty(txt_productdata.Text))
                config["productdata"] = txt_productdata.Text;
            if (!string.IsNullOrEmpty(txt_externaltexts.Text))
                config["external_texts"] = txt_externaltexts.Text;
            if (!string.IsNullOrEmpty(txt_figurepartlist.Text))
                config["figurepartlist"] = txt_figurepartlist.Text;

            var dir = Path.GetDirectoryName(configpath);
            if (dir != null && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(configpath, json);
        }
        catch
        {
        }
    }

    private void clear_click(object? sender, RoutedEventArgs e)
    {
        txt_extvars.Text = "";
        txt_furnidata.Text = "";
        txt_productdata.Text = "";
        txt_externaltexts.Text = "";
        txt_figurepartlist.Text = "";

        ext.removegamedata("external_variables");
        ext.removegamedata("furnidata");
        ext.removegamedata("productdata");
        ext.removegamedata("external_texts");
        ext.removegamedata("figurepartlist");

        saveconfig();
    }

    private async void selectextvars_click(object? sender, RoutedEventArgs e)
    {
        var file = await selectfile();
        if (file != null)
        {
            txt_extvars.Text = file;
            ext.setgamedata("external_variables", file);
            saveconfig();
        }
    }

    private async void selectfurnidata_click(object? sender, RoutedEventArgs e)
    {
        var file = await selectfile();
        if (file != null)
        {
            txt_furnidata.Text = file;
            ext.setgamedata("furnidata", file);
            saveconfig();
        }
    }

    private async void selectproductdata_click(object? sender, RoutedEventArgs e)
    {
        var file = await selectfile();
        if (file != null)
        {
            txt_productdata.Text = file;
            ext.setgamedata("productdata", file);
            saveconfig();
        }
    }

    private async void selectexternaltexts_click(object? sender, RoutedEventArgs e)
    {
        var file = await selectfile();
        if (file != null)
        {
            txt_externaltexts.Text = file;
            ext.setgamedata("external_texts", file);
            saveconfig();
        }
    }

    private async void selectfigurepartlist_click(object? sender, RoutedEventArgs e)
    {
        var file = await selectfile();
        if (file != null)
        {
            txt_figurepartlist.Text = file;
            ext.setgamedata("figurepartlist", file);
            saveconfig();
        }
    }

    private async void loadedit_extvars_click(object? sender, RoutedEventArgs e)
    {
        await loadeditfile("external_variables", txt_extvars);
    }

    private async void loadedit_furnidata_click(object? sender, RoutedEventArgs e)
    {
        await loadeditfile("furnidata", txt_furnidata);
    }

    private async void loadedit_productdata_click(object? sender, RoutedEventArgs e)
    {
        await loadeditfile("productdata", txt_productdata);
    }

    private async void loadedit_externaltexts_click(object? sender, RoutedEventArgs e)
    {
        await loadeditfile("external_texts", txt_externaltexts);
    }

    private async void loadedit_figurepartlist_click(object? sender, RoutedEventArgs e)
    {
        await loadeditfile("figurepartlist", txt_figurepartlist);
    }

    private async Task loadeditfile(string name, TextBox textbox)
    {
        try
        {
            var handler = new HttpClientHandler
            {
                UseProxy = false
            };

            using var client = new HttpClient(handler);
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

            var hashesurl = isunity ? "https://www.habbo.com/gamedata/hashes2" : "https://www.habbo.com/gamedata/hashes";
            var hashesjson = await client.GetStringAsync(hashesurl);
            using var doc = JsonDocument.Parse(hashesjson);
            var hashes = doc.RootElement.GetProperty("hashes");

            string? fileurl = null;
            foreach (var hash in hashes.EnumerateArray())
            {
                var hashname = hash.GetProperty("name").GetString();
                if (hashname == name)
                {
                    var url = hash.GetProperty("url").GetString();
                    var hashvalue = hash.GetProperty("hash").GetString();
                    fileurl = $"{url}/{hashvalue}";
                    break;
                }
            }

            if (fileurl == null)
                return;

            var tempdir = Path.Combine(Path.GetTempPath(), "VarChanger");
            if (!Directory.Exists(tempdir))
                Directory.CreateDirectory(tempdir);

            var filepath = Path.Combine(tempdir, $"{name}.txt");

            var content = await client.GetStringAsync(fileurl);
            await File.WriteAllTextAsync(filepath, content);

            var startinfo = new ProcessStartInfo
            {
                FileName = filepath,
                UseShellExecute = true
            };

            Process.Start(startinfo);

            textbox.Text = filepath;
            ext.setgamedata(name, filepath);
            saveconfig();

            await Task.Delay(500);

            var watcher = new FileSystemWatcher(tempdir)
            {
                Filter = Path.GetFileName(filepath),
                NotifyFilter = NotifyFilters.LastWrite,
                EnableRaisingEvents = true
            };

            var extension = ext;
            watcher.Changed += (s, e) =>
            {
                Task.Delay(100).ContinueWith(_ =>
                {
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    {
                        extension.setgamedata(name, filepath);
                        saveconfig();
                    });
                });
            };
        }
        catch (Exception ex)
        {
            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(async () =>
            {
                var dialog = new Window
                {
                    Title = "Error",
                    Width = 400,
                    Height = 150,
                    Content = new TextBlock
                    {
                        Text = $"Failed to load file: {ex.Message}",
                        Margin = new Avalonia.Thickness(20),
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap
                    }
                };
                await dialog.ShowDialog(this);
            });
        }
    }

    private async Task<string?> selectfile()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select file",
            AllowMultiple = false
        });

        return files.Count > 0 ? files[0].Path.LocalPath : null;
    }
}
