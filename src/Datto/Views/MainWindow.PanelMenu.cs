using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
namespace Datto;
public partial class MainWindow {
 static string AppVersion => typeof(MainWindow).Assembly.GetName().Version?.ToString(3) ?? "—";
 void ToggleFavoriteFilter(object sender, RoutedEventArgs e) {
  filter = filter == "favorite" ? "all" : "favorite";
  FavoriteTab.Content = filter == "favorite" ? "\uE735" : "\uE734";
  FavoriteTab.ToolTip = filter == "favorite" ? "显示全部历史" : "只看收藏";
  UpdateTabs(); Refresh(); Search.Focus();
 }
 void OpenPanelMenu(object sender, RoutedEventArgs e) {
  var menu = new ContextMenu { PlacementTarget = (Button)sender, Placement = PlacementMode.Bottom };
  menu.SetResourceReference(Control.BackgroundProperty, "PopupSurface");
  menu.SetResourceReference(Control.ForegroundProperty, "Text");
  var pause = new MenuItem { Header = paused ? "恢复监听" : "暂停监听" };
  pause.Click += (_,_) => ToggleListening();
  var settings = new MenuItem { Header = "设置…" };
  settings.Click += (_,_) => OpenSettings();
  var preview = new MenuItem { Header = "预览选中内容", InputGestureText = "Ctrl+P" };
  preview.Click += (_,_) => ShowPreview();
  var close = new MenuItem { Header = "收起面板", InputGestureText = "Esc" };
  close.Click += (_,_) => Dismiss();
  menu.Items.Add(preview); menu.Items.Add(pause); menu.Items.Add(settings);
  menu.Items.Add(new Separator()); menu.Items.Add(close);
  menu.Items.Add(new Separator()); menu.Items.Add(new MenuItem { Header = "Datto " + AppVersion, IsEnabled = false });
  menu.IsOpen = true;
 }
}
