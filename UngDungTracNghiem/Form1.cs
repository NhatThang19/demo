using System;
using System.Drawing;
using System.Windows.Forms;

namespace UngDungTracNghiem
{
    public partial class Form1 : Form
    {
        private TabControl tabControl;
        private QuizUserControl quizControl;
        private FlashCardUserControl flashCardControl;
        private WritingUserControl writingControl;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Ứng dụng Học Tiếng Anh Đa Năng";
            this.Size = new Size(500, 520);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Dữ liệu mẫu
            string data = @"Family|Gia đình
                Batman|Người dơi
                Apple|Quả táo
                Banana|Quả chuối
                Car|Xe hơi
                Dog|Con chó
                Cat|Con mèo
                Computer|Máy tính
                School|Trường học
                Universe|Vũ trụ
                Galaxy|Thiên hà";

            // 1. Tạo TabControl
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            this.Controls.Add(tabControl);

            // 2. Tạo Tab 1: Học Flashcard
            TabPage tabFlashcard = new TabPage("Học Từ (Flashcard)");
            flashCardControl = new FlashCardUserControl();
            flashCardControl.Dock = DockStyle.Fill; // Tự co giãn đầy tab
            flashCardControl.LoadData(data);

            tabFlashcard.Controls.Add(flashCardControl);
            tabControl.TabPages.Add(tabFlashcard);

            // 3. Tạo Tab 2: Trắc nghiệm
            TabPage tabQuiz = new TabPage("Kiểm Tra (Quiz)");
            quizControl = new QuizUserControl();
            quizControl.Dock = DockStyle.Fill; // Tự co giãn đầy tab
            quizControl.LoadData(data);

            tabQuiz.Controls.Add(quizControl);
            tabControl.TabPages.Add(tabQuiz);

            // 4. Tạo Tab 3: Luyện Viết (MỚI)
            TabPage tabWriting = new TabPage("Luyện Viết (Writing)");
            writingControl = new WritingUserControl();
            writingControl.Dock = DockStyle.Fill; // Tự co giãn đầy tab
            writingControl.LoadData(data);

            tabWriting.Controls.Add(writingControl);
            tabControl.TabPages.Add(tabWriting);
        }
    }
}