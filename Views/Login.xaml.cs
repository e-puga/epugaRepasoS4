namespace epugaRepasoS4.Views;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private void btnIniciar_Clicked(object sender, EventArgs e)
    {
		try
		{
			string usuarioLogin = txtUsuario.Text;
			Navigation.PushAsync(new dos(usuarioLogin));
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error: " + ex.ToString());	
		}

    }
}