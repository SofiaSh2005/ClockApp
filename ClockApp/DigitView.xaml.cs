namespace ClockApp;

public partial class DigitView : ContentView
{
    private readonly BoxView[,] boxes = new BoxView[7, 5];

    private static readonly byte[,,] patterns = new byte[10, 7, 5]
    {
        // 0
        {{1,1,1,1,1},{1,0,0,0,1},{1,0,0,0,1},{1,0,0,0,1},{1,0,0,0,1},{1,0,0,0,1},{1,1,1,1,1}},
        // 1
        {{0,0,0,0,1},{0,0,0,1,1},{0,0,1,0,1},{0,1,0,0,1},{0,0,0,0,1},{0,0,0,0,1},{0,0,0,0,1}},
        // 2
        {{1,1,1,1,1},{0,0,0,0,1},{0,0,0,0,1},{1,1,1,1,1},{1,0,0,0,0},{1,0,0,0,0},{1,1,1,1,1}},
        // 3
        {{1,1,1,1,1},{0,0,0,0,1},{0,0,0,0,1},{1,1,1,1,1},{0,0,0,0,1},{0,0,0,0,1},{1,1,1,1,1}},
        // 4
        {{1,0,0,0,1},{1,0,0,0,1},{1,0,0,0,1},{1,1,1,1,1},{0,0,0,0,1},{0,0,0,0,1},{0,0,0,0,1}},
        // 5
        {{1,1,1,1,1},{1,0,0,0,0},{1,0,0,0,0},{1,1,1,1,1},{0,0,0,0,1},{0,0,0,0,1},{1,1,1,1,1}},
        // 6
        {{1,1,1,1,1},{1,0,0,0,0},{1,0,0,0,0},{1,1,1,1,1},{1,0,0,0,1},{1,0,0,0,1},{1,1,1,1,1}},
        // 7
        {{1,1,1,1,1},{0,0,0,0,1},{0,0,0,0,1},{0,0,0,0,1},{0,0,0,0,1},{0,0,0,0,1},{0,0,0,0,1}},
        // 8
        {{1,1,1,1,1},{1,0,0,0,1},{1,0,0,0,1},{1,1,1,1,1},{1,0,0,0,1},{1,0,0,0,1},{1,1,1,1,1}},
        // 9
        {{1,1,1,1,1},{1,0,0,0,1},{1,0,0,0,1},{1,1,1,1,1},{0,0,0,0,1},{0,0,0,0,1},{1,1,1,1,1}}
    };

    public static readonly BindableProperty DigitProperty =
        BindableProperty.Create(nameof(Digit), typeof(int), typeof(DigitView), 0, propertyChanged: OnDigitChanged);
    //свойство Digit может быть только у объектов типа DigitView и значение может быть только int
    //когда меняется цифра вызываем OnDigitChanged

    public int Digit //свойство меняем цифру через BindableProperty (авт.вызов перерисовки)
    {
        get => (int)GetValue(DigitProperty); //читать
        set => SetValue(DigitProperty, value); //записать
    }

    public DigitView() //загружаем DigitView.xaml и создаем пустую сетку
    {
        InitializeComponent();

        // Создаём 7×5 квадратиков
        for (int r = 0; r < 7; r++)
        for (int c = 0; c < 5; c++)
        {
            var box = new BoxView
            {
                CornerRadius = 5,
                WidthRequest = 18,
                HeightRequest = 18
            };
            grid.Add(box);
            Grid.SetRow(box, r);
            Grid.SetColumn(box, c);
            boxes[r, c] = box; //сохраняем ссылку на квадратик
        }

        Draw(0);
    }
    //обработчик события - цифра - сарое знач - новое знач
    private static void OnDigitChanged(BindableObject b, object o, object n)
    {
        if (b is DigitView view && n is int v) //проверяем тип и созд view и v
            view.Draw(v);
    }

    private void Draw(int num)
    {
        int d = num % 10;
        for (int r = 0; r < 7; r++)
        for (int c = 0; c < 5; c++)
        {

            bool isOn = patterns[d, r, c] == 1; //проверяем цифру строку и столбец (1 или 0)
            boxes[r, c].Color = isOn ? Colors.Black : Colors.White;
            }
    }
}