using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CompMath2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Initialize();
            EquationGraph();
            SystemGraph();
        }

        private void Initialize()
        {
            methodChoose.Items.Clear();
            methodChoose.Items.AddRange(new string[] { "Метод хорд", "Метод Ньютона", "Метод простой итерации" });
            methodChoose.SelectedIndex = 0;

            equationGraph.Series[0].ChartType = SeriesChartType.Spline;
            equationGraph.Series[0].BorderWidth = 2;
            equationGraph.Series[0].Color = Color.Red;
            equationGraph.ChartAreas[0].AxisX.LabelStyle.Format = "0.##";
            equationGraph.ChartAreas[0].AxisY.LabelStyle.Format = "0.##";

            if (equationGraph.Series.Count == 1)
            {
                var rootPoint = new Series("Корень")
                {
                    ChartType = SeriesChartType.Point,
                    MarkerStyle = MarkerStyle.Circle,
                    MarkerSize = 7,
                    Color = Color.Green
                };
                equationGraph.Series.Add(rootPoint);
            }

            systemGraph.Series[0].ChartType = SeriesChartType.Spline;
            systemGraph.Series[0].BorderWidth = 2;
            systemGraph.Series[0].Color = Color.Red;
            systemGraph.ChartAreas[0].AxisX.LabelStyle.Format = "0.##";
            systemGraph.ChartAreas[0].AxisY.LabelStyle.Format = "0.##";

            if (systemGraph.Series.Count == 1)
            {
                systemGraph.Series.Add(new Series());
                systemGraph.Series[1].ChartType = SeriesChartType.Spline;
                systemGraph.Series[1].BorderWidth = 2;
                systemGraph.Series[1].Color = Color.Blue;

                var rootPointSys = new Series("Корень")
                {
                    ChartType = SeriesChartType.Point,
                    MarkerStyle = MarkerStyle.Circle,
                    MarkerSize = 7,
                    Color = Color.Green
                };
                systemGraph.Series.Add(rootPointSys);
            }
        }

        private void EquationGraph()
        {
            equationGraph.Series[0].Points.Clear();
            if (equationGraph.Series.Count > 1) equationGraph.Series[1].Points.Clear();
            equationGraph.ChartAreas[0].AxisX.Minimum = -10;
            equationGraph.ChartAreas[0].AxisX.Maximum = 10;
            equationGraph.ChartAreas[0].AxisY.Minimum = -10;
            equationGraph.ChartAreas[0].AxisY.Maximum = 10;
            equationGraph.ChartAreas[0].AxisX.Interval = 2;
            equationGraph.ChartAreas[0].AxisY.Interval = 2;

            Func<double, double> f = null;
            if (equation1.Checked) f = x => 2 * Math.Pow(x, 3) - 1.89 * Math.Pow(x, 2) - 5 * x + 2.34;
            else if (equation2.Checked) f = x => Math.Pow(x, 3) - 2.18 * Math.Pow(x, 2) - 3.27 * x + 1.43;
            else if (equation3.Checked) f = x => -2.7 * Math.Pow(x, 3) - 1.48 * Math.Pow(x, 2) + 19.23 * x + 6.35;

            if (f != null)
            {
                for (double x = -10; x <= 10; x += 0.1)
                {
                    equationGraph.Series[0].Points.AddXY(x, f(x));
                }
            }
            equationGraph.ChartAreas[0].AxisY.StripLines.Clear();
            equationGraph.ChartAreas[0].AxisY.StripLines.Add(new StripLine { IntervalOffset = 0, StripWidth = 0.05, BackColor = Color.Black });
        }

        private void SystemGraph()
        {
            systemGraph.Series[0].Points.Clear();
            systemGraph.Series[1].Points.Clear();
            if (systemGraph.Series.Count > 2) systemGraph.Series[2].Points.Clear();

            systemGraph.ChartAreas[0].AxisX.Minimum = -3;
            systemGraph.ChartAreas[0].AxisX.Maximum = 3;
            systemGraph.ChartAreas[0].AxisY.Minimum = -3;
            systemGraph.ChartAreas[0].AxisY.Maximum = 3;
            systemGraph.ChartAreas[0].AxisX.Interval = 1;
            systemGraph.ChartAreas[0].AxisY.Interval = 1;

            if (system1.Checked)
            {
                systemGraph.Series[1].ChartType = SeriesChartType.Spline;
                for (double t = -5; t <= 5; t += 0.1)
                {
                    systemGraph.Series[0].Points.AddXY(t, 0.8 + Math.Sin(t + 1));
                    systemGraph.Series[1].Points.AddXY(1.3 - Math.Sin(t - 1), t);
                }
            }
            else if (system2.Checked)
            {
                systemGraph.Series[1].ChartType = SeriesChartType.Line;
                for (double t = 0; t <= 2 * Math.PI + 0.1; t += 0.05)
                {
                    double x = Math.Sqrt(2) * Math.Cos(t);
                    double y = (1.0 / Math.Sqrt(2)) * Math.Sin(t);
                    systemGraph.Series[0].Points.AddXY(x, y);
                }
                for (double x = -3; x <= -0.001; x += 0.01)
                    systemGraph.Series[1].Points.AddXY(x, Math.Atan(x * x) / x);
                systemGraph.Series[1].Points.Add(new DataPoint { IsEmpty = true });

                for (double x = 0.001; x <= 3; x += 0.01)
                    systemGraph.Series[1].Points.AddXY(x, Math.Atan(x * x) / x);

                systemGraph.Series[1].Points.Add(new DataPoint { IsEmpty = true });
                systemGraph.Series[1].Points.AddXY(0, -10);
                systemGraph.Series[1].Points.AddXY(0, 10);
            }
        }

        private void SolveEqation_Click(object sender, EventArgs e)
        {
            equationText.Clear();

            if (!double.TryParse(min.Text.Replace(".", ","), out double a) ||
                !double.TryParse(max.Text.Replace(".", ","), out double b) ||
                !double.TryParse(accuracyEquation.Text.Replace(".", ","), out double eps))
            {
                MessageBox.Show("Введите корректные a, b, ε");
                return;
            }

            if (a >= b) { MessageBox.Show("a должно быть меньше b"); return; }

            Func<double, double> f = null;
            Func<double, double> df = null;
            Func<double, double> d2f = null;

            if (equation1.Checked)
            {
                f = x => 2 * Math.Pow(x, 3) - 1.89 * Math.Pow(x, 2) - 5 * x + 2.34;
                df = x => 6 * Math.Pow(x, 2) - 3.78 * x - 5;
                d2f = x => 12 * x - 3.78;
            }
            else if (equation2.Checked)
            {
                f = x => Math.Pow(x, 3) - 2.18 * Math.Pow(x, 2) - 3.27 * x + 1.43;
                df = x => 3 * Math.Pow(x, 2) - 4.36 * x - 3.27;
                d2f = x => 6 * x - 4.36;
            }
            else if (equation3.Checked)
            {
                f = x => -2.7 * Math.Pow(x, 3) - 1.48 * Math.Pow(x, 2) + 19.23 * x + 6.35;
                df = x => -8.1 * Math.Pow(x, 2) - 2.96 * x + 19.23;
                d2f = x => -16.2 * x - 2.96;
            }

            equationGraph.Series[1].Points.Clear();
            double minBorder = Math.Floor(a - (b - a) * 0.1);
            double maxBorder = Math.Ceiling(b + (b - a) * 0.1);
            equationGraph.ChartAreas[0].AxisX.Minimum = minBorder;
            equationGraph.ChartAreas[0].AxisX.Maximum = maxBorder;
            equationGraph.ChartAreas[0].AxisX.Interval = double.NaN;
            equationGraph.ChartAreas[0].AxisY.Interval = double.NaN;

            if (f(a) * f(b) > 0)
            {
                equationText.Text = "Корней нет\n";
                return;
            }

            try
            {
                string result = $"{methodChoose.Text}\n";
                double finalRoot = 0;
                bool success = true;

                if (methodChoose.SelectedIndex == 0)
                {
                    var (root, iters) = Equations.Chords(f, d2f, a, b, eps);
                    finalRoot = root;
                    result += $"x = {finalRoot:F5}\nИтераций: {iters}\nf(x) = {f(finalRoot):E5}";
                }
                else if (methodChoose.SelectedIndex == 1)
                {
                    var (root, iters) = Equations.Newton(f, df, d2f, a, b, eps);
                    finalRoot = root;
                    result += $"x = {finalRoot:F5}\nИтераций: {iters}\nf(x) = {f(finalRoot):E5}";
                }
                else if (methodChoose.SelectedIndex == 2)
                {
                    var res = Equations.Iters(f, df, a, b, eps);
                    finalRoot = res.root;
                    success = res.success;
                    if (success)
                        result += $"x = {finalRoot:F5}\nИтераций: {res.iters}\nf(x) = {f(finalRoot):E5}";
                    else
                        result += "Условие сходимости не выполнено";
                }

                equationText.Text = result;
                if (success)
                {
                    equationGraph.Series[1].Points.AddXY(finalRoot, f(finalRoot));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void SolveSystems(object sender, EventArgs e)
        {
            systemText.Clear();
            if (!double.TryParse(x0.Text.Replace(".", ","), out double startX) ||
                !double.TryParse(y0.Text.Replace(".", ","), out double startY) ||
                !double.TryParse(accuracySystem.Text.Replace(".", ","), out double eps))
            {
                MessageBox.Show("Введите корректные x0, y0, ε");
                return;
            }
            systemGraph.Series[2].Points.Clear();
            string result;

            if (system1.Checked)
            {
                double F1(double x, double y) => x + Math.Sin(y - 1) - 1.3;
                double F2(double x, double y) => y - Math.Sin(x + 1) - 0.8;
                double dF1dx(double x, double y) => 1;
                double dF1dy(double x, double y) => Math.Cos(y - 1);
                double dF2dx(double x, double y) => -Math.Cos(x + 1);
                double dF2dy(double x, double y) => 1;

                var res = Systems.Newton(F1, F2, dF1dx, dF1dy, dF2dx, dF2dy, startX, startY, eps);

                result = $"x = {res.x:F5}\n  y = {res.y:F5}\n\nКоличество итераций: {res.iters}\n\n";
                result += $"F1(x,y) = {F1(res.x, res.y):E5}\n  F2(x,y) = {F2(res.x, res.y):E5}";

                if (res.iters > 0 && Math.Abs(F1(res.x, res.y)) < 0.1 && Math.Abs(F2(res.x, res.y)) < 0.1)
                {
                    systemGraph.Series[2].Points.AddXY(res.x, res.y);
                }
                else
                {
                    result += "\n\nМетод расходится\n";
                }
                systemText.Text = result;
            }
            else if (system2.Checked)
            {
                double F1(double x, double y) => Math.Tan(x * y) - x * x;
                double F2(double x, double y) => 0.5 * x * x + 2 * y * y - 1;
                double dF1dx(double x, double y) => y / Math.Pow(Math.Cos(x * y), 2) - 2 * x;
                double dF1dy(double x, double y) => x / Math.Pow(Math.Cos(x * y), 2);
                double dF2dx(double x, double y) => x;
                double dF2dy(double x, double y) => 4 * y;

                var res = Systems.Newton(F1, F2, dF1dx, dF1dy, dF2dx, dF2dy, startX, startY, eps);

                result = $"x = {res.x:F5}\n  y = {res.y:F5}\n\nКоличество итераций: {res.iters}\n\n";
                result += $"F1(x,y) = {F1(res.x, res.y):E5}\n  F2(x,y) = {F2(res.x, res.y):E5}";
                if (res.iters > 0 && Math.Abs(F1(res.x, res.y)) < 0.1 && Math.Abs(F2(res.x, res.y)) < 0.1)
                {
                    systemGraph.Series[2].Points.AddXY(res.x, res.y);
                }
                else
                {
                    result += "\n\nМетод расходится\n";
                }
                systemText.Text = result;
            }
        }


        private void FileInput_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                openFileDialog.Title = "Выберите файл, содержащий a, b, eps на отдельных строках";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string[] lines = System.IO.File.ReadAllLines(openFileDialog.FileName);
                        if (lines.Length >= 3)
                        {
                            min.Text = lines[0].Trim();
                            max.Text = lines[1].Trim();
                            accuracyEquation.Text = lines[2].Trim();
                        }
                        else
                        {
                            MessageBox.Show("Выберите файл, содержащий a, b, eps на отдельных строках", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
            }
        }

        private void FileOutput_Click(object sender, EventArgs e)
        {
            SolveEqation_Click(null, null);
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                saveFileDialog.FileName = "Result.txt";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string textToSave = $"Интервал: [{min.Text}; {max.Text}]\n" +
                                            $"Точность: {accuracyEquation.Text}\n\n" +
                                            $"Результат\n" +
                                            equationText.Text;
                        System.IO.File.WriteAllText(saveFileDialog.FileName, textToSave);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
            }
        }

        private void Equation1_CheckedChanged(object sender, EventArgs e)
        {
            EquationGraph();
        }
        private void Equation2_CheckedChanged(object sender, EventArgs e)
        {
            EquationGraph();
        }
        private void Equation3_CheckedChanged(object sender, EventArgs e)
        {
            EquationGraph();
        }
        private void System1_CheckedChanged(object sender, EventArgs e)
        {
            SystemGraph();
        }
        private void System2_CheckedChanged(object sender, EventArgs e)
        {
            SystemGraph();
        }
    }
}