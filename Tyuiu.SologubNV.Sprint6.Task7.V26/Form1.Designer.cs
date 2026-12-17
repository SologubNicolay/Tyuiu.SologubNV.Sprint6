namespace Tyuiu.SologubNV.Sprint6.Task7.V26
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            buttonDone = new Button();
            buttonSaveFile = new Button();
            groupBox1 = new GroupBox();
            label1 = new Label();
            dataGridViewIn = new DataGridView();
            dataGridViewOut = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogMatrix = new SaveFileDialog();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GrayText;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(97, 46);
            button1.TabIndex = 9;
            button1.Text = "Открыть файл";
            button1.UseVisualStyleBackColor = false;
            button1.Click += buttonOpenFile_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(115, 14);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(90, 44);
            buttonDone.TabIndex = 10;
            buttonDone.Text = "Выполнить действия";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonSaveFile
            // 
            buttonSaveFile.BackColor = SystemColors.GrayText;
            buttonSaveFile.Location = new Point(211, 14);
            buttonSaveFile.Name = "buttonSaveFile";
            buttonSaveFile.Size = new Size(97, 46);
            buttonSaveFile.TabIndex = 11;
            buttonSaveFile.Text = "Сохранить файл";
            buttonSaveFile.UseVisualStyleBackColor = false;
            buttonSaveFile.Click += buttonSaveFile_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 66);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(536, 100);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(489, 75);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            // 
            // dataGridViewIn
            // 
            dataGridViewIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn.Location = new Point(52, 182);
            dataGridViewIn.Name = "dataGridViewIn";
            dataGridViewIn.Size = new Size(455, 217);
            dataGridViewIn.TabIndex = 13;
            // 
            // dataGridViewOut
            // 
            dataGridViewOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut.Location = new Point(529, 182);
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.Size = new Size(259, 217);
            dataGridViewOut.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 169);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 15;
            label2.Text = "Ввод";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(529, 164);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 16;
            label3.Text = "Вывод";
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dataGridViewOut);
            Controls.Add(dataGridViewIn);
            Controls.Add(groupBox1);
            Controls.Add(buttonSaveFile);
            Controls.Add(buttonDone);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button buttonDone;
        private Button buttonSaveFile;
        private GroupBox groupBox1;
        private Label label1;
        private DataGridView dataGridViewIn;
        private DataGridView dataGridViewOut;
        private Label label2;
        private Label label3;
        private OpenFileDialog openFileDialogTask;
        private SaveFileDialog saveFileDialogMatrix;
    }
}
