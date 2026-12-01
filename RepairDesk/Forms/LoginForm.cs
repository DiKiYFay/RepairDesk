using System.ComponentModel;
using RepairDesk.Core.Models;
using RepairDesk.Core.Services;
using RepairDesk.UI;

namespace RepairDesk.Forms;

[DesignerCategory("Code")]
public class LoginForm : Form
{
    private readonly AuthService _auth;
    private readonly TextBox _email = new() { PlaceholderText = "name@repair.test" };
    private readonly TextBox _password = new() { UseSystemPasswordChar = true };

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public User? CurrentUser { get; private set; }

    public LoginForm(AuthService auth)
    {
        _auth = auth;
        UiStyles.Apply(this);
        Text = "RepairDesk — вхід";
        ClientSize = new Size(440, 270);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var title = new Label
        {
            Text = "RepairDesk", Dock = DockStyle.Top, Height = 70,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.White, BackColor = UiStyles.Accent,
            TextAlign = ContentAlignment.MiddleCenter
        };
        var login = UiStyles.CreateButton("Увійти", primary: true);
        login.Click += (_, _) => TryLogin();
        AcceptButton = login;

        var fields = UiStyles.CreateFieldsPanel();
        UiStyles.AddField(fields, "Пошта", _email);
        UiStyles.AddField(fields, "Пароль", _password);
        fields.Controls.Add(login, 1, 2);

        Controls.Add(fields);
        Controls.Add(title);
    }

    private void TryLogin()
    {
        if (string.IsNullOrWhiteSpace(_email.Text) || _password.TextLength == 0)
        {
            UiStyles.ShowError(this, "Введіть пошту та пароль.");
            return;
        }

        CurrentUser = _auth.Login(_email.Text, _password.Text);
        if (CurrentUser is not null)
        {
            DialogResult = DialogResult.OK;
            return;
        }

        UiStyles.ShowError(this, "Неправильна пошта або пароль.");
        _password.Clear();
        _password.Focus();
    }
}
