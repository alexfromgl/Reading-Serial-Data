using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Reading_Serial_Data
{
    public class serialDataRichTextBox : RichTextBox
    {
        public serialDataRichTextBox()
        {
            this.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
            this.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            this.IsReadOnly = true;
        }

        public void AddSendCommand(string command)
        {
            Paragraph paragraph = new Paragraph() { TextAlignment = TextAlignment.Left, FontSize = 14, Foreground = Brushes.Gray, FontStyle = FontStyles.Italic };
            paragraph.Margin = new Thickness(0, 0, 0, 5);
            paragraph.Inlines.Add($"→ [{DateTime.Now.ToString("HH:mm:ss.fff")}] {command}");
            this.Document.Blocks.Add(paragraph);
            this.ScrollToEnd();
        }

        public void AddReceived(string receiveddata)
        {
            Paragraph paragraph = new Paragraph() { TextAlignment = TextAlignment.Left, FontSize = 18 };
            paragraph.Margin = new Thickness(0, 0, 0, 5);
            paragraph.Inlines.Add($"← [{DateTime.Now.ToString("HH:mm:ss.fff")}] {receiveddata}");
            this.Document.Blocks.Add(paragraph);
            this.ScrollToEnd();
        }
    }
}
