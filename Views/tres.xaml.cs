namespace epugaRepasoS4.Views;

public partial class tres : ContentPage
{
	public tres(string nombre, int edad, string fecha)
	{
		InitializeComponent();
		txtNombre.Text = nombre;
		txtEdad.Text = edad.ToString();
		txtFecha.Text = fecha;
	}

    private void btnSalir_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new Login());
    }
}