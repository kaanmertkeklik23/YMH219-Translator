using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using YMH219_Translator.Exceptions;
using YMH219_Translator.Models;
using YMH219_Translator.Services;
using YMH219_Translator.UI;

namespace YMH219_Translator
{
    public sealed class MainForm : Form
    {
        private readonly ICeviriServisi _ceviriServisi;
        private readonly CeviriGecmisiServisi _gecmisServisi;
        private readonly SesliOkumaServisi _sesliOkumaServisi;
        private readonly string _baseDirectory;

        private CancellationTokenSource _activeCts;
        private CeviriKaydi _aktifKayit;
        private bool _isTranslating;

        private LingoHeaderBar _header;
        private LingoCard _langBarCard;
        private LingoSelect _selSource;
        private LingoSelect _selTarget;
        private LingoButton _btnSwap;
        private LingoButton _btnOfflineToggle;

        private LingoCard _sourceCard;
        private TextBox _txtSource;
        private Label _lblCharCount;
        private LingoButton _btnTranslate;
        private LingoButton _btnClear;
        private LingoButton _btnSpeakSource;

        private LingoCard _targetCard;
        private Panel _dstWrap;
        private TextBox _txtTarget;
        private LingoAlertCard _alertCard;
        private LingoButton _btnSpeakTarget;
        private LingoButton _btnStar;
        private LingoButton _btnCopy;

        private LingoCard _dictCard;
        private LingoVirtualList<AlternatifCeviri> _dictList;

        private LingoCard _historyCard;
        private LingoVirtualList<CeviriKaydi> _historyList;
        private LingoButton _btnExportHistory;
        private LingoButton _btnClearHistory;

        private Label _lblFooter;

        public MainForm(bool loadExistingHistory = true)
        {
            _baseDirectory = ResolveProjectRoot();
            _ceviriServisi = new CeviriServisi();
            _gecmisServisi = new CeviriGecmisiServisi(loadExistingHistory ? Path.Combine(_baseDirectory, "history.json") : null);
            _sesliOkumaServisi = new SesliOkumaServisi();
            _sesliOkumaServisi.OkumaTamamlandi += (_, __) => UpdateSpeakButtonState(false);

            InitializeLayout();
            SyncHistoryUi();
        }

