using System;
using System.Drawing;
using System.Windows.Forms;

namespace EscapeRoom
{
    internal static class InputBox
    {
        public static string Show(string prompt, string title)
        {
            using (var form = new Form())
            {
                form.Text = title;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ClientSize = new Size(300, 120);
                form.MinimizeBox = false;
                form.MaximizeBox = false;

                var label = new Label() { Left = 10, Top = 10, Width = 280, Text = prompt };
                var textBox = new TextBox() { Left = 10, Top = 35, Width = 280 };
                var ok = new Button() { Text = "OK", Left = 140, Width = 70, Top = 70, DialogResult = DialogResult.OK };
                var cancel = new Button() { Text = IdiomaManager.Obtener("InputBoxCancelar"), Left = 220, Width = 70, Top = 70, DialogResult = DialogResult.Cancel };

                ok.Click += (s, e) => { form.Close(); };
                cancel.Click += (s, e) => { textBox.Text = string.Empty; form.Close(); };

                form.Controls.Add(label);
                form.Controls.Add(textBox);
                form.Controls.Add(ok);
                form.Controls.Add(cancel);
                form.AcceptButton = ok;
                form.CancelButton = cancel;

                return form.ShowDialog() == DialogResult.OK ? textBox.Text : string.Empty;
            }
        }
    }
}
