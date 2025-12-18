namespace Memory_game
{
    public partial class Form1 : Form
    {

        Color[] colors =
        {
            Color.Red, Color.Blue, Color.Green, Color.Yellow,
            Color.Orange, Color.Magenta, Color.Brown, Color.Pink,
            Color.Red, Color.Blue, Color.Green, Color.Yellow,
            Color.Orange, Color.Magenta, Color.Brown, Color.Pink
        };

        Button[] buttons;

        Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Hazır olun oyun başlayır!", "Məlumar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            for (int i = 0; i < colors.Length; i++)
            {
                int index = random.Next(colors.Length);
                Color temp = colors[i];
                colors[i] = colors[index];
                colors[index] = temp;
            }

            buttons = new Button[]{
                btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8,
                btn9, btn10, btn11, btn12, btn13, btn14, btn15, btn16
            };

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].BackColor = colors[i];
            }

            await Task.Delay(1000);

            foreach (Button btn in buttons)
            {
                btn.BackColor = Color.LightGray;
                btn.Enabled = true;
            }
        }

        int s1 = 0, s2 = 0;

        bool isFirstClick = true;

        Button first, second;

        private void btn_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            for (int i = 0; i < buttons.Length; i++)
            {
                if (button == buttons[i])
                {
                    button.BackColor = colors[i];
                    break;
                }
            }

            if (isFirstClick)
            {
                first = button;
                button.Enabled = false;
                isFirstClick = false;
            }
            else
            {
                foreach (Button btn in buttons)
                {
                    btn.Enabled = false;
                }
                second = button;
                isFirstClick = true;
                checkMatch();
            }
        }

        private async void checkMatch()
        {
            if (first.BackColor == second.BackColor)
            {
                if (query.Text == "Oyunçu 1")
                {
                    MessageBox.Show("Oyunçu 1 doğru tapdı!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    s1++;
                    score1.Text = s1.ToString();
                }
                else
                {
                    MessageBox.Show("Oyunçu 2 doğru tapdı!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    s2++;
                    score2.Text = s2.ToString();
                }
                if (s1 + s2 == colors.Length / 2)
                {
                    first.Enabled = false;
                    second.Enabled = false;

                    await Task.Delay(1000);

                    if (s1 > s2)
                    {
                        MessageBox.Show("Oyunçu 1 qalib gəldi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (s2 > s1)
                    {
                        MessageBox.Show("Oyunçu 2 qalib gəldi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Oyun bərabərliklə nəticələndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    DialogResult dr = MessageBox.Show("Yeni oyuna başlamaq istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes) reset_Click(null, null);

                    return;
                }
            }
            else
            {
                await Task.Delay(1000);

                if (query.Text == "Oyunçu 1")
                {
                    query.Text = "Oyunçu 2";
                }
                else
                {
                    query.Text = "Oyunçu 1";
                }

                first.BackColor = Color.LightGray;
                second.BackColor = Color.LightGray;
                first.Enabled = true;
                second.Enabled = true;
            }

            foreach (Button btn in buttons)
            {
                if (btn != first && btn != second)
                {
                    btn.Enabled = true;
                }
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            foreach(Button btn in buttons)
            {
                btn.BackColor = Color.LightGray;
            }
            isFirstClick = true;
            s1 = 0;
            score1.Text = s1.ToString();
            s2 = 0;
            score2.Text = s2.ToString();
            Form1_Load(null, null);
        }

        private void exit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Oyundan çıxmaq istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
