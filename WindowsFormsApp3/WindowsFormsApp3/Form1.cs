using System;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int GetSelectedEquation()
        {
            if (radioButton3.Checked) return 1;
            if (radioButton4.Checked) return 2; 
            if (radioButton5.Checked) return 3; 
            return 0;
        }

        private double f(double x)
        {
            switch (GetSelectedEquation())
            {
                case 1: return Math.Pow(x, 3) - x - 2;
                case 2: return Math.Cos(x) - x;
                case 3: return Math.Exp(-x) - x;
                default: throw new Exception("Не вибрано рівняння.");
            }
        }

        private double f1(double x)
        {
            switch (GetSelectedEquation())
            {
                case 1: return 3 * x * x - 1;
                case 2: return -Math.Sin(x) - 1;
                case 3: return -Math.Exp(-x) - 1;
                default: throw new Exception("Не вибрано рівняння.");
            }
        }

        private void NewtonMethod(double a, double b, double eps, int kmax, out double root, out int k)
        {
            double x = (a + b) / 2.0;
            k = 0;

            while (Math.Abs(f(x)) > eps && k < kmax)
            {
                double fx = f(x);
                double fpx = f1(x);

                if (Math.Abs(fpx) < 1e-10)
                    throw new Exception("Похідна близька до нуля — метод не застосовний.");

                x = x - fx / fpx;
                k++;
            }

            if (k >= kmax)
                throw new Exception("Досягнуто максимальну кількість ітерацій.");

            root = x; 
        }


        private void SecantMethod(double a, double b, double eps, int kmax, out double root, out int k)
        {
            double x0 = a;
            double x1 = b;
            k = 0;

            while (Math.Abs(x1 - x0) > eps && k < kmax)
            {
                double fx0 = f(x0);
                double fx1 = f(x1);

                if (Math.Abs(fx1 - fx0) < 1e-12)
                    throw new Exception("Ділення на нуль у формулі методу дотичних.");

                double x2 = x1 - fx1 * (x1 - x0) / (fx1 - fx0);
                x0 = x1;
                x1 = x2;
                k++;
            }

            if (k >= kmax)
                throw new Exception("Досягнуто максимальну кількість ітерацій.");

            root = x1; 
        }




        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!radioButton1.Checked && !radioButton2.Checked)
                {
                    MessageBox.Show("Оберіть метод розв’язання.");
                    return;
                }

                if (GetSelectedEquation() == 0)
                {
                    MessageBox.Show("Оберіть рівняння.");
                    return;
                }

                double a = Convert.ToDouble(textBox1.Text);
                double b = Convert.ToDouble(textBox2.Text);
                double eps = Convert.ToDouble(textBox3.Text);
                int kmax = Convert.ToInt32(textBox4.Text);

                if (a >= b)
                {
                    MessageBox.Show("Ліва межа має бути меншою за праву.");
                    return;
                }

                double root;
                int iterations;

                if (radioButton1.Checked)
                    NewtonMethod(a, b, eps, kmax, out root, out iterations);
                else
                    SecantMethod(a, b, eps, kmax, out root, out iterations);

                textBox5.Text = root.ToString("F6");
                textBox6.Text = iterations.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Помилка введення даних. Перевірте формат чисел.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                label7.Visible = true;  
                textBox4.Visible = true; 
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                label7.Visible = false;
                textBox4.Visible = false;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged_1(object sender, EventArgs e)
        {

        }
    }
}

