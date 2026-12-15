using System.Runtime.InteropServices;
using System.Windows;

namespace StageManager.Services
{
	/// <summary>
	/// Which screen edge the sidebar docks to, and every number that follows from it.
	/// <para>
	/// The side is read once, when the process starts, and never changes while it runs.
	/// Several things are baked in at that point and cannot follow a live change: the XAML
	/// pulls its alignment, padding and hover origin from here through <c>x:Static</c>, and
	/// every tile caches a transform solved for one side. So the tray-menu toggle only
	/// stores the choice, and it takes effect on the next start.
	/// </para>
	/// <para>
	/// Everything here is written so that the left side reproduces the pre-existing
	/// behaviour exactly — left is the identity case, right is the mirror image.
	/// </para>
	/// </summary>
	public static class SidebarLayout
	{
		/// <summary>True when the sidebar is docked to the right edge of the primary monitor.</summary>
		public static readonly bool IsRight = Settings.GetSidebarOnRight();

		/// <summary>
		/// True when the cards are drawn flat instead of tilted in 3D. Unlike the side, this can
		/// change while the app runs: nothing is baked in, the tilt angles and card sizes are
		/// re-read from here whenever they are computed.
		/// </summary>
		public static bool Flat3D { get; set; } = Settings.GetDisable3DEffect();

		/// <summary>Whether app icons get a rounded contrast-coloured backing. Live.</summary>
		public static bool IconBackgrounds { get; set; } = Settings.GetIconBackgrounds();

		/// <summary>
		/// True when each monitor gets a sidebar of its own. Read once at startup: the windows
		/// are created then, so the tray toggle only stores the choice.
		/// </summary>
		public static readonly bool SidebarPerMonitor = Settings.GetSidebarPerMonitor();

		/// <summary>
		/// Whether a scene switch only touches the monitors the new scene lives on. Live. Only
		/// meaningful with more than one monitor; see <see cref="MonitorAwareActive"/>.
		/// </summary>
		public static bool MonitorAwareSwitching { get; set; } = Settings.GetMonitorAwareSwitching();

		/// <summary>True when per-monitor switching is on AND there is more than one monitor.</summary>
		public static bool MonitorAwareActive => MonitorAwareSwitching && System.Windows.Forms.Screen.AllScreens.Length > 1;

		/// <summary>Card size choices offered in the tray menu, as multipliers of the default.</summary>
		public static readonly double[] CardSizeFactors = { 0.8, 1.0, 1.25, 1.5 };
		public static readonly string[] CardSizeNames = { "Small", "Medium", "Large", "Extra large" };

		private static int _cardSizeStep = ClampStep(Settings.GetCardSizeStep());

		/// <summary>Index into <see cref="CardSizeFactors"/>. Live: card sizes are re-read from here.</summary>
		public static int CardSizeStep
		{
			get => _cardSizeStep;
			set => _cardSizeStep = ClampStep(value);
		}

		public static double CardSizeFactor => CardSizeFactors[_cardSizeStep];

		private static int ClampStep(int step) => step < 0 ? 0 : step >= CardSizeFactors.Length ? CardSizeFactors.Length - 1 : step;

		/// <summary>
		/// Widest a card may be. The strip is 240 DIP wide with <see cref="ListPadding"/> on the
		/// screen side, so anything wider would be cut off by the window edge. Without this cap a
		/// wide window, or a short one that the 96 DIP height floor scales up, lost its far end.
		/// </summary>
		public const double MaxCardWidthDip = 240.0 - 22.0 - 2.0;

		/// <summary>
		/// Multiplier for every card-edge angle. The tilt law and the DPs use "positive = right
		/// end rises"; a card on the right edge is the horizontal mirror image of one on the
		/// left, and mirroring a slope negates it.
		/// </summary>
		public static double TiltSign => IsRight ? -1.0 : 1.0;

		/// <summary>Side a tile pins its edge to — the edge facing the screen border.</summary>
		public static HorizontalAlignment TileAlignment => IsRight ? HorizontalAlignment.Right : HorizontalAlignment.Left;

		/// <summary>Where a hovered tile's scale is anchored: its screen-side edge, so it grows toward the stage.</summary>
		public static Point HoverOrigin => IsRight ? new Point(1.0, 0.5) : new Point(0.0, 0.5);

		/// <summary>Gap between the tiles and the screen border.</summary>
		public static Thickness ListPadding => IsRight ? new Thickness(0, 0, 22, 0) : new Thickness(22, 0, 0, 0);

		/// <summary>
		/// <see cref="Window.Left"/> (DIPs) of the sidebar when it is showing. The left side keeps
		/// the literal 0 it always had.
		/// </summary>
		public static double DockedLeft(double sidebarWidth)
			=> IsRight ? SystemParameters.WorkArea.Right - sidebarWidth : 0.0;

		/// <summary>
		/// <see cref="Window.Left"/> (DIPs) of the sidebar when it is parked off-screen. Parked,
		/// not hidden, so DWM keeps compositing the tiles.
		/// </summary>
		public static double ParkedLeft(double sidebarWidth)
			=> IsRight ? SystemParameters.WorkArea.Right : -sidebarWidth;

		/// <summary>
		/// Starting X offset for the slide-in of an overlay that travels with the sidebar, and
		/// the end offset of the slide-out. Negative moves it off the left edge, positive off
		/// the right.
		/// </summary>
		public static double SlideOffset(double sidebarWidth) => IsRight ? sidebarWidth : -sidebarWidth;

		/// <summary>
		/// Right edge of the primary monitor's work area in physical pixels — the same space
		/// as global mouse-hook coordinates and window rects. A call per mouse move is fine:
		/// this is one cheap user32 call.
		/// </summary>
		public static double WorkAreaRightPhysical()
		{
			return SystemParametersInfo(SPI_GETWORKAREA, 0, out var rect, 0)
				? rect.Right
				: GetSystemMetrics(SM_CXSCREEN);
		}

		/// <summary>Right edge of the primary monitor in physical pixels.</summary>
		public static double ScreenRightPhysical() => GetSystemMetrics(SM_CXSCREEN);

		private const int SM_CXSCREEN = 0;
		private const uint SPI_GETWORKAREA = 0x0030;

		[StructLayout(LayoutKind.Sequential)]
		private struct RECT
		{
			public int Left, Top, Right, Bottom;
		}

		[DllImport("user32.dll")]
		private static extern int GetSystemMetrics(int nIndex);

		[DllImport("user32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, out RECT pvParam, uint fWinIni);
	}
}
