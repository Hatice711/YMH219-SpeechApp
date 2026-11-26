using System.Globalization;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private TextToSpeechService? tts;   // ses aygıtı yoksa null kalır
        private readonly SpeechToTextService stt = new SpeechToTextService();
        private readonly TranscriptFileService transcriptService = new TranscriptFileService();

        // Text-to-Speech bölümü
        private readonly ComboBox cmbVoices = new ComboBox();
        private readonly TrackBar trkRate = new TrackBar();
        private readonly Label lblRate = new Label();
        private readonly RichTextBox txtTts = new RichTextBox();
        private readonly Button btnSpeak = new Button();
        private readonly Button btnPause = new Button();
        private readonly Button btnStopSpeak = new Button();
        private readonly Button btnClearTts = new Button();

        // Speech-to-Text bölümü
        private readonly ComboBox cmbLanguage = new ComboBox();
        private readonly Button btnListen = new Button();
        private readonly Button btnStopListen = new Button();
        private readonly Button btnClearStt = new Button();
        private readonly Button btnSaveStt = new Button();
        private readonly Label lblLanguage = new Label();
        private readonly TextBox txtStt = new TextBox();
        private readonly ListBox lstStt = new ListBox();

        // Alttaki durum çubuğu: hangi işlem aktif?
        private readonly StatusStrip statusStrip = new StatusStrip();
        private readonly ToolStripStatusLabel lblActive = new ToolStripStatusLabel();

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            InitTextToSpeech();
            InitLanguages();

            stt.TextRecognized += Stt_TextRecognized;
            stt.ListeningChanged += () => RunOnUi(UpdateUi);
            FormClosing += Form1_FormClosing;

            UpdateUi();
        }

        // ---------------- Arayüzün oluşturulması ----------------

        private void BuildUi()
        {
            Text = "Speech-to-Text & Text-to-Speech - YMH219";
            ClientSize = new Size(920, 640);
            MinimumSize = new Size(880, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            // İki bölümü alt alta eşit yükseklikte yerleştiren tablo
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 2;
            layout.Padding = new Padding(8);
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.Controls.Add(BuildTtsGroup(), 0, 0);
            layout.Controls.Add(BuildSttGroup(), 0, 1);

            lblActive.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            statusStrip.Items.Add(lblActive);

            Controls.Add(layout);
            Controls.Add(statusStrip);
        }

        private GroupBox BuildTtsGroup()
        {
            GroupBox group = new GroupBox { Text = "Metni Sese Çevir (Text-to-Speech)", Dock = DockStyle.Fill, Padding = new Padding(8) };

            // Ayarlar: ses seçimi ve hız
            FlowLayoutPanel settings = CreateRow(DockStyle.Top);
            cmbVoices.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVoices.Width = 260;
            cmbVoices.SelectedIndexChanged += CmbVoices_SelectedIndexChanged;
            trkRate.Minimum = -10;
            trkRate.Maximum = 10;
            trkRate.Value = 0;
            trkRate.TickFrequency = 2;
            trkRate.AutoSize = false;
            trkRate.Size = new Size(180, 32);
            trkRate.ValueChanged += TrkRate_ValueChanged;
            lblRate.AutoSize = true;
            lblRate.Margin = new Padding(0, 7, 0, 0);
            lblRate.Text = "0";
            settings.Controls.AddRange(new Control[] { CreateLabel("Ses:"), cmbVoices, CreateLabel("Hız:"), trkRate, lblRate });

            // Okunacak metin
            txtTts.Dock = DockStyle.Fill;
            txtTts.Text = "Merhaba! Bu uygulama Nesne Tabanlı Programlama dersi için hazırlandı.";

            // Düğmeler
            FlowLayoutPanel buttons = CreateRow(DockStyle.Bottom);
            SetupButton(btnSpeak, "▶ Oku", BtnSpeak_Click);
            SetupButton(btnPause, "⏸ Duraklat", BtnPause_Click);
            SetupButton(btnStopSpeak, "⏹ Durdur", BtnStopSpeak_Click);
            SetupButton(btnClearTts, "Temizle", BtnClearTts_Click);
            buttons.Controls.AddRange(new Control[] { btnSpeak, btnPause, btnStopSpeak, btnClearTts });

            group.Controls.Add(txtTts);
            group.Controls.Add(settings);
            group.Controls.Add(buttons);
            txtTts.BringToFront();   // Fill olan kontrol en son yerleşsin
            return group;
        }

        private GroupBox BuildSttGroup()
        {
            GroupBox group = new GroupBox { Text = "Sesi Metne Çevir (Speech-to-Text)", Dock = DockStyle.Fill, Padding = new Padding(8) };

            // Düğmeler, dil seçimi ve tanıma dili bilgisi
            FlowLayoutPanel buttons = CreateRow(DockStyle.Top);
            SetupButton(btnListen, "🎤 Dinlemeyi Başlat", BtnListen_Click);
            SetupButton(btnStopListen, "⏹ Durdur", BtnStopListen_Click);
            SetupButton(btnClearStt, "Temizle", BtnClearStt_Click);
            SetupButton(btnSaveStt, "Kaydet (.txt)", BtnSaveStt_Click);
            cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLanguage.Width = 200;
            cmbLanguage.DisplayMember = "DisplayName";   // listede dilin tam adı görünsün
            cmbLanguage.Margin = new Padding(0, 4, 0, 0);
            lblLanguage.AutoSize = true;
            lblLanguage.ForeColor = Color.Gray;
            lblLanguage.Margin = new Padding(8, 8, 0, 0);
            buttons.Controls.AddRange(new Control[] { btnListen, btnStopListen, btnClearStt, btnSaveStt, CreateLabel("  Dil:"), cmbLanguage, lblLanguage });

            // Tanınan metin (sol) ve zaman damgalı liste (sağ)
            txtStt.Multiline = true;
            txtStt.ScrollBars = ScrollBars.Vertical;
            txtStt.Dock = DockStyle.Fill;

            lstStt.Dock = DockStyle.Right;
            lstStt.Width = 300;
            lstStt.IntegralHeight = false;
            lstStt.HorizontalScrollbar = true;

            group.Controls.Add(txtStt);
            group.Controls.Add(lstStt);
            group.Controls.Add(buttons);
            txtStt.BringToFront();
            return group;
        }

        private static FlowLayoutPanel CreateRow(DockStyle dock)
        {
            return new FlowLayoutPanel { Dock = dock, AutoSize = true, WrapContents = false, Padding = new Padding(0, 2, 0, 4) };
        }

        private static Label CreateLabel(string text)
        {
            return new Label { Text = text, AutoSize = true, Margin = new Padding(0, 7, 4, 0) };
        }

        private static void SetupButton(Button button, string text, EventHandler onClick)
        {
            button.Text = text;
            button.AutoSize = true;
            button.MinimumSize = new Size(100, 34);
            button.Click += onClick;
        }

        // ---------------- Başlangıç ve yardımcı metotlar ----------------

        private void InitTextToSpeech()
        {
            try
            {
                tts = new TextToSpeechService();
                tts.StateChanged += () => RunOnUi(UpdateUi);

                cmbVoices.Items.AddRange(tts.GetVoiceNames().ToArray());
                if (cmbVoices.Items.Count > 0)
                    cmbVoices.SelectedIndex = 0;
                else
                    MessageBox.Show("Bilgisayarda yüklü bir okuma sesi bulunamadı.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                tts = null;
                MessageBox.Show("Metin okuma (Text-to-Speech) başlatılamadı. Ses çıkış aygıtını kontrol edin.\n\nAyrıntı: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Bilgisayarda yüklü konuşma tanıma dillerini listeye doldurur
        private void InitLanguages()
        {
            foreach (CultureInfo culture in SpeechToTextService.GetAvailableLanguages())
                cmbLanguage.Items.Add(culture);

            if (cmbLanguage.Items.Count > 0)
                cmbLanguage.SelectedIndex = 0;
            else
                lblLanguage.Text = "Yüklü tanıma dili bulunamadı";
        }

        // Konuşma kütüphanesi olayları arka plan thread'inden gelebilir; arayüzü güvenle güncelle
        private void RunOnUi(Action action)
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        // Düğmeleri ve "aktif işlem" göstergesini günceller
        private void UpdateUi()
        {
            bool ttsReady = tts != null;
            TtsState ttsState = tts?.State ?? TtsState.Idle;

            btnSpeak.Enabled = ttsReady && ttsState == TtsState.Idle;
            btnPause.Enabled = ttsReady && ttsState != TtsState.Idle;
            btnPause.Text = ttsState == TtsState.Paused ? "▶ Devam Et" : "⏸ Duraklat";
            btnStopSpeak.Enabled = ttsReady && ttsState != TtsState.Idle;
            cmbVoices.Enabled = ttsReady && ttsState == TtsState.Idle && cmbVoices.Items.Count > 0;
            txtTts.ReadOnly = ttsState != TtsState.Idle;

            bool listening = stt.IsListening;
            btnListen.Enabled = !listening && cmbLanguage.Items.Count > 0;
            btnStopListen.Enabled = listening;
            cmbLanguage.Enabled = !listening && cmbLanguage.Items.Count > 0;
            if (cmbLanguage.Items.Count > 0)
                lblLanguage.Text = listening ? $"Dinleniyor: {stt.LanguageName}" : "";

            List<string> active = new List<string>();
            if (ttsState == TtsState.Speaking) active.Add("🔊 Metin okunuyor");
            if (ttsState == TtsState.Paused) active.Add("⏸ Okuma duraklatıldı");
            if (listening) active.Add("🎤 Mikrofon dinleniyor");

            lblActive.Text = active.Count > 0
                ? "Aktif işlem: " + string.Join("   |   ", active)
                : "Hazır - aktif işlem yok";
            lblActive.ForeColor = active.Count > 0 ? Color.ForestGreen : Color.DimGray;
        }

        // ---------------- Text-to-Speech olayları ----------------

        private void BtnSpeak_Click(object? sender, EventArgs e)
        {
            if (tts == null)
                return;

            try
            {
                tts.Speak(txtTts.Text);
            }
            catch (ArgumentException)
            {
                MessageBox.Show("Lütfen okunacak bir metin yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Metin okunamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPause_Click(object? sender, EventArgs e)
        {
            if (tts == null)
                return;

            if (tts.State == TtsState.Paused)
                tts.Resume();
            else
                tts.Pause();
        }

        private void BtnStopSpeak_Click(object? sender, EventArgs e)
        {
            tts?.Stop();
        }

        private void BtnClearTts_Click(object? sender, EventArgs e)
        {
            tts?.Stop();
            txtTts.Clear();
            txtTts.Focus();
        }

        private void CmbVoices_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tts == null || cmbVoices.SelectedItem is not string voiceName)
                return;

            try
            {
                tts.SelectVoice(voiceName);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                MessageBox.Show("Bu ses seçilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TrkRate_ValueChanged(object? sender, EventArgs e)
        {
            lblRate.Text = trkRate.Value.ToString();
            if (tts != null)
                tts.Rate = trkRate.Value;
        }

        // ---------------- Speech-to-Text olayları ----------------

        private void BtnListen_Click(object? sender, EventArgs e)
        {
            string? cultureName = (cmbLanguage.SelectedItem as CultureInfo)?.Name;

            try
            {
                stt.Start(cultureName);
            }
            catch (Exception ex)   // konuşma motoru farklı türde hatalar fırlatabildiği için genel yakalıyoruz
            {
                MessageBox.Show(
                    "Konuşma tanıma başlatılamadı.\n\n" + ex.Message +
                    "\n\nMikrofonun bağlı olduğundan ve Windows Ayarları > Gizlilik ve güvenlik > Mikrofon " +
                    "bölümünde masaüstü uygulamalarına izin verildiğinden emin olun.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateUi();
        }

        private void BtnStopListen_Click(object? sender, EventArgs e)
        {
            stt.Stop();
        }

        private void BtnClearStt_Click(object? sender, EventArgs e)
        {
            txtStt.Clear();
            lstStt.Items.Clear();
        }

        private void BtnSaveStt_Click(object? sender, EventArgs e)
        {
            if (txtStt.TextLength == 0)
            {
                MessageBox.Show("Kaydedilecek metin yok. Önce konuşma tanımayla metin oluşturun.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Dönüştürülen Metni Kaydet";
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                string language = (cmbLanguage.SelectedItem as CultureInfo)?.DisplayName ?? "-";
                transcriptService.Save(dialog.FileName, txtStt.Text, lstStt.Items.Cast<string>(), language);
                MessageBox.Show("Metin kaydedildi:\n" + dialog.FileName, "Kaydedildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Stt_TextRecognized(string text, float confidence)
        {
            RunOnUi(() =>
            {
                txtStt.AppendText(text + " ");
                lstStt.Items.Add($"[{DateTime.Now:HH:mm:ss}] {text}  (%{confidence * 100:0})");
                lstStt.TopIndex = lstStt.Items.Count - 1;
            });
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            stt.Dispose();    // mikrofonu serbest bırak
            tts?.Dispose();
        }
    }
}