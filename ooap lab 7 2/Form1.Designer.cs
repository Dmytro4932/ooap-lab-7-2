namespace SimpleNotepad
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button btnCut;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnPaste;
        private System.Windows.Forms.Button btnItalic;
        private System.Windows.Forms.Button btnUndo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.btnCut = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnPaste = new System.Windows.Forms.Button();
            this.btnItalic = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // richTextBox1
            this.richTextBox1.Location = new System.Drawing.Point(12, 50);
            this.richTextBox1.Size = new System.Drawing.Size(560, 350);
            this.richTextBox1.Name = "richTextBox1";

            // btnCut
            this.btnCut.Location = new System.Drawing.Point(12, 12);
            this.btnCut.Size = new System.Drawing.Size(75, 30);
            this.btnCut.Text = "Вирізати";
            this.btnCut.Click += new System.EventHandler(this.BtnCut_Click);

            // btnCopy
            this.btnCopy.Location = new System.Drawing.Point(93, 12);
            this.btnCopy.Size = new System.Drawing.Size(75, 30);
            this.btnCopy.Text = "Копіювати";
            this.btnCopy.Click += new System.EventHandler(this.BtnCopy_Click);

            // btnPaste
            this.btnPaste.Location = new System.Drawing.Point(174, 12);
            this.btnPaste.Size = new System.Drawing.Size(75, 30);
            this.btnPaste.Text = "Вставити";
            this.btnPaste.Click += new System.EventHandler(this.BtnPaste_Click);

            // btnItalic
            this.btnItalic.Location = new System.Drawing.Point(255, 12);
            this.btnItalic.Size = new System.Drawing.Size(75, 30);
            this.btnItalic.Text = "Курсив";
            this.btnItalic.Click += new System.EventHandler(this.BtnItalic_Click);

            // btnUndo
            this.btnUndo.Location = new System.Drawing.Point(336, 12);
            this.btnUndo.Size = new System.Drawing.Size(75, 30);
            this.btnUndo.Text = "Скасувати";
            this.btnUndo.Click += new System.EventHandler(this.BtnUndo_Click);

            // MainForm
            this.ClientSize = new System.Drawing.Size(584, 411);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.btnCut);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnPaste);
            this.Controls.Add(this.btnItalic);
            this.Controls.Add(this.btnUndo);
            this.Name = "MainForm";
            this.Text = "Простий Блокнот";
            this.ResumeLayout(false);
        }
    }
}