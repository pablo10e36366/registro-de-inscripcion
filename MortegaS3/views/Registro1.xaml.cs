using System.Linq;

namespace MortegaS3.views;

public partial class Registro1 : ContentPage
{
    public Registro1()
    {
        InitializeComponent();
    }

    private async void OnEnviarInscripcionClicked(object? sender, EventArgs e)
    {
        string identificacion = pickerIdentificacion.SelectedItem?.ToString()?.Trim() ?? "";
        string numero = txtNumero.Text?.Trim() ?? "";
        string apellidoP = txtApellidoPaterno.Text?.Trim() ?? "";
        string apellidoM = txtApellidoMaterno.Text?.Trim() ?? "";
        string nombres = txtNombres.Text?.Trim() ?? "";
        string telefono = txtTelefono.Text?.Trim() ?? "";
        string correo = txtCorreo.Text?.Trim() ?? "";
        string confirmar = txtConfirmarCorreo.Text?.Trim() ?? "";
        string carrera = pickerCarrera.SelectedItem?.ToString()?.Trim() ?? "";
        string modalidad = pickerModalidad.SelectedItem?.ToString()?.Trim() ?? "";
        string campus = pickerCampus.SelectedItem?.ToString()?.Trim() ?? "";

        // Validaciones paso a paso
        if (string.IsNullOrWhiteSpace(identificacion))
        {
            await DisplayAlert("Advertencia", "Selecciona el tipo de identificación.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(numero))
        {
            await DisplayAlert("Advertencia", "Ingresa el número de identificación.", "OK");
            return;
        }

        if (!numero.All(char.IsDigit))
        {
            await DisplayAlert("Advertencia", "El número de identificación solo debe contener números.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(apellidoP))
        {
            await DisplayAlert("Advertencia", "Ingresa el apellido paterno.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(apellidoM))
        {
            await DisplayAlert("Advertencia", "Ingresa el apellido materno.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(nombres))
        {
            await DisplayAlert("Advertencia", "Ingresa los nombres completos.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(telefono))
        {
            await DisplayAlert("Advertencia", "Ingresa el teléfono personal.", "OK");
            return;
        }

        if (!telefono.All(char.IsDigit))
        {
            await DisplayAlert("Advertencia", "El teléfono solo debe contener números.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(correo))
        {
            await DisplayAlert("Advertencia", "Ingresa el correo personal.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(confirmar))
        {
            await DisplayAlert("Advertencia", "Confirma el correo electrónico.", "OK");
            return;
        }

        if (!correo.Contains("@") || !correo.Contains("."))
        {
            await DisplayAlert("Advertencia", "Ingresa un correo electrónico válido.", "OK");
            return;
        }

        if (correo != confirmar)
        {
            await DisplayAlert("Advertencia", "Los correos no coinciden.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(carrera))
        {
            await DisplayAlert("Advertencia", "Selecciona una carrera.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(modalidad))
        {
            await DisplayAlert("Advertencia", "Selecciona una modalidad.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(campus))
        {
            await DisplayAlert("Advertencia", "Selecciona un campus.", "OK");
            return;
        }

        string mensaje =
            $"Tipo de identificación: {identificacion}\n" +
            $"Número: {numero}\n" +
            $"Apellidos: {apellidoP} {apellidoM}\n" +
            $"Nombres: {nombres}\n" +
            $"Teléfono: {telefono}\n" +
            $"Correo: {correo}\n" +
            $"Carrera: {carrera}\n" +
            $"Modalidad: {modalidad}\n" +
            $"Campus: {campus}";

        await DisplayAlert("Inscripción registrada", mensaje, "OK");
    }
}