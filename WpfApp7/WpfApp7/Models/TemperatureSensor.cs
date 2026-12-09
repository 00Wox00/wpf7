using System.ComponentModel;

namespace WpfApp7.Models
{
    public class TemperatureSensor : INotifyPropertyChanged
    {
        private string _sensorName = "Датчик 1";
        public string SensorName
        {
            get { return _sensorName; }
            set
            {
                if (_sensorName != value)
                {
                    _sensorName = value;
                    OnPropertyChanged("SensorName");
                }
            }
        }

        private double _temperature = 20;
        public double Temperature
        {
            get { return _temperature; }
            set
            {
                if (_temperature != value)
                {
                    _temperature = value;
                    OnPropertyChanged("Temperature");
                    OnPropertyChanged("IsNormal");
                }
            }
        }

        private double _minimum = 10;
        public double Minimum
        {
            get { return _minimum; }
            set
            {
                if (_minimum != value)
                {
                    _minimum = value;
                    OnPropertyChanged("Minimum");
                    OnPropertyChanged("IsNormal");
                }
            }
        }

        private double _maximum = 30;
        public double Maximum
        {
            get { return _maximum; }
            set
            {
                if (_maximum != value)
                {
                    _maximum = value;
                    OnPropertyChanged("Maximum");
                    OnPropertyChanged("IsNormal");
                }
            }
        }

        public bool IsNormal
        {
            get { return Temperature >= Minimum && Temperature <= Maximum; }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}