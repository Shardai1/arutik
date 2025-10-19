using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WaterTrackerNew
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private int waterCount = 0;

        [RelayCommand]
        private void AddWater()
        {
            WaterCount++;
        }
    }
}