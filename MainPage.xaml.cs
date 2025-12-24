namespace Clock;

public partial class MainPage : ContentPage
{
    readonly IDispatcherTimer _timer;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;

        _timer = Dispatcher.CreateTimer(); //таймер в уи потоке
        _timer.Interval = TimeSpan.FromMilliseconds(16); //примерно 60 кадров в секунду (16 миллисекунд)
        _timer.Tick += (s, e) => UpdateClock();
        _timer.Start();

        UpdateClock(); // пересчёт углов и обновление позиций стрелок
    }

    public string TimeText { get; set; } = "";

    void UpdateClock()
    {
        var now = DateTime.Now;
        //обновление текста
        TimeText = now.ToString("HH:mm:ss");
        OnPropertyChanged(nameof(TimeText));

        //точный расчет углов через секунды
        double totalSeconds = now.TimeOfDay.TotalSeconds;
        double secAngle = totalSeconds * 6.0; //360/60
        double minAngle = totalSeconds * 0.1; //360/3600
        double hourAngle = totalSeconds * (360.0 / (12 * 3600.0)); //полный оборот за 12часов

        //установка поворотов
        SecondHand.Rotation = secAngle;
        MinuteHand.Rotation = minAngle;
        HourHand.Rotation = hourAngle;
    }
}