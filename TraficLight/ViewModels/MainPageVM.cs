using __XamlGeneratedCode__;
using System.Windows.Input;
using TraficLight.Models;

namespace TraficLight.ViewModels
{
    internal class MainPageVM:ObservableObject
    {
        private ModelsLogic.TraficLight tl = new ();
        public ICommand ChangeLightCommand { get => new Command(ChangeLight); }
        public ICommand SwithAutoChangeCommand { get => new Command(SwithAutoChange); }
        public ICommand Submit { get => new Command(ChangeMS); }
        public int NumOfSecs {  get => tl.NumOfSecs; set => tl.NumOfSecs = value; }
        private void SwithAutoChange()
        {
            tl.SwithAutoChange();
            OnPropertyChanged(nameof(SwitchChangeLightText));
        }

        public Color RedColor => tl.RedColor;
        public Color YellowColor => tl.YellowColor;
        public Color GreenColor => tl.GreenColor;
        public string LightImage => tl.LightImage;
        public string SwitchChangeLightText => tl.SwitchChangeLightText;
        private void ChangeLight()
        {
            tl.ChangeLight();
            
        }
        public MainPageVM()
        {
            tl.LightChanged += OnLightChanged;
        }

        private void OnLightChanged(object? sender, LightChengedEventArgs e)
        {
            ColorChanged(e.Light);
        }

        private void ColorChanged(TraficLightModel.TraficLight light)
        {
            switch(light)
            {
                case TraficLightModel.TraficLight.Red:
                    OnPropertyChanged(nameof(RedColor));
                    break;
                case TraficLightModel.TraficLight.Yellow:
                    OnPropertyChanged(nameof(YellowColor));
                    break;
                case TraficLightModel.TraficLight.Green:
                    OnPropertyChanged(nameof(GreenColor));
                    break;
            }
            OnPropertyChanged(nameof(LightImage));
        }
        public void ChangeMS()
        {
            tl.ChangeTimer();
        }
    }
}
