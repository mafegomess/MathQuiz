namespace MathQuiz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Random randomizer = new Random();
        int parcela1;
        int parcela2;

        int minuendo;
        int subtraendo;

        int multiplicando;
        int multiplicador;

        int dividendo;
        int divisor;
        int timeLeft;

        public void StartTheQuiz()
        {
            parcela1 = randomizer.Next(51);
            parcela2 = randomizer.Next(51);

            plusLeftLabel.Text = parcela1.ToString();
            plusRightLabel.Text = parcela2.ToString();

            soma.Value = 0;

            minuendo = randomizer.Next(1, 101);
            subtraendo = randomizer.Next(1, minuendo);
            minusLeftLabel.Text = minuendo.ToString();
            minusRightLabel.Text = subtraendo.ToString();
            diferença.Value = 0;

            multiplicando = randomizer.Next(2, 11);
            multiplicador = randomizer.Next(2, 11);
            timesLeftLabel.Text = multiplicando.ToString();
            timesRightLabel.Text = multiplicador.ToString();
            produto.Value = 0;

            divisor = randomizer.Next(2, 11);
            int temporaryQuotient = randomizer.Next(2, 11);
            dividendo = divisor * temporaryQuotient;
            dividedLeftLabel.Text = dividendo.ToString();
            dividedRightLabel.Text = divisor.ToString();
            quociente.Value = 0;

            timeLeft = 30;
            timeLabel.Text = "30 segundos";
            timer1.Start();
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            StartTheQuiz();
            startButton.Enabled = false;
        }
        private bool CheckTheAnswer()
        {
            if ((parcela1 + parcela2 == soma.Value)
                && (minuendo - subtraendo == diferença.Value)
                && (multiplicando * multiplicador == produto.Value)
                && (dividendo / divisor == quociente.Value))
                return true;
            else
                return false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (CheckTheAnswer())
            {
                timer1.Stop();
                MessageBox.Show("Você acertou todas as questões, parabéns!!!");
                startButton.Enabled = true;
            }
            else if (timeLeft > 0)
            {
                timeLeft = timeLeft - 1;
                timeLabel.Text = timeLeft + " segundos";
            }
            else
            {
                timer1.Stop();
                timeLabel.Text = "Fim do tempo!";
                MessageBox.Show("Você não terminou a tempo");
                soma.Value = parcela1 + parcela2;
                diferença.Value = minuendo - subtraendo;
                produto.Value = multiplicando * multiplicador;
                quociente.Value = dividendo / divisor;
                startButton.Enabled = true;
            }
        }

        private void resposta_Enter(object sender, EventArgs e)
        {
            NumericUpDown answerBox = sender as NumericUpDown;

            if (answerBox != null)
            {
                int lengthOfAnswer = answerBox.Value.ToString().Length;
                answerBox.Select(0, lengthOfAnswer);
            }
        }
    }
}
