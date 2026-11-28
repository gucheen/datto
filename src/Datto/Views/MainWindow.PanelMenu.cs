using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
namespace Datto;
public partial class MainWindow {
 void ToggleFavoriteFilter(object sender, RoutedEventArgs e) {
  filter = filter == "favorite" ? "all" : "favorite";
  FavoriteTab.Content = filter == "favorite" ? "\uE735" : "\uE734";
  FavoriteTab.ToolTip = filter == "favorite" ? "显示全部历史" : "只看收藏";
  UpdateTabs(); Refresh(); Search.Focus();
 }
 void OpenPanelMenu(object sender, RoutedEventArgs e) {
  var menu = new ContextMenu { PlacementTarget = (Button)sender, Placement = PlacementMode.Bottom };
  menu.SetResourceReference(Control.BackgroundProperty, "Card");
  menu.SetResourceReference(Control.ForegroundProperty, "Text");
  var pause = new MenuItem { Header = paused ? "恢复监听" : "暂停监听" };
  pause.Click += (_,_) => ToggleListening();
  var settings = new MenuItem { Header = "设置…" };
  settings.Click += (_,_) => OpenSettings();
  var help = new MenuItem { Header = "快捷键", IsEnabled = false };
  var keys = new MenuItem { Header = "↑↓ 选择 · Enter 粘贴 · Ctrl 1–9 快速粘贴", IsEnabled = false };
  var preview = new MenuItem { Header = "Ctrl P 预览 · Esc 收起", IsEnabled = false };
  menu.Items.Add(pause); menu.Items.Add(settings); menu.Items.Add(new Separator());
  menu.Items.Add(help); menu.Items.Add(keys); menu.Items.Add(preview);
  menu.IsOpen = true;
 }
}
