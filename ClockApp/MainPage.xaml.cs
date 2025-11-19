namespace ClockApp;

public partial class MainPage : ContentPage //класс наследуется от стандартной страницы MAUI
{
    public double ColonOpacity { get; set; } = 1; //прозрачность двоеточия (изначально = 1) (читаем и записываем значение)
    public double SecondColonOpacity { get; set; } = 1;

    public MainPage()
    {
        InitializeComponent(); //дизайн из файла MainPage.xaml (цифры и двоеточия)
        BindingContext = this;

        Device.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            var n = DateTime.Now;

            // Часы и минуты
            H1.Digit = n.Hour / 10;
            H2.Digit = n.Hour % 10;
            M1.Digit = n.Minute / 10;
            M2.Digit = n.Minute % 10;

            // секунды
            S1.Digit = n.Second / 10;
            S2.Digit = n.Second % 10;

            
            ColonOpacity = n.Second % 2 == 0 ? 1 : 0;
            OnPropertyChanged(nameof(ColonOpacity)); //все кто зависит от этого свойства обновляются

           
            SecondColonOpacity = n.Second % 2 == 0 ? 1 : 0; ;
            OnPropertyChanged(nameof(SecondColonOpacity));


            return true;
        });
    }
}