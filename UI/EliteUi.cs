using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace YMH219_Translator.UI
{
    /// <summary>
    /// Dil öğrenmeye odaklı sıcak, ferah ve şirin pastel tema paleti ve tipografi yardımcıları.
    /// </summary>
    public static class LingoTheme
    {
        // Sıcak krem / kitap kağıdı zemin ve saf beyaz kartlar
        public static readonly Color BgCanvas = Color.FromArgb(250, 246, 240);
        public static readonly Color BgCard = Color.FromArgb(255, 255, 255);
        public static readonly Color BgSurfaceSoft = Color.FromArgb(247, 243, 236);
        public static readonly Color BgInput = Color.FromArgb(252, 250, 246);
        public static readonly Color BgRowEven = Color.FromArgb(255, 255, 255);
        public static readonly Color BgRowOdd = Color.FromArgb(251, 248, 243);
        public static readonly Color BgRowSelected = Color.FromArgb(239, 235, 255);
        public static readonly Color BgRowHover = Color.FromArgb(246, 243, 255);

        public static readonly Color BorderWarm = Color.FromArgb(231, 223, 211);
        public static readonly Color ShadowWarm = Color.FromArgb(223, 213, 198);

        // Yumuşak koyu mürekkep tonları (keskin siyah yerine göz dostu)
        public static readonly Color TextPrimary = Color.FromArgb(47, 45, 62);
        public static readonly Color TextSecondary = Color.FromArgb(116, 112, 134);
        public static readonly Color TextMuted = Color.FromArgb(156, 150, 168);

        // Şirin ve enerjik dil öğrenme vurgu renkleri
        public static readonly Color Mint = Color.FromArgb(34, 181, 115);
        public static readonly Color MintDark = Color.FromArgb(24, 145, 90);
        public static readonly Color MintSoft = Color.FromArgb(230, 248, 239);

        public static readonly Color Lavender = Color.FromArgb(124, 92, 252);
        public static readonly Color LavenderDark = Color.FromArgb(95, 64, 218);
        public static readonly Color LavenderSoft = Color.FromArgb(239, 235, 255);

        public static readonly Color Sky = Color.FromArgb(46, 158, 240);
        public static readonly Color SkyDark = Color.FromArgb(30, 126, 200);
        public static readonly Color SkySoft = Color.FromArgb(232, 245, 255);

        public static readonly Color Coral = Color.FromArgb(245, 110, 86);
        public static readonly Color CoralDark = Color.FromArgb(208, 78, 56);
        public static readonly Color CoralSoft = Color.FromArgb(255, 238, 234);

        public static readonly Color Honey = Color.FromArgb(242, 168, 29);
        public static readonly Color HoneyDark = Color.FromArgb(204, 134, 12);
        public static readonly Color HoneySoft = Color.FromArgb(255, 246, 224);

        public static Font Display(float sizePx, FontStyle style = FontStyle.Bold)
            => new Font("Candara", sizePx, style, GraphicsUnit.Pixel);

        public static Font Body(float sizePx, FontStyle style = FontStyle.Regular)
            => new Font("Segoe UI Variable Text", sizePx, style, GraphicsUnit.Pixel);

        public static Font LabelBold(float sizePx)
            => new Font("Candara", sizePx, FontStyle.Bold, GraphicsUnit.Pixel);

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int maxR = Math.Min(bounds.Width, bounds.Height) / 2;
            int r = Math.Min(radius, Math.Max(0, maxR - 1));
            int d = r * 2;
            var path = new GraphicsPath();
            if (r <= 0 || bounds.Width <= 2 || bounds.Height <= 2)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Şirin vektörel konuşma balonu maskotlu, yumuşak pastel üst öğrenme başlığı.
    /// </summary>
    public class LingoHeaderBar : Panel
    {
        public string BrandTitle { get; set; } = "LingoDefter";
        public string Subtitle { get; set; } = "Çok Dilli Sözlük, Telaffuz & Kelime Öğrenme Arkadaşın";
        public string StatusText { get; set; } = "Çevrimiçi · Hazır";
        public Color StatusColor { get; set; } = LingoTheme.Mint;
        public int StreakCount { get; set; } = 0;
        public int FavoriteCount { get; set; } = 0;

        public LingoHeaderBar()
        {
            Dock = DockStyle.Top;
            Height = 76;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Yumuşak beyaz-lavanta-krem üst şerit
            using (var br = new LinearGradientBrush(ClientRectangle,
                Color.FromArgb(255, 255, 255), Color.FromArgb(248, 244, 255), LinearGradientMode.Horizontal))
            {
                g.FillRectangle(br, ClientRectangle);
            }

            // Şirin vektörel maskot rozeti (konuşma balonu + gülümseme)
            Rectangle mascotBg = new Rectangle(22, 14, 48, 48);
            using (var path = LingoTheme.RoundedRect(mascotBg, 15))
            using (var grad = new LinearGradientBrush(mascotBg, LingoTheme.Mint, LingoTheme.Sky, LinearGradientMode.ForwardDiagonal))
            {
                g.FillPath(grad, path);
            }

            // Beyaz konuşma balonu gövdesi
            Rectangle bubble = new Rectangle(31, 23, 30, 23);
            using (var bPath = LingoTheme.RoundedRect(bubble, 9))
            using (var wb = new SolidBrush(Color.White))
            {
                g.FillPath(wb, bPath);
                Point[] tail = { new Point(38, 44), new Point(34, 52), new Point(45, 45) };
                g.FillPolygon(wb, tail);
            }

            // Maskot gözleri ve gülümseme
            using (var eyeBrush = new SolidBrush(LingoTheme.TextPrimary))
            using (var smilePen = new Pen(LingoTheme.MintDark, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.FillEllipse(eyeBrush, 39, 30, 4, 4);
                g.FillEllipse(eyeBrush, 49, 30, 4, 4);
                g.DrawArc(smilePen, 41, 33, 10, 7, 15, 150);
            }

            // Marka Başlığı ve Alt Başlık
            using (Font fBrand = LingoTheme.Display(23f, FontStyle.Bold))
            using (Font fSub = LingoTheme.Body(12.5f))
            {
                TextRenderer.DrawText(g, BrandTitle, fBrand, new Rectangle(82, 11, 320, 30), LingoTheme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                TextRenderer.DrawText(g, Subtitle, fSub, new Rectangle(83, 42, 460, 20), LingoTheme.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }

            // Sağda şirin öğrenme rozetleri (Kelime Sayacı, Yıldızlılar, Durum Hapı)
            DrawPill(g, new Rectangle(Width - 454, 21, 126, 34), LingoTheme.HoneySoft, LingoTheme.HoneyDark,
                $"★ {FavoriteCount} Yıldızlı");
            DrawPill(g, new Rectangle(Width - 318, 21, 130, 34), LingoTheme.LavenderSoft, LingoTheme.LavenderDark,
                $"✦ {StreakCount} Çeviri");

            Color statusBg = StatusColor == LingoTheme.Coral ? LingoTheme.CoralSoft
                : StatusColor == LingoTheme.Sky ? LingoTheme.SkySoft
                : StatusColor == LingoTheme.Honey ? LingoTheme.HoneySoft : LingoTheme.MintSoft;
            Color statusFg = StatusColor == LingoTheme.Coral ? LingoTheme.CoralDark
                : StatusColor == LingoTheme.Sky ? LingoTheme.SkyDark
                : StatusColor == LingoTheme.Honey ? LingoTheme.HoneyDark : LingoTheme.MintDark;

            DrawPill(g, new Rectangle(Width - 178, 21, 156, 34), statusBg, statusFg, "● " + StatusText);

            using (var sep = new Pen(LingoTheme.BorderWarm, 1.5f))
                g.DrawLine(sep, 0, Height - 1, Width, Height - 1);
        }

        private static void DrawPill(Graphics g, Rectangle rect, Color bg, Color fg, string text)
        {
            using (var path = LingoTheme.RoundedRect(rect, 17))
            using (var fill = new SolidBrush(bg))
            using (var pen = new Pen(Color.FromArgb(65, fg), 1.2f))
            using (Font f = LingoTheme.LabelBold(13f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
                TextRenderer.DrawText(g, text, f, rect, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }
        }
    }

    /// <summary>
    /// Yumuşak alt gölgeli, pastel vurgulu, kitap/defter kartı görünümünde panel.
    /// </summary>
    public class LingoCard : Panel
    {
        public string HeaderText { get; set; } = string.Empty;
        public string BadgeText { get; set; } = string.Empty;
        public Color AccentColor { get; set; } = LingoTheme.Mint;
        public Color BadgeBgColor { get; set; } = LingoTheme.MintSoft;
        public int CornerRadius { get; set; } = 16;

        public LingoCard()
        {
            DoubleBuffered = true;
            BackColor = LingoTheme.BgCard;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(LingoTheme.BgCanvas);

            // Yumuşak 3px alt derinlik gölgesi (şirin 3D kart hissi)
            Rectangle shadowRect = new Rectangle(1, 3, Width - 3, Height - 4);
            using (var sPath = LingoTheme.RoundedRect(shadowRect, CornerRadius))
            using (var sBrush = new SolidBrush(LingoTheme.ShadowWarm))
            {
                g.FillPath(sBrush, sPath);
            }

            Rectangle cardRect = new Rectangle(1, 0, Width - 3, Height - 4);
            using (var path = LingoTheme.RoundedRect(cardRect, CornerRadius))
            using (var fill = new SolidBrush(LingoTheme.BgCard))
            using (var border = new Pen(LingoTheme.BorderWarm, 1.3f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            if (!string.IsNullOrEmpty(HeaderText))
            {
                // Renkli şirin başlık noktası
                using (var dot = new SolidBrush(AccentColor))
                    g.FillEllipse(dot, 18, 17, 10, 10);

                using (Font fHead = LingoTheme.Display(16f, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, HeaderText, fHead, new Rectangle(35, 10, Width - 220, 24), LingoTheme.TextPrimary,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                }

                if (!string.IsNullOrEmpty(BadgeText))
                {
                    Rectangle bRect = new Rectangle(Width - 196, 11, 178, 24);
                    using (var bPath = LingoTheme.RoundedRect(bRect, 12))
                    using (var bFill = new SolidBrush(BadgeBgColor))
                    using (Font fBadge = LingoTheme.LabelBold(12f))
                    {
                        g.FillPath(bFill, bPath);
                        TextRenderer.DrawText(g, BadgeText, fBadge, bRect, AccentColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                    }
                }

                using (var sep = new Pen(Color.FromArgb(241, 236, 228), 1.2f))
                    g.DrawLine(sep, 16, 42, Width - 16, 42);
            }
        }
    }

    /// <summary>
    /// Duolingo tarzı yumuşak 3D alt kenarlıklı, bastırılabilir yuvarlatılmış buton.
    /// </summary>
    public class LingoButton : Control
    {
        public Color BaseColor { get; set; } = LingoTheme.Mint;
        public Color ShadowColor { get; set; } = LingoTheme.MintDark;
        public Color TextColor { get; set; } = Color.White;
        public bool IsSoft { get; set; } = false;
        public Color SoftBgColor { get; set; } = LingoTheme.LavenderSoft;
        public float FontSizePx { get; set; } = 14f;
        public int CornerRadius { get; set; } = 12;

        private bool _hover;
        private bool _pressed;

        public LingoButton()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            Height = 38;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(Parent?.BackColor ?? LingoTheme.BgCard);

            int pressOffset = _pressed ? 2 : 0;
            Rectangle baseRect = new Rectangle(0, 3, Width - 1, Height - 4);
            Rectangle topRect = new Rectangle(0, pressOffset, Width - 1, Height - 4);

            if (!Enabled)
            {
                using (var p = LingoTheme.RoundedRect(topRect, CornerRadius))
                using (var br = new SolidBrush(Color.FromArgb(236, 232, 226)))
                using (var pen = new Pen(LingoTheme.BorderWarm, 1f))
                using (Font f = LingoTheme.LabelBold(FontSizePx))
                {
                    g.FillPath(br, p);
                    g.DrawPath(pen, p);
                    TextRenderer.DrawText(g, Text, f, topRect, LingoTheme.TextMuted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                }
                return;
            }

            if (IsSoft)
            {
                Color bg = _hover ? ControlPaint.Dark(SoftBgColor, 0.04f) : SoftBgColor;
                using (var p = LingoTheme.RoundedRect(new Rectangle(0, pressOffset, Width - 1, Height - 2 - pressOffset), CornerRadius))
                using (var fill = new SolidBrush(bg))
                using (var border = new Pen(Color.FromArgb(_hover ? 140 : 80, BaseColor), 1.2f))
                using (Font f = LingoTheme.LabelBold(FontSizePx))
                {
                    g.FillPath(fill, p);
                    g.DrawPath(border, p);
                    TextRenderer.DrawText(g, Text, f, new Rectangle(0, pressOffset, Width - 1, Height - 2), BaseColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                }
            }
            else
            {
                // 3D alt gölge tabanı
                using (var sp = LingoTheme.RoundedRect(baseRect, CornerRadius))
                using (var sb = new SolidBrush(ShadowColor))
                {
                    g.FillPath(sb, sp);
                }

                // Üst renkli yüzey
                Color face = _hover ? ControlPaint.Light(BaseColor, 0.08f) : BaseColor;
                using (var tp = LingoTheme.RoundedRect(topRect, CornerRadius))
                using (var fb = new SolidBrush(face))
                using (Font f = LingoTheme.LabelBold(FontSizePx))
                {
                    g.FillPath(fb, tp);
                    TextRenderer.DrawText(g, Text, f, topRect, TextColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                }
            }
        }
    }

    /// <summary>
    /// Şirin yuvarlak dil kodu hapına sahip, açık pastel açılır dil seçici.
    /// </summary>
    public class LingoSelect : Control
    {
        private readonly List<(string Code, string Name)> _items = new List<(string, string)>();
        private int _selectedIndex = 0;
        private bool _hover;
        private readonly ContextMenuStrip _menu;

        public event EventHandler SelectedIndexChanged;
        public Color BadgeColor { get; set; } = LingoTheme.Sky;
        public Color BadgeBg { get; set; } = LingoTheme.SkySoft;

        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (value >= 0 && value < _items.Count && value != _selectedIndex)
                {
                    _selectedIndex = value;
                    Invalidate();
                    SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public LingoSelect()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            Height = 40;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _menu = new ContextMenuStrip
            {
                Renderer = new SoftMenuRenderer(),
                BackColor = LingoTheme.BgCard,
                ForeColor = LingoTheme.TextPrimary,
                ShowImageMargin = false
            };
        }

        public void SetItems(IEnumerable<(string Code, string Name)> items, int initialIndex = 0)
        {
            _items.Clear();
            _items.AddRange(items);
            _selectedIndex = (_items.Count > 0 && initialIndex >= 0 && initialIndex < _items.Count) ? initialIndex : 0;
            RebuildMenu();
            Invalidate();
        }

        private void RebuildMenu()
        {
            _menu.Items.Clear();
            for (int i = 0; i < _items.Count; i++)
            {
                int idx = i;
                var mi = new ToolStripMenuItem($"{_items[i].Code}   {_items[i].Name}")
                {
                    ForeColor = LingoTheme.TextPrimary,
                    BackColor = LingoTheme.BgCard,
                    Font = LingoTheme.Body(13.5f)
                };
                mi.Click += (_, __) => SelectedIndex = idx;
                _menu.Items.Add(mi);
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (_items.Count > 0)
            {
                _menu.Width = Math.Max(Width, 190);
                _menu.Show(this, new Point(0, Height + 3));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(Parent?.BackColor ?? LingoTheme.BgCard);
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (var path = LingoTheme.RoundedRect(rect, 12))
            using (var bg = new SolidBrush(LingoTheme.BgInput))
            using (var border = new Pen(_hover ? BadgeColor : LingoTheme.BorderWarm, 1.4f))
            {
                g.FillPath(bg, path);
                g.DrawPath(border, path);
            }

            if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
            {
                var cur = _items[_selectedIndex];
                Rectangle codePill = new Rectangle(8, 7, 40, Height - 14);
                using (var cp = LingoTheme.RoundedRect(codePill, 8))
                using (var cb = new SolidBrush(BadgeBg))
                using (Font fCode = LingoTheme.LabelBold(12.5f))
                {
                    g.FillPath(cb, cp);
                    TextRenderer.DrawText(g, cur.Code, fCode, codePill, BadgeColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }

                using (Font fName = LingoTheme.Display(15f, FontStyle.Bold))
                using (Font fArrow = LingoTheme.Body(13f))
                {
                    TextRenderer.DrawText(g, cur.Name, fName, new Rectangle(56, 0, Width - 84, Height), LingoTheme.TextPrimary,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                    TextRenderer.DrawText(g, "▾", fArrow, new Rectangle(Width - 30, 0, 22, Height), BadgeColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }
        }

        private sealed class SoftMenuRenderer : ToolStripProfessionalRenderer
        {
            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                Color c = e.Item.Selected ? LingoTheme.LavenderSoft : LingoTheme.BgCard;
                using (var br = new SolidBrush(c))
                    e.Graphics.FillRectangle(br, new Rectangle(Point.Empty, e.Item.Size));
            }
            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using (var pen = new Pen(LingoTheme.BorderWarm, 1.2f))
                    e.Graphics.DrawRectangle(pen, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
            }
        }
    }

    /// <summary>
    /// Çevrimdışı veya geçersiz girdi durumlarında şirin pastel uyarı kutusu.
    /// </summary>
    public class LingoAlertCard : Panel
    {
        public string AlertTitle { get; set; } = string.Empty;
        public string AlertMessage { get; set; } = string.Empty;
        public string HintText { get; set; } = string.Empty;
        public Color AccentColor { get; set; } = LingoTheme.Coral;
        public Color SoftBgColor { get; set; } = LingoTheme.CoralSoft;

        public LingoAlertCard()
        {
            DoubleBuffered = true;
            Visible = false;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void ShowAlert(string title, string message, string hint, Color accent, Color softBg)
        {
            AlertTitle = title;
            AlertMessage = message;
            HintText = hint;
            AccentColor = accent;
            SoftBgColor = softBg;
            Visible = true;
            BringToFront();
            Invalidate();
        }

        public void HideAlert() => Visible = false;

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(LingoTheme.BgCard);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = LingoTheme.RoundedRect(r, 14))
            using (var fill = new SolidBrush(SoftBgColor))
            using (var pen = new Pen(Color.FromArgb(140, AccentColor), 1.4f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            // Şirin yuvarlak uyarı ikonu
            Rectangle iconCircle = new Rectangle(18, 22, 42, 42);
            using (var ib = new SolidBrush(AccentColor))
            using (Font fBang = LingoTheme.Display(22f, FontStyle.Bold))
            {
                g.FillEllipse(ib, iconCircle);
                TextRenderer.DrawText(g, "!", fBang, iconCircle, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            using (Font fTitle = LingoTheme.Display(16.5f, FontStyle.Bold))
            using (Font fMsg = LingoTheme.Body(13.5f))
            using (Font fHint = LingoTheme.Body(12f))
            {
                TextRenderer.DrawText(g, AlertTitle, fTitle, new Rectangle(74, 18, Width - 90, 24), AccentColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, AlertMessage, fMsg, new Rectangle(74, 45, Width - 90, 44), LingoTheme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                if (!string.IsNullOrEmpty(HintText))
                {
                    TextRenderer.DrawText(g, HintText, fHint, new Rectangle(74, Height - 32, Width - 90, 22), LingoTheme.TextSecondary,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                }
            }
        }
    }

    /// <summary>
    /// Sıcak pastel temalı, yuvarlatılmış ince kaydırma çubuklu liste bileşeni.
    /// </summary>
    public class LingoVirtualList<T> : Control
    {
        private readonly List<T> _items = new List<T>();
        private int _scrollOffset;
        private int _selectedIndex = -1;
        private int _hoverIndex = -1;

        public int ItemHeight { get; set; } = 50;
        public string EmptyText { get; set; } = "Henüz kayıt yok.";
        public Action<Graphics, Rectangle, T, int, bool, bool> DrawItemHandler { get; set; }
        public event EventHandler<T> SelectedItemChanged;

        public LingoVirtualList()
        {
            DoubleBuffered = true;
            BackColor = LingoTheme.BgInput;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void SetItems(IEnumerable<T> items)
        {
            _items.Clear();
            if (items != null) _items.AddRange(items);
            _scrollOffset = 0;
            _selectedIndex = _items.Count > 0 ? 0 : -1;
            Invalidate();
        }

        public void ClearItems()
        {
            _items.Clear();
            _scrollOffset = 0;
            _selectedIndex = -1;
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            int maxScroll = Math.Max(0, _items.Count * ItemHeight - Height);
            _scrollOffset = Math.Clamp(_scrollOffset - Math.Sign(e.Delta) * ItemHeight * 2, 0, maxScroll);
            Invalidate();
            base.OnMouseWheel(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int idx = (e.Y + _scrollOffset) / ItemHeight;
            int newHover = (idx >= 0 && idx < _items.Count) ? idx : -1;
            if (newHover != _hoverIndex)
            {
                _hoverIndex = newHover;
                Cursor = _hoverIndex >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { _hoverIndex = -1; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                int idx = (e.Y + _scrollOffset) / ItemHeight;
                if (idx >= 0 && idx < _items.Count)
                {
                    _selectedIndex = idx;
                    Invalidate();
                    SelectedItemChanged?.Invoke(this, _items[idx]);
                }
            }
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            g.Clear(LingoTheme.BgCard);
            Rectangle outer = new Rectangle(0, 0, Width - 1, Height - 1);

            using (var clipPath = LingoTheme.RoundedRect(outer, 12))
            using (var bg = new SolidBrush(LingoTheme.BgInput))
            {
                g.FillPath(bg, clipPath);

                Region oldClip = g.Clip;
                g.SetClip(clipPath);

                if (_items.Count == 0)
                {
                    using (Font f = LingoTheme.Body(13f))
                    {
                        TextRenderer.DrawText(g, EmptyText, f, outer, LingoTheme.TextMuted,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                    }
                }
                else
                {
                    int totalHeight = _items.Count * ItemHeight;
                    bool showScroll = totalHeight > Height;
                    int contentW = showScroll ? Width - 12 : Width - 2;

                    int first = Math.Max(0, _scrollOffset / ItemHeight);
                    int last = Math.Min(_items.Count - 1, (_scrollOffset + Height) / ItemHeight + 1);

                    for (int i = first; i <= last; i++)
                    {
                        Rectangle row = new Rectangle(1, i * ItemHeight - _scrollOffset, contentW, ItemHeight);
                        bool selected = i == _selectedIndex;
                        bool hover = i == _hoverIndex;

                        Color rowBg = selected ? LingoTheme.BgRowSelected
                            : hover ? LingoTheme.BgRowHover
                            : (i % 2 == 0 ? LingoTheme.BgRowEven : LingoTheme.BgRowOdd);

                        using (var br = new SolidBrush(rowBg))
                            g.FillRectangle(br, row);

                        if (selected)
                        {
                            using (var bar = new SolidBrush(LingoTheme.Lavender))
                                g.FillRectangle(bar, row.X + 2, row.Y + 6, 4, row.Height - 12);
                        }

                        DrawItemHandler?.Invoke(g, row, _items[i], i, selected, hover);

                        using (var sep = new Pen(Color.FromArgb(241, 236, 228), 1f))
                            g.DrawLine(sep, row.X + 10, row.Bottom - 1, row.Right - 10, row.Bottom - 1);
                    }

                    if (showScroll)
                    {
                        int thumbH = Math.Max(28, (int)((Height / (float)totalHeight) * (Height - 12)));
                        int maxScroll = Math.Max(1, totalHeight - Height);
                        int thumbY = 6 + (int)((_scrollOffset / (float)maxScroll) * (Height - 12 - thumbH));
                        Rectangle thumb = new Rectangle(Width - 8, thumbY, 5, thumbH);
                        using (var p = LingoTheme.RoundedRect(thumb, 3))
                        using (var sb = new SolidBrush(Color.FromArgb(208, 198, 184)))
                            g.FillPath(sb, p);
                    }
                }

                g.Clip = oldClip;
                using (var border = new Pen(LingoTheme.BorderWarm, 1.2f))
                    g.DrawPath(border, clipPath);
            }
        }
    }
}