        private static string ResolveProjectRoot()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 6; i++)
            {
                if (File.Exists(Path.Combine(dir, "YMH219-Translator.csproj")))
                    return dir;
                DirectoryInfo parent = Directory.GetParent(dir);
                if (parent == null) break;
                dir = parent.FullName;
            }
            return AppContext.BaseDirectory;
        }

        private void InitializeLayout()
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = "LingoDefter · Çok Dilli Sözlük ve Çeviri Arkadaşın";
            ClientSize = new Size(1260, 810);
            MinimumSize = new Size(1260, 810);
            MaximumSize = new Size(1260, 810);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = LingoTheme.BgCanvas;
            ForeColor = LingoTheme.TextPrimary;
            DoubleBuffered = true;

            // 1) Şirin Maskotlu Üst Başlık
            _header = new LingoHeaderBar
            {
                BrandTitle = "LingoDefter",
                Subtitle = "Çok Dilli Sözlük, Telaffuz & Kelime Öğrenme Arkadaşın · YMH 219",
                StatusText = "Çevrimiçi · Hazır",
                StatusColor = LingoTheme.Mint
            };
            Controls.Add(_header);

            // 2) Dil Seçim & Hızlı Pratik Kartı
            _langBarCard = new LingoCard
            {
                Bounds = new Rectangle(22, 88, ClientSize.Width - 44, 108),
                CornerRadius = 16
            };

            var langPairs = DilKatalogu.Diller.Select(d => (d.KisaEtiket, d.Ad)).ToArray();

            _selSource = new LingoSelect
            {
                Bounds = new Rectangle(16, 12, 214, 40),
                BadgeColor = LingoTheme.Sky,
                BadgeBg = LingoTheme.SkySoft
            };
            _selSource.SetItems(langPairs, 0); // TR
            _selSource.SelectedIndexChanged += (_, __) => UpdateCardBadges();

            _btnSwap = new LingoButton
            {
                Bounds = new Rectangle(240, 12, 46, 40),
                Text = "⇄",
                BaseColor = LingoTheme.Lavender,
                SoftBgColor = LingoTheme.LavenderSoft,
                IsSoft = true,
                FontSizePx = 18f,
                CornerRadius = 12
            };
            _btnSwap.Click += (_, __) => OnSwapLanguages();

            _selTarget = new LingoSelect
            {
                Bounds = new Rectangle(296, 12, 214, 40),
                BadgeColor = LingoTheme.MintDark,
                BadgeBg = LingoTheme.MintSoft
            };
            _selTarget.SetItems(langPairs, 1); // EN
            _selTarget.SelectedIndexChanged += (_, __) => UpdateCardBadges();

            // Hazır Dil Çiftleri (İsteğe bağlı: hızlı dil menüsü)
            var presets = new (string Label, int Src, int Dst, Color Col, Color Bg)[]
            {
                ("TR → EN", 0, 1, LingoTheme.SkyDark, LingoTheme.SkySoft),
                ("EN → TR", 1, 0, LingoTheme.LavenderDark, LingoTheme.LavenderSoft),
                ("TR → DE", 0, 2, LingoTheme.MintDark, LingoTheme.MintSoft),
                ("TR → FR", 0, 3, LingoTheme.CoralDark, LingoTheme.CoralSoft),
                ("TR → ES", 0, 4, LingoTheme.HoneyDark, LingoTheme.HoneySoft)
            };

            int px = 532;
            foreach (var p in presets)
            {
                var btn = new LingoButton
                {
                    Bounds = new Rectangle(px, 14, 80, 36),
                    Text = p.Label,
                    BaseColor = p.Col,
                    SoftBgColor = p.Bg,
                    IsSoft = true,
                    FontSizePx = 13f,
                    CornerRadius = 11
                };
                int sIdx = p.Src, dIdx = p.Dst;
                btn.Click += (_, __) =>
                {
                    _selSource.SelectedIndex = sIdx;
                    _selTarget.SelectedIndex = dIdx;
                    UpdateCardBadges();
                    SetStatus($"Hazır dil çifti seçildi: {p.Label}", LingoTheme.Sky, "Dil Seçildi");
                };
                _langBarCard.Controls.Add(btn);
                px += 88;
            }

            _btnOfflineToggle = new LingoButton
            {
                Bounds = new Rectangle(_langBarCard.Width - 188, 14, 170, 36),
                Text = "Bağlantı Testi: Çevrimiçi",
                BaseColor = LingoTheme.HoneyDark,
                SoftBgColor = LingoTheme.HoneySoft,
                IsSoft = true,
                FontSizePx = 12.5f,
                CornerRadius = 11
            };
            _btnOfflineToggle.Click += (_, __) => OnToggleOfflineSimulation();

            // 2. Satır: Dil Öğrenme Pratiği İfadeleri (Tek tıkla dene & öğren!)
            var lblPractice = new Label
            {
                Bounds = new Rectangle(18, 63, 142, 30),
                Text = "✦ Hızlı Pratik:",
                Font = LingoTheme.LabelBold(13.5f),
                ForeColor = LingoTheme.LavenderDark,
                BackColor = LingoTheme.BgCard,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var practicePhrases = new (string Text, int Src, int Dst)[]
            {
                ("Merhaba, nasılsın?", 0, 1),
                ("Yeni bir dil öğrenmek harika!", 0, 1),
                ("Bugün hava çok güzel.", 0, 2),
                ("learning a language", 1, 0),
                ("Teşekkür ederim", 0, 3)
            };

            int chipX = 152;
            foreach (var ph in practicePhrases)
            {
                int w = Math.Min(215, Math.Max(120, ph.Text.Length * 7 + 34));
                var chip = new LingoButton
                {
                    Bounds = new Rectangle(chipX, 63, w, 30),
                    Text = ph.Text,
                    BaseColor = LingoTheme.TextSecondary,
                    SoftBgColor = LingoTheme.BgSurfaceSoft,
                    IsSoft = true,
                    FontSizePx = 12.5f,
                    CornerRadius = 15
                };
                var capture = ph;
                chip.Click += async (_, __) =>
                {
                    _selSource.SelectedIndex = capture.Src;
                    _selTarget.SelectedIndex = capture.Dst;
                    UpdateCardBadges();
                    _txtSource.Text = capture.Text;
                    UpdateCharCounter();
                    await OnTranslateClickedAsync();
                };
                _langBarCard.Controls.Add(chip);
                chipX += w + 8;
            }

            _langBarCard.Controls.AddRange(new Control[] { _selSource, _btnSwap, _selTarget, _btnOfflineToggle, lblPractice });
            Controls.Add(_langBarCard);

            // 3) Ana Çeviri Kartları (Sol: Kaynak Metin, Sağ: Çeviri & Telaffuz)
            int midY = 208;
            int midH = 290;
            int halfW = (ClientSize.Width - 44 - 18) / 2;

            _sourceCard = new LingoCard
            {
                Bounds = new Rectangle(22, midY, halfW, midH),
                HeaderText = "Ne Öğrenmek İstiyorsun?",
                BadgeText = "Türkçe · Kaynak",
                AccentColor = LingoTheme.Sky,
                BadgeBgColor = LingoTheme.SkySoft
            };

            var srcWrap = CreateSoftInputFrame(new Rectangle(18, 54, halfW - 36, 162));
            _txtSource = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                BorderStyle = BorderStyle.None,
                BackColor = LingoTheme.BgInput,
                ForeColor = LingoTheme.TextPrimary,
                Font = LingoTheme.Body(16.5f),
                MaxLength = 500,
                ScrollBars = ScrollBars.None,
                PlaceholderText = "Çevirmek istediğin kelime veya cümleyi buraya yaz..."
            };
            _txtSource.TextChanged += (_, __) => UpdateCharCounter();
            _txtSource.KeyDown += async (_, e) =>
            {
                if (e.Control && e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await OnTranslateClickedAsync();
                }
            };
            srcWrap.Controls.Add(_txtSource);

            _lblCharCount = new Label
            {
                Bounds = new Rectangle(18, 228, 155, 38),
                Text = "0 / 500 karakter",
                Font = LingoTheme.Body(12.5f),
                ForeColor = LingoTheme.TextMuted,
                BackColor = LingoTheme.BgCard,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _btnSpeakSource = new LingoButton
            {
                Bounds = new Rectangle(halfW - 374, 228, 108, 40),
                Text = "♪ Dinle",
                BaseColor = LingoTheme.SkyDark,
                SoftBgColor = LingoTheme.SkySoft,
                IsSoft = true,
                FontSizePx = 13.5f
            };
            _btnSpeakSource.Click += (_, __) => OnSpeakText(_txtSource.Text, DilKatalogu.Diller[_selSource.SelectedIndex].KulturKodu, isTarget: false);

            _btnClear = new LingoButton
            {
                Bounds = new Rectangle(halfW - 256, 228, 96, 40),
                Text = "Temizle",
                BaseColor = LingoTheme.TextSecondary,
                SoftBgColor = LingoTheme.BgSurfaceSoft,
                IsSoft = true,
                FontSizePx = 13.5f
            };
            _btnClear.Click += (_, __) =>
            {
                _txtSource.Clear();
                _txtTarget.Clear();
                HideTargetAlert();
                _dictList.ClearItems();
                _aktifKayit = null;
                UpdateStarButton();
                UpdateCharCounter();
            };

            _btnTranslate = new LingoButton
            {
                Bounds = new Rectangle(halfW - 150, 228, 132, 40),
                Text = "Çevir →",
                BaseColor = LingoTheme.Mint,
                ShadowColor = LingoTheme.MintDark,
                FontSizePx = 15f
            };
            _btnTranslate.Click += async (_, __) => await OnTranslateClickedAsync();

            _sourceCard.Controls.AddRange(new Control[] { srcWrap, _lblCharCount, _btnSpeakSource, _btnClear, _btnTranslate });
            Controls.Add(_sourceCard);

            // Sağ Kart: Çeviri & Telaffuz
            int rightX = 22 + halfW + 18;
            _targetCard = new LingoCard
            {
                Bounds = new Rectangle(rightX, midY, halfW, midH),
                HeaderText = "Çeviri & Telaffuz",
                BadgeText = "İngilizce · Hedef",
                AccentColor = LingoTheme.MintDark,
                BadgeBgColor = LingoTheme.MintSoft
            };

            _dstWrap = CreateSoftInputFrame(new Rectangle(18, 54, halfW - 36, 162));
            _txtTarget = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = LingoTheme.BgInput,
                ForeColor = LingoTheme.MintDark,
                Font = LingoTheme.Display(19f, FontStyle.Bold),
                ScrollBars = ScrollBars.None
            };
            _dstWrap.Controls.Add(_txtTarget);

            _alertCard = new LingoAlertCard
            {
                Bounds = new Rectangle(18, 54, halfW - 36, 162)
            };

            _btnSpeakTarget = new LingoButton
            {
                Bounds = new Rectangle(18, 228, 168, 40),
                Text = "♪ Telaffuz Dinle",
                BaseColor = LingoTheme.Lavender,
                ShadowColor = LingoTheme.LavenderDark,
                FontSizePx = 14f
            };
            _btnSpeakTarget.Click += (_, __) =>
            {
                if (_sesliOkumaServisi.OkuyorMu)
                {
                    _sesliOkumaServisi.Durdur();
                    UpdateSpeakButtonState(false);
                    SetStatus("Sesli okuma durduruldu.", LingoTheme.Mint, "Çevrimiçi · Hazır");
                }
                else
                {
                    OnSpeakText(_txtTarget.Text, DilKatalogu.Diller[_selTarget.SelectedIndex].KulturKodu, isTarget: true);
                }
            };

            _btnStar = new LingoButton
            {
                Bounds = new Rectangle(196, 228, 152, 40),
                Text = "☆ Yıldızla",
                BaseColor = LingoTheme.HoneyDark,
                SoftBgColor = LingoTheme.HoneySoft,
                IsSoft = true,
                FontSizePx = 13.5f
            };
            _btnStar.Click += (_, __) => OnToggleStarCurrent();

            _btnCopy = new LingoButton
            {
                Bounds = new Rectangle(halfW - 128, 228, 110, 40),
                Text = "Kopyala",
                BaseColor = LingoTheme.SkyDark,
                SoftBgColor = LingoTheme.SkySoft,
                IsSoft = true,
                FontSizePx = 13.5f
            };
            _btnCopy.Click += (_, __) =>
            {
                if (!string.IsNullOrWhiteSpace(_txtTarget.Text))
                {
                    Clipboard.SetText(_txtTarget.Text);
                    SetStatus("Çeviri panoya kopyalandı, istediğin yere yapıştırabilirsin!", LingoTheme.Mint, "Kopyalandı");
                }
            };

            _targetCard.Controls.AddRange(new Control[] { _alertCard, _dstWrap, _btnSpeakTarget, _btnStar, _btnCopy });
            Controls.Add(_targetCard);

            // 4) Alt Kartlar (Sol: Sözlük & Alternatifler, Sağ: Öğrenme Geçmişim & Kelime Defteri)
            int botY = 508;
            int botH = 240;

            _dictCard = new LingoCard
            {
                Bounds = new Rectangle(22, botY, halfW, botH),
                HeaderText = "Sözlük & Benzer Kullanımlar",
                BadgeText = "Seç & Uygula",
                AccentColor = LingoTheme.HoneyDark,
                BadgeBgColor = LingoTheme.HoneySoft
            };

            _dictList = new LingoVirtualList<AlternatifCeviri>
            {
                Bounds = new Rectangle(18, 52, halfW - 36, botH - 68),
                ItemHeight = 50,
                EmptyText = "Bir kelime veya cümle çevirdiğinde alternatif sözlük karşılıkları burada belirecek.",
                DrawItemHandler = DrawDictRow
            };
            _dictList.SelectedItemChanged += (_, alt) =>
            {
                if (alt != null && !string.IsNullOrWhiteSpace(alt.CeviriMetni))
                {
                    _txtTarget.Text = alt.CeviriMetni;
                    SetStatus($"Sözlük önerisi seçildi: \"{alt.CeviriMetni}\"", LingoTheme.Lavender, "Alternatif Seçildi");
                }
            };
            _dictCard.Controls.Add(_dictList);
            Controls.Add(_dictCard);

            _historyCard = new LingoCard
            {
                Bounds = new Rectangle(rightX, botY, halfW, botH),
                HeaderText = "Öğrenme Geçmişim & Kelime Defteri",
                BadgeText = "0 Kelime",
                AccentColor = LingoTheme.Lavender,
                BadgeBgColor = LingoTheme.LavenderSoft
            };

            _historyList = new LingoVirtualList<CeviriKaydi>
            {
                Bounds = new Rectangle(18, 52, halfW - 36, botH - 114),
                ItemHeight = 48,
                EmptyText = "Çevirdiğin kelimeler burada birikecek. Tek tıkla tekrar çalışabilirsin!",
                DrawItemHandler = DrawHistoryRow
            };
            _historyList.SelectedItemChanged += (_, rec) =>
            {
                if (rec != null) RestoreHistoryRecord(rec);
            };

            _btnExportHistory = new LingoButton
            {
                Bounds = new Rectangle(18, botH - 52, 248, 36),
                Text = "Defteri Kaydet (TXT / CSV / JSON)",
                BaseColor = LingoTheme.LavenderDark,
                SoftBgColor = LingoTheme.LavenderSoft,
                IsSoft = true,
                FontSizePx = 13f
            };
            _btnExportHistory.Click += (_, __) => OnExportHistory();

            _btnClearHistory = new LingoButton
            {
                Bounds = new Rectangle(halfW - 144, botH - 52, 126, 36),
                Text = "Geçmişi Temizle",
                BaseColor = LingoTheme.CoralDark,
                SoftBgColor = LingoTheme.CoralSoft,
                IsSoft = true,
                FontSizePx = 13f
            };
            _btnClearHistory.Click += (_, __) =>
            {
                _gecmisServisi.Temizle();
                _aktifKayit = null;
                UpdateStarButton();
                SyncHistoryUi();
                SetStatus("Öğrenme geçmişi temizlendi.", LingoTheme.Sky, "Temizlendi");
            };

            _historyCard.Controls.AddRange(new Control[] { _historyList, _btnExportHistory, _btnClearHistory });
            Controls.Add(_historyCard);

            // Alt Bilgi Şeridi
            _lblFooter = new Label
            {
                Bounds = new Rectangle(24, 756, ClientSize.Width - 48, 22),
                Text = "Hazır · Ücretsiz MyMemory Sözlük & Çeviri API ile anlık çeviri ve sesli telaffuz (Ctrl+Enter ile hızlı çevir).",
                Font = LingoTheme.Body(12f),
                ForeColor = LingoTheme.TextSecondary,
                BackColor = LingoTheme.BgCanvas,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };
            Controls.Add(_lblFooter);
        }

        private static Panel CreateSoftInputFrame(Rectangle bounds)
        {
            var panel = new RoundedInputBox
            {
                Bounds = bounds,
                Padding = new Padding(14, 12, 14, 12),
                BackColor = LingoTheme.BgInput
            };
            return panel;
        }

        private sealed class RoundedInputBox : Panel
        {
            public RoundedInputBox()
            {
                DoubleBuffered = true;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(LingoTheme.BgCard);
                Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
                using (var path = LingoTheme.RoundedRect(r, 13))
                using (var fill = new SolidBrush(LingoTheme.BgInput))
                using (var pen = new Pen(LingoTheme.BorderWarm, 1.3f))
                {
                    e.Graphics.FillPath(fill, path);
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private void DrawDictRow(Graphics g, Rectangle row, AlternatifCeviri item, int index, bool selected, bool hover)
        {
            using (Font fMain = LingoTheme.Display(15f, FontStyle.Bold))
            using (Font fSub = LingoTheme.Body(12f))
            using (Font fPill = LingoTheme.LabelBold(12f))
            {
                TextRenderer.DrawText(g, item.CeviriMetni, fMain,
                    new Rectangle(row.X + 14, row.Y + 5, row.Width - 135, 22),
                    LingoTheme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                string sub = string.IsNullOrWhiteSpace(item.KaynakIfade)
                    ? item.KaynakTur
                    : $"{item.KaynakIfade}  ·  {item.KaynakTur}";

                TextRenderer.DrawText(g, sub, fSub,
                    new Rectangle(row.X + 14, row.Y + 27, row.Width - 135, 18),
                    LingoTheme.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                bool high = item.EslesmeOrani >= 0.80;
                Color pillBg = high ? LingoTheme.MintSoft : LingoTheme.HoneySoft;
                Color pillFg = high ? LingoTheme.MintDark : LingoTheme.HoneyDark;
                string label = $"{(high ? "Yüksek" : "Benzer")} · %{item.EslesmeOrani * 100:F0}";

                Rectangle pill = new Rectangle(row.Right - 116, row.Y + 12, 104, 26);
                using (var path = LingoTheme.RoundedRect(pill, 13))
                using (var fill = new SolidBrush(pillBg))
                {
                    g.FillPath(fill, path);
                    TextRenderer.DrawText(g, label, fPill, pill, pillFg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }
        }

        private void DrawHistoryRow(Graphics g, Rectangle row, CeviriKaydi item, int index, bool selected, bool hover)
        {
            using (Font fMain = LingoTheme.Display(14.5f, FontStyle.Bold))
            using (Font fSub = LingoTheme.Body(11.5f))
            using (Font fBadge = LingoTheme.LabelBold(12f))
            {
                Rectangle langPill = new Rectangle(row.X + 12, row.Y + 11, 74, 26);
                using (var path = LingoTheme.RoundedRect(langPill, 13))
                using (var fill = new SolidBrush(LingoTheme.SkySoft))
                {
                    g.FillPath(fill, path);
                    TextRenderer.DrawText(g, item.DilCiftiEtiketi, fBadge, langPill, LingoTheme.SkyDark,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }

                string starPrefix = item.Favori ? "★ " : string.Empty;
                TextRenderer.DrawText(g, $"{starPrefix}{item.KaynakMetin}  →  {item.CevrilenMetin}", fMain,
                    new Rectangle(row.X + 96, row.Y + 5, row.Width - 114, 21),
                    item.Favori ? LingoTheme.LavenderDark : LingoTheme.TextPrimary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                TextRenderer.DrawText(g, $"{item.Zaman:HH:mm}  ·  Eşleşme %{item.GuvenSkoru * 100:F0}  ·  {item.GecikmeMs} ms", fSub,
                    new Rectangle(row.X + 96, row.Y + 26, row.Width - 114, 17),
                    LingoTheme.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }
        }

        private async Task OnTranslateClickedAsync()
        {
            if (_isTranslating) return;

            HideTargetAlert();
            _activeCts?.Cancel();
            _activeCts?.Dispose();
            _activeCts = new CancellationTokenSource();

            var srcLang = DilKatalogu.Diller[_selSource.SelectedIndex];
            var dstLang = DilKatalogu.Diller[_selTarget.SelectedIndex];

            SetTranslatingState(true, $"{srcLang.Ad} → {dstLang.Ad} çevirisi hazırlanıyor...");
            try
            {
                CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(_txtSource.Text, srcLang.Kod, dstLang.Kod, _activeCts.Token);
                ApplyTranslationResult(sonuc, recordToHistory: true);
                SetStatus($"Harika! {srcLang.Ad} → {dstLang.Ad} çevirisi {sonuc.GecikmeMs} ms içinde tamamlandı ({sonuc.Alternatifler.Count} sözlük önerisi).",
                    LingoTheme.Mint, "Çevrimiçi · Hazır");
            }
            catch (GecersizGirdiException ex)
            {
                ShowTargetAlert("Küçük Bir Hatırlatma", ex.Message, "İpucu: Yukarıdan kaynak ve hedef dili farklı seçip bir ifade yazabilirsin.",
                    LingoTheme.HoneyDark, LingoTheme.HoneySoft);
                SetStatus(ex.Message, LingoTheme.Honey, "Girdi Bekleniyor");
            }
            catch (AgBaglantiHatasiException ex)
            {
                _txtTarget.Clear();
                _dictList.ClearItems();
                ShowTargetAlert("İnternet Bağlantısı Bulunamadı", ex.Message,
                    "Endişelenme, öğrendiğin kelimeler ve geçmiş defterin güvende. Bağlantı gelince tekrar deneyebilirsin.",
                    LingoTheme.CoralDark, LingoTheme.CoralSoft);
                SetStatus($"Bağlantı yok: {ex.Message}", LingoTheme.Coral, "Çevrimdışı");
            }
            catch (CeviriApiHatasiException ex)
            {
                ShowTargetAlert("Çeviri Servisi Geçici Olarak Yanıt Vermedi", ex.Message,
                    "Birkaç saniye sonra tekrar deneyebilirsin.",
                    LingoTheme.CoralDark, LingoTheme.CoralSoft);
                SetStatus($"Servis uyarısı: {ex.Message}", LingoTheme.Coral, "Servis Hatası");
            }
            catch (OperationCanceledException)
            {
                SetStatus("Çeviri isteği iptal edildi.", LingoTheme.Sky, "İptal Edildi");
            }
            catch (Exception ex)
            {
                ShowTargetAlert("Beklenmeyen Bir Durum Oluştu", ex.Message, "Uygulama çalışmaya devam ediyor; tekrar deneyebilirsin.",
                    LingoTheme.CoralDark, LingoTheme.CoralSoft);
                SetStatus($"Hata: {ex.Message}", LingoTheme.Coral, "Hata");
            }
            finally
            {
                SetTranslatingState(false);
            }
        }

        private void ApplyTranslationResult(CeviriSonucu sonuc, bool recordToHistory)
        {
            HideTargetAlert();
            _txtTarget.Text = sonuc.CevrilenMetin;
            _dictList.SetItems(sonuc.Alternatifler);

            if (recordToHistory)
            {
                _aktifKayit = _gecmisServisi.Ekle(sonuc);
                SyncHistoryUi();
                UpdateStarButton();
            }
        }

        private void RestoreHistoryRecord(CeviriKaydi rec)
        {
            int srcIdx = FindLanguageIndex(rec.KaynakDilKodu);
            int dstIdx = FindLanguageIndex(rec.HedefDilKodu);
            if (srcIdx >= 0) _selSource.SelectedIndex = srcIdx;
            if (dstIdx >= 0) _selTarget.SelectedIndex = dstIdx;

            _aktifKayit = rec;
            HideTargetAlert();
            _txtSource.Text = rec.KaynakMetin;
            _txtTarget.Text = rec.CevrilenMetin;
            _dictList.SetItems(rec.Alternatifler);
            UpdateCardBadges();
            UpdateCharCounter();
            UpdateStarButton();
        }

        private void OnToggleStarCurrent()
        {
            if (_aktifKayit == null)
            {
                SetStatus("Yıldızlamak için önce bir kelime veya cümle çevirmelisin.", LingoTheme.Honey, "Önce Çevir");
                return;
            }
            bool fav = _gecmisServisi.FavoriDegistir(_aktifKayit.Id);
            UpdateStarButton();
            SyncHistoryUi();
            SetStatus(fav ? "Kelime defterinde yıldızlandı! ★" : "Yıldız işareti kaldırıldı.", LingoTheme.Honey, fav ? "Yıldızlandı ★" : "Çevrimiçi · Hazır");
        }

        private void UpdateStarButton()
        {
            bool fav = _aktifKayit != null && _aktifKayit.Favori;
            _btnStar.Text = fav ? "★ Yıldızlandı" : "☆ Yıldızla";
            _btnStar.BaseColor = fav ? LingoTheme.HoneyDark : LingoTheme.HoneyDark;
            _btnStar.SoftBgColor = fav ? Color.FromArgb(255, 236, 184) : LingoTheme.HoneySoft;
            _btnStar.Invalidate();
        }

        private void OnSwapLanguages()
        {
            int oldSrc = _selSource.SelectedIndex;
            int oldDst = _selTarget.SelectedIndex;
            _selSource.SelectedIndex = oldDst;
            _selTarget.SelectedIndex = oldSrc;

            if (!string.IsNullOrWhiteSpace(_txtTarget.Text))
            {
                string prevSrc = _txtSource.Text;
                _txtSource.Text = _txtTarget.Text;
                _txtTarget.Text = prevSrc;
            }

            UpdateCardBadges();
            UpdateCharCounter();
        }

        private void OnToggleOfflineSimulation()
        {
            _ceviriServisi.CevrimdisiTestModu = !_ceviriServisi.CevrimdisiTestModu;
            bool off = _ceviriServisi.CevrimdisiTestModu;
            _btnOfflineToggle.Text = off ? "Bağlantı Testi: Çevrimdışı" : "Bağlantı Testi: Çevrimiçi";
            _btnOfflineToggle.BaseColor = off ? LingoTheme.CoralDark : LingoTheme.HoneyDark;
            _btnOfflineToggle.SoftBgColor = off ? LingoTheme.CoralSoft : LingoTheme.HoneySoft;
            _btnOfflineToggle.Invalidate();

            SetStatus(
                off ? "Çevrimdışı hata test modu açık. 'Çevir'e basarak internet yokken gösterilen uyarıyı inceleyebilirsin."
                    : "Çevrimiçi moda dönüldü. Canlı MyMemory API aktif.",
                off ? LingoTheme.Coral : LingoTheme.Mint,
                off ? "Çevrimdışı Test" : "Çevrimiçi · Hazır");
        }

        private void OnSpeakText(string metin, string kulturKodu, bool isTarget)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                SetStatus("Dinlemek için önce bir metin olmalı.", LingoTheme.Honey, "Metin Boş");
                return;
            }

            try
            {
                string sesAdi = _sesliOkumaServisi.SesliOku(metin, kulturKodu);
                if (isTarget) UpdateSpeakButtonState(true);
                SetStatus($"Telaffuz okunuyor ({kulturKodu} · {sesAdi})...", LingoTheme.Lavender, "Telaffuz Okunuyor");
            }
            catch (Exception ex)
            {
                SetStatus($"Sesli okuma başlatılamadı: {ex.Message}", LingoTheme.Coral, "Ses Hatası");
            }
        }

        private void UpdateSpeakButtonState(bool speaking)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => UpdateSpeakButtonState(speaking)));
                return;
            }
            _btnSpeakTarget.Text = speaking ? "■ Durdur" : "♪ Telaffuz Dinle";
            _btnSpeakTarget.BaseColor = speaking ? LingoTheme.Coral : LingoTheme.Lavender;
            _btnSpeakTarget.ShadowColor = speaking ? LingoTheme.CoralDark : LingoTheme.LavenderDark;
            _btnSpeakTarget.Invalidate();
        }

        private void OnExportHistory()
        {
            if (_gecmisServisi.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kelime/çeviri geçmişi henüz boş.", "LingoDefter", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Öğrenme Geçmişini Kaydet";
                sfd.Filter = "Metin Defteri (*.txt)|*.txt|Excel / CSV (*.csv)|*.csv|JSON Yedeği (*.json)|*.json";
                sfd.FileName = $"lingodefter_gecmis_{DateTime.Now:yyyyMMdd_HHmm}";

                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    string ext = Path.GetExtension(sfd.FileName).ToLowerInvariant();
                    if (ext == ".csv") _gecmisServisi.DisaAktarCsv(sfd.FileName);
                    else if (ext == ".json") _gecmisServisi.DisaAktarJson(sfd.FileName);
                    else _gecmisServisi.DisaAktarTxt(sfd.FileName);

                    SetStatus($"Kelime defterin kaydedildi: {Path.GetFileName(sfd.FileName)}", LingoTheme.Mint, "Kaydedildi ✓");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SyncHistoryUi()
        {
            _historyList.SetItems(_gecmisServisi.Kayitlar);
            _historyCard.BadgeText = $"{_gecmisServisi.Kayitlar.Count} Kelime";
            _historyCard.Invalidate();
            _header.StreakCount = _gecmisServisi.Kayitlar.Count;
            _header.FavoriteCount = _gecmisServisi.FavoriSayisi;
            _header.Invalidate();
        }

        private void UpdateCardBadges()
        {
            var s = DilKatalogu.Diller[_selSource.SelectedIndex];
            var d = DilKatalogu.Diller[_selTarget.SelectedIndex];
            _sourceCard.BadgeText = $"{s.Ad} · Kaynak";
            _targetCard.BadgeText = $"{d.Ad} · Hedef";
            _sourceCard.Invalidate();
            _targetCard.Invalidate();
        }

        private void UpdateCharCounter()
        {
            int len = _txtSource.TextLength;
            _lblCharCount.Text = $"{len} / 500 karakter";
            _lblCharCount.ForeColor = len >= 460 ? LingoTheme.CoralDark : LingoTheme.TextMuted;
        }

        private void ShowTargetAlert(string title, string message, string hint, Color accent, Color softBg)
        {
            _dstWrap.Visible = false;
            _alertCard.ShowAlert(title, message, hint, accent, softBg);
        }

        private void HideTargetAlert()
        {
            _alertCard.HideAlert();
            _dstWrap.Visible = true;
        }

        private static int FindLanguageIndex(string kod)
        {
            for (int i = 0; i < DilKatalogu.Diller.Count; i++)
            {
                if (string.Equals(DilKatalogu.Diller[i].Kod, kod, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        private void SetTranslatingState(bool translating, string statusText = null)
        {
            _isTranslating = translating;
            _btnTranslate.Enabled = !translating;
            _btnTranslate.Text = translating ? "Çevriliyor..." : "Çevir →";
            _btnSwap.Enabled = !translating;
            if (!string.IsNullOrEmpty(statusText))
                SetStatus(statusText, LingoTheme.Sky, "Çevriliyor...");
        }

        private void SetStatus(string text, Color accent, string badge)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetStatus(text, accent, badge)));
                return;
            }
            _lblFooter.Text = text;
            _header.StatusColor = accent;
            _header.StatusText = badge;
            _header.Invalidate();
        }

        public async Task CaptureScreenshotsAsync()
        {
            string ssDir = Path.Combine(_baseDirectory, "screenshots");
            Directory.CreateDirectory(ssDir);

            // 1. Ekran: TR -> EN canlı çeviri + yıldızlama
            _selSource.SelectedIndex = 0; // TR
            _selTarget.SelectedIndex = 1; // EN
            UpdateCardBadges();
            _txtSource.Text = "Yeni bir dil öğrenmek, dünyaya yeni bir pencere açmak gibidir.";
            UpdateCharCounter();
            await OnTranslateClickedAsync();
            if (_aktifKayit != null) OnToggleStarCurrent();
            SaveFormBitmap(Path.Combine(ssDir, "ekran1.png"));

            // 2. Ekran: TR -> DE ve EN -> TR sözlük alternatifleri + birikmiş kelime defteri
            _selSource.SelectedIndex = 0; // TR
            _selTarget.SelectedIndex = 2; // DE
            UpdateCardBadges();
            _txtSource.Text = "Bugün hava çok güzel.";
            UpdateCharCounter();
            await OnTranslateClickedAsync();

            _selSource.SelectedIndex = 1; // EN
            _selTarget.SelectedIndex = 0; // TR
            UpdateCardBadges();
            _txtSource.Text = "learning a language";
            UpdateCharCounter();
            await OnTranslateClickedAsync();
            if (_aktifKayit != null) OnToggleStarCurrent();
            SaveFormBitmap(Path.Combine(ssDir, "ekran2.png"));

            // 3. Ekran: Çevrimdışı / Ağ Hatası Yönetimi
            _ceviriServisi.CevrimdisiTestModu = true;
            _btnOfflineToggle.Text = "Bağlantı Testi: Çevrimdışı";
            _btnOfflineToggle.BaseColor = LingoTheme.CoralDark;
            _btnOfflineToggle.SoftBgColor = LingoTheme.CoralSoft;
            _btnOfflineToggle.Invalidate();

            _selSource.SelectedIndex = 0; // TR
            _selTarget.SelectedIndex = 3; // FR
            UpdateCardBadges();
            _txtSource.Text = "İnternet bağlantısı olmadığında bile geçmiş defterim güvende kalır.";
            UpdateCharCounter();
            await OnTranslateClickedAsync();
            SaveFormBitmap(Path.Combine(ssDir, "ekran3.png"));
        }

        private void SaveFormBitmap(string outputPath)
        {
            Application.DoEvents();
            using (var bmp = new Bitmap(Width, Height, PixelFormat.Format32bppArgb))
            {
                DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                bmp.Save(outputPath, ImageFormat.Png);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try { _activeCts?.Cancel(); } catch { }
                try { _activeCts?.Dispose(); } catch { }
                try { _ceviriServisi?.Dispose(); } catch { }
                try { _sesliOkumaServisi?.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }
    }
}
