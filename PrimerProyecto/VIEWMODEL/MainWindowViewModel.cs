using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PrimerProyecto.VIEW
{
    public partial class MainWindowViewModel : ObservableObject

    {
        [ObservableProperty]
        private string originalName = "";

        [ObservableProperty]
        private string newName = "";
        //Lo unico que la diferencia es que la primera

        [ObservableProperty]
        private string result = "";

        [RelayCommand]
        private void Replace() 
        {
            Result = $"Hola {NewName}, antes te llamabas {OriginalName}";
        }    
            
        
    }
}
