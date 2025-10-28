namespace epugaRepasoS4.Views;

public partial class dos : ContentPage
{
	public dos(string usuario)
	{
		InitializeComponent();
		DisplayAlert("Bienvenida", $"Bienvenido {usuario}", "Cerrar");
        lblUsuario.Text = "USUARIO CONECTADO " + usuario;	
	}

    private void btnEnviar_Clicked(object sender, EventArgs e)
    {
		try
		{
			string nombre = txtNombre.Text;
			int edad =  Convert.ToInt32(txtEdad.Text);
			string fecha = dpFecha.ToString();

			Navigation.PushAsync(new tres(nombre, edad, fecha));
		}
		catch (Exception ex)
		{
			throw;
		}
    }
}