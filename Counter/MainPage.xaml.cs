using Counter.Models;
using Counter.Services;

namespace Counter
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private List<CounterModel> counters;
        private CounterService counterService;

        public MainPage()
        {
            InitializeComponent();
            counters = new List<CounterModel>();
            counterService = new CounterService();

            LoadCounters();
        }

        private void MinusClickedBtn(object sender, EventArgs e)
        {
            count--;
            counterLabel.Text = count.ToString();
        }

        private void PlusClickedBtn(object sender, EventArgs e)
        {
            count++;
            counterLabel.Text = count.ToString();
        }

        private void AddNewCounterBtn(object sender, EventArgs e)
        {
            string name = CounterName.Text;

            if (string.IsNullOrWhiteSpace(name))
                name = $"Licznik {counters.Count + 1}";

            var counter = new CounterModel(name);
            counters.Add(counter);

            CreateCounterView(counter);

            counterService.SaveCounters(counters);

            CounterName.Text = "";
        }

        private void CreateCounterView(CounterModel counter)
        {
            var layout = new VerticalStackLayout { Spacing = 10 };

            layout.Children.Add(new Label
            {
                Text = counter.Name,
                FontSize = 20,
                HorizontalOptions = LayoutOptions.Center
            });

            var valueLabel = new Label
            {
                Text = counter.Value.ToString(),
                FontSize = 40,
                HorizontalOptions = LayoutOptions.Center
            };
            layout.Children.Add(valueLabel);

            var buttons = new HorizontalStackLayout
            {
                Spacing = 20,
                HorizontalOptions = LayoutOptions.Center
            };

            var minusBtn = new Button { Text = "-", WidthRequest = 70 };
            minusBtn.Clicked += (s, ev) =>
            {
                counter.Value--;
                valueLabel.Text = counter.Value.ToString();
                counterService.SaveCounters(counters);
            };

            var plusBtn = new Button { Text = "+", WidthRequest = 70 };
            plusBtn.Clicked += (s, ev) =>
            {
                counter.Value++;
                valueLabel.Text = counter.Value.ToString();
                counterService.SaveCounters(counters);
            };

            buttons.Children.Add(minusBtn);
            buttons.Children.Add(plusBtn);
            layout.Children.Add(buttons);

            CountersContainer.Children.Add(layout);
        }

        private void LoadCounters()
        {
            counters = counterService.LoadCounters();

            foreach (var counter in counters)
            {
                CreateCounterView(counter);
            }
        }
    }
}