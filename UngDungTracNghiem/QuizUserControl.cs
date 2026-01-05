using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace UngDungTracNghiem
{
    public partial class QuizUserControl : UserControl
    {
        // --- CÁC CONTROL GIAO DIỆN ---
        private Label lblQuestion;
        private RadioButton rbOption1;
        private RadioButton rbOption2;
        private RadioButton rbOption3;
        private RadioButton rbOption4;
        private GroupBox gbAnswers;

        // --- CÁC NÚT CHỨC NĂNG KHÁC ---
        private Button btnShuffle;       // Nút tráo câu hỏi
        private ProgressBar progressBar; // Thanh tiến độ
        private Label lblProgress;       // Hiển thị dạng số 1/10
        private Label lblScore;          // Hiển thị điểm số hiện tại

        // --- BIẾN DỮ LIỆU ---
        private List<TuVung> _danhSachTuVung = new List<TuVung>();
        private TuVung _cauHoiHienTai;
        private Random _random = new Random();
        private int _currentIndex = 0; // Theo dõi câu hỏi hiện tại
        private int _soCauDung = 0;    // Theo dõi số câu làm đúng

        public QuizUserControl()
        {
            // Tự động tạo giao diện bằng code
            InitializeCustomUI();
        }

        // --- PHẦN 1: LOGIC XỬ LÝ ---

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

            // Cập nhật ProgressBar max
            if (_danhSachTuVung.Count > 0)
            {
                progressBar.Maximum = _danhSachTuVung.Count;
                // Tráo danh sách ngay khi nạp
                TraoDanhSachCauHoi();
            }
            else
            {
                lblQuestion.Text = "Không có dữ liệu!";
            }
        }

        private void TraoDanhSachCauHoi()
        {
            // Thuật toán Fisher-Yates Shuffle cho danh sách chính
            int n = _danhSachTuVung.Count;
            while (n > 1)
            {
                n--;
                int k = _random.Next(n + 1);
                TuVung value = _danhSachTuVung[k];
                _danhSachTuVung[k] = _danhSachTuVung[n];
                _danhSachTuVung[n] = value;
            }

            // Reset trạng thái
            _currentIndex = 0;
            _soCauDung = 0; // Reset điểm số
            if (lblScore != null) lblScore.Text = "Đúng: 0";
            HienThiCauHoi();
        }

        private void HienThiCauHoi()
        {
            if (_danhSachTuVung.Count < 4)
            {
                lblQuestion.Text = "Cần ít nhất 4 từ vựng để tạo trắc nghiệm!";
                return;
            }

            // 1. Kiểm tra nếu đã hết câu hỏi
            if (_currentIndex >= _danhSachTuVung.Count)
            {
                lblQuestion.Text = "Đã hoàn thành tất cả câu hỏi!";
                return;
            }

            // 2. Reset UI cho câu hỏi mới
            rbOption1.Checked = false; rbOption2.Checked = false;
            rbOption3.Checked = false; rbOption4.Checked = false;

            rbOption1.ForeColor = Color.Black;
            rbOption2.ForeColor = Color.Black;
            rbOption3.ForeColor = Color.Black;
            rbOption4.ForeColor = Color.Black;

            _cauHoiHienTai = _danhSachTuVung[_currentIndex];
            lblQuestion.Text = $"Câu {_currentIndex + 1}: Nghĩa của từ \"{_cauHoiHienTai.TiengAnh}\" là gì?";

            // Cập nhật Progress
            progressBar.Value = _currentIndex + 1;
            lblProgress.Text = $"{_currentIndex + 1}/{_danhSachTuVung.Count}";

            // 3. Tạo danh sách đáp án
            List<TuVung> cacDapAn = new List<TuVung>();
            cacDapAn.Add(_cauHoiHienTai);

            while (cacDapAn.Count < 4)
            {
                int indexNgauNhien = _random.Next(_danhSachTuVung.Count);
                TuVung tuNgauNhien = _danhSachTuVung[indexNgauNhien];

                bool daTonTai = false;
                foreach (TuVung t in cacDapAn)
                {
                    if (t.TiengAnh == tuNgauNhien.TiengAnh)
                    {
                        daTonTai = true;
                        break;
                    }
                }

                if (!daTonTai)
                {
                    cacDapAn.Add(tuNgauNhien);
                }
            }

            // 4. Trộn đáp án
            for (int i = cacDapAn.Count - 1; i > 0; i--)
            {
                int k = _random.Next(i + 1);
                TuVung temp = cacDapAn[i];
                cacDapAn[i] = cacDapAn[k];
                cacDapAn[k] = temp;
            }

            // 5. Gán lên giao diện
            SetupRadioButton(rbOption1, cacDapAn[0]);
            SetupRadioButton(rbOption2, cacDapAn[1]);
            SetupRadioButton(rbOption3, cacDapAn[2]);
            SetupRadioButton(rbOption4, cacDapAn[3]);
        }

        private void SetupRadioButton(RadioButton rb, TuVung tu)
        {
            rb.Text = tu.TiengViet;
            rb.Tag = tu;
        }

        // --- SỰ KIỆN CHỌN ĐÁP ÁN (Thay thế cho nút Kiểm tra) ---
        private void RadioButton_Click(object sender, EventArgs e)
        {
            RadioButton selected = sender as RadioButton;
            if (selected == null || selected.Tag == null) return;

            // Chỉ xử lý khi được check (tránh sự kiện khi reset)
            if (!selected.Checked) return;

            TuVung dapAnChon = selected.Tag as TuVung;
            bool isCorrect = dapAnChon.TiengAnh == _cauHoiHienTai.TiengAnh;

            if (isCorrect)
            {
                _soCauDung++;
                lblScore.Text = $"Đúng: {_soCauDung}";
                MessageBox.Show("CHÍNH XÁC!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"SAI RỒI!\nĐáp án đúng là: {_cauHoiHienTai.TiengViet}", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Sau khi bấm OK ở MessageBox, chuyển câu tiếp theo
            ChuyenCauTiepTheo();
        }

        private void ChuyenCauTiepTheo()
        {
            if (_currentIndex < _danhSachTuVung.Count - 1)
            {
                _currentIndex++;
                HienThiCauHoi();
            }
            else
            {
                MessageBox.Show(
                    $"Bạn đã hoàn thành bài kiểm tra!\nKết quả: Đúng {_soCauDung}/{_danhSachTuVung.Count} câu.\n\nHãy bấm 'Tráo & Làm lại' để thử lại.",
                    "Tổng kết",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
            if (_danhSachTuVung.Count < 2) return;

            DialogResult dialogResult = MessageBox.Show("Bạn có muốn tráo và làm lại từ đầu không?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                TraoDanhSachCauHoi();
                MessageBox.Show("Đã tráo câu hỏi và reset điểm về 0.");
            }
        }

        // --- PHẦN 2: TẠO GIAO DIỆN BẰNG CODE (GUI) ---
        private void InitializeCustomUI()
        {
            this.Size = new Size(400, 350);
            this.BorderStyle = BorderStyle.FixedSingle;

            // Label Tiến độ
            lblProgress = new Label();
            lblProgress.Location = new Point(340, 10);
            lblProgress.Size = new Size(40, 20);
            lblProgress.Text = "0/0";
            lblProgress.TextAlign = ContentAlignment.TopRight;
            this.Controls.Add(lblProgress);

            // Label Điểm số
            lblScore = new Label();
            lblScore.Location = new Point(230, 10);
            lblScore.Size = new Size(100, 20);
            lblScore.Text = "Đúng: 0";
            lblScore.ForeColor = Color.DarkBlue;
            lblScore.Font = new Font("Arial", 9, FontStyle.Bold);
            this.Controls.Add(lblScore);

            // ProgressBar
            progressBar = new ProgressBar();
            progressBar.Location = new Point(20, 10);
            progressBar.Size = new Size(200, 15);
            progressBar.Style = ProgressBarStyle.Continuous;
            this.Controls.Add(progressBar);

            // Label Câu hỏi
            lblQuestion = new Label();
            lblQuestion.Location = new Point(20, 40);
            lblQuestion.Size = new Size(360, 40);
            lblQuestion.Font = new Font("Arial", 12, FontStyle.Bold);
            lblQuestion.Text = "Đang tải câu hỏi...";
            this.Controls.Add(lblQuestion);

            // GroupBox chứa đáp án
            gbAnswers = new GroupBox();
            gbAnswers.Location = new Point(20, 90);
            gbAnswers.Size = new Size(360, 150);
            gbAnswers.Text = "Chọn đáp án đúng:";
            this.Controls.Add(gbAnswers);

            // Các RadioButton
            rbOption1 = CreateRadio(20, 30);
            rbOption2 = CreateRadio(20, 60);
            rbOption3 = CreateRadio(20, 90);
            rbOption4 = CreateRadio(20, 120);

            gbAnswers.Controls.Add(rbOption1);
            gbAnswers.Controls.Add(rbOption2);
            gbAnswers.Controls.Add(rbOption3);
            gbAnswers.Controls.Add(rbOption4);

            btnShuffle = new Button();
            btnShuffle.Text = "Tráo & Làm lại";
            btnShuffle.Location = new Point(130, 260);
            btnShuffle.Size = new Size(140, 40);
            btnShuffle.BackColor = Color.AliceBlue;
            btnShuffle.Click += new EventHandler(btnShuffle_Click);
            this.Controls.Add(btnShuffle);
        }

        private RadioButton CreateRadio(int x, int y)
        {
            RadioButton rb = new RadioButton();
            rb.Location = new Point(x, y);
            rb.Size = new Size(300, 25);
            rb.Font = new Font("Arial", 10);
            // Quan trọng: Gán sự kiện Click để tự động kiểm tra
            rb.Click += new EventHandler(RadioButton_Click);
            return rb;
        }
    }
}