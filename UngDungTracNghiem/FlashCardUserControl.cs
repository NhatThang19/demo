using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace UngDungTracNghiem
{
    public partial class FlashCardUserControl : UserControl
    {
        // --- UI CONTROLS ---
        private Panel pnlCard;       // Khung thẻ
        private Label lblContent;    // Nội dung chữ trên thẻ
        private Label lblSide;       // Hiển thị "Mặt trước" / "Mặt sau"
        private Button btnFlip;      // Nút lật
        private Button btnPrev;      // Nút lùi
        private Button btnNext;      // Nút tiến
        private Label lblCount;      // Hiển thị số thứ tự (1/10)

        // Mới thêm
        private Button btnShuffle;   // Nút tráo thẻ
        private ProgressBar progressBar; // Thanh tiến độ

        // --- DATA & LOGIC ---
        private List<TuVung> _danhSachTuVung = new List<TuVung>();
        private int _currentIndex = 0;
        private bool _isFront = true; // true = Tiếng Anh, false = Tiếng Việt
        private Random _random = new Random(); // Đối tượng Random để tráo thẻ

        public FlashCardUserControl()
        {
            InitializeCustomUI();
        }

        public void LoadData(string rawData)
        {
            _danhSachTuVung.Clear();
            string[] lines = rawData.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length == 2)
                {
                    TuVung tu = new TuVung();
                    tu.TiengAnh = parts[0].Trim();
                    tu.TiengViet = parts[1].Trim();
                    _danhSachTuVung.Add(tu);
                }
            }

            // Cập nhật giới hạn cho ProgressBar
            if (_danhSachTuVung.Count > 0)
            {
                progressBar.Maximum = _danhSachTuVung.Count;
                _currentIndex = 0;
                _isFront = true;
                HienThiThe();
            }
            else
            {
                lblContent.Text = "Không có dữ liệu";
                progressBar.Value = 0;
            }
        }

        private void HienThiThe()
        {
            if (_danhSachTuVung.Count == 0) return;

            TuVung tuHienTai = _danhSachTuVung[_currentIndex];

            // Đổi màu để dễ nhận biết mặt trước sau
            if (_isFront)
            {
                pnlCard.BackColor = Color.LightBlue;
                lblContent.Text = tuHienTai.TiengAnh;
                lblSide.Text = "Mặt Trước (Tiếng Anh)";
                lblContent.ForeColor = Color.DarkBlue;
            }
            else
            {
                pnlCard.BackColor = Color.LightYellow;
                lblContent.Text = tuHienTai.TiengViet;
                lblSide.Text = "Mặt Sau (Tiếng Việt)";
                lblContent.ForeColor = Color.DarkRed;
            }

            // Cập nhật số thứ tự
            lblCount.Text = $"{_currentIndex + 1} / {_danhSachTuVung.Count}";

            // Cập nhật ProgressBar
            progressBar.Value = _currentIndex + 1;

            // Cập nhật trạng thái nút
            btnPrev.Enabled = _currentIndex > 0;
            btnNext.Enabled = _currentIndex < _danhSachTuVung.Count - 1;
        }

        // --- EVENTS ---

        private void btnFlip_Click(object sender, EventArgs e)
        {
            // Đảo ngược trạng thái mặt
            _isFront = !_isFront;
            HienThiThe();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (_currentIndex > 0)
            {
                _currentIndex--;
                _isFront = true; // Luôn quay về mặt trước khi chuyển từ
                HienThiThe();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_currentIndex < _danhSachTuVung.Count - 1)
            {
                _currentIndex++;
                _isFront = true; // Luôn quay về mặt trước khi chuyển từ
                HienThiThe();
            }
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
            if (_danhSachTuVung.Count < 2) return;

            // Thuật toán Fisher-Yates shuffle
            int n = _danhSachTuVung.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                TuVung value = _danhSachTuVung[k];
                _danhSachTuVung[k] = _danhSachTuVung[n];
                _danhSachTuVung[n] = value;
            }

            // Reset về thẻ đầu tiên sau khi tráo
            _currentIndex = 0;
            _isFront = true;
            MessageBox.Show("Đã tráo đổi vị trí các thẻ!", "Thông báo");
            HienThiThe();
        }

        private void pnlCard_Click(object sender, EventArgs e)
        {
            // Bấm vào thẻ cũng lật
            btnFlip_Click(sender, e);
        }

        // --- GUI SETUP (Code thuần không cần kéo thả) ---
        private void InitializeCustomUI()
        {
            this.Size = new Size(400, 380); // Tăng chiều cao để chứa thêm control
            this.BorderStyle = BorderStyle.FixedSingle;

            // 1. Thẻ (Panel)
            pnlCard = new Panel();
            pnlCard.Location = new Point(20, 20);
            pnlCard.Size = new Size(360, 200);
            pnlCard.BackColor = Color.LightBlue;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Cursor = Cursors.Hand; // Hình bàn tay khi rê chuột vào
            pnlCard.Click += new EventHandler(pnlCard_Click); // Sự kiện click vào thẻ
            this.Controls.Add(pnlCard);

            // Label nội dung chính giữa thẻ
            lblContent = new Label();
            lblContent.AutoSize = false;
            lblContent.Dock = DockStyle.Fill; // Lấp đầy Panel
            lblContent.TextAlign = ContentAlignment.MiddleCenter;
            lblContent.Font = new Font("Arial", 24, FontStyle.Bold);
            lblContent.Text = "Flashcard";
            // Quan trọng: Để click vào label cũng ăn sự kiện click của panel
            lblContent.Click += new EventHandler(pnlCard_Click);
            pnlCard.Controls.Add(lblContent);

            // Label chỉ dẫn góc thẻ (Mặt trước/sau)
            lblSide = new Label();
            lblSide.Location = new Point(5, 5);
            lblSide.AutoSize = true;
            lblSide.Font = new Font("Arial", 8, FontStyle.Italic);
            lblSide.ForeColor = Color.Gray;
            pnlCard.Controls.Add(lblSide);

            // 2. Các nút điều khiển
            // Điều chỉnh vị trí Y xuống một chút (230)
            int controlY = 230;

            btnPrev = new Button();
            btnPrev.Text = "<< Trước";
            btnPrev.Location = new Point(20, controlY);
            btnPrev.Size = new Size(80, 40);
            btnPrev.Click += new EventHandler(btnPrev_Click);
            this.Controls.Add(btnPrev);

            btnFlip = new Button();
            btnFlip.Text = "Lật Thẻ (Space)";
            btnFlip.Location = new Point(110, controlY);
            btnFlip.Size = new Size(180, 40);
            btnFlip.Font = new Font("Arial", 10, FontStyle.Bold);
            btnFlip.Click += new EventHandler(btnFlip_Click);
            this.Controls.Add(btnFlip);

            btnNext = new Button();
            btnNext.Text = "Sau >>";
            btnNext.Location = new Point(300, controlY);
            btnNext.Size = new Size(80, 40);
            btnNext.Click += new EventHandler(btnNext_Click);
            this.Controls.Add(btnNext);

            // 3. Nút Tráo thẻ (Mới)
            btnShuffle = new Button();
            btnShuffle.Text = "Tráo Thẻ Ngẫu Nhiên";
            btnShuffle.Location = new Point(110, controlY + 50); // Nằm dưới nút Lật
            btnShuffle.Size = new Size(180, 30);
            btnShuffle.BackColor = Color.WhiteSmoke;
            btnShuffle.Click += new EventHandler(btnShuffle_Click);
            this.Controls.Add(btnShuffle);

            // 4. ProgressBar (Mới)
            progressBar = new ProgressBar();
            progressBar.Location = new Point(20, controlY + 90);
            progressBar.Size = new Size(360, 20);
            progressBar.Style = ProgressBarStyle.Continuous;
            this.Controls.Add(progressBar);

            // Số thứ tự
            lblCount = new Label();
            lblCount.Location = new Point(150, 5);
            lblCount.Size = new Size(100, 20);
            lblCount.TextAlign = ContentAlignment.TopCenter;
            lblCount.Text = "0/0";
            this.Controls.Add(lblCount);
        }

        // Xử lý phím tắt (Mũi tên và Space)
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left)
            {
                btnPrev.PerformClick();
                return true;
            }
            if (keyData == Keys.Right)
            {
                btnNext.PerformClick();
                return true;
            }
            if (keyData == Keys.Space)
            {
                btnFlip.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}