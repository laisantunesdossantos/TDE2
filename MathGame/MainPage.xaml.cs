namespace MathGame;

public partial class MainPage : ContentPage
{
    Random rnd = new Random();

    int numero1;
    int numero2;
    string operacaoAtual = "+";
    int respostaCorreta;

    int acertos = 0;
    int erros = 0;
    int pontuacao = 0;
    int questaoAtual = 0;
    int tempoRestante = 30;

    const int TOTAL_QUESTOES = 10;

    public MainPage()
    {
        InitializeComponent();
    }

    void btIniciar_Clicked(object sender, EventArgs e)
    {
        if (pkOperacao.SelectedIndex == -1 || pkDificuldade.SelectedIndex == -1)
        {
            DisplayAlert("Atenção", "Escolha a operação e a dificuldade antes de começar.", "OK");
            return;
        }

        acertos = 0;
        erros = 0;
        pontuacao = 0;
        questaoAtual = 0;

        lbAcertou.Text = "Acertos: 0";
        lbErrou.Text = "Erros: 0";
        lbPontuacao.Text = "Pontuação: 0";

        NovaQuestao();
    }

    void NovaQuestao()
    {
        if (questaoAtual >= TOTAL_QUESTOES)
        {
            FinalizarJogo();
            return;
        }

        questaoAtual = questaoAtual + 1;
        lbProgresso.Text = "Questão " + questaoAtual + "/" + TOTAL_QUESTOES;

        // define o limite dos números conforme a dificuldade escolhida
        int limite = 10;
        if (pkDificuldade.SelectedIndex == 1)
            limite = 50;
        else if (pkDificuldade.SelectedIndex == 2)
            limite = 100;

        // define a operação escolhida
        string operacaoEscolhida = pkOperacao.SelectedItem.ToString();
        if (operacaoEscolhida == "Adição")
            operacaoAtual = "+";
        else if (operacaoEscolhida == "Subtração")
            operacaoAtual = "-";
        else if (operacaoEscolhida == "Multiplicação")
            operacaoAtual = "*";
        else
            operacaoAtual = "/";

        // sorteia os números
        numero1 = rnd.Next(1, limite + 1);
        numero2 = rnd.Next(1, limite + 1);

        if (operacaoAtual == "/")
        {
            // pra divisão dar sempre exata, montamos o número1 a partir do resultado
            numero2 = rnd.Next(1, 11);
            respostaCorreta = rnd.Next(1, limite + 1);
            numero1 = numero2 * respostaCorreta;
        }
        else if (operacaoAtual == "-")
        {
            // evita resultado negativo na subtração
            if (numero2 > numero1)
            {
                int troca = numero1;
                numero1 = numero2;
                numero2 = troca;
            }
            respostaCorreta = numero1 - numero2;
        }
        else if (operacaoAtual == "+")
        {
            respostaCorreta = numero1 + numero2;
        }
        else
        {
            respostaCorreta = numero1 * numero2;
        }

        lb1.Text = numero1.ToString();
        lb2.Text = operacaoAtual;
        lb3.Text = numero2.ToString();

        txR.Text = "";
        imR.Source = "question.png";

        IniciarTimer();
    }

    void IniciarTimer()
    {
        tempoRestante = 30;
        lbTimer.Text = "Tempo: " + tempoRestante + "s";
        lbTimer.TextColor = Colors.Green;

        // Dispatcher.StartTimer chama o código a cada 1 segundo
        // e continua chamando enquanto o código retornar "true"
        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            tempoRestante = tempoRestante - 1;
            lbTimer.Text = "Tempo: " + tempoRestante + "s";

            if (tempoRestante <= 10)
                lbTimer.TextColor = Colors.Red;

            if (tempoRestante <= 0)
            {
                erros = erros + 1;
                lbErrou.Text = "Erros: " + erros;
                imR.Source = "errado.png";
                NovaQuestao();
                return false; // para o timer
            }

            return true; // continua contando
        });
    }

    void btOK_Clicked(object sender, EventArgs e)
    {
        int respostaUsuario;
        bool ehNumero = int.TryParse(txR.Text, out respostaUsuario);

        if (!ehNumero)
        {
            DisplayAlert("Atenção", "Digite apenas números.", "OK");
            return;
        }

        if (respostaUsuario == respostaCorreta)
        {
            acertos = acertos + 1;
            lbAcertou.Text = "Acertos: " + acertos;
            imR.Source = "correto.png";

            // pontos base conforme a dificuldade
            int pontosBase = 10;
            if (pkDificuldade.SelectedIndex == 1)
                pontosBase = 20;
            else if (pkDificuldade.SelectedIndex == 2)
                pontosBase = 30;

            // bônus de velocidade = tempo que sobrou
            pontuacao = pontuacao + pontosBase + tempoRestante;
            lbPontuacao.Text = "Pontuação: " + pontuacao;
        }
        else
        {
            erros = erros + 1;
            lbErrou.Text = "Erros: " + erros;
            imR.Source = "errado.png";
        }

        NovaQuestao();
    }

    async void FinalizarJogo()
    {
        lbProgresso.Text = "Jogo finalizado!";
        lbTimer.Text = "Tempo: --";

        double percentual = (acertos * 100.0) / TOTAL_QUESTOES;

        string classificacao;
        if (percentual >= 90)
            classificacao = "Excelente!";
        else if (percentual >= 70)
            classificacao = "Muito bom!";
        else if (percentual >= 50)
            classificacao = "Bom, continue treinando!";
        else
            classificacao = "Precisa melhorar, tente novamente!";

        await DisplayAlert("Resultado Final",
            "Acertos: " + acertos + "/" + TOTAL_QUESTOES +
            "\nPontuação: " + pontuacao +
            "\n" + classificacao,
            "OK");
    }
}