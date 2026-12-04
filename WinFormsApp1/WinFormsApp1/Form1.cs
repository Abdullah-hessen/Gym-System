namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // الالوان الي بستخدمها بكثره خزنتها في متغير
        Color bgColor = ColorTranslator.FromHtml("#121212");
        Color uniqueColor = ColorTranslator.FromHtml("#FF6B35");
        Color borderColor = ColorTranslator.FromHtml("#1E1E1E");
        Color foreColor = ColorTranslator.FromHtml("#FFFFFF");

        private Label welcome = new Label();
        private Label userName = new Label();
        private Label password = new Label();
        private TextBox typeUserName = new TextBox();
        private TextBox typePassword = new TextBox();
        private Button loginBtn = new Button();
        private Button exitBtn = new Button();
        GroupBox loginBox = new GroupBox();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            // لو في حاجه عاوز تضيفها في الفورم لازم الاول تحطها هنا الاول تحت الفورم لود عشان تظهرلك في الفورم الاول
            this.Controls.Add(welcome);
            this.Controls.Add(loginBox);

            this.Text = "Fit Gym";
            this.BackColor = bgColor;

            // ده موجودين عشان لو المستخدم داس بره الحقل تبع ميعملش اليوزر نيم يشيل الفوكس من عليه
            this.ActiveControl = welcome;
            this.Click += (s, ev) => this.ActiveControl = null;
            loginBox.Click += (s, ev) => this.ActiveControl = null;
            welcome.Click += (s, ev) => this.ActiveControl = null;

            loginBox.Controls.Add(userName);
            loginBox.Controls.Add(password);
            loginBox.Controls.Add(typeUserName);
            loginBox.Controls.Add(typePassword);
            loginBox.Controls.Add(loginBtn);
            loginBox.Controls.Add(exitBtn);

            welcome.Text = "Welcome to Fit Gym";
            welcome.ForeColor = uniqueColor;
            welcome.Font = new Font("Segoe UI", 36, FontStyle.Bold);
            welcome.AutoSize = true;
            welcome.Location = new Point((ClientSize.Width - welcome.Width) / 2, 30);

            loginBox.Text = "Login";
            loginBox.ForeColor = uniqueColor;
            loginBox.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            loginBox.Size = new Size((int)(ClientSize.Width * 0.8), 350);
            loginBox.Location = new Point((ClientSize.Width - loginBox.Width) / 2, welcome.Bottom + 80);

            userName.Text = "Username: ";
            userName.ForeColor = foreColor;
            userName.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            userName.AutoSize = true;
            userName.Location = new Point(50, 80);

            password.Text = "Password:";
            password.ForeColor = foreColor;
            password.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            password.AutoSize = true;
            password.Location = new Point(50, 140);

            typeUserName.PlaceholderText = "example230";
            typeUserName.Width = 260;
            typeUserName.Height = 30;
            typeUserName.Location = new Point(210, 80);

            typePassword.PlaceholderText = "Ex6A4m2Ple";
            typePassword.Width = 260;
            typePassword.Height = 30;
            typePassword.Location = new Point(210, 140);

            loginBtn.Text = "Login";
            loginBtn.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            loginBtn.Size = new Size(150, 50);
            loginBtn.Cursor = Cursors.Hand;
            loginBtn.ForeColor = foreColor;
            loginBtn.Location = new Point(60, 220);

            exitBtn.Text = "Exit";
            exitBtn.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            exitBtn.Size = new Size(150, 50);
            exitBtn.Cursor = Cursors.Hand;
            exitBtn.ForeColor = foreColor;
            exitBtn.Location = new Point(310, 220);
        }

        //private void loginBtn_Click(object sender, EventArgs e)
        //{
        //    if (typeUserName.Text == "admin")
        //}
    }
}
