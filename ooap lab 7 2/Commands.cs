using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleNotepad
{
    interface ICommand
    {
        void Execute();
        void Undo();
    }

    class CutCommand : ICommand
    {
        private RichTextBox rtb;
        private string backup;
        private int selectionStart;

        public CutCommand(RichTextBox rtb) { this.rtb = rtb; }

        public void Execute()
        {
            backup = rtb.SelectedText;
            selectionStart = rtb.SelectionStart;
            rtb.Cut();
        }

        public void Undo()
        {
            rtb.Text = rtb.Text.Insert(selectionStart, backup);
        }
    }

    class CopyCommand : ICommand
    {
        private RichTextBox rtb;
        private string backup;

        public CopyCommand(RichTextBox rtb) { this.rtb = rtb; }

        public void Execute()
        {
            backup = rtb.SelectedText;
            rtb.Copy();
        }

        public void Undo()
        {
            Clipboard.Clear(); // Для Undo копіювання очищаємо буфер
        }
    }

    class PasteCommand : ICommand
    {
        private RichTextBox rtb;
        private string backup;
        private int selectionStart;

        public PasteCommand(RichTextBox rtb) { this.rtb = rtb; }

        public void Execute()
        {
            backup = rtb.Text;
            selectionStart = rtb.SelectionStart;
            rtb.Paste();
        }

        public void Undo()
        {
            rtb.Text = backup;
        }
    }

    class ItalicCommand : ICommand
    {
        private RichTextBox rtb;
        private Font oldFont;
        private int selectionStart;
        private int selectionLength;

        public ItalicCommand(RichTextBox rtb) { this.rtb = rtb; }

        public void Execute()
        {
            selectionStart = rtb.SelectionStart;
            selectionLength = rtb.SelectionLength;
            oldFont = rtb.SelectionFont;
            if (oldFont != null)
                rtb.SelectionFont = new Font(oldFont, oldFont.Style ^ FontStyle.Italic);
        }

        public void Undo()
        {
            rtb.SelectionStart = selectionStart;
            rtb.SelectionLength = selectionLength;
            rtb.SelectionFont = oldFont;
        }
    }
}