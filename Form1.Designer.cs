namespace CompMath2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.equationGraph = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.equationText = new System.Windows.Forms.RichTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.FileOutput = new System.Windows.Forms.Button();
            this.FileInput = new System.Windows.Forms.Button();
            this.equations = new System.Windows.Forms.GroupBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.equation3 = new System.Windows.Forms.RadioButton();
            this.equation2 = new System.Windows.Forms.RadioButton();
            this.equation1 = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.accuracyEquation = new System.Windows.Forms.TextBox();
            this.solveEqation = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.max = new System.Windows.Forms.TextBox();
            this.methodChoose = new System.Windows.Forms.ComboBox();
            this.method = new System.Windows.Forms.Label();
            this.min = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.systemGraph = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.systemText = new System.Windows.Forms.RichTextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.solveSystem = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.accuracySystem = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.y0 = new System.Windows.Forms.TextBox();
            this.x0 = new System.Windows.Forms.TextBox();
            this.systems = new System.Windows.Forms.GroupBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.system1 = new System.Windows.Forms.RadioButton();
            this.system2 = new System.Windows.Forms.RadioButton();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.equationGraph)).BeginInit();
            this.panel1.SuspendLayout();
            this.equations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.systemGraph)).BeginInit();
            this.panel2.SuspendLayout();
            this.systems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(932, 706);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.equationGraph);
            this.tabPage1.Controls.Add(this.equationText);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(924, 677);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Уравнение";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // equationGraph
            // 
            chartArea1.Name = "ChartArea1";
            this.equationGraph.ChartAreas.Add(chartArea1);
            this.equationGraph.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.equationGraph.Legends.Add(legend1);
            this.equationGraph.Location = new System.Drawing.Point(3, 131);
            this.equationGraph.Name = "equationGraph";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.equationGraph.Series.Add(series1);
            this.equationGraph.Size = new System.Drawing.Size(918, 393);
            this.equationGraph.TabIndex = 5;
            this.equationGraph.Text = "chart1";
            // 
            // equationText
            // 
            this.equationText.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.equationText.Location = new System.Drawing.Point(3, 524);
            this.equationText.Name = "equationText";
            this.equationText.Size = new System.Drawing.Size(918, 150);
            this.equationText.TabIndex = 4;
            this.equationText.Text = "";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.FileOutput);
            this.panel1.Controls.Add(this.FileInput);
            this.panel1.Controls.Add(this.equations);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.accuracyEquation);
            this.panel1.Controls.Add(this.solveEqation);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.max);
            this.panel1.Controls.Add(this.methodChoose);
            this.panel1.Controls.Add(this.method);
            this.panel1.Controls.Add(this.min);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(918, 128);
            this.panel1.TabIndex = 0;
            // 
            // FileOutput
            // 
            this.FileOutput.Location = new System.Drawing.Point(616, 66);
            this.FileOutput.Name = "FileOutput";
            this.FileOutput.Size = new System.Drawing.Size(134, 45);
            this.FileOutput.TabIndex = 13;
            this.FileOutput.Text = "Выести решение в файл";
            this.FileOutput.UseVisualStyleBackColor = true;
            this.FileOutput.Click += new System.EventHandler(this.FileOutput_Click);
            // 
            // FileInput
            // 
            this.FileInput.Location = new System.Drawing.Point(616, 5);
            this.FileInput.Name = "FileInput";
            this.FileInput.Size = new System.Drawing.Size(134, 45);
            this.FileInput.TabIndex = 12;
            this.FileInput.Text = "Ввести данные с файла";
            this.FileInput.UseVisualStyleBackColor = true;
            this.FileInput.Click += new System.EventHandler(this.FileInput_Click);
            // 
            // equations
            // 
            this.equations.Controls.Add(this.pictureBox5);
            this.equations.Controls.Add(this.pictureBox4);
            this.equations.Controls.Add(this.pictureBox3);
            this.equations.Controls.Add(this.equation3);
            this.equations.Controls.Add(this.equation2);
            this.equations.Controls.Add(this.equation1);
            this.equations.Location = new System.Drawing.Point(0, 0);
            this.equations.Name = "equations";
            this.equations.Size = new System.Drawing.Size(322, 100);
            this.equations.TabIndex = 11;
            this.equations.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(53, 67);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(244, 27);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 5;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(52, 42);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(244, 19);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 4;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(53, 14);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(244, 19);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            // 
            // equation3
            // 
            this.equation3.AutoSize = true;
            this.equation3.Location = new System.Drawing.Point(6, 66);
            this.equation3.Name = "equation3";
            this.equation3.Size = new System.Drawing.Size(41, 20);
            this.equation3.TabIndex = 2;
            this.equation3.Text = "→";
            this.equation3.UseVisualStyleBackColor = true;
            this.equation3.CheckedChanged += new System.EventHandler(this.Equation3_CheckedChanged);
            // 
            // equation2
            // 
            this.equation2.AutoSize = true;
            this.equation2.Location = new System.Drawing.Point(5, 40);
            this.equation2.Name = "equation2";
            this.equation2.Size = new System.Drawing.Size(41, 20);
            this.equation2.TabIndex = 1;
            this.equation2.Text = "→";
            this.equation2.UseVisualStyleBackColor = true;
            this.equation2.CheckedChanged += new System.EventHandler(this.Equation2_CheckedChanged);
            // 
            // equation1
            // 
            this.equation1.AutoSize = true;
            this.equation1.Checked = true;
            this.equation1.Location = new System.Drawing.Point(6, 12);
            this.equation1.Name = "equation1";
            this.equation1.Size = new System.Drawing.Size(41, 20);
            this.equation1.TabIndex = 0;
            this.equation1.TabStop = true;
            this.equation1.Text = "→";
            this.equation1.UseVisualStyleBackColor = true;
            this.equation1.CheckedChanged += new System.EventHandler(this.Equation1_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(378, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 20);
            this.label3.TabIndex = 10;
            this.label3.Text = "ε:";
            // 
            // accuracyEquation
            // 
            this.accuracyEquation.Location = new System.Drawing.Point(403, 94);
            this.accuracyEquation.Name = "accuracyEquation";
            this.accuracyEquation.Size = new System.Drawing.Size(116, 22);
            this.accuracyEquation.TabIndex = 9;
            this.accuracyEquation.Text = "0,1";
            // 
            // solveEqation
            // 
            this.solveEqation.Location = new System.Drawing.Point(770, 3);
            this.solveEqation.Name = "solveEqation";
            this.solveEqation.Size = new System.Drawing.Size(134, 47);
            this.solveEqation.TabIndex = 3;
            this.solveEqation.Text = "Решить";
            this.solveEqation.UseVisualStyleBackColor = true;
            this.solveEqation.Click += new System.EventHandler(this.SolveEqation_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(379, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "a:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(379, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "b:";
            // 
            // max
            // 
            this.max.Location = new System.Drawing.Point(403, 66);
            this.max.Name = "max";
            this.max.Size = new System.Drawing.Size(116, 22);
            this.max.TabIndex = 6;
            this.max.Text = "1";
            // 
            // methodChoose
            // 
            this.methodChoose.FormattingEnabled = true;
            this.methodChoose.Location = new System.Drawing.Point(403, 5);
            this.methodChoose.Name = "methodChoose";
            this.methodChoose.Size = new System.Drawing.Size(182, 24);
            this.methodChoose.TabIndex = 5;
            // 
            // method
            // 
            this.method.AutoSize = true;
            this.method.Location = new System.Drawing.Point(345, 8);
            this.method.Name = "method";
            this.method.Size = new System.Drawing.Size(52, 16);
            this.method.TabIndex = 4;
            this.method.Text = "Метод:";
            // 
            // min
            // 
            this.min.Location = new System.Drawing.Point(403, 38);
            this.min.Name = "min";
            this.min.Size = new System.Drawing.Size(116, 22);
            this.min.TabIndex = 2;
            this.min.Text = "0";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.systemGraph);
            this.tabPage2.Controls.Add(this.systemText);
            this.tabPage2.Controls.Add(this.panel2);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(924, 677);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Система";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // systemGraph
            // 
            chartArea2.Name = "ChartArea1";
            this.systemGraph.ChartAreas.Add(chartArea2);
            this.systemGraph.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Name = "Legend1";
            this.systemGraph.Legends.Add(legend2);
            this.systemGraph.Location = new System.Drawing.Point(3, 129);
            this.systemGraph.Name = "systemGraph";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.systemGraph.Series.Add(series2);
            this.systemGraph.Size = new System.Drawing.Size(918, 395);
            this.systemGraph.TabIndex = 3;
            this.systemGraph.Text = "chart2";
            // 
            // systemText
            // 
            this.systemText.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.systemText.Location = new System.Drawing.Point(3, 524);
            this.systemText.Name = "systemText";
            this.systemText.Size = new System.Drawing.Size(918, 150);
            this.systemText.TabIndex = 2;
            this.systemText.Text = "";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.solveSystem);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.accuracySystem);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.y0);
            this.panel2.Controls.Add(this.x0);
            this.panel2.Controls.Add(this.systems);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(918, 126);
            this.panel2.TabIndex = 0;
            // 
            // solveSystem
            // 
            this.solveSystem.Location = new System.Drawing.Point(747, 13);
            this.solveSystem.Name = "solveSystem";
            this.solveSystem.Size = new System.Drawing.Size(134, 47);
            this.solveSystem.TabIndex = 20;
            this.solveSystem.Text = "Решить";
            this.solveSystem.UseVisualStyleBackColor = true;
            this.solveSystem.Click += new System.EventHandler(this.SolveSystems);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(566, 66);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(23, 20);
            this.label5.TabIndex = 19;
            this.label5.Text = "ε:";
            // 
            // accuracySystem
            // 
            this.accuracySystem.Location = new System.Drawing.Point(591, 66);
            this.accuracySystem.Name = "accuracySystem";
            this.accuracySystem.Size = new System.Drawing.Size(116, 22);
            this.accuracySystem.TabIndex = 18;
            this.accuracySystem.Text = "0,1";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(559, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(30, 16);
            this.label6.TabIndex = 17;
            this.label6.Text = "x_0:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(559, 38);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "y_0:";
            // 
            // y0
            // 
            this.y0.Location = new System.Drawing.Point(591, 38);
            this.y0.Name = "y0";
            this.y0.Size = new System.Drawing.Size(116, 22);
            this.y0.TabIndex = 15;
            this.y0.Text = "1";
            // 
            // x0
            // 
            this.x0.Location = new System.Drawing.Point(591, 10);
            this.x0.Name = "x0";
            this.x0.Size = new System.Drawing.Size(116, 22);
            this.x0.TabIndex = 14;
            this.x0.Text = "1";
            // 
            // systems
            // 
            this.systems.Controls.Add(this.pictureBox2);
            this.systems.Controls.Add(this.pictureBox1);
            this.systems.Controls.Add(this.system1);
            this.systems.Controls.Add(this.system2);
            this.systems.Location = new System.Drawing.Point(18, 3);
            this.systems.Name = "systems";
            this.systems.Size = new System.Drawing.Size(524, 128);
            this.systems.TabIndex = 13;
            this.systems.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(275, 10);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(243, 75);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(6, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(243, 75);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // system1
            // 
            this.system1.AutoSize = true;
            this.system1.Checked = true;
            this.system1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.system1.Location = new System.Drawing.Point(89, 91);
            this.system1.Name = "system1";
            this.system1.Size = new System.Drawing.Size(43, 29);
            this.system1.TabIndex = 0;
            this.system1.TabStop = true;
            this.system1.Text = "↑";
            this.system1.UseVisualStyleBackColor = true;
            this.system1.CheckedChanged += new System.EventHandler(this.System1_CheckedChanged);
            // 
            // system2
            // 
            this.system2.AutoSize = true;
            this.system2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.system2.Location = new System.Drawing.Point(360, 91);
            this.system2.Name = "system2";
            this.system2.Size = new System.Drawing.Size(43, 29);
            this.system2.TabIndex = 1;
            this.system2.TabStop = true;
            this.system2.Text = "↑";
            this.system2.UseVisualStyleBackColor = true;
            this.system2.CheckedChanged += new System.EventHandler(this.System2_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 706);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.equationGraph)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.equations.ResumeLayout(false);
            this.equations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.systemGraph)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.systems.ResumeLayout(false);
            this.systems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart equationGraph;
        private System.Windows.Forms.RichTextBox equationText;
        private System.Windows.Forms.Button solveEqation;
        private System.Windows.Forms.TextBox min;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label method;
        private System.Windows.Forms.ComboBox methodChoose;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox accuracyEquation;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox max;
        private System.Windows.Forms.RadioButton system2;
        private System.Windows.Forms.RadioButton system1;
        private System.Windows.Forms.GroupBox systems;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox accuracySystem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox y0;
        private System.Windows.Forms.TextBox x0;
        private System.Windows.Forms.Button solveSystem;
        private System.Windows.Forms.DataVisualization.Charting.Chart systemGraph;
        private System.Windows.Forms.RichTextBox systemText;
        private System.Windows.Forms.GroupBox equations;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.RadioButton equation3;
        private System.Windows.Forms.RadioButton equation2;
        private System.Windows.Forms.RadioButton equation1;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Button FileInput;
        private System.Windows.Forms.Button FileOutput;
    }
}

