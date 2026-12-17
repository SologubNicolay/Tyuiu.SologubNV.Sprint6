namespace Tyuiu.SologubNV.Sprint6.Task6.V27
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            button2 = new Button();
            groupBox1 = new GroupBox();
            label1 = new Label();
            textBoxLoadFromFile = new TextBox();
            textBoxResult = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            toolTip1 = new ToolTip(components);
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GrayText;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(97, 46);
            button1.TabIndex = 8;
            button1.Text = "Открыть файл";
            toolTip1.SetToolTip(button1, "Открыть файл");
            button1.UseVisualStyleBackColor = false;
            button1.Click += buttonopenfile_click;
            // 
            // button2
            // 
            button2.Location = new Point(115, 12);
            button2.Name = "button2";
            button2.Size = new Size(90, 44);
            button2.TabIndex = 9;
            button2.Text = "Выполнить действия";
            toolTip1.SetToolTip(button2, "Выпо");
            button2.UseVisualStyleBackColor = true;
            button2.Click += ButtonDone_click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 64);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(536, 100);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(527, 45);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            // 
            // textBoxLoadFromFile
            // 
            textBoxLoadFromFile.Location = new Point(14, 169);
            textBoxLoadFromFile.Multiline = true;
            textBoxLoadFromFile.Name = "textBoxLoadFromFile";
            textBoxLoadFromFile.ReadOnly = true;
            textBoxLoadFromFile.Size = new Size(191, 216);
            textBoxLoadFromFile.TabIndex = 11;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(354, 169);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(191, 216);
            textBoxResult.TabIndex = 12;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxResult);
            Controls.Add(textBoxLoadFromFile);
            Controls.Add(groupBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private GroupBox groupBox1;
        private Label label1;
        private TextBox textBoxLoadFromFile;
        private TextBox textBoxResult;
        private ToolTip toolTip1;
        private OpenFileDialog openFileDialog1;
    }
}
