using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace UngDungTracNghiem
{
    public partial class WritingUserControl : UserControl
    {
        // --- UI CONTROLS ---
        private Label lblQuestion;       // Hiển thị nghĩa tiếng Việt
        private TextBox txtAnswer;       // Ô nhập liệu
        private Button btnCheck;         // Nút kiểm tra
        private Button btnNext;          // Nút câu tiếp
        private Button btnShuffle;       // Nút tráo đề
        private Label lblResult;         // Hiển thị Đúng/Sai
        private Label lblCorrectAnswer;  // Hiển thị đáp án đúng khi làm sai

        // --- THÔNG SỐ ---
        private ProgressBar progressBar;
        private Label lblProgress;
        private Label lblScore;

        // --- DATA ---
        private List<TuVung> _danhSachTuVung = new List<TuVung>();
        private TuVung _cauHoiHienTai;
        private Random _random = new Random();
        private int _currentIndex = 0;
        private int _soCauDung = 0;

        public WritingUserControl()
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

            if (_danhSachTuVung.Count > 0)
            {
                progressBar.Maximum = _danhSachTuVung.Count;
                TraoDanhSach();
            }
            else
            {
                lblQuestion.Text = "Không có dữ liệu!";
                txtAnswer.Enabled = false;
            }
        }

        private void TraoDanhSach()
        {
            // Shuffle
            int n = _danhSachTuVung.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                TuVung value = _danhSachTuVung[k];
                _danhSachTuVung[k] = _danhSachTuVung[n];
                _danhSachTuVung[n] = value;
            }

            _currentIndex = 0;
            _soCauDung = 0;
            lblScore.Text = "Đúng: 0";
            HienThiCauHoi();
        }

        private void HienThiCauHoi()
        {
            if (_currentIndex >= _danhSachTuVung.Count)
            {
                lblQuestion.Text = "Đã hoàn thành!";
                txtAnswer.Enabled = false;
                btnCheck.Enabled = false;
                btnNext.Enabled = false;
                return;
            }

            // Reset UI
            _cauHoiHienTai = _danhSachTuVung[_currentIndex];

            lblQuestion.Text = $"Nghĩa tiếng Việt: \"{_cauHoiHienTai.TiengViet}\"";
            txtAnswer.Text = "";
            txtAnswer.Enabled = true;
            txtAnswer.Focus(); // Tự động trỏ chuột vào ô nhập

            lblResult.Text = "";
            lblCorrectAnswer.Text = "";

            btnCheck.Enabled = true;
            btnNext.Enabled = false; // Phải kiểm tra xong mới được next

            // Update Progress
            progressBar.Value = _currentIndex + 1;
            lblProgress.Text = $"{_currentIndex + 1}/{_danhSachTuVung.Count}";
        }

        // --- XỬ LÝ KIỂM TRA ---
        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAnswer.Text))
            {
                MessageBox.Show("Hãy nhập câu trả lời!");
                txtAnswer.Focus();
                return;
            }

            string userAns = txtAnswer.Text.Trim().ToLower();
            string correctAns = _cauHoiHienTai.TiengAnh.Trim().ToLower();

            if (userAns == correctAns)
            {
                _soCauDung++;
                lblScore.Text = $"Đúng: {_soCauDung}";
                lblResult.Text = "CHÍNH XÁC! (Correct)";
                lblResult.ForeColor = Color.Green;
            }
            else
            {
                lblResult.Text = "SAI RỒI! (Incorrect)";
                lblResult.ForeColor = Color.Red;
                lblCorrectAnswer.Text = $"Đáp án đúng: {_cauHoiHienTai.TiengAnh}";
                lblCorrectAnswer.ForeColor = Color.DarkRed;
            }

            // Khóa nhập liệu sau khi kiểm tra
            txtAnswer.Enabled = false;
            btnCheck.Enabled = false;
            btnNext.Enabled = true;
            btnNext.Focus(); // Chuyển focus sang nút Next để bấm Enter là qua bài
        }

        // Hỗ trợ bấm Enter trong TextBox
        private void txtAnswer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Loại bỏ tiếng 'ding' của windows khi bấm enter
                e.SuppressKeyPress = true;
                btnCheck.PerformClick();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_currentIndex < _danhSachTuVung.Count - 1)
            {
                _currentIndex++;
                HienThiCauHoi();
            }
            else
            {
                MessageBox.Show($"Hoàn thành!\nBạn viết đúng: {_soCauDung}/{_danhSachTuVung.Count} từ.", "Kết quả");
            }
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Làm lại từ đầu?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                TraoDanhSach();
            }
        }

        // --- GIAO DIỆN ---
        private void InitializeCustomUI()
        {
            this.Size = new Size(400, 350);
            this.BorderStyle = BorderStyle.FixedSingle;

            // Header Info
            lblScore = new Label { Location = new Point(20, 10), Size = new Size(100, 20), Text = "Đúng: 0", Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.Blue };
            lblProgress = new Label { Location = new Point(320, 10), Size = new Size(60, 20), Text = "0/0", TextAlign = ContentAlignment.TopRight };
            progressBar = new ProgressBar { Location = new Point(130, 10), Size = new Size(180, 15), Style = ProgressBarStyle.Continuous };

            this.Controls.Add(lblScore);
            this.Controls.Add(lblProgress);
            this.Controls.Add(progressBar);

            // Câu hỏi
            lblQuestion = new Label();
            lblQuestion.Location = new Point(20, 50);
            lblQuestion.Size = new Size(360, 40);
            lblQuestion.Font = new Font("Arial", 14, FontStyle.Regular);
            lblQuestion.Text = "Tiếng Việt...";
            this.Controls.Add(lblQuestion);

            // Ô nhập liệu
            txtAnswer = new TextBox();
            txtAnswer.Location = new Point(20, 100);
            txtAnswer.Size = new Size(360, 30);
            txtAnswer.Font = new Font("Arial", 14);
            txtAnswer.KeyDown += txtAnswer_KeyDown; // Gán sự kiện Enter
            this.Controls.Add(txtAnswer);

            // Nút Kiểm tra
            btnCheck = new Button { Text = "Kiểm tra (Enter)", Location = new Point(20, 150), Size = new Size(120, 40), BackColor = Color.LightGreen };
            btnCheck.Click += btnCheck_Click;
            this.Controls.Add(btnCheck);

            // Nút Tiếp theo
            btnNext = new Button { Text = "Tiếp theo >>", Location = new Point(150, 150), Size = new Size(100, 40) };
            btnNext.Click += btnNext_Click;
            this.Controls.Add(btnNext);

            // Nút Tráo
            btnShuffle = new Button { Text = "Làm lại", Location = new Point(260, 150), Size = new Size(100, 40) };
            btnShuffle.Click += btnShuffle_Click;
            this.Controls.Add(btnShuffle);

            // Hiển thị kết quả
            lblResult = new Label();
            lblResult.Location = new Point(20, 210);
            lblResult.Size = new Size(360, 30);
            lblResult.Font = new Font("Arial", 12, FontStyle.Bold);
            this.Controls.Add(lblResult);

            lblCorrectAnswer = new Label();
            lblCorrectAnswer.Location = new Point(20, 250);
            lblCorrectAnswer.Size = new Size(360, 30);
            lblCorrectAnswer.Font = new Font("Arial", 12, FontStyle.Italic);
            this.Controls.Add(lblCorrectAnswer);
        }
    }
}