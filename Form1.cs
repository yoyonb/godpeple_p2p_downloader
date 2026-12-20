using System.Diagnostics;
using System.IO;
using System.Reflection.Metadata;

namespace hello
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sb = textBox1.Text;
            Process.Start("powershell.exe", $"-Command \"start '{sb}'\"");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Process.Start("powershell.exe","tree C:");
            using (StreamWriter sw = new StreamWriter("test.txt"))
            {
                sw.Write("爆钱，出现了一点点问题。都叫机霸了，它肯定是神人啊。");
            }
            MessageBox.Show("下崽出现了一点点问题，请在软件目录查看");
        }
    }
}
