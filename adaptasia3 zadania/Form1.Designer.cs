namespace adaptasia3_zadania
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.potok1 = new System.Windows.Forms.Button();
            this.potok2 = new System.Windows.Forms.Button();
            this.potoc3 = new System.Windows.Forms.Button();
            this.pagepotoc1 = new System.Windows.Forms.Button();
            this.dawnpotoc1 = new System.Windows.Forms.Button();
            this.pagepotoc2 = new System.Windows.Forms.Button();
            this.dawnpotoc2 = new System.Windows.Forms.Button();
            this.pagepotok3 = new System.Windows.Forms.Button();
            this.dawnpotoc3 = new System.Windows.Forms.Button();
            this.listBoxResults = new System.Windows.Forms.ListBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.sourceFileTextBox = new System.Windows.Forms.TextBox();
            this.destFolderTextBox = new System.Windows.Forms.TextBox();
            this.threadCountNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.browseSourceButton = new System.Windows.Forms.Button();
            this.browseDestButton = new System.Windows.Forms.Button();
            this.startButton = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.threadCountNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // potok1
            // 
            this.potok1.Location = new System.Drawing.Point(30, 32);
            this.potok1.Name = "potok1";
            this.potok1.Size = new System.Drawing.Size(75, 23);
            this.potok1.TabIndex = 0;
            this.potok1.Text = "поток 1";
            this.potok1.UseVisualStyleBackColor = true;
            this.potok1.Click += new System.EventHandler(this.potok1_Click);
            // 
            // potok2
            // 
            this.potok2.Location = new System.Drawing.Point(112, 31);
            this.potok2.Name = "potok2";
            this.potok2.Size = new System.Drawing.Size(75, 23);
            this.potok2.TabIndex = 2;
            this.potok2.Text = "поток 2";
            this.potok2.UseVisualStyleBackColor = true;
            this.potok2.Click += new System.EventHandler(this.potok2_Click);
            // 
            // potoc3
            // 
            this.potoc3.Location = new System.Drawing.Point(193, 31);
            this.potoc3.Name = "potoc3";
            this.potoc3.Size = new System.Drawing.Size(75, 23);
            this.potoc3.TabIndex = 3;
            this.potoc3.Text = "поток 3";
            this.potoc3.UseVisualStyleBackColor = true;
            this.potoc3.Click += new System.EventHandler(this.potoc3_Click);
            // 
            // pagepotoc1
            // 
            this.pagepotoc1.Location = new System.Drawing.Point(30, 75);
            this.pagepotoc1.Name = "pagepotoc1";
            this.pagepotoc1.Size = new System.Drawing.Size(75, 23);
            this.pagepotoc1.TabIndex = 4;
            this.pagepotoc1.Text = "увеличить приоретет ";
            this.pagepotoc1.UseVisualStyleBackColor = true;
            this.pagepotoc1.Click += new System.EventHandler(this.pagepotoc1_Click);
            // 
            // dawnpotoc1
            // 
            this.dawnpotoc1.Location = new System.Drawing.Point(30, 105);
            this.dawnpotoc1.Name = "dawnpotoc1";
            this.dawnpotoc1.Size = new System.Drawing.Size(75, 23);
            this.dawnpotoc1.TabIndex = 5;
            this.dawnpotoc1.Text = "уменьшить приоретет ";
            this.dawnpotoc1.UseVisualStyleBackColor = true;
            this.dawnpotoc1.Click += new System.EventHandler(this.dawnpotoc1_Click);
            // 
            // pagepotoc2
            // 
            this.pagepotoc2.Location = new System.Drawing.Point(112, 74);
            this.pagepotoc2.Name = "pagepotoc2";
            this.pagepotoc2.Size = new System.Drawing.Size(75, 23);
            this.pagepotoc2.TabIndex = 6;
            this.pagepotoc2.Text = "увеличить приоретет ";
            this.pagepotoc2.UseVisualStyleBackColor = true;
            this.pagepotoc2.Click += new System.EventHandler(this.pagepotoc2_Click);
            // 
            // dawnpotoc2
            // 
            this.dawnpotoc2.Location = new System.Drawing.Point(112, 104);
            this.dawnpotoc2.Name = "dawnpotoc2";
            this.dawnpotoc2.Size = new System.Drawing.Size(75, 23);
            this.dawnpotoc2.TabIndex = 7;
            this.dawnpotoc2.Text = "уменьшить приоретет ";
            this.dawnpotoc2.UseVisualStyleBackColor = true;
            this.dawnpotoc2.Click += new System.EventHandler(this.dawnpotoc2_Click);
            // 
            // pagepotok3
            // 
            this.pagepotok3.Location = new System.Drawing.Point(194, 73);
            this.pagepotok3.Name = "pagepotok3";
            this.pagepotok3.Size = new System.Drawing.Size(75, 23);
            this.pagepotok3.TabIndex = 8;
            this.pagepotok3.Text = "увеличить приоретет ";
            this.pagepotok3.UseVisualStyleBackColor = true;
            this.pagepotok3.Click += new System.EventHandler(this.pagepotok3_Click);
            // 
            // dawnpotoc3
            // 
            this.dawnpotoc3.Location = new System.Drawing.Point(194, 104);
            this.dawnpotoc3.Name = "dawnpotoc3";
            this.dawnpotoc3.Size = new System.Drawing.Size(75, 23);
            this.dawnpotoc3.TabIndex = 9;
            this.dawnpotoc3.Text = "уменьшить приоретет ";
            this.dawnpotoc3.UseVisualStyleBackColor = true;
            this.dawnpotoc3.Click += new System.EventHandler(this.dawnpotoc3_Click);
            // 
            // listBoxResults
            // 
            this.listBoxResults.FormattingEnabled = true;
            this.listBoxResults.Location = new System.Drawing.Point(610, 31);
            this.listBoxResults.Name = "listBoxResults";
            this.listBoxResults.Size = new System.Drawing.Size(151, 225);
            this.listBoxResults.TabIndex = 10;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(610, 288);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(178, 150);
            this.dataGridView1.TabIndex = 12;
            // 
            // sourceFileTextBox
            // 
            this.sourceFileTextBox.Location = new System.Drawing.Point(30, 205);
            this.sourceFileTextBox.Name = "sourceFileTextBox";
            this.sourceFileTextBox.Size = new System.Drawing.Size(419, 20);
            this.sourceFileTextBox.TabIndex = 13;
            // 
            // destFolderTextBox
            // 
            this.destFolderTextBox.Location = new System.Drawing.Point(30, 235);
            this.destFolderTextBox.Name = "destFolderTextBox";
            this.destFolderTextBox.Size = new System.Drawing.Size(419, 20);
            this.destFolderTextBox.TabIndex = 14;
            // 
            // threadCountNumericUpDown
            // 
            this.threadCountNumericUpDown.Location = new System.Drawing.Point(30, 179);
            this.threadCountNumericUpDown.Name = "threadCountNumericUpDown";
            this.threadCountNumericUpDown.Size = new System.Drawing.Size(120, 20);
            this.threadCountNumericUpDown.TabIndex = 15;
            // 
            // browseSourceButton
            // 
            this.browseSourceButton.Location = new System.Drawing.Point(456, 201);
            this.browseSourceButton.Name = "browseSourceButton";
            this.browseSourceButton.Size = new System.Drawing.Size(75, 23);
            this.browseSourceButton.TabIndex = 16;
            this.browseSourceButton.Text = "выбор папки";
            this.browseSourceButton.UseVisualStyleBackColor = true;
            this.browseSourceButton.Click += new System.EventHandler(this.browseSourceButton_Click);
            // 
            // browseDestButton
            // 
            this.browseDestButton.Location = new System.Drawing.Point(456, 232);
            this.browseDestButton.Name = "browseDestButton";
            this.browseDestButton.Size = new System.Drawing.Size(75, 23);
            this.browseDestButton.TabIndex = 17;
            this.browseDestButton.Text = "button2";
            this.browseDestButton.UseVisualStyleBackColor = true;
            this.browseDestButton.Click += new System.EventHandler(this.browseDestButton_Click);
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(456, 262);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(75, 23);
            this.startButton.TabIndex = 18;
            this.startButton.Text = "button3";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(30, 261);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(289, 23);
            this.progressBar.TabIndex = 19;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.browseDestButton);
            this.Controls.Add(this.browseSourceButton);
            this.Controls.Add(this.threadCountNumericUpDown);
            this.Controls.Add(this.destFolderTextBox);
            this.Controls.Add(this.sourceFileTextBox);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.listBoxResults);
            this.Controls.Add(this.dawnpotoc3);
            this.Controls.Add(this.pagepotok3);
            this.Controls.Add(this.dawnpotoc2);
            this.Controls.Add(this.pagepotoc2);
            this.Controls.Add(this.dawnpotoc1);
            this.Controls.Add(this.pagepotoc1);
            this.Controls.Add(this.potoc3);
            this.Controls.Add(this.potok2);
            this.Controls.Add(this.potok1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.threadCountNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button potok1;
        private System.Windows.Forms.Button potok2;
        private System.Windows.Forms.Button potoc3;
        private System.Windows.Forms.Button pagepotoc1;
        private System.Windows.Forms.Button dawnpotoc1;
        private System.Windows.Forms.Button pagepotoc2;
        private System.Windows.Forms.Button dawnpotoc2;
        private System.Windows.Forms.Button pagepotok3;
        private System.Windows.Forms.Button dawnpotoc3;
        private System.Windows.Forms.ListBox listBoxResults;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox sourceFileTextBox;
        private System.Windows.Forms.TextBox destFolderTextBox;
        private System.Windows.Forms.NumericUpDown threadCountNumericUpDown;
        private System.Windows.Forms.Button browseSourceButton;
        private System.Windows.Forms.Button browseDestButton;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.ProgressBar progressBar;
    }
}

