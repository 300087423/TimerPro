using TimerPro.Custom;
namespace TimerPro;

public partial class MainPage : ContentPage
{
    private TimerLogic oTimerLogic = new TimerLogic();
    private bool isRunning = false;

    public MainPage()
    {
        InitializeComponent();
    }

    private void Start_OnClicked(object sender, EventArgs e)
    {
        isRunning = true;
        btnStart.IsEnabled = false;
        btnStop.IsEnabled = true;
            Dispatcher.StartTimer(TimeSpan.FromSeconds(1), (() =>
            {
                if (isRunning)
                {
                    oTimerLogic.SetTickCount();
                    lblDisplay.Text = oTimerLogic.GetFormatedString();
                }
             
                
                
                return isRunning;
            }) );
    }

    private void Stop_OnClicked(object sender, EventArgs e)
    {
        btnStop.IsEnabled =  false;
        btnStart.IsEnabled = true;
        isRunning = false;
    }

    private void Reset_OnClicked(object sender, EventArgs e)
    {
        oTimerLogic.Reset();
        lblDisplay.Text = oTimerLogic.GetFormatedString();
    }
}
