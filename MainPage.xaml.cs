using System.Threading.Tasks;

namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int ilB1 = 0;
        int ilB2 = 0;
        int ilB3 = 0;

        float fr = 0;
        int iAcertouCont= 0;
        int iErrouCont = 0;

        Random rand = new Random();
        public MainPage()
        {
            InitializeComponent();
            GerarJogo();
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            float fResult = 0.0f;
            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch(Exception ex)
            {
               await DisplayAlert("Erro", "Digite um valor  inválido", "OK");
                return;
            }


            if(fResult == fr)
            {
                iAcertouCont++;
                lbAcertou.Text = "Acertos: " + Convert.ToString(iAcertouCont);
                imR.Source = "win.png";
                GerarJogo();
            }
            else if (fResult != fr)
            {
                iErrouCont++;
                lbErrou.Text = "Erros: " + Convert.ToString(iErrouCont);
                imR.Source = "loose.png";
                GerarJogo();
            }

            await Task.Delay(2000);


        }



        private void GerarJogo()
        {
            ilB1 = rand.Next(1, 10);
            ilB2 = rand.Next(1, 5);
            ilB3 = rand.Next(1,10);




            lbl1.Text = Convert.ToString(ilB1);
            lbl3.Text = Convert.ToString(ilB3);


            switch(ilB2)
            {
                case 1:
                    lbl2.Text = "+";
                    fr = ilB1 + ilB3;
                    break;
                case 2:
                    lbl2.Text = "-";
                    fr = ilB1 - ilB3;
                    break;
                case 3:
                    lbl2.Text = "*";
                    fr = ilB1 * ilB3;
                    break;
                case 4:
                    lbl2.Text = "/";
                    fr = ilB1 / ilB3;
                    break;
            }





            txR.Text = "";
        }

   
    }
}
