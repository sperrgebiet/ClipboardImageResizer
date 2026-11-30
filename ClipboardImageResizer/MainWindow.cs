namespace ClipboardImageResizer
{
    public partial class MainWindow : Form
    {
        private const string ConfigFileName = "ClipboardImageResizer.config";
        private const string TranslationsFileName = "ClipboardImageResizer.translations.config";

        private Image? _sourceImage;
        private bool _isSyncingTargetValues;
        private readonly string _configPath;
        private readonly string _translationsPath;
        private readonly Dictionary<string, Dictionary<string, string>> _translations = new();
        private string _languageCode = "en";
        private string _languageSetting = "auto";

        public MainWindow()
        {
            InitializeComponent();
            _configPath = Path.Combine(Application.StartupPath, ConfigFileName);
            _translationsPath = Path.Combine(Application.StartupPath, TranslationsFileName);

            EnsureConfigurationFilesExist();
            LoadTranslations();
            LoadSettings();
            ApplyLocalization();
            UpdateCurrentSizeLabel();
            UpdateTargetRatioDisplay();
            SaveSettings();
        }

        private decimal CurrentAspectRatio
        {
            get
            {
                if (_sourceImage is null || _sourceImage.Height == 0)
                {
                    return nudTargetHeight.Value == 0 ? 1m : nudTargetWidth.Value / nudTargetHeight.Value;
                }

                return (decimal)_sourceImage.Width / _sourceImage.Height;
            }
        }

        private void EnsureConfigurationFilesExist()
        {
            if (!File.Exists(_configPath))
            {
                File.WriteAllText(_configPath, GetDefaultAppConfigXml());
            }

            if (!File.Exists(_translationsPath))
            {
                File.WriteAllText(_translationsPath, GetDefaultTranslationsConfigXml());
            }
        }

        private static string GetDefaultAppConfigXml()
        {
            return """
<?xml version="1.0" encoding="utf-8"?>
<settings>
  <width>800</width>
  <height>600</height>
  <anchor>true</anchor>
  <language>auto</language>
</settings>
""";
        }

        private static string GetDefaultTranslationsConfigXml()
        {
            return """
<?xml version="1.0" encoding="utf-8"?>
<translations>
  <language code="en">
    <text key="window.title">Clipboard Image Resizer</text>
    <text key="button.checkClipboard">Check Clipboard</text>
    <text key="group.targetSize">Target Size</text>
    <text key="label.width">Width</text>
    <text key="label.height">Height</text>
    <text key="label.anchor">Anchor (Keep aspect ratio)</text>
    <text key="label.sizeRelation">Size relation (W / H):</text>
    <text key="button.copyResized">Copy Resized Image to Clipboard</text>
    <text key="current.noImage">Current: no image loaded (Ratio: -)</text>
    <text key="current.withImage">Current: {0} x {1} px (Ratio: {2})</text>
    <text key="title.info">Info</text>
    <text key="title.error">Error</text>
    <text key="title.success">Success</text>
    <text key="help.title">Help</text>
    <text key="help.url">https://github.com/sperrgebiet/ClipboardImageResizer</text>
    <text key="help.text">For more information checkout the repo at: https://github.com/sperrgebiet/ClipboardImageResizer</text>
    <text key="help.copyright">Copyright (c) 2026 Hans Moser (LoMoX GmbH)</text>
    <text key="msg.clipboard.noImage">There is no image in the clipboard.</text>
    <text key="msg.clipboard.loadError">The image could not be loaded.</text>
    <text key="msg.clipboard.readException">Error while reading clipboard: {0}</text>
    <text key="msg.source.required">Please load an image first via 'Check Clipboard'.</text>
    <text key="msg.clipboard.writeSuccess">Image was copied to clipboard in target size.</text>
    <text key="msg.clipboard.writeException">Error while writing to clipboard: {0}</text>
  </language>
  <language code="de">
    <text key="window.title">Clipboard Bild-Resizer</text>
    <text key="button.checkClipboard">Check Clipboard</text>
    <text key="group.targetSize">Zielgröße</text>
    <text key="label.width">Breite</text>
    <text key="label.height">Höhe</text>
    <text key="label.anchor">Anchor (Seitenverhältnis beibehalten)</text>
    <text key="label.sizeRelation">Seitenverhältnis (B / H):</text>
    <text key="button.copyResized">Skaliertes Bild in Zwischenablage kopieren</text>
    <text key="current.noImage">Aktuell: kein Bild geladen (Verhältnis: -)</text>
    <text key="current.withImage">Aktuell: {0} x {1} px (Verhältnis: {2})</text>
    <text key="title.info">Hinweis</text>
    <text key="title.error">Fehler</text>
    <text key="title.success">Erfolg</text>
    <text key="help.title">Hilfe</text>
    <text key="help.url">https://github.com/sperrgebiet/ClipboardImageResizer</text>
    <text key="help.text">Für weitere Informationen besuche das Repo unter: https://github.com/sperrgebiet/ClipboardImageResizer</text>
    <text key="help.copyright">Copyright (c) 2026 Hans Moser (LoMoX GmbH)</text>
    <text key="msg.clipboard.noImage">In der Zwischenablage ist kein Bild.</text>
    <text key="msg.clipboard.loadError">Das Bild konnte nicht geladen werden.</text>
    <text key="msg.clipboard.readException">Fehler beim Lesen der Zwischenablage: {0}</text>
    <text key="msg.source.required">Bitte zuerst ein Bild mit 'Check Clipboard' laden.</text>
    <text key="msg.clipboard.writeSuccess">Bild wurde in der Zielgröße in die Zwischenablage kopiert.</text>
    <text key="msg.clipboard.writeException">Fehler beim Schreiben in die Zwischenablage: {0}</text>
  </language>
</translations>
""";
        }

        private void btnCheckClipboard_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Clipboard.ContainsImage())
                {
                    MessageBox.Show(T("msg.clipboard.noImage"), T("title.info"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var clipboardImage = Clipboard.GetImage();
                if (clipboardImage is null)
                {
                    MessageBox.Show(T("msg.clipboard.loadError"), T("title.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SetSourceImage(new Bitmap(clipboardImage));
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("msg.clipboard.readException"), ex.Message), T("title.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetSourceImage(Image image)
        {
            _sourceImage?.Dispose();
            _sourceImage = image;
            picPreview.Image = _sourceImage;

            if (nudTargetWidth.Value == 1 && nudTargetHeight.Value == 1)
            {
                _isSyncingTargetValues = true;
                nudTargetWidth.Value = Math.Min(nudTargetWidth.Maximum, _sourceImage.Width);
                nudTargetHeight.Value = Math.Min(nudTargetHeight.Maximum, _sourceImage.Height);
                _isSyncingTargetValues = false;
            }
            else if (chkAnchor.Checked)
            {
                ApplyAspectFromWidth();
            }

            UpdateCurrentSizeLabel();
            UpdateTargetRatioDisplay();
        }

        private void nudTargetWidth_ValueChanged(object sender, EventArgs e)
        {
            if (_isSyncingTargetValues)
            {
                return;
            }

            if (chkAnchor.Checked)
            {
                ApplyAspectFromWidth();
            }

            UpdateTargetRatioDisplay();
            SaveSettings();
        }

        private void nudTargetHeight_ValueChanged(object sender, EventArgs e)
        {
            if (_isSyncingTargetValues)
            {
                return;
            }

            if (chkAnchor.Checked)
            {
                ApplyAspectFromHeight();
            }

            UpdateTargetRatioDisplay();
            SaveSettings();
        }

        private void chkAnchor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAnchor.Checked)
            {
                ApplyAspectFromWidth();
            }

            UpdateTargetRatioDisplay();
            SaveSettings();
        }

        private void ApplyAspectFromWidth()
        {
            var ratio = CurrentAspectRatio;
            if (ratio <= 0)
            {
                return;
            }

            _isSyncingTargetValues = true;
            var calculatedHeight = (int)Math.Round((double)(nudTargetWidth.Value / ratio));
            calculatedHeight = Math.Max((int)nudTargetHeight.Minimum, calculatedHeight);
            calculatedHeight = Math.Min((int)nudTargetHeight.Maximum, calculatedHeight);
            nudTargetHeight.Value = calculatedHeight;
            _isSyncingTargetValues = false;
        }

        private void ApplyAspectFromHeight()
        {
            var ratio = CurrentAspectRatio;
            if (ratio <= 0)
            {
                return;
            }

            _isSyncingTargetValues = true;
            var calculatedWidth = (int)Math.Round((double)(nudTargetHeight.Value * ratio));
            calculatedWidth = Math.Max((int)nudTargetWidth.Minimum, calculatedWidth);
            calculatedWidth = Math.Min((int)nudTargetWidth.Maximum, calculatedWidth);
            nudTargetWidth.Value = calculatedWidth;
            _isSyncingTargetValues = false;
        }

        private void UpdateTargetRatioDisplay()
        {
            if (nudTargetHeight.Value == 0)
            {
                lblTargetRatio.Text = "-";
                return;
            }

            var ratio = nudTargetWidth.Value / nudTargetHeight.Value;
            lblTargetRatio.Text = ratio.ToString("0.###");
        }

        private void UpdateCurrentSizeLabel()
        {
            if (_sourceImage is null)
            {
                lblCurrentSize.Text = T("current.noImage");
                return;
            }

            var ratio = ((decimal)_sourceImage.Width / _sourceImage.Height).ToString("0.###");
            lblCurrentSize.Text = string.Format(T("current.withImage"), _sourceImage.Width, _sourceImage.Height, ratio);
        }

        private void btnCopyResized_Click(object sender, EventArgs e)
        {
            if (_sourceImage is null)
            {
                MessageBox.Show(T("msg.source.required"), T("title.info"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var targetWidth = (int)nudTargetWidth.Value;
            var targetHeight = (int)nudTargetHeight.Value;

            using var resized = new Bitmap(targetWidth, targetHeight);
            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.DrawImage(_sourceImage, 0, 0, targetWidth, targetHeight);
            }

            try
            {
                Clipboard.SetImage((Bitmap)resized.Clone());
                MessageBox.Show(T("msg.clipboard.writeSuccess"), T("title.success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("msg.clipboard.writeException"), ex.Message), T("title.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTranslations()
        {
            _translations.Clear();

            if (!File.Exists(_translationsPath))
            {
                return;
            }

            var document = System.Xml.Linq.XDocument.Load(_translationsPath);
            var root = document.Root;
            if (root is null)
            {
                return;
            }

            foreach (var languageElement in root.Elements("language"))
            {
                var code = languageElement.Attribute("code")?.Value?.Trim().ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(code))
                {
                    continue;
                }

                var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var textElement in languageElement.Elements("text"))
                {
                    var key = textElement.Attribute("key")?.Value?.Trim();
                    if (string.IsNullOrWhiteSpace(key))
                    {
                        continue;
                    }

                    values[key] = textElement.Value;
                }

                _translations[code] = values;
            }
        }

        private void LoadSettings()
        {
            _languageSetting = "auto";
            _languageCode = GetDefaultLanguageCode();

            try
            {
                if (!File.Exists(_configPath))
                {
                    return;
                }

                var document = System.Xml.Linq.XDocument.Load(_configPath);
                var root = document.Root;
                if (root is null)
                {
                    return;
                }

                _isSyncingTargetValues = true;

                var width = ReadInt(root, "width");
                if (width.HasValue)
                {
                    nudTargetWidth.Value = Math.Clamp(width.Value, (int)nudTargetWidth.Minimum, (int)nudTargetWidth.Maximum);
                }

                var height = ReadInt(root, "height");
                if (height.HasValue)
                {
                    nudTargetHeight.Value = Math.Clamp(height.Value, (int)nudTargetHeight.Minimum, (int)nudTargetHeight.Maximum);
                }

                var anchor = ReadBool(root, "anchor");
                if (anchor.HasValue)
                {
                    chkAnchor.Checked = anchor.Value;
                }

                var language = ReadString(root, "language");
                _languageSetting = ParseLanguageSetting(language);
                _languageCode = ResolveLanguageCode(_languageSetting);
            }
            catch
            {
                _languageSetting = "auto";
                _languageCode = GetDefaultLanguageCode();
            }
            finally
            {
                _isSyncingTargetValues = false;
            }
        }

        private void SaveSettings()
        {
            try
            {
                var document = new System.Xml.Linq.XDocument(
                    new System.Xml.Linq.XElement("settings",
                        new System.Xml.Linq.XElement("width", (int)nudTargetWidth.Value),
                        new System.Xml.Linq.XElement("height", (int)nudTargetHeight.Value),
                        new System.Xml.Linq.XElement("anchor", chkAnchor.Checked),
                        new System.Xml.Linq.XElement("language", _languageSetting)));

                document.Save(_configPath);
            }
            catch
            {
            }
        }

        private void ApplyLocalization()
        {
            Text = T("window.title");
            btnCheckClipboard.Text = T("button.checkClipboard");
            grpTargetSize.Text = T("group.targetSize");
            lblTargetWidth.Text = T("label.width");
            lblTargetHeight.Text = T("label.height");
            chkAnchor.Text = T("label.anchor");
            lblTargetRatioCaption.Text = T("label.sizeRelation");
            btnCopyResized.Text = T("button.copyResized");
        }

        private string T(string key)
        {
            if (_translations.TryGetValue(_languageCode, out var languageValues) &&
                languageValues.TryGetValue(key, out var translatedValue) &&
                !string.IsNullOrWhiteSpace(translatedValue))
            {
                return translatedValue;
            }

            if (_translations.TryGetValue("en", out var englishValues) &&
                englishValues.TryGetValue(key, out var fallbackValue) &&
                !string.IsNullOrWhiteSpace(fallbackValue))
            {
                return fallbackValue;
            }

            return key;
        }

        private static string ParseLanguageSetting(string? languageFromConfig)
        {
            var normalized = languageFromConfig?.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(normalized))
            {
                return "auto";
            }

            return normalized is "auto" or "de" or "en" ? normalized : "auto";
        }

        private string ResolveLanguageCode(string languageSetting)
        {
            return languageSetting == "auto" ? GetDefaultLanguageCode() : languageSetting;
        }

        private static string GetDefaultLanguageCode()
        {
            var osCode = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
            return osCode == "de" ? "de" : "en";
        }

        private static int? ReadInt(System.Xml.Linq.XElement root, string elementName)
        {
            var value = root.Element(elementName)?.Value;
            return int.TryParse(value, out var parsed) ? parsed : null;
        }

        private static bool? ReadBool(System.Xml.Linq.XElement root, string elementName)
        {
            var value = root.Element(elementName)?.Value;
            return bool.TryParse(value, out var parsed) ? parsed : null;
        }

        private static string? ReadString(System.Xml.Linq.XElement root, string elementName)
        {
            return root.Element(elementName)?.Value;
        }

        private void MainWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveSettings();
            _sourceImage?.Dispose();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            using var helpDialog = new Form();
            helpDialog.Text = T("help.title");
            helpDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            helpDialog.StartPosition = FormStartPosition.CenterParent;
            helpDialog.ClientSize = new Size(520, 150);
            helpDialog.MaximizeBox = false;
            helpDialog.MinimizeBox = false;
            helpDialog.ShowInTaskbar = false;

            var helpText = T("help.text");
            var url = T("help.url");

            var linkLabel = new LinkLabel
            {
                AutoSize = false,
                Location = new Point(16, 16),
                Size = new Size(488, 46),
                Text = helpText,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var urlIndex = helpText.IndexOf(url, StringComparison.OrdinalIgnoreCase);
            if (urlIndex >= 0)
            {
                linkLabel.LinkArea = new LinkArea(urlIndex, url.Length);
                linkLabel.UseCompatibleTextRendering = true;
            }

            linkLabel.LinkClicked += (_, _) => OpenUrl(url);

            var lblCopyright = new Label
            {
                AutoSize = true,
                Location = new Point(16, 80),
                Text = T("help.copyright")
            };

            var btnClose = new Button
            {
                Text = "OK",
                Size = new Size(90, 28),
                Location = new Point(414, 108),
                DialogResult = DialogResult.OK
            };

            helpDialog.Controls.Add(linkLabel);
            helpDialog.Controls.Add(lblCopyright);
            helpDialog.Controls.Add(btnClose);
            helpDialog.AcceptButton = btnClose;

            helpDialog.ShowDialog(this);
        }

        private static void OpenUrl(string url)
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                };

                System.Diagnostics.Process.Start(psi);
            }
            catch
            {
            }
        }
    }
}
