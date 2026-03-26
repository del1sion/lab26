using System;
using System.IO;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace lab26
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFio.Text) ||
                string.IsNullOrWhiteSpace(txtPosition.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text) ||
                string.IsNullOrWhiteSpace(txtDate.Text) ||
                string.IsNullOrWhiteSpace(txtReason.Text) ||
                string.IsNullOrWhiteSpace(txtOrderNumber.Text))
            {
                MessageBox.Show(
                    "Заповніть усі поля.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string templatePath = Path.Combine(Application.StartupPath, "template.docx");

            if (!File.Exists(templatePath))
            {
                MessageBox.Show(
                    "Не знайдено файл template.docx.\nПокладіть його в папку запуску програми.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Word.Application wordApp = null;
            Word.Document wordDoc = null;

            try
            {
                wordApp = new Word.Application();
                wordApp.Visible = false;

                wordDoc = wordApp.Documents.Open(templatePath);

                FindAndReplace(wordApp, "{fio}", txtFio.Text);
                FindAndReplace(wordApp, "{posada}", txtPosition.Text);
                FindAndReplace(wordApp, "{viddil}", txtDepartment.Text);
                FindAndReplace(wordApp, "{datazv}", txtDate.Text);
                FindAndReplace(wordApp, "{pidstava}", txtReason.Text);
                FindAndReplace(wordApp, "{nakaz}", txtOrderNumber.Text);

                wordApp.Visible = true;

                MessageBox.Show(
                    "Документ успішно сформовано.",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Помилка під час створення документа:\n" + ex.Message,
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                if (wordDoc != null)
                {
                    try
                    {
                        wordDoc.Close(false);
                    }
                    catch
                    {
                    }
                }

                if (wordApp != null)
                {
                    try
                    {
                        wordApp.Quit(false);
                    }
                    catch
                    {
                    }
                }
            }
        }

        private void FindAndReplace(Word.Application wordApp, object findText, object replaceText)
        {
            object matchCase = false;
            object matchWholeWord = true;
            object matchWildcards = false;
            object matchSoundsLike = false;
            object matchAllWordForms = false;
            object forward = true;
            object wrap = Word.WdFindWrap.wdFindContinue;
            object format = false;
            object replace = Word.WdReplace.wdReplaceAll;

            wordApp.Selection.Find.ClearFormatting();
            wordApp.Selection.Find.Replacement.ClearFormatting();

            wordApp.Selection.Find.Execute(
                ref findText,
                ref matchCase,
                ref matchWholeWord,
                ref matchWildcards,
                ref matchSoundsLike,
                ref matchAllWordForms,
                ref forward,
                ref wrap,
                ref format,
                ref replaceText,
                ref replace);
        }
    }
}