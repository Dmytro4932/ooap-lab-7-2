using System;
using System.Windows.Forms;

namespace SimpleNotepad
{
    public partial class MainForm : Form
    {
        private CommandInvoker invoker = new CommandInvoker();

        public MainForm()
        {
            InitializeComponent();
        }

        private void BtnCut_Click(object sender, EventArgs e)
        {
            invoker.ExecuteCommand(new CutCommand(richTextBox1));
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            invoker.ExecuteCommand(new CopyCommand(richTextBox1));
        }

        private void BtnPaste_Click(object sender, EventArgs e)
        {
            invoker.ExecuteCommand(new PasteCommand(richTextBox1));
        }

        private void BtnItalic_Click(object sender, EventArgs e)
        {
            invoker.ExecuteCommand(new ItalicCommand(richTextBox1));
        }

        private void BtnUndo_Click(object sender, EventArgs e)
        {
            invoker.Undo();
        }
    }
}