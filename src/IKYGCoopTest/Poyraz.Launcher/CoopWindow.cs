using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Poyraz.Net;
using WinForms = System.Windows.Forms;

namespace Poyraz.Launcher;

// Orijinal launcher'ın yalnızca LAN co-op kısmı: sunucu kur, sunucu bul, katıl, oyunu LAN modunda başlat.
// Ağ kodu (Poyraz.Net) ve oyun hazırlığı (GameSetup) orijinalden değiştirilmeden alındı, protokol aynı.
internal class CoopWindow : Window
{
	private const int Port = 29555;

	private readonly Settings _set = new Settings();
	private readonly LanServer _server = new LanServer();
	private readonly List<Bot> _bots = new List<Bot>();
	private readonly DispatcherTimer _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.0) };
	private GameSetup _game;
	private bool _searching;
	private bool _joining;
	private int _watch;

	private readonly RadioButton _legacy = new RadioButton { Content = "GTA V Legacy", IsChecked = true, GroupName = "surum" };
	private readonly RadioButton _enhanced = new RadioButton { Content = "GTA V Enhanced", GroupName = "surum" };
	private readonly TextBox _dir = new TextBox { IsReadOnly = true };
	private readonly TextBox _name = new TextBox();
	private readonly TextBlock _checks = new TextBlock { TextWrapping = TextWrapping.Wrap };
	private readonly Button _restoreIni = new Button { Content = "ScriptHookVDotNet.ini'yi yedeğinden geri yükle", Visibility = Visibility.Collapsed, HorizontalAlignment = HorizontalAlignment.Left, Padding = new Thickness(10.0, 3.0, 10.0, 3.0) };
	private readonly RadioButton _free = new RadioButton { Content = "Serbest LAN (en fazla 8 kişi)", IsChecked = true, GroupName = "mod" };
	private readonly RadioButton _mission = new RadioButton { Content = "Co-op görev", GroupName = "mod" };
	private readonly ComboBox _missionBox = new ComboBox { IsEnabled = false };
	private readonly TextBox _hostPw = new TextBox();
	private readonly CheckBox _pvp = new CheckBox { Content = "PvP" };
	private readonly CheckBox _traffic = new CheckBox { Content = "Trafik senkronu", IsChecked = true };
	private readonly Button _hostBtn = new Button { Content = "Sunucu oluştur" };
	private readonly Button _stopBtn = new Button { Content = "Sunucuyu kapat", IsEnabled = false };
	private readonly Button _botBtn = new Button { Content = "Test botu ekle", IsEnabled = false };
	private readonly Button _hostPlayBtn = new Button { Content = "Kendi sunucunda oyna", IsEnabled = false };
	private readonly TextBlock _hostText = new TextBlock { TextWrapping = TextWrapping.Wrap, Text = "Sunucu kapalı." };
	private readonly ListBox _servers = new ListBox { Height = 110 };
	private readonly TextBlock _empty = new TextBlock { Foreground = Brushes.Gray, TextWrapping = TextWrapping.Wrap };
	private readonly TextBox _ip = new TextBox();
	private readonly PasswordBox _joinPw = new PasswordBox();
	private readonly Button _joinBtn = new Button { Content = "Katıl ve oyna" };
	private readonly TextBox _log = new TextBox { IsReadOnly = true, Height = 110, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, TextWrapping = TextWrapping.Wrap, FontFamily = new FontFamily("Consolas"), FontSize = 12.0 };

	public CoopWindow()
	{
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		Title = "IKYG Co-op Test v" + version.ToString(3);
		Width = 640.0;
		SizeToContent = SizeToContent.Height;
		ResizeMode = ResizeMode.CanMinimize;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		FontSize = 13.0;
		try
		{
			Icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location).Handle, Int32Rect.Empty, System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
		}
		catch (Exception)
		{
		}

		_enhanced.IsChecked = _set["surum"] == "enhanced";
		UseVersion();
		_name.Text = _set["ad"] != "" ? _set["ad"] : Environment.MachineName;
		foreach (Mission m in Missions.All)
		{
			_missionBox.Items.Add(new ComboBoxItem { Content = m.Id + " - " + m.Title, Tag = m });
		}
		_missionBox.SelectedIndex = 0;

		StackPanel root = new StackPanel { Margin = new Thickness(14.0) };
		Content = root;

		Button pick = new Button { Content = "Seç", Padding = new Thickness(12.0, 1.0, 12.0, 1.0) };
		pick.Click += (s, e) => PickDir();
		_legacy.Checked += (s, e) => UseVersion();
		_enhanced.Checked += (s, e) => UseVersion();
		_restoreIni.Click += (s, e) => RestoreIni();
		root.Children.Add(Group("Oyun", Line(_legacy, _enhanced), Row("Klasör", _dir, pick), Row("Oyuncu adı", _name), _checks, _restoreIni));

		_mission.Checked += (s, e) => ModeChanged();
		_free.Checked += (s, e) => ModeChanged();
		root.Children.Add(Group("Mod", Line(_free, _mission), Row("Görev", _missionBox)));

		_hostBtn.Click += (s, e) => Host();
		_stopBtn.Click += (s, e) => StopHost();
		_botBtn.Click += (s, e) => AddBot();
		_hostPlayBtn.Click += (s, e) => Launch(new IPEndPoint(IPAddress.Loopback, Port), _server.Password);
		root.Children.Add(Group("Sunucu kur", Row("Parola (boş = açık)", _hostPw), Line(_pvp, _traffic), Line(_hostBtn, _stopBtn, _botBtn, _hostPlayBtn), _hostText));

		_joinBtn.Click += (s, e) => Join();
		_servers.MouseDoubleClick += (s, e) =>
		{
			if (_servers.SelectedItem != null)
			{
				Join();
			}
		};
		_servers.SelectionChanged += (s, e) =>
		{
			if (_servers.SelectedItem != null)
			{
				_ip.Text = "";
			}
		};
		_ip.TextChanged += (s, e) =>
		{
			if (_ip.Text != "")
			{
				_servers.SelectedItem = null;
			}
		};
		root.Children.Add(Group("Sunucuya katıl", _servers, _empty, Row("ya da IP", _ip), Row("Parola", _joinPw), Line(_joinBtn)));

		Button fw = new Button { Content = "Güvenlik duvarı izni ekle (UDP " + Port + ")" };
		fw.Click += (s, e) => Firewall();
		root.Children.Add(Group("Kayıt", _log, Line(fw)));

		Closing += OnClosing;
		_timer.Tick += (s, e) => Refresh();
		_timer.Start();
		Loaded += (s, e) =>
		{
			_game.RemoveMod();
			Checks();
			Refresh();
			Log("Hazır. Protokol sürümü " + Proto.Version + ", port UDP " + Port + ". Yerel IP: " + LocalIp());
		};
	}

	private static GroupBox Group(string title, params UIElement[] items)
	{
		StackPanel panel = new StackPanel { Margin = new Thickness(6.0) };
		foreach (UIElement item in items)
		{
			if (item is FrameworkElement fe)
			{
				fe.Margin = new Thickness(0.0, 3.0, 0.0, 3.0);
			}
			panel.Children.Add(item);
		}
		return new GroupBox { Header = title, Content = panel, Margin = new Thickness(0.0, 0.0, 0.0, 8.0) };
	}

	private static Grid Row(string label, FrameworkElement field, FrameworkElement extra = null)
	{
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140.0) });
		grid.ColumnDefinitions.Add(new ColumnDefinition());
		grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		TextBlock text = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center };
		grid.Children.Add(text);
		Grid.SetColumn(field, 1);
		grid.Children.Add(field);
		if (extra != null)
		{
			extra.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
			Grid.SetColumn(extra, 2);
			grid.Children.Add(extra);
		}
		return grid;
	}

	private static WrapPanel Line(params FrameworkElement[] items)
	{
		WrapPanel panel = new WrapPanel();
		foreach (FrameworkElement item in items)
		{
			item.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
			if (item is Button b)
			{
				b.Padding = new Thickness(10.0, 3.0, 10.0, 3.0);
			}
			panel.Children.Add(item);
		}
		return panel;
	}

	private bool MissionMode => _server.Running ? _server.Missions : _mission.IsChecked == true;

	private int MissionId => MissionMode && _missionBox.SelectedItem is ComboBoxItem item ? ((Mission)item.Tag).Id : 0;

	private void ModeChanged()
	{
		bool m = _mission.IsChecked == true;
		_missionBox.IsEnabled = m;
		_pvp.IsEnabled = !m;
		_traffic.IsEnabled = !m;
		_hostBtn.Content = m ? "Görev sunucusu oluştur" : "Sunucu oluştur";
	}

	private void Log(string s)
	{
		_log.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + s + "\r\n");
		_log.ScrollToEnd();
	}

	private void Checks()
	{
		List<string> lines = new List<string>();
		if (!_game.HasGame)
		{
			lines.Add("✗ " + (IsEnhanced ? "GTA V Enhanced" : "GTA V Legacy") + " bulunamadı. Seç'e basıp oyunun klasörünü göster.");
		}
		else
		{
			lines.Add("✓ " + _game.Title + " (" + _game.Starter + ")");
			lines.Add(_game.HasHook ? "✓ ScriptHookV " + _game.HookVersion + (_game.HookTooOld ? "  (oyun sürümünü tanımıyor, güncelle)" : "") : "✗ ScriptHookV eksik (ScriptHookV.dll + " + _game.LoaderName + ")");
			lines.Add(_game.HasDotNet ? (_game.DotNetOk ? "✓ " : "✗ ") + "ScriptHookVDotNet " + _game.DotNetVersion + (_game.DotNetOk ? "" : "  (en az " + _game.DotNetMin + " gerekli)") : "✗ ScriptHookVDotNet eksik (ScriptHookVDotNet.asi + ScriptHookVDotNet3.dll)");
			lines.Add("• LAN modu oyun başlarken scripts klasörüne kurulur, oyun kapanınca kaldırılır.");
			if (!_game.ScriptsOk)
			{
				lines.Add("✗ ScriptHookVDotNet.ini script klasörü olarak \"" + _game.ScriptsLocation + "\" gösteriyor, mod yüklenmez. " + (_game.HasIniBackup ? "Aşağıdaki düğmeyle eski hâline döndürebilirsin." : "ScriptsLocation satırını silip ya da \"scripts\" yapıp tekrar dene."));
			}
		}
		_checks.Text = string.Join("\n", lines);
		_restoreIni.Visibility = _game.HasGame && !_game.ScriptsOk && _game.HasIniBackup ? Visibility.Visible : Visibility.Collapsed;
	}

	// Orijinal launcher'la aynı ayar anahtarları: Legacy klasörü "oyun", Enhanced klasörü "oyun2".
	private bool IsEnhanced => _enhanced.IsChecked == true;

	private string DirKey => IsEnhanced ? "oyun2" : "oyun";

	private void UseVersion()
	{
		string dir = _set[DirKey];
		GameSetup g = new GameSetup(dir);
		if (!g.HasGame || g.Enhanced != IsEnhanced)
		{
			dir = GameSetup.FindGame(IsEnhanced);
		}
		_game = new GameSetup(dir);
		_dir.Text = dir;
		_set["surum"] = IsEnhanced ? "enhanced" : "legacy";
		if (IsLoaded)
		{
			Checks();
		}
	}

	private void RestoreIni()
	{
		if (MessageBox.Show("ScriptHookVDotNet.ini, " + _game.Dir + " içindeki .poyraz-yedek dosyasıyla değiştirilecek. Devam edilsin mi?", Title, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			_game.RestoreIni();
			Log("ScriptHookVDotNet.ini yedeğinden geri yüklendi. Script klasörü: " + _game.ScriptsLocation);
		}
		catch (Exception ex)
		{
			Log("Geri yüklenemedi: " + ex.Message);
		}
		Checks();
	}

	private void PickDir()
	{
		using WinForms.FolderBrowserDialog dlg = new WinForms.FolderBrowserDialog { Description = "GTA5.exe dosyasının olduğu klasörü seç", SelectedPath = _game.Dir };
		if (dlg.ShowDialog() != WinForms.DialogResult.OK)
		{
			return;
		}
		GameSetup g = new GameSetup(dlg.SelectedPath);
		if (!g.HasGame)
		{
			Log("Bu klasörde GTA V ve başlatıcısı (PlayGTAV.exe, GTAVLauncher.exe ya da PlayGTAV.bat) yok.");
			return;
		}
		_set[g.Enhanced ? "oyun2" : "oyun"] = g.Dir;
		if (g.Enhanced != IsEnhanced)
		{
			Log("Bu klasör " + g.Title + ", o sürüme geçildi.");
			(g.Enhanced ? _enhanced : _legacy).IsChecked = true;
			return;
		}
		_game = g;
		_dir.Text = g.Dir;
		Checks();
	}

	private string PlayerName()
	{
		string text = Proto.Clean(_name.Text, 20);
		if (text == "")
		{
			text = Environment.MachineName;
		}
		_set["ad"] = text;
		return text;
	}

	private async void Refresh()
	{
		if (WindowState == WindowState.Minimized)
		{
			return;
		}
		if (_server.Running)
		{
			List<RosterEntry> list = _server.Players();
			_hostText.Text = (_server.Missions ? "Görev sunucun açık: " : "Sunucun açık: ") + _server.Name + "  •  " + LocalIp() + "\n" + (_server.Password == "" ? "Parola yok, herkes girebilir" : "Parola: " + _server.Password) + "\n" + (list.Count == 0 ? "Henüz kimse yok." : list.Count + "/" + _server.Max + ": " + string.Join(", ", list.Select(x => x.Name + (x.InGame ? " (oyunda, " + x.Ping + " ms)" : " (bağlı, oyundan konum gelmiyor)"))));
		}
		if (_searching)
		{
			return;
		}
		_searching = true;
		try
		{
			Fill(await Task.Run(() => Discovery.Find()));
		}
		catch (SocketException ex)
		{
			_empty.Text = "Ağ aranamadı: " + ex.Message;
			_empty.Visibility = Visibility.Visible;
		}
		finally
		{
			_searching = false;
		}
	}

	private void Fill(List<ServerInfo> found)
	{
		string selected = _servers.SelectedItem is ListBoxItem sel ? ((ServerInfo)sel.Tag).EndPoint.ToString() : null;
		_servers.Items.Clear();
		foreach (ServerInfo info in found)
		{
			ListBoxItem item = new ListBoxItem
			{
				Content = info.Name + (info.Locked ? "  (parolalı)" : "") + "   —   " + (info.Missions ? "Görev, " : info.Pvp ? "PvP, " : "") + info.Players + "/" + info.Max + " kişi  •  " + info.EndPoint.Address,
				Tag = info
			};
			_servers.Items.Add(item);
			if (info.EndPoint.ToString() == selected)
			{
				_servers.SelectedItem = item;
			}
		}
		_empty.Text = "Açık sunucu aranıyor... Yoksa yukarıdan sen oluştur ya da sunucunun IP adresini yaz.";
		_empty.Visibility = found.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
	}

	private void Host()
	{
		string name = PlayerName();
		bool missions = _mission.IsChecked == true;
		try
		{
			_server.Start(name + (missions ? " ekibi" : " sunucusu"), 8, !missions && _pvp.IsChecked == true, missions || _traffic.IsChecked == true, Port, _hostPw.Text, missions);
		}
		catch (SocketException ex)
		{
			Log("Sunucu açılamadı (UDP " + Port + "): " + ex.Message);
			return;
		}
		Log("Sunucu açıldı: " + _server.Name + (missions ? ", görev " + MissionId : "") + ", parola " + (_server.Password == "" ? "yok" : "var"));
		HostUi(on: true);
		Refresh();
	}

	private void StopHost()
	{
		foreach (Bot bot in _bots)
		{
			bot.Dispose();
		}
		_bots.Clear();
		bool was = _server.Running;
		_server.Dispose();
		HostUi(on: false);
		_hostText.Text = "Sunucu kapalı.";
		if (was)
		{
			Log("Sunucu kapatıldı.");
		}
	}

	private void HostUi(bool on)
	{
		_hostBtn.IsEnabled = !on;
		_stopBtn.IsEnabled = on;
		_botBtn.IsEnabled = on;
		_hostPlayBtn.IsEnabled = on;
		_legacy.IsEnabled = !on;
		_enhanced.IsEnabled = !on;
		_free.IsEnabled = !on;
		_mission.IsEnabled = !on;
		_hostPw.IsEnabled = !on;
	}

	private void AddBot()
	{
		_bots.Add(new Bot(new IPEndPoint(IPAddress.Loopback, Port), _bots.Count + 1, _server.Password));
		Log("Test botu eklendi (" + _bots.Count + "/3).");
		if (_bots.Count >= 3)
		{
			_botBtn.IsEnabled = false;
		}
	}

	private void Join()
	{
		string text = _ip.Text.Trim();
		IPEndPoint ep;
		if (text != "")
		{
			if (text.Split('.').Length != 4 || !IPAddress.TryParse(text, out IPAddress address))
			{
				Log("IP adresi hatalı. Örnek: 192.168.1.25");
				return;
			}
			ep = new IPEndPoint(address, Port);
		}
		else if (_servers.SelectedItem is ListBoxItem item)
		{
			ep = ((ServerInfo)item.Tag).EndPoint;
		}
		else
		{
			Log("Önce listeden bir sunucu seç ya da IP adresi yaz.");
			return;
		}
		TryJoin(ep, _server.Running && IPAddress.IsLoopback(ep.Address) ? _server.Password : _joinPw.Password);
	}

	private async void TryJoin(IPEndPoint ep, string password)
	{
		if (_joining)
		{
			return;
		}
		_joining = true;
		try
		{
			password = Proto.Clean(password, 20);
			Log(ep + " kontrol ediliyor...");
			string text = await Task.Run(() => Discovery.Check(ep, password));
			if (text == "")
			{
				_joinPw.Password = "";
				Launch(ep, password);
			}
			else if (text == LanServer.WrongPassword)
			{
				Log(password == "" ? "Bu sunucu parolalı. Parolayı yaz." : "Parola yanlış.");
				_joinPw.Password = "";
				_joinPw.Focus();
			}
			else if (text == null)
			{
				Log("Sunucu yanıt vermiyor. Açık olduğundan, güvenlik duvarının izin verdiğinden ve iki tarafta da aynı protokol sürümü olduğundan emin ol.");
			}
			else
			{
				Log(text.StartsWith("Cok") ? "Çok fazla yanlış parola. Yarım dakika bekle." : "Sunucu cevabı: " + text);
			}
		}
		catch (SocketException ex)
		{
			Log("Sunucuya ulaşılamadı: " + ex.Message);
		}
		finally
		{
			_joining = false;
		}
	}

	private void Launch(IPEndPoint ep, string password)
	{
		if (_game.HasGame && !_game.ScriptsOk)
		{
			Log("Başlatılmadı: ScriptHookVDotNet.ini script klasörü olarak \"" + _game.ScriptsLocation + "\" gösteriyor, mod scripts klasöründen yüklenmez.");
			return;
		}
		try
		{
			_game.Prepare(Mode.Lan, ep.Address.ToString(), ep.Port, PlayerName(), password, MissionId);
			string starter = _game.Start(Mode.Lan);
			Log(_game.Title + " LAN modunda başlatıldı (" + starter + ") → " + ep + (MissionId != 0 ? ", görev " + MissionId : ""));
			Checks();
			WindowState = WindowState.Minimized;
			Watch();
		}
		catch (Exception ex)
		{
			Log(ex is UnauthorizedAccessException ? "Oyun klasörüne yazma izni yok. Aracı yönetici olarak çalıştır." : ex.Message);
		}
	}

	// ScriptHookV'nin "bilinmeyen oyun sürümü" penceresini kapatır, oyun kapanınca izlemeyi bırakır.
	private async void Watch()
	{
		int id = ++_watch;
		Stopwatch sw = Stopwatch.StartNew();
		bool seen = false;
		int gone = 0;
		while (id == _watch)
		{
			bool early = sw.Elapsed.TotalMinutes < 5.0;
			int prompt = early ? await Task.Run(() => HookPrompt.Dismiss()) : 0;
			if (prompt == 2)
			{
				Log("Oyun güncellenmiş, ScriptHookV bu sürümü tanımıyor. Modlar çalışmayabilir.");
			}
			bool running = await Task.Run(() => GameSetup.IsRunning());
			seen |= running;
			gone = running ? 0 : gone + 1;
			if (!seen ? !early : (gone > 5 && !early) || gone > 20)
			{
				break;
			}
			await Task.Delay(early ? 300 : 3000);
		}
		if (id == _watch)
		{
			_game.RemoveMod();
			Log("Oyun kapandı, LAN modu scripts klasöründen kaldırıldı.");
		}
	}

	private static string LocalIp()
	{
		return string.Join(" / ", from n in NetworkInterface.GetAllNetworkInterfaces()
			where n.OperationalStatus == OperationalStatus.Up && n.GetIPProperties().GatewayAddresses.Count > 0
			from a in n.GetIPProperties().UnicastAddresses
			where a.Address.AddressFamily == AddressFamily.InterNetwork
			select a.Address.ToString());
	}

	private void Firewall()
	{
		string args = "advfirewall firewall add rule name=\"IKYG LAN Co-op Test\" dir=in action=allow protocol=UDP localport=" + Port + " remoteip=localsubnet profile=any program=\"" + Assembly.GetExecutingAssembly().Location + "\"";
		try
		{
			using Process p = Process.Start(new ProcessStartInfo("netsh", args)
			{
				Verb = "runas",
				UseShellExecute = true,
				WindowStyle = ProcessWindowStyle.Hidden
			});
			p.WaitForExit(15000);
			Log(p.HasExited && p.ExitCode == 0 ? "Güvenlik duvarı izni eklendi." : "Güvenlik duvarı izni eklenemedi.");
		}
		catch (Win32Exception)
		{
			Log("Yönetici onayı verilmedi, izin eklenmedi.");
		}
	}

	private void OnClosing(object s, CancelEventArgs e)
	{
		int n = _server.Running ? _server.Players().Count(p => !p.Name.StartsWith(Bot.NamePrefix)) : 0;
		if (n > 0 && MessageBox.Show("Sunucunda " + n + " oyuncu var. Kapatırsan herkesin bağlantısı kopar. Kapatılsın mı?", "IKYG Co-op Test", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
		{
			e.Cancel = true;
			return;
		}
		StopHost();
		_watch++;
		_game.RemoveMod();
	}
}
