
namespace kalkulatorOFN
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.wykres = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.AplusB = new System.Windows.Forms.Button();
            this.AminusB = new System.Windows.Forms.Button();
            this.Arazyn = new System.Windows.Forms.Button();
            this.Aprzezn = new System.Windows.Forms.Button();
            this.ArazyB = new System.Windows.Forms.Button();
            this.wynik_1 = new System.Windows.Forms.Label();
            this.wynik_2 = new System.Windows.Forms.Label();
            this.wynik_3 = new System.Windows.Forms.Label();
            this.wynik_4 = new System.Windows.Forms.Label();
            this.liczbaA_1 = new System.Windows.Forms.NumericUpDown();
            this.liczbaB_1 = new System.Windows.Forms.NumericUpDown();
            this.liczbaA_3 = new System.Windows.Forms.NumericUpDown();
            this.liczbaA_2 = new System.Windows.Forms.NumericUpDown();
            this.liczbaA_4 = new System.Windows.Forms.NumericUpDown();
            this.liczbaB_2 = new System.Windows.Forms.NumericUpDown();
            this.liczbaB_3 = new System.Windows.Forms.NumericUpDown();
            this.liczbaB_4 = new System.Windows.Forms.NumericUpDown();
            this.liczban = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.wykres)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaA_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaB_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaA_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaA_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaA_4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaB_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaB_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaB_4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczban)).BeginInit();
            this.SuspendLayout();
            // 
            // wykres
            // 
            chartArea1.Name = "ChartArea1";
            this.wykres.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.wykres.Legends.Add(legend1);
            this.wykres.Location = new System.Drawing.Point(156, 128);
            this.wykres.Name = "wykres";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.wykres.Series.Add(series1);
            this.wykres.Size = new System.Drawing.Size(945, 454);
            this.wykres.TabIndex = 0;
            this.wykres.Text = "chart1";
            // 
            // AplusB
            // 
            this.AplusB.Location = new System.Drawing.Point(156, 63);
            this.AplusB.Name = "AplusB";
            this.AplusB.Size = new System.Drawing.Size(75, 23);
            this.AplusB.TabIndex = 1;
            this.AplusB.Text = "A+B";
            this.AplusB.UseVisualStyleBackColor = true;
            this.AplusB.Click += new System.EventHandler(this.AplusB_Click);
            // 
            // AminusB
            // 
            this.AminusB.Location = new System.Drawing.Point(237, 63);
            this.AminusB.Name = "AminusB";
            this.AminusB.Size = new System.Drawing.Size(75, 23);
            this.AminusB.TabIndex = 2;
            this.AminusB.Text = "A-B";
            this.AminusB.UseVisualStyleBackColor = true;
            this.AminusB.Click += new System.EventHandler(this.AminusB_Click);
            // 
            // Arazyn
            // 
            this.Arazyn.Location = new System.Drawing.Point(319, 63);
            this.Arazyn.Name = "Arazyn";
            this.Arazyn.Size = new System.Drawing.Size(75, 23);
            this.Arazyn.TabIndex = 3;
            this.Arazyn.Text = "A*n";
            this.Arazyn.UseVisualStyleBackColor = true;
            this.Arazyn.Click += new System.EventHandler(this.Arazyn_Click);
            // 
            // Aprzezn
            // 
            this.Aprzezn.Location = new System.Drawing.Point(400, 63);
            this.Aprzezn.Name = "Aprzezn";
            this.Aprzezn.Size = new System.Drawing.Size(75, 23);
            this.Aprzezn.TabIndex = 4;
            this.Aprzezn.Text = "A/n";
            this.Aprzezn.UseVisualStyleBackColor = true;
            this.Aprzezn.Click += new System.EventHandler(this.Aprzezn_Click);
            // 
            // ArazyB
            // 
            this.ArazyB.Location = new System.Drawing.Point(482, 62);
            this.ArazyB.Name = "ArazyB";
            this.ArazyB.Size = new System.Drawing.Size(75, 23);
            this.ArazyB.TabIndex = 5;
            this.ArazyB.Text = "A*B";
            this.ArazyB.UseVisualStyleBackColor = true;
            this.ArazyB.Click += new System.EventHandler(this.ArazyB_Click);
            // 
            // wynik_1
            // 
            this.wynik_1.AutoSize = true;
            this.wynik_1.Location = new System.Drawing.Point(234, 99);
            this.wynik_1.Name = "wynik_1";
            this.wynik_1.Size = new System.Drawing.Size(35, 13);
            this.wynik_1.TabIndex = 16;
            this.wynik_1.Text = "label1";
            // 
            // wynik_2
            // 
            this.wynik_2.AutoSize = true;
            this.wynik_2.Location = new System.Drawing.Point(277, 98);
            this.wynik_2.Name = "wynik_2";
            this.wynik_2.Size = new System.Drawing.Size(35, 13);
            this.wynik_2.TabIndex = 17;
            this.wynik_2.Text = "label2";
            // 
            // wynik_3
            // 
            this.wynik_3.AutoSize = true;
            this.wynik_3.Location = new System.Drawing.Point(318, 99);
            this.wynik_3.Name = "wynik_3";
            this.wynik_3.Size = new System.Drawing.Size(35, 13);
            this.wynik_3.TabIndex = 18;
            this.wynik_3.Text = "label3";
            // 
            // wynik_4
            // 
            this.wynik_4.AutoSize = true;
            this.wynik_4.Location = new System.Drawing.Point(359, 98);
            this.wynik_4.Name = "wynik_4";
            this.wynik_4.Size = new System.Drawing.Size(35, 13);
            this.wynik_4.TabIndex = 19;
            this.wynik_4.Text = "label4";
            // 
            // liczbaA_1
            // 
            this.liczbaA_1.Location = new System.Drawing.Point(55, 12);
            this.liczbaA_1.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.liczbaA_1.Name = "liczbaA_1";
            this.liczbaA_1.Size = new System.Drawing.Size(52, 20);
            this.liczbaA_1.TabIndex = 20;
            // 
            // liczbaB_1
            // 
            this.liczbaB_1.Location = new System.Drawing.Point(55, 155);
            this.liczbaB_1.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.liczbaB_1.Name = "liczbaB_1";
            this.liczbaB_1.Size = new System.Drawing.Size(52, 20);
            this.liczbaB_1.TabIndex = 21;
            // 
            // liczbaA_3
            // 
            this.liczbaA_3.Location = new System.Drawing.Point(55, 66);
            this.liczbaA_3.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.liczbaA_3.Name = "liczbaA_3";
            this.liczbaA_3.Size = new System.Drawing.Size(52, 20);
            this.liczbaA_3.TabIndex = 22;
            // 
            // liczbaA_2
            // 
            this.liczbaA_2.Location = new System.Drawing.Point(55, 38);
            this.liczbaA_2.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.liczbaA_2.Name = "liczbaA_2";
            this.liczbaA_2.Size = new System.Drawing.Size(52, 20);
            this.liczbaA_2.TabIndex = 23;
            // 
            // liczbaA_4
            // 
            this.liczbaA_4.Location = new System.Drawing.Point(55, 92);
            this.liczbaA_4.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.liczbaA_4.Name = "liczbaA_4";
            this.liczbaA_4.Size = new System.Drawing.Size(52, 20);
            this.liczbaA_4.TabIndex = 24;
            // 
            // liczbaB_2
            // 
            this.liczbaB_2.Location = new System.Drawing.Point(55, 181);
            this.liczbaB_2.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.liczbaB_2.Name = "liczbaB_2";
            this.liczbaB_2.Size = new System.Drawing.Size(52, 20);
            this.liczbaB_2.TabIndex = 25;
            // 
            // liczbaB_3
            // 
            this.liczbaB_3.Location = new System.Drawing.Point(55, 207);
            this.liczbaB_3.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.liczbaB_3.Name = "liczbaB_3";
            this.liczbaB_3.Size = new System.Drawing.Size(52, 20);
            this.liczbaB_3.TabIndex = 26;
            // 
            // liczbaB_4
            // 
            this.liczbaB_4.Location = new System.Drawing.Point(55, 233);
            this.liczbaB_4.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.liczbaB_4.Name = "liczbaB_4";
            this.liczbaB_4.Size = new System.Drawing.Size(52, 20);
            this.liczbaB_4.TabIndex = 27;
            // 
            // liczban
            // 
            this.liczban.Location = new System.Drawing.Point(55, 291);
            this.liczban.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.liczban.Name = "liczban";
            this.liczban.Size = new System.Drawing.Size(52, 20);
            this.liczban.TabIndex = 28;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 13);
            this.label1.TabIndex = 29;
            this.label1.Text = "OFN A";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 30;
            this.label2.Text = "OFN B";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 293);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 13);
            this.label3.TabIndex = 31;
            this.label3.Text = "n";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(153, 99);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 32;
            this.label4.Text = "wynik";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 605);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.liczban);
            this.Controls.Add(this.liczbaB_4);
            this.Controls.Add(this.liczbaB_3);
            this.Controls.Add(this.liczbaB_2);
            this.Controls.Add(this.liczbaA_4);
            this.Controls.Add(this.liczbaA_2);
            this.Controls.Add(this.liczbaA_3);
            this.Controls.Add(this.liczbaB_1);
            this.Controls.Add(this.liczbaA_1);
            this.Controls.Add(this.wynik_4);
            this.Controls.Add(this.wynik_3);
            this.Controls.Add(this.wynik_2);
            this.Controls.Add(this.wynik_1);
            this.Controls.Add(this.ArazyB);
            this.Controls.Add(this.Aprzezn);
            this.Controls.Add(this.Arazyn);
            this.Controls.Add(this.AminusB);
            this.Controls.Add(this.AplusB);
            this.Controls.Add(this.wykres);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.wykres)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaA_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaB_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaA_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaA_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaA_4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaB_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaB_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczbaB_4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.liczban)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart wykres;
        private System.Windows.Forms.Button AplusB;
        private System.Windows.Forms.Button AminusB;
        private System.Windows.Forms.Button Arazyn;
        private System.Windows.Forms.Button Aprzezn;
        private System.Windows.Forms.Button ArazyB;
        private System.Windows.Forms.Label wynik_1;
        private System.Windows.Forms.Label wynik_2;
        private System.Windows.Forms.Label wynik_3;
        private System.Windows.Forms.Label wynik_4;
        private System.Windows.Forms.NumericUpDown liczbaA_1;
        private System.Windows.Forms.NumericUpDown liczbaB_1;
        private System.Windows.Forms.NumericUpDown liczbaA_3;
        private System.Windows.Forms.NumericUpDown liczbaA_2;
        private System.Windows.Forms.NumericUpDown liczbaA_4;
        private System.Windows.Forms.NumericUpDown liczbaB_2;
        private System.Windows.Forms.NumericUpDown liczbaB_3;
        private System.Windows.Forms.NumericUpDown liczbaB_4;
        private System.Windows.Forms.NumericUpDown liczban;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

