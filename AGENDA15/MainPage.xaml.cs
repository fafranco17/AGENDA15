using AGENDA15.Models;
using System;

namespace AGENDA15;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        int.TryParse(ParticipantesEntry.Text, out int participantes);
        decimal.TryParse(CustoEntry.Text, out decimal custo);

        var evento = new Evento
        {
            Nome = NomeEntry.Text,

            DataInicio = DataInicioPicker.Date ?? DateTime.Today,
            DataTermino = DataTerminoPicker.Date ?? DateTime.Today.AddDays(1),

            NumeroParticipantes = participantes,
            Local = LocalEntry.Text,
            CustoPorParticipante = custo
        };

        await Navigation.PushAsync(new ResumoPage(evento));
    }
}