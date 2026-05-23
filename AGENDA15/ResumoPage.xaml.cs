using AGENDA15.Models;

namespace AGENDA15;

public partial class ResumoPage : ContentPage
{
    public ResumoPage(Evento evento)
    {
        InitializeComponent();

        BindingContext = evento;
    }
}