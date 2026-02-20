namespace MailAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);
                string msg = "";

                if (gasolina * 0.7 >= etanol)
                { msg = "Etanol compensará mais"; }
                else
                { msg = "Etanol compensará mais"; }

                DisplayAlert("Aviso", msg, "Fechar");
            }
            catch (Exception ex)
            { 
                DisplayAlert("Ops", ex.Message, "Fechar");
            }

        }
    }
}
