namespace dz._09._12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Зображення (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Усі файли (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog1.FileName;
                txtFilePath.Text = filePath;

                try
                {
                    pictureBox1.Image = Image.FromFile(filePath);
                }
                catch (Exception)
                {
                    pictureBox1.Image = null;
                    MessageBox.Show(
                        "ви обрали файл, який не підтримується.Оьеріть файл зображення.",
                        "помилка файлу",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }
    }
}
